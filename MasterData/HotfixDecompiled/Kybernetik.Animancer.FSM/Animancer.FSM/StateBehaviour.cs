namespace Animancer.FSM
{
	public abstract class StateBehaviour : MonoBehaviour, IState
	{
		public virtual bool CanEnterState => true;

		public virtual bool CanExitState => true;

		public virtual void OnEnterState()
		{
			enabled = true;
		}

		public virtual void OnExitState()
		{
			if (!(this == null))
			{
				enabled = false;
			}
		}
	}
}
