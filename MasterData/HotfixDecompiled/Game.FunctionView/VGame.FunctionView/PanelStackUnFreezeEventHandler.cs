namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class PanelStackUnFreezeEventHandler : AEvent<Evt_UnFreezePanelStack>
	{
		protected override void Run(Scene scene, Evt_UnFreezePanelStack a)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).UnfreezePanelStackManagement())
					{
						break;
					}
					return;
				case 1:
					Log.Error((string)("[System][Domain]切域时存在残留Panel冻结快照，兜底解冻UI冻结堆栈"));
					return;
				}
				num = 1;
			}
		}
	}
}
