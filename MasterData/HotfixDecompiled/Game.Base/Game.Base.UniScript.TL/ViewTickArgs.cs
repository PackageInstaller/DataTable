namespace Game.Base.UniScript.TL
{
	internal sealed class ViewTickArgs
	{
		public FP Time;

		public FP Previous;

		[PoolManualRelease("ViewCallbackInvoker.Execute 执行时归还，命令被丢时由 Discard 归还")]
		internal static readonly ObjectPool<ViewTickArgs> Pool = new ObjectPool<ViewTickArgs>(null, null);
	}
}
