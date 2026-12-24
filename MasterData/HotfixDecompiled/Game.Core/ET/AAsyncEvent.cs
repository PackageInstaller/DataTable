namespace ET
{
	public abstract class AAsyncEvent<A> : IEvent
	{
		public Type Type => typeof(A);

		protected abstract ETTask Run(Scene scene, A evt);

		public virtual async ETTask Handle(Scene scene, A evt)
		{
			try
			{
				await Run(scene, evt);
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
		}
	}
}
