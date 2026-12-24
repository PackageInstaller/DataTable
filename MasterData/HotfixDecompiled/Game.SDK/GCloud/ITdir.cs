namespace GCloud
{
	public interface ITdir
	{
		event QueryAllHandler QueryAllEvent;

		event QueryTreeHandler QueryTreeEvent;

		event QueryLeafHandler QueryLeafEvent;

		event GetAccountBatchHandler GetAccountBatchEvent;

		bool Initialize(TdirInitInfo initInfo);

		int QueryTree(int treeId);

		int QueryLeaf(int treeId, int leafId);

		int GetAccountBatch(int treeId, OpenIdList openIds);

		void Update();

		bool IsConnected();

		void Close();
	}
}
