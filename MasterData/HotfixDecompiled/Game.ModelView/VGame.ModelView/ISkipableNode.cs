namespace VGame.ModelView
{
	public interface ISkipableNode
	{
		bool canSkip { get; }

		FlowOutput skipOutput { get; }

		Flow cachedFlow { get; }

		string waitPanelCloseName { get; set; }

		ETTask waitPanelCloseTcs { get; set; }
	}
}
