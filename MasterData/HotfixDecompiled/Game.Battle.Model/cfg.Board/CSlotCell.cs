namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSlotCell : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ESlotType __Type;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("color")]
		[LubanName("color")]
		private string __color;

		[fsSerializeAs("BG")]
		[LubanName("BG")]
		private string __BG;

		[fsSerializeAs("LockBG")]
		[LubanName("LockBG")]
		private string __LockBG;

		[fsSerializeAs("CanUnlock")]
		[LubanName("CanUnlock")]
		private string __CanUnlock;

		[fsSerializeAs("LockIcon")]
		[LubanName("LockIcon")]
		private string __LockIcon;

		[fsSerializeAs("cell_map")]
		[LubanName("cell_map")]
		private Dictionary<ECellType, bool> __cell_map;

		public const int __ID__ = -2047001413;

		public ESlotType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Color
		{
			get
			{
				return __color;
			}
			set
			{
				__color = value;
			}
		}

		public string BG
		{
			get
			{
				return __BG;
			}
			set
			{
				__BG = value;
			}
		}

		public string LockBG
		{
			get
			{
				return __LockBG;
			}
			set
			{
				__LockBG = value;
			}
		}

		public string CanUnlock
		{
			get
			{
				return __CanUnlock;
			}
			set
			{
				__CanUnlock = value;
			}
		}

		public string LockIcon
		{
			get
			{
				return __LockIcon;
			}
			set
			{
				__LockIcon = value;
			}
		}

		public Dictionary<ECellType, bool> CellMap
		{
			get
			{
				return __cell_map;
			}
			set
			{
				__cell_map = value;
			}
		}

		public CSlotCell(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1952_default;
			__obf_state_1952_default:
				base..ctor();
				((CSlotCell)(this)).Type = (cfg.Board.ESlotType)(((ByteBuf)(_buf)).ReadInt());
				((CSlotCell)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).LockBG = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).CanUnlock = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).LockIcon = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSlotCell)(this)).CellMap = (Dictionary<cfg.Board.ECellType, bool>)(new Dictionary<ECellType, bool>(num3 * 3 / 2));
				num2 = 0;
				goto IL_011b;
			__obf_state_1952_0:
				{
					ECellType key = (ECellType)((ByteBuf)(_buf)).ReadInt();
					bool value = ((ByteBuf)(_buf)).ReadBool();
					((CSlotCell)(this)).CellMap.Add(key, value);
					num2 += 1;
					goto IL_011b;
				}
			__obf_state_1952_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1952_0;
					}
					return;
				}
			IL_011b:
				goto __obf_state_1952_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1953_default;
			__obf_state_1953_default:
				((CSlotCell)(this)).Type = (cfg.Board.ESlotType)(((ByteBuf)(_buf)).ReadInt());
				((CSlotCell)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).LockBG = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).CanUnlock = (string)(((ByteBuf)(_buf)).ReadString());
				((CSlotCell)(this)).LockIcon = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSlotCell)(this)).CellMap = (Dictionary<cfg.Board.ECellType, bool>)(new Dictionary<ECellType, bool>(ExprUtility.Divide((num3 * 3), (2))));
				num2 = 0;
				goto IL_0106;
			__obf_state_1953_0:
				{
					ECellType key = (ECellType)((ByteBuf)(_buf)).ReadInt();
					bool value = ((ByteBuf)(_buf)).ReadBool();
					((CSlotCell)(this)).CellMap.Add(key, value);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0106;
				}
			__obf_state_1953_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1953_0;
					}
					return;
				}
			IL_0106:
				goto __obf_state_1953_2;


		}

		public static CSlotCell DeserializeCSlotCell(ByteBuf _buf)
		{
			return new CSlotCell(_buf);
		}

		public override int GetTypeId()
		{
			return -2047001413;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ Type:";
			array[1] = ((CSlotCell)(this)).Type.ToString();
			array[2] = ",Name:";
			array[3] = ((CSlotCell)(this)).Name;
			array[4] = ",Color:";
			array[5] = ((CSlotCell)(this)).Color;
			array[6] = ",BG:";
			array[7] = ((CSlotCell)(this)).BG;
			array[8] = ",LockBG:";
			array[9] = ((CSlotCell)(this)).LockBG;
			array[10] = ",CanUnlock:";
			array[11] = ((CSlotCell)(this)).CanUnlock;
			array[12] = ",LockIcon:";
			array[13] = ((CSlotCell)(this)).LockIcon;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",CellMap:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IDictionary<cfg.Board.ECellType, bool>)(((CSlotCell)(this)).CellMap));
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CSlotCell)(this)).Name.ToString();
		}
	}
}
