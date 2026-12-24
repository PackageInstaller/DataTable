namespace VGame.YIUI
{
	[Preserve]
	public sealed class NewbieGuideLayerBlockRegistrar : IHotUpdateModuleRegistration
	{
		public void Register()
		{
			NewbieGuideLayerBlockBridge.Begin = BeginBlock;
			NewbieGuideLayerBlockBridge.End = EndBlock;
			Log.LogInfo((string)("[引导拦截][调试] Bridge.Register 已执行"));
		}

		private static int BeginBlock()
		{
			int num = 1;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				default:
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					num = ((panelMgr != null) ? 0 : 2);
					break;
				case 0:
				{
					int num2 = ((PanelMgr)(panelMgr)).BanLayerOptionForever();
					Log.LogInfo((string)(ZString.Format((string)("[引导拦截][调试] Bridge.BeginBlock code={0}"), (num2))));
					return num2;
				}
				}
			}
		}

		private static void EndBlock(int code)
		{
			if (code == 0)
			{
				return;
			}
			int num = 0;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				default:
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr == null)
					{
						return;
					}
					break;
				case 1:
					((PanelMgr)(panelMgr)).RecoverLayerOptionForever((code));
					Log.LogInfo((string)(ZString.Format((string)("[引导拦截][调试] Bridge.EndBlock code={0}"), (code))));
					return;
				}
				num = 1;
			}
		}
	}
}
