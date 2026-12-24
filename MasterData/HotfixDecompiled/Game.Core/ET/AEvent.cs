namespace ET
{
	public abstract class AEvent<A> : IEvent
	{
		public Type Type => typeof(A);

		protected abstract void Run(Scene scene, A evt);

		public virtual void Handle(Scene scene, A evt)
		{
			try
			{
				Run(scene, evt);
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
		}
	}
}
