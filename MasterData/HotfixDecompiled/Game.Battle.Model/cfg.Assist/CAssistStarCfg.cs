namespace cfg.Assist
{
	[Serializable]
	public sealed class CAssistStarCfg : BeanBase
	{
		[fsSerializeAs("Star")]
		[LubanName("Star")]
		private int __Star;

		[fsSerializeAs("ItemId")]
		[LubanName("ItemId")]
		private int __ItemId;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		[fsSerializeAs("EquipCostEnergy")]
		[LubanName("EquipCostEnergy")]
		private int __EquipCostEnergy;

		[fsSerializeAs("AssistEffectIdList")]
		[LubanName("AssistEffectIdList")]
		private List<int> __AssistEffectIdList;

		public const int __ID__ = -1331666805;

		public int Star
		{
			get
			{
				return __Star;
			}
			set
			{
				__Star = value;
			}
		}

		public int ItemId
		{
			get
			{
				return __ItemId;
			}
			set
			{
				__ItemId = value;
			}
		}

		public cfg.item.CItemConf ItemId_Ref { get; private set; }

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public int EquipCostEnergy
		{
			get
			{
				return __EquipCostEnergy;
			}
			set
			{
				__EquipCostEnergy = value;
			}
		}

		public List<int> AssistEffectIdList
		{
			get
			{
				return __AssistEffectIdList;
			}
			set
			{
				__AssistEffectIdList = value;
			}
		}

		public CAssistStarCfg(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1738_default;
			__obf_state_1738_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Assist.CAssistStarCfg)(this)).AssistEffectIdList.Add(item);
					num3 += 1;
					goto IL_0057;
				}
			__obf_state_1738_0:
				if (num3 < num2)
				{
					goto __obf_state_1738_2;
				}
				return;
			__obf_state_1738_default:
				{
					base..ctor();
					((cfg.Assist.CAssistStarCfg)(this)).Star = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistStarCfg)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistStarCfg)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistStarCfg)(this)).AssistEffectIdList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_1738_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1739_default;
			__obf_state_1739_1:
				if (num3 < num2)
				{
					goto __obf_state_1739_0;
				}
				return;
			__obf_state_1739_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Assist.CAssistStarCfg)(this)).AssistEffectIdList.Add(item);
					num3 += 1;
					goto IL_001a;
				}
			__obf_state_1739_default:
				{
					((cfg.Assist.CAssistStarCfg)(this)).Star = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistStarCfg)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistStarCfg)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistStarCfg)(this)).AssistEffectIdList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1739_1;


		}

		public static CAssistStarCfg DeserializeCAssistStarCfg(ByteBuf _buf)
		{
			return new CAssistStarCfg(_buf);
		}

		public override int GetTypeId()
		{
			return -1331666805;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Assist.CAssistStarCfg)(this)).ItemId_Ref = (cfg.item.CItemConf)(((cfg.item.TbItemConf)(_tables["item.TbItemConf"] as cfg.item.TbItemConf)).GetOrDefault((((cfg.Assist.CAssistStarCfg)(this)).ItemId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ Star:";
			array[1] = ((cfg.Assist.CAssistStarCfg)(this)).Star.ToString();
			array[2] = ",ItemId:";
			array[3] = ((cfg.Assist.CAssistStarCfg)(this)).ItemId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Count:";
			array[5] = ((cfg.Assist.CAssistStarCfg)(this)).Count.ToString();
			array[6] = ",EquipCostEnergy:";
			array[7] = ((cfg.Assist.CAssistStarCfg)(this)).EquipCostEnergy.ToString();
			array[8] = ",AssistEffectIdList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Assist.CAssistStarCfg)(this)).AssistEffectIdList));
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
