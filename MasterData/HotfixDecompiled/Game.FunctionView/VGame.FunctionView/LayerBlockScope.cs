namespace VGame.FunctionView
{
	internal sealed class LayerBlockScope : IInteractionBlockScope, IDisposable
	{
		private readonly int _code;

		private bool _released;

		private LayerBlockScope()
		{
			_code = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).BanLayerOptionForever();
		}

		public static IInteractionBlockScope Create()
		{
			switch (0)
			{
			default:
				if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
				{
					return null;
				}
				return new LayerBlockScope();
			}
		}

		public void Dispose()
		{
			int num = 0;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_released)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					return;
				case 2:
				{
					_released = (byte)(1) != 0;
					PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr2 == null)
					{
						panelMgr = panelMgr2;
						num = 1;
					}
					else
					{
						panelMgr = panelMgr2;
						num = 3;
					}
					break;
				}
				case 3:
					((PanelMgr)(panelMgr)).RecoverLayerOptionForever((_code));
					return;
				}
			}
		}
	}
}
