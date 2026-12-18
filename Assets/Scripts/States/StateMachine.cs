using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    List<State> acceptableStates = new();
    State currentState;

    private void Update()
    {
        currentState.Evaluate();
    }
}
