namespace Animancer
{
	[Serializable]
	public class UnityEvent : UnityEngine.Events.UnityEvent, IInvokable, IPolymorphic
	{
		void IInvokable.Invoke()
		{
			Invoke();
		}
	}
}
