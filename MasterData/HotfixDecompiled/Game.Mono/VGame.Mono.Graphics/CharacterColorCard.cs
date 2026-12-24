namespace VGame.Mono.Graphics
{
	[CreateAssetMenu(fileName = "CharacterColorCard", menuName = "CustomData/角色色卡", order = 2)]
	public class CharacterColorCard : ScriptableObject
	{
		public List<CharacterColorCardPreset> presets = new List<CharacterColorCardPreset>();

		public CharacterColorCardPreset Find(string presetName)
		{
			int num = 8;
			int num2 = default;
			CharacterColorCardPreset characterColorCardPreset = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (presets.Count == 0)
					{
						goto IL_00fa;
					}
					num = 1;
					break;
				case 2:
					return presets[0];
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010e;
				case 4:
					if (num2 < presets.Count)
					{
						num = 5;
						break;
					}
					return null;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010e;
				case 1:
					num = (string.IsNullOrEmpty(presetName) ? 2 : 0);
					break;
				default:
					if (presets != null)
					{
						num = 6;
						break;
					}
					goto IL_00fa;
				case 5:
					characterColorCardPreset = presets[num2];
					if (characterColorCardPreset != null)
					{
						num = 7;
						break;
					}
					goto IL_00da;
				case 7:
					{
						if (characterColorCardPreset.name == presetName)
						{
							return characterColorCardPreset;
						}
						goto IL_00da;
					}
					IL_00fa:
					return null;
					IL_00da:
					num = 3;
					break;
					IL_010e:
					num = 4;
					break;
				}
			}
		}
	}
}
