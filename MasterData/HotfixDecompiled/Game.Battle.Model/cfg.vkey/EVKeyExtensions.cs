namespace cfg.vkey
{
	public static class EVKeyExtensions
	{
		private static readonly Dictionary<byte, string> enumToStringCache = new Dictionary<byte, string>();

		public static CVKeyTemplate GetPoseVkeyTemplate(this cfg.attackCombo.EPoseDirection dir, int character)
		{
			int num = 1;
			PoseVkeyMap poseVkeyMap = default;
			while (true)
			{
				PoseVkeyMap poseVkeyMap2;
				switch (num)
				{
				default:
					poseVkeyMap2 = ((TbPoseVkeyMap)(((Tables)(CfgManager.tables)).TbPoseVkeyMap)).Get((character), (cfg.attackCombo.EPoseDirection)((int)dir));
					if (poseVkeyMap2 == null)
					{
						poseVkeyMap = poseVkeyMap2;
						num = 0;
						break;
					}
					goto IL_008b;
				case 0:
					poseVkeyMap2 = ((TbPoseVkeyMap)(((Tables)(CfgManager.tables)).TbPoseVkeyMap)).Get((0), (cfg.attackCombo.EPoseDirection)(0));
					goto IL_008b;
				case 2:
					{
						return ((PoseVkeyMap)(poseVkeyMap)).VkeyTemplate_Ref;
					}
					IL_008b:
					poseVkeyMap = poseVkeyMap2;
					num = 2;
					break;
				}
			}
		}

		public static string ToCachedString(this EInputKey value)
		{
			int num = 1;
			string value2;
			while (true)
			{
				switch (num)
				{
				default:
					value2 = string.Empty;
					if (!enumToStringCache.TryGetValue((byte)value, out value2))
					{
						goto IL_004b;
					}
					break;
				case 0:
					value2 = value.ToString();
					enumToStringCache[(byte)value] = value2;
					break;
				}
				break;
				IL_004b:
				num = 0;
			}
			return value2;
		}
	}
}
