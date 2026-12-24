namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public sealed class SettingsLoginEvent : AEvent<Evt_LoginData>
	{
		protected override void Run(Scene scene, Evt_LoginData evt)
		{
			int num = 2;
			SettingsComponent settingsComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					settingsComponent = ((Entity)(scene)).SettingsComp();
					num = ((settingsComponent == null) ? 3 : 1);
					break;
				case 3:
					Log.Warning((string)("[Settings] 登录成功，但 SettingsComponent 不存在"));
					return;
				default:
					if (evt.result != LoginResult.Success)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					Log.Info((string)("[Settings] 登录成功，加载设置数据"));
					((SettingsComponent)(settingsComponent)).LoadSettingsData();
					TraceRt.ViewEnter((ExprUtility.Xor((16034607), (444467075))));
					((Entity)(scene)).GetOrAddComponent<UISafeAreaAdpterComponent>();
					TraceRt.ViewExit();
					return;
				}
			}
		}
	}
}
