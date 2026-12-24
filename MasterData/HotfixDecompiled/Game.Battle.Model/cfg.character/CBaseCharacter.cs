namespace cfg.character
{
	[Serializable]
	public abstract class CBaseCharacter : cfg.unit.CUnit
	{
		[fsSerializeAs("effect")]
		[LubanName("effect")]
		private string __effect;

		[fsSerializeAs("action_map")]
		[LubanName("action_map")]
		private Dictionary<cfg.action.EActionType, int> __action_map;

		public string Effect
		{
			get
			{
				return __effect;
			}
			set
			{
				__effect = value;
			}
		}

		public Dictionary<cfg.action.EActionType, int> ActionMap
		{
			get
			{
				return __action_map;
			}
			set
			{
				__action_map = value;
			}
		}

		public CBaseCharacter(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1913_default;
			__obf_state_1913_1:
				{
					cfg.action.EActionType key = (cfg.action.EActionType)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CBaseCharacter)(this)).ActionMap.Add(key, value);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00cc;
				}
			__obf_state_1913_default:
				base..ctor(_buf);
				((cfg.character.CBaseCharacter)(this)).Effect = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.character.CBaseCharacter)(this)).ActionMap = (Dictionary<cfg.action.EActionType, int>)(new Dictionary<cfg.action.EActionType, int>(num3 * 3 / 2));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00cc;
			__obf_state_1913_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1913_1;
				}
			IL_00cc:
				goto __obf_state_1913_0;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					cfg.action.EActionType key = (cfg.action.EActionType)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((cfg.character.CBaseCharacter)(this)).ActionMap.Add(key, value);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				default:
					((cfg.character.CBaseCharacter)(this)).Effect = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.character.CBaseCharacter)(this)).ActionMap = (Dictionary<cfg.action.EActionType, int>)(new Dictionary<cfg.action.EActionType, int>(ExprUtility.Divide((num3 * 3), (2))));
					num2 = 0;
					break;
				case 1:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public static CBaseCharacter DeserializeCBaseCharacter(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num2 != 606303755)
					{
						break;
					}
					num = 2;
					continue;
				case 4:
					return new CPuppet(_buf);
				case 2:
					return new CCharacter(_buf);
				case 3:
					num = ((num2 == -1876648154) ? 5 : 7);
					continue;
				case 5:
					return new CNpcCharacter(_buf);
				case 7:
					if (num2 == ExprUtility.Xor((703004658), (-1181402437)))
					{
						num = 8;
						continue;
					}
					break;
				case 1:
					num = ((num2 == (-1071178094)) ? 4 : 6);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= (-1871461047)) ? 3 : 1);
					continue;
				case 8:
					return new CBattleItem(_buf);
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.unit.CUnit)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.unit.CUnit)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ Id:";
			array[1] = ((cfg.unit.CUnit)(this)).Id.ToString();
			array[2] = ",Tags:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.tag.ETagId>)(((cfg.unit.CUnit)(this)).Tags));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",EditorName:";
			array[5] = ((cfg.unit.CUnit)(this)).EditorName;
			array[6] = ",Prefab:";
			array[7] = ((cfg.unit.CUnit)(this)).Prefab;
			array[8] = ",Fsm:";
			array[9] = ((cfg.unit.CUnit)(this)).Fsm.ToString();
			array[10] = ",Name:";
			array[11] = ((cfg.unit.CUnit)(this)).Name;
			array[12] = ",Effect:";
			array[13] = ((cfg.character.CBaseCharacter)(this)).Effect;
			array[14] = ",ActionMap:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IDictionary<cfg.action.EActionType, int>)(((cfg.character.CBaseCharacter)(this)).ActionMap));
			array[16] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
