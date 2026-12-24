namespace ET
{
	public abstract class AInvokeHandler<A, T> : IInvoke where A : struct
	{
		public Type Type => typeof(A);

		public abstract T Handle(A a);
	}
}
