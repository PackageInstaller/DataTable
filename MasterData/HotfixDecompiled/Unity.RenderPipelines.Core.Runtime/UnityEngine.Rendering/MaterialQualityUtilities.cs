namespace UnityEngine.Rendering
{
	[MovedFrom("Utilities")]
	public static class MaterialQualityUtilities
	{
		public static string[] KeywordNames = new string[3] { "MATERIAL_QUALITY_LOW", "MATERIAL_QUALITY_MEDIUM", "MATERIAL_QUALITY_HIGH" };

		public static string[] EnumNames = Enum.GetNames(typeof(MaterialQuality));

		public static ShaderKeyword[] Keywords = new ShaderKeyword[3]
		{
			new ShaderKeyword(KeywordNames[0]),
			new ShaderKeyword(KeywordNames[1]),
			new ShaderKeyword(KeywordNames[2])
		};

		public static MaterialQuality GetHighestQuality(this MaterialQuality levels)
		{
			if (WrappersManagerImpl.IsPatched(1663))
			{
				return WrappersManagerImpl.GetPatch(1663).__Gen_Wrap_645(levels);
			}
			for (int num = Keywords.Length - 1; num >= 0; num--)
			{
				MaterialQuality materialQuality = (MaterialQuality)(1 << num);
				if ((levels & materialQuality) != 0)
				{
					return materialQuality;
				}
			}
			return (MaterialQuality)0;
		}

		public static MaterialQuality GetClosestQuality(this MaterialQuality availableLevels, MaterialQuality requestedLevel)
		{
			if (WrappersManagerImpl.IsPatched(1664))
			{
				return WrappersManagerImpl.GetPatch(1664).__Gen_Wrap_648(availableLevels, requestedLevel);
			}
			if (availableLevels == 0)
			{
				return MaterialQuality.Low;
			}
			int num = requestedLevel.ToFirstIndex();
			MaterialQuality materialQuality = (MaterialQuality)0;
			for (int num2 = num; num2 >= 0; num2--)
			{
				MaterialQuality materialQuality2 = FromIndex(num2);
				if ((materialQuality2 & availableLevels) != 0)
				{
					materialQuality = materialQuality2;
					break;
				}
			}
			if (materialQuality != 0)
			{
				return materialQuality;
			}
			for (int i = num + 1; i < Keywords.Length; i++)
			{
				MaterialQuality materialQuality3 = FromIndex(i);
				Math.Abs(requestedLevel - materialQuality3);
				if ((materialQuality3 & availableLevels) != 0)
				{
					materialQuality = materialQuality3;
					break;
				}
			}
			return materialQuality;
		}

		[IDTag(0)]
		public static void SetGlobalShaderKeywords(this MaterialQuality level)
		{
			if (WrappersManagerImpl.IsPatched(1667))
			{
				WrappersManagerImpl.GetPatch(1667).__Gen_Wrap_649(level);
				return;
			}
			for (int i = 0; i < KeywordNames.Length; i++)
			{
				if (((uint)level & (uint)(1 << i)) != 0)
				{
					Shader.EnableKeyword(KeywordNames[i]);
				}
				else
				{
					Shader.DisableKeyword(KeywordNames[i]);
				}
			}
		}

		[IDTag(1)]
		public static void SetGlobalShaderKeywords(this MaterialQuality level, CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1668))
			{
				WrappersManagerImpl.GetPatch(1668).__Gen_Wrap_650(level, cmd);
				return;
			}
			for (int i = 0; i < KeywordNames.Length; i++)
			{
				if (((uint)level & (uint)(1 << i)) != 0)
				{
					cmd.EnableShaderKeyword(KeywordNames[i]);
				}
				else
				{
					cmd.DisableShaderKeyword(KeywordNames[i]);
				}
			}
		}

		public static int ToFirstIndex(this MaterialQuality level)
		{
			if (WrappersManagerImpl.IsPatched(1665))
			{
				return WrappersManagerImpl.GetPatch(1665).__Gen_Wrap_646(level);
			}
			for (int i = 0; i < KeywordNames.Length; i++)
			{
				if (((uint)level & (uint)(1 << i)) != 0)
				{
					return i;
				}
			}
			return -1;
		}

		public static MaterialQuality FromIndex(int index)
		{
			if (WrappersManagerImpl.IsPatched(1666))
			{
				return WrappersManagerImpl.GetPatch(1666).__Gen_Wrap_647(index);
			}
			return (MaterialQuality)(1 << index);
		}
	}
}
