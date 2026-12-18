using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;

    [SerializeField] float aggroRange;
    [SerializeField] float shootRange;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        //MoveNorth();

        // Maybe update your statemachine here? ;)

        if(Vector3.Distance(transform.position, ThirdPersonMovement.playerPosition) < aggroRange)
        {
            controller.moveBuffer.Clear();
            List<Vector2Int> path = BFSGetPath(ThirdPersonMovement.playerPosition);
            controller.SetMoveBuffer(path);

            if(Vector3.Distance(transform.position, ThirdPersonMovement.playerPosition) < shootRange)
            {

                if (controller.shootBuffer.Count > 0)
                {
                    controller.shootBuffer.Clear();
                }

                if (controller.shootBuffer.Count == 0)
                {
                    controller.moveBuffer.Clear();
                    controller.AddShootBuffer(ThirdPersonMovement.playerPosition - new Vector3(0, 1f, 0));
                }
            }


        } 
        else
        {
            if (controller.moveBuffer.Count == 0)
            {
                controller.SetMoveBuffer(BFSGetPath(transform.position + new Vector3(Random.Range(-5, 5), 0, Random.Range(-5, 5)))); //Scouting
            }
        }
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    class BFSNode
    {
        public BFSNode(Vector2Int aPosition)
        { 
            position = aPosition;
        }
        public BFSNode parent = null;
        public Vector2Int position;
    }

    public List<Vector2Int> BFSGetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        List<BFSNode> visitiedNodes = new();
        Queue<BFSNode> UnvisitiedNodes = new();

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)

        BFSNode start = new BFSNode(controller.GetPosition(transform.position));
        UnvisitiedNodes.Enqueue(start);
        visitiedNodes.Add(start);

        BFSNode goal = new BFSNode(controller.GetPosition(aGoal));

        if (!controller.IsWalkable(start.position) || !controller.IsWalkable(goal.position))
        {
            return path;
        }

        BFSNode current = null;

        while (UnvisitiedNodes.Count > 0)
        {
            current = UnvisitiedNodes.Dequeue();
            BFSNode tempParent = current;
            List<Vector2Int> neighbors = controller.GetNeighbors(current.position);

            if(current.position == goal.position)
            {
                Debug.Log("BFS Reached the goal");
                break;
            }

            for (int i = 0; i < neighbors.Count && !visitiedNodes.Contains(goal); i++)
            {
                bool canAddNeighbour = true;
                if (controller.CanStep(current.position, neighbors[i]))
                {
                    foreach(BFSNode visited in visitiedNodes)
                    {
                        if(visited.position == neighbors[i])
                        {
                            canAddNeighbour = false;
                            break;
                        }
                    }

                    if (canAddNeighbour)
                    {
                        visitiedNodes.Add(new BFSNode(neighbors[i]) { parent = tempParent });
                        UnvisitiedNodes.Enqueue(new BFSNode(neighbors[i]) {parent = tempParent});
                    }
                }
            }
        }

        while (current.position != start.position)
        {
            path.Add(current.position);
            current = current.parent;
        }   

        path.Reverse();
        return path;
    }
}
