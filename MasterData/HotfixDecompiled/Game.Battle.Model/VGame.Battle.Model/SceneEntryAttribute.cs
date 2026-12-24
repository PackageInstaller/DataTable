namespace VGame.Battle.Model
{
	public class SceneEntryAttribute : BaseAttribute
	{
		public SceneType SceneType { get; }

		public int SceneId { get; }

		public cfg.SysCommon.ESystemDomainType DefaultSystemDomain
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				SceneEntryAttribute sceneEntryAttribute = default;
				while (true)
				{
					SceneEntryAttribute sceneEntryAttribute2;
					int num3;
					switch (num)
					{
					default:
						sceneEntryAttribute2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							sceneEntryAttribute = sceneEntryAttribute2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						sceneEntryAttribute2 = sceneEntryAttribute;
						num3 = TraceRt.WI((num2), (411617771));
						goto IL_004a;
					case 0:
						{
							sceneEntryAttribute.<DefaultSystemDomain>k__BackingField = (cfg.SysCommon.ESystemDomainType)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						sceneEntryAttribute = sceneEntryAttribute2;
						num = 0;
						break;
					}
				}
			}
		}

		public SceneEntryAttribute(SceneType sceneType, int sceneId, cfg.SysCommon.ESystemDomainType defaultSystemDomain = cfg.SysCommon.ESystemDomainType.None)
		{
			SceneType = sceneType;
			SceneId = sceneId;
			((SceneEntryAttribute)(this)).DefaultSystemDomain = (cfg.SysCommon.ESystemDomainType)((int)defaultSystemDomain);
		}
	}
}
