namespace ET
{
	public abstract class AInvokeHandler<A> : IInvoke where A : struct
	{
		public Type Type => typeof(A);

		public abstract void Handle(A a);
	}
}
