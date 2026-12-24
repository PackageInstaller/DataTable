namespace VGame.YIUI.MatchRecord
{
	public sealed class ConsumeTipsItem : ConsumeTipsItemBase
	{
		private MemoryCardBriefData _briefData;

		private cfg.MemoryCard.CMemoryCard _memoryCardCfg;

		private float _curDurabilityRange;

		private float _repairStartValue;

		private long _haveItemCount;

		private int _repairCount;

		private int RepairUnitPoint
		{
			get
			{
				int num = 4;
				TbConstant tbConstant = default;
				object obj2 = default;
				Tables tables = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 6:
						return ((TbConstant)(tbConstant)).MEMORYCARDREPAIRUNITVALUE;
					case 3:
						if (((TbConstant)(tbConstant)).MEMORYCARDREPAIRUNITVALUE > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 6;
							continue;
						}
						goto IL_0082;
					case 1:
						tbConstant = (TbConstant)obj2;
						if (tbConstant != null)
						{
							num = 3;
							continue;
						}
						goto IL_0082;
					case 0:
						obj = null;
						goto IL_00bf;
					case 5:
						obj = ((Tables)(tables)).TbConstant;
						goto IL_00bf;
					case 2:
						{
							return 40;
						}
						IL_00bf:
						obj2 = obj;
						num = 1;
						continue;
						IL_0082:
						num = 2;
						continue;
					}
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 0;
					}
					else
					{
						tables = tables2;
						num = 5;
					}
				}
			}
		}

		protected override void Initialize()
		{
			((UnityEvent<float>)(((UnityEngine.UI.Slider)(((ConsumeTipsItemBase)(this)).u_ComSlider_All_1Slider)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(OnSliderValueChanged)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public void SetData(MemoryCardBriefData data)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((TMP_Text)(((ConsumeTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("<font=\"YingHeiPRC W4\">{0}</font><font=\"HATTEN SDF\"><color=#FF4B4B>{1}</color></font><font=\"YingHeiPRC W4\"> {2}</font>"), (string)(Lang.GetText((300882), (((byte)(0))) != 0)), (_haveItemCount), (string)(Lang.GetText((1265066551 ^ 0x4B63F563), (((byte)(0))) != 0))));
					goto IL_030d;
				case 3:
					((TMP_Text)(((ConsumeTipsItemBase)(this)).u_ComTxt_DataTextMeshProUGUI)).ForceMeshUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
					return;
				case 1:
					((TMP_Text)(((ConsumeTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("<font=\"YingHeiPRC W4\">{0}</font><font=\"HATTEN SDF\"><color=#0C0C0C>{1}</color></font><font=\"YingHeiPRC W4\"> {2}</font>"), (string)(Lang.GetText((300882), (((byte)(0))) != 0)), (_haveItemCount), (string)(Lang.GetText((1265066551 ^ 0x4B63F563), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))));
					goto IL_030d;
				case 2:
					{
						((ConsumeTipsItem)(this)).ForceRebuildCurrentNumMesh();
						if (((ConsumeTipsItem)(this)).IsItemNotEnough((num2)))
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_030d:
					num = 2;
					continue;
				}
				_briefData = data;
				_haveItemCount = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetDurabilityCount();
				_memoryCardCfg = ((IEnumerable<cfg.MemoryCard.CMemoryCard>)(((cfg.MemoryCard.TbMemoryCard)(((Tables)(CfgManager.tables)).TbMemoryCard)).DataList)).FirstOrDefault((Func<cfg.MemoryCard.CMemoryCard, bool>)((Func<cfg.MemoryCard.CMemoryCard, bool>)((cfg.MemoryCard.CMemoryCard x) => ((cfg.MemoryCard.CMemoryCard)(x)).Evaluation == (cfg.Cultivation.EMemoryCardGradeType)((MemoryCardBriefData)(_briefData)).Rating.Level)));
				_curDurabilityRange = (float)((MemoryCardBriefData)(data)).Durability / (float)((MemoryCardBriefData)(data)).MaxDurability;
				int num3 = Mathf.Min(((int)MathF.Floor(ExprUtility.Divide((_haveItemCount), (((cfg.MemoryCard.CMemoryCard)(_memoryCardCfg)).RepairCostPerUnit)))), (((ConsumeTipsItem)(this)).GetMaxRepairCount()));
				_repairStartValue = Mathf.Min((1908845755), (ExprUtility.Add((_curDurabilityRange), ((float)num3 * ((ConsumeTipsItem)(this)).GetServerStep()))));
				((UnityEngine.UI.Slider)(((ConsumeTipsItemBase)(this)).u_ComSlider_RepairSlider)).value = (_curDurabilityRange);
				((UnityEngine.UI.Slider)(((ConsumeTipsItemBase)(this)).u_ComSlider_AllSlider)).value = (_repairStartValue);
				((UnityEngine.UI.Slider)(((ConsumeTipsItemBase)(this)).u_ComSlider_All_1Slider)).value = (_repairStartValue);
				num2 = (_repairCount = ((ConsumeTipsItem)(this)).GetConsumeCount((_repairStartValue)));
				((TMP_Text)(((DropDetailItemBase)(((ConsumeTipsItemBase)(this)).u_UIDropDetailItem)).u_ComTxt_DataTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (num2)));
				num = ((num2 > _haveItemCount) ? 4 : 1);
			}
		}

		private void OnSliderValueChanged(float value)
		{
			int num = 3;
			float num3 = default;
			float num4 = default;
			float repairStartValue = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30040), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num3 = ((ConsumeTipsItem)(this)).GetServerStep();
					num4 = Mathf.Min((1908845755), (_curDurabilityRange + (float)((ConsumeTipsItem)(this)).GetMaxRepairCount() * num3));
					num = ((value >= num4 - 240918158) ? 1 : 0);
					break;
				case 1:
					repairStartValue = num4;
					goto IL_0020;
				case 0:
				{
					int num2 = Mathf.RoundToInt((ExprUtility.Subtract((value), (_repairStartValue)) / num3));
					repairStartValue = Mathf.Clamp((_repairStartValue + ExprUtility.Multiply((num2), (num3))), (_curDurabilityRange), (num4));
					goto IL_0020;
				}
				case 2:
					{
						_repairStartValue = repairStartValue;
						((UnityEngine.UI.Slider)(((ConsumeTipsItemBase)(this)).u_ComSlider_AllSlider)).value = (_repairStartValue);
						((UnityEngine.UI.Slider)(((ConsumeTipsItemBase)(this)).u_ComSlider_All_1Slider)).value = (_repairStartValue);
						((ConsumeTipsItem)(this)).RefreshUI();
						return;
					}
					IL_0020:
					num = 2;
					break;
				}
			}
		}

		private float GetServerStep()
		{
			return (float)((ConsumeTipsItem)(this)).RepairUnitPoint / (float)((MemoryCardBriefData)(_briefData)).MaxDurability;
		}

		private int GetMaxRepairCount()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (num2 + ((ConsumeTipsItem)(this)).RepairUnitPoint - (1)) / ((ConsumeTipsItem)(this)).RepairUnitPoint;
				}
				num2 = ((MemoryCardBriefData)(_briefData)).MaxDurability - ((MemoryCardBriefData)(_briefData)).Durability;
				num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
			}
		}

		private void RefreshUI()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TMP_Text)(((ConsumeTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("<font=\"YingHeiPRC W4\">{0}</font><font=\"HATTEN SDF\"><color=#FF4B4B>{1}</color></font><font=\"YingHeiPRC W4\"> {2}</font>"), (string)(Lang.GetText((300882), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (_haveItemCount), (string)(Lang.GetText((1265066551 ^ 0x4B63F563), (((byte)(0))) != 0))));
					goto IL_00ab;
				default:
					num2 = ((ConsumeTipsItem)(this)).GetConsumeCount((_repairStartValue));
					num = ((num2 > _haveItemCount) ? 3 : 1);
					break;
				case 1:
					((TMP_Text)(((ConsumeTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("<font=\"YingHeiPRC W4\">{0}</font><font=\"HATTEN SDF\"><color=#0C0C0C>{1}</color></font><font=\"YingHeiPRC W4\"> {2}</font>"), (string)(Lang.GetText((300882), (((byte)(0))) != 0)), (_haveItemCount), (string)(Lang.GetText((1265066551 ^ 0x4B63F563), (((byte)(0))) != 0))));
					goto IL_00ab;
				case 0:
					{
						_repairCount = num2;
						((TMP_Text)(((DropDetailItemBase)(((ConsumeTipsItemBase)(this)).u_UIDropDetailItem)).u_ComTxt_DataTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (num2)));
						((ConsumeTipsItem)(this)).ForceRebuildCurrentNumMesh();
						return;
					}
					IL_00ab:
					num = 0;
					break;
				}
			}
		}

		private void ForceRebuildCurrentNumMesh()
		{
			((TMP_Text)(((ConsumeTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI)).ForceMeshUpdate((((byte)(1))) != 0, (((byte)(1))) != 0);
		}

		private int GetConsumeCount(float targetRange)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_528_default;
			__obf_state_528_default:
				num3 = ExprUtility.Subtract((Mathf.RoundToInt((targetRange * (float)((MemoryCardBriefData)(_briefData)).MaxDurability))), (((MemoryCardBriefData)(_briefData)).Durability));
				num2 = 0;
				if (num3 > 0)
				{
					goto __obf_state_528_0;
				}
				goto IL_002e;
			__obf_state_528_0:
				num2 = ExprUtility.Divide((num3 + ((ConsumeTipsItem)(this)).RepairUnitPoint - (1)), (((ConsumeTipsItem)(this)).RepairUnitPoint));
				goto IL_002e;
			__obf_state_528_3:
				num2 = 1;
				goto IL_0046;
			__obf_state_528_5:
				num2 = Mathf.Clamp((num2), (0), (((ConsumeTipsItem)(this)).GetMaxRepairCount()));
				if (num2 <= 0)
				{
					goto __obf_state_528_2;
				}
				goto IL_0046;
			__obf_state_528_2:
				if (((MemoryCardBriefData)(_briefData)).Durability < ((MemoryCardBriefData)(_briefData)).MaxDurability)
				{
					goto __obf_state_528_3;
				}
				goto IL_0046;
			__obf_state_528_1:
				{
					return ((cfg.MemoryCard.CMemoryCard)(_memoryCardCfg)).RepairCostPerUnit * num2;
				}
			IL_002e:
				goto __obf_state_528_5;
			IL_0046:
				goto __obf_state_528_1;


		}

		private bool IsItemNotEnough(int consumeCount)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					return consumeCount > _haveItemCount;
				case 1:
					num = ((_haveItemCount >= ((cfg.MemoryCard.CMemoryCard)(_memoryCardCfg)).RepairCostPerUnit) ? 4 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((_curDurabilityRange >= 1908845755) ? 3 : 1);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public int GetRepairDurablityCount()
		{
			return _repairCount / ((cfg.MemoryCard.CMemoryCard)(_memoryCardCfg)).RepairCostPerUnit;
		}

		public int GetRepairCostCoin()
		{
			return _repairCount;
		}
	}
}
