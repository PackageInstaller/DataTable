namespace ET
{
	public interface IPresentationCommandInvoker
	{
		void Execute(object target, object argument, long extra);
	}
}
