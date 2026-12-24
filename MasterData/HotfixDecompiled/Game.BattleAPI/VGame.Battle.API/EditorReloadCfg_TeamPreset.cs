namespace VGame.Battle.API
{
	[Event(SceneType.Current)]
	public class EditorReloadCfg_TeamPreset : AEvent<EVT_EditorReloadCfg>
	{
		protected override void Run(Scene scene, EVT_EditorReloadCfg argv)
		{
			int num = 0;
			TeamPresetComponent teamPresetComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					teamPresetComponent = ((Entity)(scene)).GetComponent<TeamPresetComponent>();
					if (teamPresetComponent == null)
					{
						return;
					}
					break;
				case 1:
					((TeamPresetComponent)(teamPresetComponent)).FreshCfgConfig();
					return;
				}
				num = 1;
			}
		}
	}
}
