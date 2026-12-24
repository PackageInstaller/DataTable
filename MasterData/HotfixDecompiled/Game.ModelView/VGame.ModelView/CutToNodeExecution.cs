namespace VGame.ModelView
{
	public class CutToNodeExecution
	{
		public Action<ICutToNodeBase, AGlobalScriptBase, int> _cutToNodeDelayCallback;

		public ICutToNodeBase _cacheNode;

		public int _param;
	}
}
