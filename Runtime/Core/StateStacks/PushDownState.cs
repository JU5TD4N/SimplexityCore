using System.Collections.Generic;
using GrumpyCatGames.Simplexity.Common.Extensions;

namespace GrumpyCatGames.Runtime.Core.StateStacks
{
    public class PushDownState
    {
        private readonly Stack<State> _stateStack;
        
        public Context Context;
        
        public State CurrentState => _stateStack.Count > 0 ? _stateStack.Peek() : null;

        public PushDownState(Context context)
        {
            Context = context;
        }
        
        public void AddState(State newState)
        {
            _stateStack.Push(newState);
            newState.Enter();
        }

        public void DropState()
        {
            if (_stateStack.Count.IsZero()) return;
            
            CurrentState.Exit();
            _stateStack.Pop();
        }
        
        public void Update() => CurrentState?.Update();
        
        public void SetContext(Context context) => Context = context;
    }
    
    public struct Context {}
}