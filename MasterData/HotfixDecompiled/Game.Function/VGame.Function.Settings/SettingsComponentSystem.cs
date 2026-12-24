namespace VGame.Function.Settings
{
	[FriendOf(typeof(SettingsComponent))]
	public static class SettingsComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_SettingsComponent_ResetSystem : ResetSystem<SettingsComponent>
		{
			protected override void Reset(SettingsComponent self)
			{
				SettingsComponentSystem.Reset((SettingsComponent)(self));
			}
		}

		[EntitySystem]
		private static void Reset(this SettingsComponent self)
		{
		}

		public static bool GetAutoJumpReadPlot(this SettingsComponent self)
		{
			int num = ((self != null) ? 0 : 4);
			SettingsData settingsData = default;
			bool? flag2 = default;
			while (true)
			{
				bool? flag3;
				switch (num)
				{
				case 0:
				{
					SettingsData settingsData2 = ((SettingsComponent)(self)).SettingsData;
					if (settingsData2 == null)
					{
						settingsData = settingsData2;
						num = 3;
					}
					else
					{
						settingsData = settingsData2;
						num = 2;
					}
					break;
				}
				default:
					flag3 = null;
					goto IL_0085;
				case 2:
					flag3 = ((SettingsData)(settingsData)).AutoJumpReadPlot;
					goto IL_0085;
				case 3:
					flag3 = null;
					goto IL_0085;
				case 1:
					{
						bool? flag = flag2;
						return flag == true;
					}
					IL_0085:
					flag2 = flag3;
					num = 1;
					break;
				}
			}
		}

		public static SettingsComponent SettingsComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<SettingsComponent>();
		}

		public static void AssembleDomainComponents(this SettingsComponent self)
		{
		}

		public static void DisassembleDomainComponents(this SettingsComponent self)
		{
		}
	}
}
