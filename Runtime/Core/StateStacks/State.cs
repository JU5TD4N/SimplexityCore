namespace GrumpyCatGames.Runtime.Core.StateStacks
{
    public abstract class State
    {
        protected readonly PushDownState pushDownState;

        protected State(PushDownState pushDownState)
        {
            this.pushDownState = pushDownState;
        }
        
        public abstract void Enter();
        public abstract void Update();
        public abstract void Exit();
    }
}