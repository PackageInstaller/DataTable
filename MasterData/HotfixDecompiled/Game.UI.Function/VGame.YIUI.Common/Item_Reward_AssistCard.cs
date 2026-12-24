namespace VGame.YIUI.Common
{
	public sealed class Item_Reward_AssistCard : Item_Reward_AssistCardBase
	{
		private struct ExpSegment
		{
			public int From;

			public int To;

			public int NeedExp;

			public bool FillToFull;
		}

		private Item_AssistCardData originCard;

		private Item_AssistCardData upgradeCard;

		private YIUILoopScroll<Item_CardEffectData, Item_CardEffect_NoBg> _cardEffectLoop;

		private List<Item_CardEffectData> _cardEffectList = new List<Item_CardEffectData>();

		private readonly List<CommonEffectHelper.CardEffectEntry> _effectBuffer = new List<CommonEffectHelper.CardEffectEntry>();

		private bool hasLevelUp;

		private const float kTweenFillToFullDuration = 0.9f;

		private const float kTweenToTargetDuration = 1.2f;

		private const float kTweenSameLevelDuration = 1.5f;

		private readonly List<ExpSegment> _expSegments = new List<ExpSegment>();

		private int _addExp;

		private bool _reachMaxLevel;

		private bool _expAnimPending;

		private Tween _expTween;

		public void SetAssistCardData(Item_AssistCardData data)
		{
			((Item_AssistCard_Big)(((Item_Reward_AssistCardBase)(this)).u_UIItem_AssistCard_Big)).UpdateData((Item_AssistCardData)(data));
		}

		public void UpdateData(Item_AssistCardData origin, Item_AssistCardData upgrade, bool playExpAnim = false)
		{
						goto __obf_state_1282_default;
			__obf_state_1282_default:
				originCard = origin;
				upgradeCard = upgrade;
				hasLevelUp = originCard.level < upgradeCard.level;
				_cardEffectList.Clear();
				if (hasLevelUp)
				{
					goto __obf_state_1282_2;
				}
				goto IL_0063;
			__obf_state_1282_2:
				((Item_Reward_AssistCard)(this)).CreateCardEffectUpData();
				goto IL_0063;
			__obf_state_1282_1:
				{
					((YIUILoopScroll<Item_CardEffectData, Item_CardEffect_NoBg>)(_cardEffectLoop)).SetDataRefresh((IList<Item_CardEffectData>)(_cardEffectList));
					((Item_Reward_AssistCard)(this)).UpdateCardValue(((playExpAnim ? ((byte)1) : ((byte)0))) != 0);
					((Item_Reward_AssistCard)(this)).SetAssistCardData((Item_AssistCardData)(upgradeCard));
					return;
				}
			IL_0063:
				goto __obf_state_1282_1;


		}

		protected override void Initialize()
		{
			_cardEffectLoop = new YIUILoopScroll<Item_CardEffectData, Item_CardEffect_NoBg>(((Item_Reward_AssistCardBase)(this)).u_ComCardEffectLoopLoopVerticalScrollRect, EffectItemRender);
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AssistAnimEnd>)(new Action<Evt_AssistAnimEnd>(OnAssistAnimEnd)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			int num = 3;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					_expTween = null;
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AssistAnimEnd>)(new Action<Evt_AssistAnimEnd>(OnAssistAnimEnd)));
				Tween expTween = _expTween;
				if (expTween == null)
				{
					tween = expTween;
					num = 0;
				}
				else
				{
					tween = expTween;
					num = 1;
				}
			}
		}

		private void UpdateCardValue(bool playExpAnim)
		{
			int num = 3;
			int num3 = default;
			CAssistConf cAssistConf = default;
			Item_Reward_AssistCard item_Reward_AssistCard2 = default;
			Tween tween = default;
			Item_Reward_AssistCard item_Reward_AssistCard3 = default;
			int reachMaxLevel = default;
			while (true)
			{
				Item_Reward_AssistCard item_Reward_AssistCard;
				int num2;
				switch (num)
				{
				case 7:
					((Item_Reward_AssistCard)(this)).ShowExpStatic((num3));
					return;
				case 9:
					if (originCard.level >= ((CAssistConf)(cAssistConf)).MaxLevel)
					{
						num = 6;
						break;
					}
					goto IL_00e1;
				case 1:
					item_Reward_AssistCard = item_Reward_AssistCard2;
					num2 = ((((upgradeCard.level < ((CAssistConf)(cAssistConf)).MaxLevel) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_046e;
				case 14:
					cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((originCard.id));
					if (cAssistConf != null)
					{
						num = 9;
						break;
					}
					goto IL_00e1;
				case 17:
					((Item_Reward_AssistCard)(this)).ShowExpStatic((num3));
					return;
				case 18:
				{
					_expAnimPending = (byte)(0) != 0;
					Tween expTween = _expTween;
					if (expTween == null)
					{
						tween = expTween;
						num = 5;
					}
					else
					{
						tween = expTween;
						num = 19;
					}
					break;
				}
				case 13:
					_addExp = num3;
					if (cAssistConf != null)
					{
						item_Reward_AssistCard2 = this;
						num = 1;
					}
					else
					{
						item_Reward_AssistCard2 = this;
						num = 15;
					}
					break;
				case 4:
					num = ((!_reachMaxLevel) ? 7 : 11);
					break;
				case 12:
					((GameObject)(((UnityEngine.Component)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_BeforeTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_SymbolTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_AfterTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((TMP_Text)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_BeforeTextMeshProUGUI)).text = (string)(ZString.Concat((string)("LV."), (upgradeCard.level)));
					goto IL_03d8;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_BeforeTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_SymbolTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_AfterTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_BeforeTextMeshProUGUI)).text = (string)(ZString.Concat((string)("LV."), (originCard.level)));
					((TMP_Text)(((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_AfterTextMeshProUGUI)).text = (string)(ZString.Concat((string)("LV."), (upgradeCard.level)));
					goto IL_03d8;
				case 11:
					((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetMax();
					return;
				case 6:
					((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetMax();
					return;
				default:
					if (originCard == null)
					{
						return;
					}
					num = 20;
					break;
				case 19:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 5;
				case 16:
					num3 = ((Item_Reward_AssistCard)(this)).CalculateAddExp();
					num = (playExpAnim ? 13 : 17);
					break;
				case 10:
					item_Reward_AssistCard3._reachMaxLevel = (byte)reachMaxLevel != 0;
					((Item_Reward_AssistCard)(this)).BuildExpSegments();
					num = ((_expSegments.Count != 0) ? 8 : 4);
					break;
				case 5:
					num = 0;
					break;
				case 20:
					if (upgradeCard != null)
					{
						num = 18;
						break;
					}
					return;
				case 0:
					_expTween = null;
					num = (hasLevelUp ? 2 : 12);
					break;
				case 15:
					item_Reward_AssistCard = item_Reward_AssistCard2;
					num2 = 0;
					goto IL_046e;
				case 8:
					{
						((Item_Reward_AssistCard)(this)).ApplyExpSegmentStart((_expSegments[ExprUtility.Multiply((-1691519837), (0))]));
						_expAnimPending = (byte)(1) != 0;
						return;
					}
					IL_00e1:
					num = 16;
					break;
					IL_046e:
					reachMaxLevel = num2;
					item_Reward_AssistCard3 = item_Reward_AssistCard;
					num = 10;
					break;
					IL_03d8:
					num = 14;
					break;
				}
			}
		}

		private void ShowExpStatic(int addExp)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num3 = Item_Reward_AssistCard.ResolveLevelNeedExp((upgradeCard.id), (upgradeCard.level));
					((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetExp((0), (num3));
					((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetPreview((addExp), (upgradeCard.exp), (num3));
					return;
				}
				default:
					num = ((!hasLevelUp) ? 2 : 0);
					break;
				case 2:
				{
					int num2 = Item_Reward_AssistCard.ResolveLevelNeedExp((originCard.id), (originCard.level));
					((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetExp((originCard.exp), (num2));
					((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetPreview((addExp));
					return;
				}
				}
			}
		}

		private void BuildExpSegments()
		{
			int num = 1;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num3 >= upgradeCard.level) ? 0 : 2);
					break;
				case 0:
					if (!_reachMaxLevel)
					{
						num = 4;
						break;
					}
					return;
				default:
					_expSegments.Clear();
					num4 = originCard.exp;
					num3 = originCard.level;
					goto IL_0041;
				case 4:
				{
					int num5 = Item_Reward_AssistCard.ResolveLevelNeedExp((upgradeCard.id), (upgradeCard.level));
					((Item_Reward_AssistCard)(this)).AddExpSegment((num4), (upgradeCard.exp), (num5), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				case 2:
					{
						int num2 = Item_Reward_AssistCard.ResolveLevelNeedExp((originCard.id), (num3));
						((Item_Reward_AssistCard)(this)).AddExpSegment((num4), (num2), (num2), (((byte)(1))) != 0);
						num4 = 0;
						num3 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0041;
					}
					IL_0041:
					num = 3;
					break;
				}
			}
		}

		private void AddExpSegment(int from, int to, int needExp, bool fillToFull)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					from = Mathf.Clamp((from), (ExprUtility.Multiply((-1691519837), (0))), (needExp));
					to = Mathf.Clamp((to), (ExprUtility.Multiply((-1691519837), (0))), (needExp));
					if (to <= from)
					{
						return;
					}
					break;
				case 1:
					_expSegments.Add(new ExpSegment
					{
						From = from,
						To = to,
						NeedExp = needExp,
						FillToFull = fillToFull
					});
					return;
				}
				num = 1;
			}
		}

		private void ApplyExpSegmentStart(ExpSegment segment)
		{
			((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetPreview((_addExp), (segment.To), (segment.NeedExp));
			((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetExpProgress((segment.From), (segment.NeedExp));
		}

		private void OnAssistAnimEnd(Evt_AssistAnimEnd evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_expAnimPending)
					{
						return;
					}
					break;
				case 0:
					_expAnimPending = (byte)(0) != 0;
					((Item_Reward_AssistCard)(this)).PlayExpAnim();
					return;
				}
				num = 0;
			}
		}

		private void PlayExpAnim()
		{
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Tween expTween = _expTween;
					if (expTween == null)
					{
						tween = expTween;
						num = 1;
					}
					else
					{
						tween = expTween;
						num = 0;
					}
					break;
				}
				case 1:
					num = 3;
					break;
				case 0:
					((Tween)(tween)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 1;
				case 3:
				{
					DG.Tweening.Sequence sequence = DOTween.Sequence();
					List<ExpSegment>.Enumerator enumerator = _expSegments.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0149:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_009d;
									}
									num = 1;
									continue;
								}
								ExpSegment current = enumerator.Current;
								ExpSegment current2 = current;
								((DG.Tweening.Sequence)(sequence)).AppendCallback((TweenCallback)((TweenCallback)(() =>
								{
									((Item_Reward_AssistCard)(this)).ApplyExpSegmentStart((current2));
								})));
								((DG.Tweening.Sequence)(sequence)).Append((Tween)(((Tweener)(DOVirtual.Float((current2.From), (current2.To), (((Item_Reward_AssistCard)(this)).GetExpSegmentDuration((current2))), (TweenCallback<float>)((TweenCallback<float>)((float value) =>
								{
									((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetExpProgress((value), (current2.NeedExp));
								}))))).SetEase((Ease)(6))));
								goto IL_0149;
								continue;
								end_IL_009d:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 2;
										goto __obf_state_1283_default;
					__obf_state_1283_0:
						((DG.Tweening.Sequence)(sequence)).AppendCallback((TweenCallback)((TweenCallback)(() =>
						{
							((Panel_ExpBar)(((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar)).SetMax();
						})));
						goto IL_01e2;
					__obf_state_1283_default:
						if (_reachMaxLevel)
						{
							goto __obf_state_1283_0;
						}
						goto IL_01e2;
					__obf_state_1283_1:
						{
							_expTween = sequence;
							return;
						}
					IL_01e2:
						goto __obf_state_1283_1;


				}
				}
			}
		}

		private float GetExpSegmentDuration(ExpSegment segment)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!segment.FillToFull)
					{
						return -1327110102;
					}
					return 1674237483;
				}
				if (!hasLevelUp)
				{
					return -1719887780;
				}
				num = 0;
			}
		}

		private static int ResolveLevelNeedExp(int cardId, int level)
		{
			CAssistUpgrad cAssistUpgrad = default;
						goto __obf_state_1284_default;
			__obf_state_1284_2:
				return ExprUtility.Add((-2060908889), (2060908989));
			__obf_state_1284_1:
				if (((CAssistUpgrad)(cAssistUpgrad)).Exp > 0)
				{
					goto __obf_state_1284_0;
				}
				goto IL_001e;
			__obf_state_1284_default:
				cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((cardId), (level + ExprUtility.Xor((-2097817526), (-2097817525))));
				if (cAssistUpgrad != null)
				{
					goto __obf_state_1284_1;
				}
				goto IL_001e;
			__obf_state_1284_0:
				{
					return ((CAssistUpgrad)(cAssistUpgrad)).Exp;
				}
			IL_001e:
				goto __obf_state_1284_2;


		}

		private int CalculateAddExp()
		{
			int num = 4;
			int num3 = default;
			CAssistUpgrad cAssistUpgrad2 = default;
			int num2 = default;
			CAssistUpgrad cAssistUpgrad = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0092;
				case 5:
					num3 = originCard.level + (1);
					goto IL_0092;
				case 3:
					cAssistUpgrad2 = AssistCardCfgHelper.GetAssistUpgradeConf((originCard.id), (ExprUtility.Add((num3), (1))));
					if (cAssistUpgrad2 != null)
					{
						num = 9;
						break;
					}
					goto IL_0134;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					cAssistUpgrad = AssistCardCfgHelper.GetAssistUpgradeConf((originCard.id), (originCard.level + (1)));
					if (cAssistUpgrad != null)
					{
						num = 8;
						break;
					}
					goto IL_01b0;
				case 9:
					num2 = ExprUtility.Add((num2), (((CAssistUpgrad)(cAssistUpgrad2)).Exp));
					goto IL_0134;
				default:
					num = ((originCard.level != upgradeCard.level) ? 6 : 2);
					break;
				case 2:
					return upgradeCard.exp - originCard.exp;
				case 7:
					num = ((num3 >= upgradeCard.level) ? 0 : 3);
					break;
				case 8:
					num2 += ExprUtility.Subtract((((CAssistUpgrad)(cAssistUpgrad)).Exp), (originCard.exp));
					goto IL_01b0;
				case 0:
					{
						return num2 + upgradeCard.exp;
					}
					IL_0092:
					num = 7;
					break;
					IL_0134:
					num = 1;
					break;
					IL_01b0:
					num = 5;
					break;
				}
			}
		}

		private void EffectItemRender(int index, Item_CardEffectData data, Item_CardEffect_NoBg item, bool select)
		{
			((Item_CardEffect_NoBg)(item)).SetData((Item_CardEffectData)(data), ((data.isMain ? ((byte)1) : ((byte)0))) != 0);
		}

		private void CreateCardEffectUpData()
		{
			switch (0)
			{
			default:
			{
				CommonEffectHelper.CollectCardEffects((CAssistConf)(((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((originCard.id))), (List<CommonEffectHelper.CardEffectEntry>)(_effectBuffer));
				List<CommonEffectHelper.CardEffectEntry>.Enumerator enumerator = _effectBuffer.GetEnumerator();
				try
				{
					Item_CardEffectData item_CardEffectData = default;
					string text = default;
					CommonEffectHelper.CardEffectEntry current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								item_CardEffectData.UpValue = text;
								_cardEffectList.Add(item_CardEffectData);
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 4:
								text = AssistCardCfgHelper.GetEffectDifference((current.EffectId), (originCard.level), (upgradeCard.level));
								if (!string.IsNullOrEmpty(text))
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current.UnlockStar <= originCard.star)
								{
									num = 5;
									continue;
								}
								break;
							case 3:
								item_CardEffectData = AssistCardCfgHelper.CreateEffectItem((originCard.id), (current.EffectId), (current.UnlockStar), ((current.IsMain ? ((byte)1) : ((byte)0))) != 0, (upgradeCard.level));
								if (item_CardEffectData != null)
								{
									num = 0;
									continue;
								}
								break;
							case 5:
								if (AssistCardCfgHelper.HasEffectAtLevel((current.EffectId), (originCard.level)))
								{
									num = 4;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
