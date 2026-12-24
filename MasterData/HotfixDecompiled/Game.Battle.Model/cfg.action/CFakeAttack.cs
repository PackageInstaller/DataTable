namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFakeAttack : BeanBase
	{
		[fsSerializeAs("ownerID")]
		[LubanName("ownerID")]
		private int __ownerID;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("rangeMin")]
		[LubanName("rangeMin")]
		private FP __rangeMin;

		[fsSerializeAs("rangeMax")]
		[LubanName("rangeMax")]
		private FP __rangeMax;

		[fsSerializeAs("disMin")]
		[LubanName("disMin")]
		private FP __disMin;

		[fsSerializeAs("disMax")]
		[LubanName("disMax")]
		private FP __disMax;

		[fsSerializeAs("atkSkillTag")]
		[LubanName("atkSkillTag")]
		private cfg.attackCombo.EComboTag[] __atkSkillTag;

		[fsSerializeAs("InputList")]
		[LubanName("InputList")]
		private string __InputList;

		public const int __ID__ = 1019631336;

		public int OwnerID
		{
			get
			{
				return __ownerID;
			}
			set
			{
				__ownerID = value;
			}
		}

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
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

		public FP RangeMin
		{
			get
			{
				return __rangeMin;
			}
			set
			{
				__rangeMin = value;
			}
		}

		public FP RangeMax
		{
			get
			{
				return __rangeMax;
			}
			set
			{
				__rangeMax = value;
			}
		}

		public FP DisMin
		{
			get
			{
				return __disMin;
			}
			set
			{
				__disMin = value;
			}
		}

		public FP DisMax
		{
			get
			{
				return __disMax;
			}
			set
			{
				__disMax = value;
			}
		}

		public cfg.attackCombo.EComboTag[] AtkSkillTag
		{
			get
			{
				return __atkSkillTag;
			}
			set
			{
				__atkSkillTag = value;
			}
		}

		public string InputList
		{
			get
			{
				return __InputList;
			}
			set
			{
				__InputList = value;
			}
		}

		public CFakeAttack(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < num3) ? 0 : 3);
					break;
				default:
					base..ctor();
					((CFakeAttack)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CFakeAttack)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CFakeAttack)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CFakeAttack)(this)).RangeMin = (((ByteBuf)(_buf)).ReadFP64());
					((CFakeAttack)(this)).RangeMax = (((ByteBuf)(_buf)).ReadFP64());
					((CFakeAttack)(this)).DisMin = (((ByteBuf)(_buf)).ReadFP64());
					((CFakeAttack)(this)).DisMax = (((ByteBuf)(_buf)).ReadFP64());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeAttack)(this)).AtkSkillTag = (new cfg.attackCombo.EComboTag[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0157;
				case 0:
				{
					cfg.attackCombo.EComboTag eComboTag = (cfg.attackCombo.EComboTag)((ByteBuf)(_buf)).ReadInt();
					((CFakeAttack)(this)).AtkSkillTag[num2] = eComboTag;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0157;
				}
				case 3:
					{
						((CFakeAttack)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0157:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CFakeAttack)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CFakeAttack)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CFakeAttack)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CFakeAttack)(this)).RangeMin = (((ByteBuf)(_buf)).ReadFP64());
					((CFakeAttack)(this)).RangeMax = (((ByteBuf)(_buf)).ReadFP64());
					((CFakeAttack)(this)).DisMin = (((ByteBuf)(_buf)).ReadFP64());
					((CFakeAttack)(this)).DisMax = (((ByteBuf)(_buf)).ReadFP64());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeAttack)(this)).AtkSkillTag = (new cfg.attackCombo.EComboTag[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014d;
				case 2:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 0:
				{
					cfg.attackCombo.EComboTag eComboTag = (cfg.attackCombo.EComboTag)((ByteBuf)(_buf)).ReadInt();
					((CFakeAttack)(this)).AtkSkillTag[num2] = eComboTag;
					num2 += 1;
					goto IL_014d;
				}
				case 3:
					{
						((CFakeAttack)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_014d:
					num = 2;
					break;
				}
			}
		}

		public static CFakeAttack DeserializeCFakeAttack(ByteBuf _buf)
		{
			return new CFakeAttack(_buf);
		}

		public override int GetTypeId()
		{
			return 1019631336;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ OwnerID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CFakeAttack)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CFakeAttack)(this)).Id.ToString();
			array[4] = ",Name:";
			array[5] = ((CFakeAttack)(this)).Name;
			array[6] = ",RangeMin:";
			array[7] = ((CFakeAttack)(this)).RangeMin.ToString();
			array[8] = ",RangeMax:";
			array[9] = ((CFakeAttack)(this)).RangeMax.ToString();
			array[10] = ",DisMin:";
			array[11] = ((CFakeAttack)(this)).DisMin.ToString();
			array[12] = ",DisMax:";
			array[13] = ((CFakeAttack)(this)).DisMax.ToString();
			array[14] = ",AtkSkillTag:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<cfg.attackCombo.EComboTag>)(((CFakeAttack)(this)).AtkSkillTag));
			array[16] = ",InputList:";
			array[17] = ((CFakeAttack)(this)).InputList;
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CFakeAttack)(this)).Name.ToString();
		}
	}
}
