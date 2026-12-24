namespace cfg.CommonEffect
{
	[Serializable]
	[Name("信息泄露", 0)]
	public sealed class PreviewOpponentInfo : CultivationEffectBase
	{
		[fsSerializeAs("LogicID")]
		[LubanName("LogicID")]
		private int __LogicID;

		[fsSerializeAs("WeightList")]
		[LubanName("WeightList")]
		private List<int> __WeightList;

		public const int __ID__ = 923405825;

		public int LogicID
		{
			get
			{
				return __LogicID;
			}
			set
			{
				__LogicID = value;
			}
		}

		public cfg.story.CTbStoryLogic LogicID_Ref { get; private set; }

		public List<int> WeightList
		{
			get
			{
				return __WeightList;
			}
			set
			{
				__WeightList = value;
			}
		}

		public PreviewOpponentInfo(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1655_default;
			__obf_state_1655_default:
				base..ctor(_buf);
				((cfg.CommonEffect.PreviewOpponentInfo)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.PreviewOpponentInfo)(this)).WeightList = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c4;
			__obf_state_1655_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.PreviewOpponentInfo)(this)).WeightList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c4;
				}
			__obf_state_1655_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1655_0;
					}
					return;
				}
			IL_00c4:
				goto __obf_state_1655_2;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.CommonEffect.PreviewOpponentInfo)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.PreviewOpponentInfo)(this)).WeightList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.PreviewOpponentInfo)(this)).WeightList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 0;
			}
		}

		public static PreviewOpponentInfo DeserializePreviewOpponentInfo(ByteBuf _buf)
		{
			return new PreviewOpponentInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 923405825;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.PreviewOpponentInfo)(this)).LogicID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.PreviewOpponentInfo)(this)).LogicID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ LogicID:";
			array[1] = ((cfg.CommonEffect.PreviewOpponentInfo)(this)).LogicID.ToString();
			array[2] = ",WeightList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.PreviewOpponentInfo)(this)).WeightList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
