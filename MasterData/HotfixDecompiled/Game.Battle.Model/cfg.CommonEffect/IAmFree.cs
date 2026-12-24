namespace cfg.CommonEffect
{
	[Serializable]
	[Name("我Free了", 0)]
	public sealed class IAmFree : CultivationEffectBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private int __IpId;

		[fsSerializeAs("LiveStreamWeight")]
		[LubanName("LiveStreamWeight")]
		private int __LiveStreamWeight;

		[fsSerializeAs("TrainingWeight")]
		[LubanName("TrainingWeight")]
		private int __TrainingWeight;

		[fsSerializeAs("RelaxationWeight")]
		[LubanName("RelaxationWeight")]
		private int __RelaxationWeight;

		[fsSerializeAs("ExtraScheduleProbability")]
		[LubanName("ExtraScheduleProbability")]
		private int __ExtraScheduleProbability;

		[fsSerializeAs("ResumingWorkStatusID")]
		[LubanName("ResumingWorkStatusID")]
		private int __ResumingWorkStatusID;

		[fsSerializeAs("ResumingWorkStoryID")]
		[LubanName("ResumingWorkStoryID")]
		private int __ResumingWorkStoryID;

		[fsSerializeAs("LiveStreamEffectList")]
		[LubanName("LiveStreamEffectList")]
		private List<int> __LiveStreamEffectList;

		[fsSerializeAs("TrainingEffectList")]
		[LubanName("TrainingEffectList")]
		private List<int> __TrainingEffectList;

		[fsSerializeAs("RelaxationEffectList")]
		[LubanName("RelaxationEffectList")]
		private List<int> __RelaxationEffectList;

		[fsSerializeAs("AdvancedFreeProbability")]
		[LubanName("AdvancedFreeProbability")]
		private int __AdvancedFreeProbability;

		[fsSerializeAs("AdvancedFreeStatus")]
		[LubanName("AdvancedFreeStatus")]
		private int __AdvancedFreeStatus;

		public const int __ID__ = -708571665;

		public int IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public int LiveStreamWeight
		{
			get
			{
				return __LiveStreamWeight;
			}
			set
			{
				__LiveStreamWeight = value;
			}
		}

		public int TrainingWeight
		{
			get
			{
				return __TrainingWeight;
			}
			set
			{
				__TrainingWeight = value;
			}
		}

		public int RelaxationWeight
		{
			get
			{
				return __RelaxationWeight;
			}
			set
			{
				__RelaxationWeight = value;
			}
		}

		public int ExtraScheduleProbability
		{
			get
			{
				return __ExtraScheduleProbability;
			}
			set
			{
				__ExtraScheduleProbability = value;
			}
		}

		public int ResumingWorkStatusID
		{
			get
			{
				return __ResumingWorkStatusID;
			}
			set
			{
				__ResumingWorkStatusID = value;
			}
		}

		public cfg.Cultivation.CCultivationStatus ResumingWorkStatusID_Ref { get; private set; }

		public int ResumingWorkStoryID
		{
			get
			{
				return __ResumingWorkStoryID;
			}
			set
			{
				__ResumingWorkStoryID = value;
			}
		}

		public cfg.story.CTbStoryLogic ResumingWorkStoryID_Ref { get; private set; }

		public List<int> LiveStreamEffectList
		{
			get
			{
				return __LiveStreamEffectList;
			}
			set
			{
				__LiveStreamEffectList = value;
			}
		}

		public List<int> TrainingEffectList
		{
			get
			{
				return __TrainingEffectList;
			}
			set
			{
				__TrainingEffectList = value;
			}
		}

		public List<int> RelaxationEffectList
		{
			get
			{
				return __RelaxationEffectList;
			}
			set
			{
				__RelaxationEffectList = value;
			}
		}

		public int AdvancedFreeProbability
		{
			get
			{
				return __AdvancedFreeProbability;
			}
			set
			{
				__AdvancedFreeProbability = value;
			}
		}

		public int AdvancedFreeStatus
		{
			get
			{
				return __AdvancedFreeStatus;
			}
			set
			{
				__AdvancedFreeStatus = value;
			}
		}

		public IAmFree(ByteBuf _buf)
		{
			int num = 0;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			int num7 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num4 >= num5) ? 7 : 6);
					break;
				case 2:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.IAmFree)(this)).TrainingEffectList = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_0163;
				case 6:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.IAmFree)(this)).TrainingEffectList.Add(item);
					num4 += 1;
					goto IL_0163;
				}
				case 1:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.IAmFree)(this)).RelaxationEffectList.Add(item3);
					num6 += 1;
					goto IL_016f;
				}
				case 7:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.IAmFree)(this)).RelaxationEffectList = (List<int>)(new List<int>(num7));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016f;
				case 8:
					num = ((num6 < num7) ? 1 : 9);
					break;
				default:
					base..ctor(_buf);
					((cfg.CommonEffect.IAmFree)(this)).IpId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).LiveStreamWeight = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).TrainingWeight = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).RelaxationWeight = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).ExtraScheduleProbability = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStatusID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStoryID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.IAmFree)(this)).LiveStreamEffectList = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0157;
				case 3:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.IAmFree)(this)).LiveStreamEffectList.Add(item2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0157;
				}
				case 4:
					num = ((num2 < num3) ? 3 : 2);
					break;
				case 9:
					{
						((cfg.CommonEffect.IAmFree)(this)).AdvancedFreeProbability = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.IAmFree)(this)).AdvancedFreeStatus = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0157:
					num = 4;
					break;
					IL_0163:
					num = 5;
					break;
					IL_016f:
					num = 8;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num6 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num6 < num5) ? 0 : 5);
					break;
				case 0:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.IAmFree)(this)).RelaxationEffectList.Add(item2);
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0248;
				}
				case 7:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.IAmFree)(this)).RelaxationEffectList = (List<int>)(new List<int>(num5));
					num6 = 0;
					goto IL_0248;
				default:
					((cfg.CommonEffect.IAmFree)(this)).IpId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).LiveStreamWeight = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).TrainingWeight = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).RelaxationWeight = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).ExtraScheduleProbability = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStatusID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStoryID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.IAmFree)(this)).LiveStreamEffectList = (List<int>)(new List<int>(num4));
					num3 = 0;
					goto IL_01e8;
				case 1:
					num = ((num2 < num7) ? 4 : 7);
					break;
				case 9:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.IAmFree)(this)).TrainingEffectList = (List<int>)(new List<int>(num7));
					num2 = 0;
					goto IL_023c;
				case 8:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.IAmFree)(this)).LiveStreamEffectList.Add(item3);
					num3 += 1;
					goto IL_01e8;
				}
				case 6:
					num = ((num3 >= num4) ? 9 : 8);
					break;
				case 4:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.IAmFree)(this)).TrainingEffectList.Add(item);
					num2 += 1;
					goto IL_023c;
				}
				case 5:
					{
						((cfg.CommonEffect.IAmFree)(this)).AdvancedFreeProbability = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.IAmFree)(this)).AdvancedFreeStatus = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_023c:
					num = 1;
					break;
					IL_0248:
					num = 3;
					break;
					IL_01e8:
					num = 6;
					break;
				}
			}
		}

		public static IAmFree DeserializeIAmFree(ByteBuf _buf)
		{
			return new IAmFree(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1132830104), (424258439));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStatusID_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStatusID)));
			((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStoryID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStoryID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[25];
			array[0] = "{ IpId:";
			array[1] = ((cfg.CommonEffect.IAmFree)(this)).IpId.ToString();
			array[2] = ",LiveStreamWeight:";
			array[3] = ((cfg.CommonEffect.IAmFree)(this)).LiveStreamWeight.ToString();
			array[4] = ",TrainingWeight:";
			array[5] = ((cfg.CommonEffect.IAmFree)(this)).TrainingWeight.ToString();
			array[6] = ",RelaxationWeight:";
			array[7] = ((cfg.CommonEffect.IAmFree)(this)).RelaxationWeight.ToString();
			array[8] = ",ExtraScheduleProbability:";
			array[9] = ((cfg.CommonEffect.IAmFree)(this)).ExtraScheduleProbability.ToString();
			array[10] = ",ResumingWorkStatusID:";
			array[11] = ((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStatusID.ToString();
			array[12] = ",ResumingWorkStoryID:";
			array[13] = ((cfg.CommonEffect.IAmFree)(this)).ResumingWorkStoryID.ToString();
			array[14] = ",LiveStreamEffectList:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.IAmFree)(this)).LiveStreamEffectList));
			array[16] = ",TrainingEffectList:";
			array[17] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.IAmFree)(this)).TrainingEffectList));
			array[18] = ",RelaxationEffectList:";
			array[19] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.IAmFree)(this)).RelaxationEffectList));
			array[20] = ",AdvancedFreeProbability:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.CommonEffect.IAmFree)(this)).AdvancedFreeProbability.ToString();
			array[22] = ",AdvancedFreeStatus:";
			array[23] = ((cfg.CommonEffect.IAmFree)(this)).AdvancedFreeStatus.ToString();
			array[24] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
