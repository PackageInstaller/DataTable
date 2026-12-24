namespace cfg.CommonEffect
{
	[Serializable]
	[Name("约会日", 0)]
	public sealed class DateDay : CultivationEffectBase
	{
		[fsSerializeAs("InviteLogicID")]
		[LubanName("InviteLogicID")]
		private int __InviteLogicID;

		[fsSerializeAs("PigeonLogicID")]
		[LubanName("PigeonLogicID")]
		private int __PigeonLogicID;

		[fsSerializeAs("DateLogicID")]
		[LubanName("DateLogicID")]
		private int __DateLogicID;

		[fsSerializeAs("DatePressure")]
		[LubanName("DatePressure")]
		private int __DatePressure;

		[fsSerializeAs("PigeonStatusId")]
		[LubanName("PigeonStatusId")]
		private int __PigeonStatusId;

		[fsSerializeAs("SkipScheduleId")]
		[LubanName("SkipScheduleId")]
		private List<int> __SkipScheduleId;

		public const int __ID__ = 72353916;

		public int InviteLogicID
		{
			get
			{
				return __InviteLogicID;
			}
			set
			{
				__InviteLogicID = value;
			}
		}

		public cfg.story.CTbStoryLogic InviteLogicID_Ref { get; private set; }

		public int PigeonLogicID
		{
			get
			{
				return __PigeonLogicID;
			}
			set
			{
				__PigeonLogicID = value;
			}
		}

		public cfg.story.CTbStoryLogic PigeonLogicID_Ref { get; private set; }

		public int DateLogicID
		{
			get
			{
				return __DateLogicID;
			}
			set
			{
				__DateLogicID = value;
			}
		}

		public cfg.story.CTbStoryLogic DateLogicID_Ref { get; private set; }

		public int DatePressure
		{
			get
			{
				return __DatePressure;
			}
			set
			{
				__DatePressure = value;
			}
		}

		public int PigeonStatusId
		{
			get
			{
				return __PigeonStatusId;
			}
			set
			{
				__PigeonStatusId = value;
			}
		}

		public cfg.Cultivation.CCultivationStatus PigeonStatusId_Ref { get; private set; }

		public List<int> SkipScheduleId
		{
			get
			{
				return __SkipScheduleId;
			}
			set
			{
				__SkipScheduleId = value;
			}
		}

		public DateDay(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1652_default;
			__obf_state_1652_default:
				base..ctor(_buf);
				((cfg.CommonEffect.DateDay)(this)).InviteLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.CommonEffect.DateDay)(this)).PigeonLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.CommonEffect.DateDay)(this)).DateLogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.CommonEffect.DateDay)(this)).DatePressure = (((ByteBuf)(_buf)).ReadInt());
				((cfg.CommonEffect.DateDay)(this)).PigeonStatusId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.DateDay)(this)).SkipScheduleId = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1652_1:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1652_2;
			__obf_state_1652_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.DateDay)(this)).SkipScheduleId.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1652_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1653_default;
			__obf_state_1653_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.DateDay)(this)).SkipScheduleId.Add(item);
					num3 += 1;
					goto IL_0022;
				}
			__obf_state_1653_2:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1653_1;
			__obf_state_1653_default:
				{
					((cfg.CommonEffect.DateDay)(this)).InviteLogicID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.DateDay)(this)).PigeonLogicID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.DateDay)(this)).DateLogicID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.DateDay)(this)).DatePressure = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.DateDay)(this)).PigeonStatusId = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.DateDay)(this)).SkipScheduleId = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1653_2;


		}

		public static DateDay DeserializeDateDay(ByteBuf _buf)
		{
			return new DateDay(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1043271327), (981403363));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.DateDay)(this)).InviteLogicID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.DateDay)(this)).InviteLogicID)));
			((cfg.CommonEffect.DateDay)(this)).PigeonLogicID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.DateDay)(this)).PigeonLogicID)));
			((cfg.CommonEffect.DateDay)(this)).DateLogicID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.DateDay)(this)).DateLogicID)));
			((cfg.CommonEffect.DateDay)(this)).PigeonStatusId_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.CommonEffect.DateDay)(this)).PigeonStatusId)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ InviteLogicID:";
			array[1] = ((cfg.CommonEffect.DateDay)(this)).InviteLogicID.ToString();
			array[2] = ",PigeonLogicID:";
			array[3] = ((cfg.CommonEffect.DateDay)(this)).PigeonLogicID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",DateLogicID:";
			array[5] = ((cfg.CommonEffect.DateDay)(this)).DateLogicID.ToString();
			array[6] = ",DatePressure:";
			array[7] = ((cfg.CommonEffect.DateDay)(this)).DatePressure.ToString();
			array[8] = ",PigeonStatusId:";
			array[9] = ((cfg.CommonEffect.DateDay)(this)).PigeonStatusId.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",SkipScheduleId:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.DateDay)(this)).SkipScheduleId));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
