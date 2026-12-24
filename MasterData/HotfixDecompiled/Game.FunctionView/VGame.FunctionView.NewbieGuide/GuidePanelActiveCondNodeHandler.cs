namespace VGame.FunctionView.NewbieGuide
{
	public class GuidePanelActiveCondNodeHandler : AGuideBoolCondNodeHandler<GuidePanelActiveCondNode>
	{
		protected override bool Evaluate(GuidePanelActiveCondNode node)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (YIUIFramework.Singleton<PanelMgr>.Exist ? 1 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					num = (string.IsNullOrEmpty(node.PanelName) ? 3 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)(node.PanelName), ((node.ActiveRequired ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}
	}
}
