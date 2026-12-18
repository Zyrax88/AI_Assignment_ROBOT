public abstract class State
{
    public virtual void EnterState()
    {

    }
    public virtual bool Evaluate()
    {
        return true;
    }
}
