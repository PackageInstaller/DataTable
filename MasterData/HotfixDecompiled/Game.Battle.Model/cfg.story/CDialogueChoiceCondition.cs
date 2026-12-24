namespace cfg.story
{
	[Serializable]
	public abstract class CDialogueChoiceCondition : BeanBase
	{
		[fsSerializeAs("ChoiceChonditionTips")]
		[LubanName("ChoiceChonditionTips")]
		private int __ChoiceChonditionTips;

		[fsSerializeAs("ChoiceShow")]
		[LubanName("ChoiceShow")]
		private bool __ChoiceShow;

		public int ChoiceChonditionTips
		{
			get
			{
				return __ChoiceChonditionTips;
			}
			set
			{
				__ChoiceChonditionTips = value;
			}
		}

		public bool ChoiceShow
		{
			get
			{
				return __ChoiceShow;
			}
			set
			{
				__ChoiceShow = value;
			}
		}

		public CDialogueChoiceCondition(ByteBuf _buf)
		{
			((CDialogueChoiceCondition)(this)).ChoiceChonditionTips = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceCondition)(this)).ChoiceShow = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoiceCondition)(this)).ChoiceChonditionTips = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceCondition)(this)).ChoiceShow = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CDialogueChoiceCondition DeserializeCDialogueChoiceCondition(ByteBuf _buf)
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 != -1425251798) ? 6 : 7);
					continue;
				case 2:
					return new CDialogueChoiceConditionRelationTeam(_buf);
				case 5:
					return new CDialogueChoiceConditionNone(_buf);
				case 1:
					return new CDialogueChoiceConditionGlobal(_buf);
				case 3:
					if (num2 != -961926053)
					{
						break;
					}
					num = 1;
					continue;
				case 6:
					num = ((num2 != -1424748239) ? 3 : 2);
					continue;
				case 7:
					return new CDialogueChoiceConditionRelationChar(_buf);
				case 10:
					return new CDialogueChoiceConditionStatus(_buf);
				case 4:
					num = ((num2 == -903622182) ? 0 : 12);
					continue;
				case 12:
					num = ((num2 != -611387222) ? 9 : 10);
					continue;
				case 9:
					if (num2 == -99113488)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					return new CDialogueChoiceConditionInTeam(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= -961926053) ? 8 : 4);
					continue;
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChoiceChonditionTips:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
