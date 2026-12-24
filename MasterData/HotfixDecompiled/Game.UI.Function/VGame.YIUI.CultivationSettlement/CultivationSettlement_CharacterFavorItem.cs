namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_CharacterFavorItem : CultivationSettlement_CharacterFavorItemBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public CultivationSettlement_CharacterFavorItem <>4__this;

			public int requiredExp;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public CultivationSettlement_CharacterFavorItem <>4__this;

			public int prevRequiredExp;

			public int requiredExp;
		}

		private Tween m_ExpValueTextTween;

		private Tween m_LevelTextTween;

		private Tween m_LevelUpgradeIconTween;

		private const float kTweenStartDelay = 0.5f;

		private const float kTweenFillToFullDuration = 0.9f;

		private const float kTweenToTargetDuration = 1.2f;

		private const float kTweenSameLevelDuration = 1.5f;

		private const float kTweenLevelChangeDuration = 0.25f;

		protected override void Initialize()
		{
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

		protected override void OnDestroy()
		{
			int num = 9;
			Tween tween2 = default;
			Tween tween3 = default;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Tween)(tween2)).Kill((((byte)(0))) != 0);
					goto case 7;
				case 1:
					((Tween)(tween3)).Kill((((byte)(0))) != 0);
					goto case 8;
				case 11:
					num = 5;
					break;
				case 8:
					num = 4;
					break;
				case 10:
				{
					Tween expValueTextTween = m_ExpValueTextTween;
					if (expValueTextTween == null)
					{
						tween2 = expValueTextTween;
						num = 7;
					}
					else
					{
						tween2 = expValueTextTween;
						num = 0;
					}
					break;
				}
				case 7:
					num = 3;
					break;
				case 6:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 11;
				default:
					if ((UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_012b;
				case 2:
					((UnityEngine.Component)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_012b;
				case 3:
				{
					m_ExpValueTextTween = null;
					Tween levelTextTween = m_LevelTextTween;
					if (levelTextTween == null)
					{
						tween3 = levelTextTween;
						num = 8;
					}
					else
					{
						tween3 = levelTextTween;
						num = 1;
					}
					break;
				}
				case 4:
				{
					m_LevelTextTween = null;
					Tween levelUpgradeIconTween = m_LevelUpgradeIconTween;
					if (levelUpgradeIconTween == null)
					{
						tween = levelUpgradeIconTween;
						num = 11;
					}
					else
					{
						tween = levelUpgradeIconTween;
						num = 6;
					}
					break;
				}
				case 5:
					{
						m_LevelUpgradeIconTween = null;
						return;
					}
					IL_012b:
					num = 10;
					break;
				}
			}
		}

		private void PlayExpSliderAnimation(int prevExp, int prevRequiredExp, int currentExp, int requiredExp, bool isLevelUp, bool isMaxLevel)
		{
			int num = 4;
			DG.Tweening.Sequence sequence = default;
			<>c__DisplayClass13_0 CS$<>8__locals7 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(sequence)).AppendCallback((TweenCallback)(new TweenCallback(ResetSliderForNextLevel))))).Append((Tween)(((TweenerCore<float, float, FloatOptions>)(((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).DOValue((currentExp), (-1327110102), (((byte)(0))) != 0))).SetEase((Ease)(6))));
					return;
				case 5:
					((UnityEngine.Component)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).DOKill((((byte)(0))) != 0);
					if (isMaxLevel && !isLevelUp)
					{
						num = 0;
					}
					else
					{
						num = (isLevelUp ? 3 : 2);
					}
					break;
				case 0:
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).maxValue = (1908845755);
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).value = (1908845755);
					return;
				case 3:
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).maxValue = (prevRequiredExp);
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).value = (prevExp);
					sequence = ((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).SetTarget((((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)))).AppendInterval((1671585825)))).Append((Tween)(((TweenerCore<float, float, FloatOptions>)(((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).DOValue((prevRequiredExp), (1674237483), (((byte)(0))) != 0))).SetEase((Ease)(6))));
					if (!isMaxLevel)
					{
						num = 1;
						break;
					}
					return;
				default:
					CS$<>8__locals7 = new <>c__DisplayClass13_0();
					CS$<>8__locals7.<>4__this = this;
					CS$<>8__locals7.requiredExp = requiredExp;
					if (!(UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 2:
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).maxValue = (CS$<>8__locals7.requiredExp);
					((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).value = (prevExp);
					((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).SetTarget((((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)))).AppendInterval((1671585825)))).Append((Tween)(((TweenerCore<float, float, FloatOptions>)(((UnityEngine.UI.Slider)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider)).DOValue((currentExp), (-1719887780), (((byte)(0))) != 0))).SetEase((Ease)(6))));
					return;
				}
			}
		}

		private void PlayLevelTextTween(int prevLevel, int finalLevel, bool isLevelUp)
		{
			int num = 1;
			Tween tween = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Tween levelTextTween = m_LevelTextTween;
					if (levelTextTween == null)
					{
						tween = levelTextTween;
						num = 5;
					}
					else
					{
						tween = levelTextTween;
						num = 2;
					}
					break;
				}
				default:
					if (!(UIDataValueInt)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataLevelText) == (UIDataValueInt)(null))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					((Tween)(tween)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 5;
				case 5:
					num = 4;
					break;
				case 4:
					m_LevelTextTween = null;
					((UIDataValueBase<int>)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataLevelText)).SetValue((prevLevel), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (!isLevelUp)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					m_LevelTextTween = ((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).AppendInterval((-1330891684)))).Append((Tween)(((Tweener)(DOVirtual.Int((prevLevel), (finalLevel), (645235676), (TweenCallback<int>)((TweenCallback<int>)((int level) =>
					{
												goto __obf_state_725_default;
						__obf_state_725_0:
							((UIDataValueBase<int>)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataLevelText)).SetValue((level), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							return;
						__obf_state_725_default:
							if (!(UIDataValueInt)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataLevelText) != (UIDataValueInt)(null))
							{
								return;
							}
							goto __obf_state_725_0;


					}))))).SetEase((Ease)(6))));
					return;
				}
			}
		}

		private void PlayExpValueTextTween(int prevExp, int prevRequiredExp, int currentExp, int requiredExp, bool isLevelUp, bool isMaxLevel)
		{
			int num = 5;
			Tween tween = default;
			DG.Tweening.Sequence sequence = default;
			<>c__DisplayClass15_0 CS$<>8__locals17 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 6;
					continue;
				case 4:
				{
					Tween expValueTextTween = m_ExpValueTextTween;
					if (expValueTextTween == null)
					{
						tween = expValueTextTween;
						num = 3;
					}
					else
					{
						tween = expValueTextTween;
						num = 7;
					}
					continue;
				}
				case 7:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 3;
				case 6:
					m_ExpValueTextTween = null;
					if (isMaxLevel && !isLevelUp)
					{
						num = 8;
					}
					else
					{
						num = (isLevelUp ? 2 : 1);
					}
					continue;
				case 0:
					((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(sequence)).AppendCallback((TweenCallback)(new TweenCallback(ResetTextForNextLevel))))).Append((Tween)(((Tweener)(DOVirtual.Int((0), (currentExp), (-1327110102), (TweenCallback<int>)(new TweenCallback<int>(SetCurrentLevelText))))).SetEase((Ease)(6))));
					return;
				case 9:
					((DG.Tweening.Sequence)(sequence)).AppendCallback((TweenCallback)(new TweenCallback(ShowMaxText)));
					return;
				case 8:
					ShowMaxText();
					return;
				case 2:
					SetText((prevExp), (CS$<>8__locals17.prevRequiredExp));
					sequence = (DG.Tweening.Sequence)(m_ExpValueTextTween = ((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).AppendInterval((1671585825)))).Append((Tween)(((Tweener)(DOVirtual.Int((prevExp), (CS$<>8__locals17.prevRequiredExp), (1674237483), (TweenCallback<int>)(new TweenCallback<int>(SetPreviousLevelText))))).SetEase((Ease)(6)))));
					num = (isMaxLevel ? 9 : 0);
					continue;
				case 1:
					SetText((prevExp), (CS$<>8__locals17.requiredExp));
					m_ExpValueTextTween = ((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).AppendInterval((1671585825)))).Append((Tween)(((Tweener)(DOVirtual.Int((prevExp), (currentExp), (-1719887780), (TweenCallback<int>)(new TweenCallback<int>(SetCurrentLevelText))))).SetEase((Ease)(6))));
					return;
				}
				CS$<>8__locals17 = new <>c__DisplayClass15_0();
				CS$<>8__locals17.<>4__this = this;
				CS$<>8__locals17.prevRequiredExp = prevRequiredExp;
				CS$<>8__locals17.requiredExp = requiredExp;
				if ((UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 4;
			}
		}

		public unsafe void SetItemData(CultivationSettleFavorData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 19;
			UIDataValueString uIDataValueString2 = default;
			int num8 = default;
			UIDataValueBool uIDataValueBool2 = default;
			bool flag2 = default;
			bool flag4 = default;
			int num2 = default;
			int num5 = default;
			bool flag3 = default;
			string text = default;
			Tween tween = default;
			UIDataValueBool uIDataValueBool = default;
			int num3 = default;
			int num4 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					((UIDataValueBase<string>)(uIDataValueString2)).SetValue((string)(ZString.Concat((string)("Exp +"), (num8))), (((byte)(0))) != 0, (((byte)(1))) != 0);
					goto case 8;
				case 9:
					num = 14;
					break;
				case 3:
					if ((UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTeamBGRectTransform) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0288;
				case 12:
				{
					UIDataValueBool uIDataValueBool3 = ((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataShowLevelUpgrade;
					if ((object)uIDataValueBool3 == null)
					{
						uIDataValueBool2 = uIDataValueBool3;
						num = 18;
					}
					else
					{
						uIDataValueBool2 = uIDataValueBool3;
						num = 13;
					}
					break;
				}
				case 13:
					((UIDataValueBase<bool>)(uIDataValueBool2)).SetValue(((flag2 ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto case 18;
				case 4:
					((GameObject)(((UnityEngine.Component)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTeamBGRectTransform)).gameObject)).SetActive(((flag4 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0288;
				case 6:
					m_LevelUpgradeIconTween = DOVirtual.DelayedCall((-1330891684), (TweenCallback)((TweenCallback)(() =>
					{
						int num9 = 1;
						while (true)
						{
							switch (num9)
							{
							default:
								if (!(UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComLevelUpgradeRectTransform) != (UnityEngine.Object)(null))
								{
									return;
								}
								break;
							case 0:
								((GameObject)(((UnityEngine.Component)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComLevelUpgradeRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								return;
							}
							num9 = 0;
						}
					})), (((byte)(1))) != 0);
					goto IL_0195;
				default:
					num8 = data.NextFavorValue - data.PrevFavorValue;
					num2 = CultivationUtil.GetLevelByFavorValue((data.NextFavorValue));
					num5 = CultivationUtil.GetLevelByFavorValue((data.PrevFavorValue));
					flag2 = num2 > num5;
					flag3 = ((CultivationSettlement_CharacterFavorItem)(this)).IsCharacterInTeam((cfg.ip_character.IPCharacterEnum)((int)data.IP));
					flag4 = ((CultivationSettlement_CharacterFavorItem)(this)).IsTeamLeader((cfg.ip_character.IPCharacterEnum)((int)data.IP));
					text = ((CultivationSettlement_CharacterFavorItem)(this)).GetCharacterName((cfg.ip_character.IPCharacterEnum)((int)data.IP));
					if ((UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00a4;
				case 0:
					((Tween)(tween)).Kill((((byte)(0))) != 0);
					goto case 9;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComLevelUpgradeRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if (flag2)
					{
						num = 6;
						break;
					}
					goto IL_0195;
				case 14:
					if ((UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComLevelUpgradeRectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0195;
				case 8:
					num = 12;
					break;
				case 1:
					num = 3;
					break;
				case 15:
				{
					UIDataValueBool uIDataValueBool4 = ((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataShowTeamBG;
					if ((object)uIDataValueBool4 == null)
					{
						uIDataValueBool = uIDataValueBool4;
						num = 1;
					}
					else
					{
						uIDataValueBool = uIDataValueBool4;
						num = 20;
					}
					break;
				}
				case 10:
					if (!string.IsNullOrEmpty(text))
					{
						num = 11;
						break;
					}
					goto IL_00a4;
				case 18:
					num = 15;
					break;
				case 17:
				{
					((CultivationSettlement_CharacterFavorItem)(this)).PlayLevelTextTween((num5), (num2), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
					UIDataValueString uIDataValueString = ((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataExpText;
					if ((object)uIDataValueString == null)
					{
						uIDataValueString2 = uIDataValueString;
						num = 8;
					}
					else
					{
						uIDataValueString2 = uIDataValueString;
						num = 16;
					}
					break;
				}
				case 5:
				{
					Tween levelUpgradeIconTween = m_LevelUpgradeIconTween;
					if (levelUpgradeIconTween == null)
					{
						tween = levelUpgradeIconTween;
						num = 9;
					}
					else
					{
						tween = levelUpgradeIconTween;
						num = 0;
					}
					break;
				}
				case 20:
					((UIDataValueBase<bool>)(uIDataValueBool)).SetValue(((flag3 ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					goto case 1;
				case 11:
					((TMP_Text)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
					goto IL_00a4;
				case 7:
					{
						bool flag = ((CultivationSettlement_CharacterFavorItem)(this)).GetCurrentLevelExpProgress((data.NextFavorValue), (num2), out num3, out num4);
						((CultivationSettlement_CharacterFavorItem)(this)).GetCurrentLevelExpProgress((data.PrevFavorValue), (num5), out num6, out num7);
						((CultivationSettlement_CharacterFavorItem)(this)).LoadCharacterHeaderIcon((cfg.ip_character.IPCharacterEnum)((int)data.IP));
						((CultivationSettlement_CharacterFavorItem)(this)).PlayExpSliderAnimation((num6), (num7), (num3), (num4), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((CultivationSettlement_CharacterFavorItem)(this)).PlayExpValueTextTween((num6), (num7), (num3), (num4), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0195:
					num = 7;
					break;
					IL_0288:
					num = 5;
					break;
					IL_00a4:
					num = 17;
					break;
				}
			}
		}

		private bool GetCurrentLevelExpProgress(int favorValue, int currentLevel, out int currentExp, out int requiredExp)
		{
			int num = 3;
			List<cfg.ip_character.CCharacterFavorLevel> list2 = default;
			object obj2 = default;
			List<cfg.ip_character.CCharacterFavorLevel> list = default;
			int num2 = default;
			cfg.ip_character.TbCharacterFavorLevel tbCharacterFavorLevel2 = default;
			Tables tables = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 13:
					list2 = (List<cfg.ip_character.CCharacterFavorLevel>)obj2;
					if (list2 != null)
					{
						num = 15;
						continue;
					}
					goto IL_020b;
				case 11:
					requiredExp = ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				case 5:
					num = ((((cfg.ip_character.CCharacterFavorLevel)(list[num2])).LevelID != currentLevel) ? 14 : 9);
					continue;
				case 14:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00cb;
				case 9:
					num = ((num2 != list.Count - (1)) ? 6 : 11);
					continue;
				case 6:
				{
					int num3 = ((cfg.ip_character.CCharacterFavorLevel)(list[num2])).Experience;
					currentExp = Math.Max(0, ExprUtility.Subtract((favorValue), (num3)));
					requiredExp = ((cfg.ip_character.CCharacterFavorLevel)(list[num2 + (1)])).Experience - num3;
					return (byte)(0) != 0;
				}
				case 8:
					obj = ((cfg.ip_character.TbCharacterFavorLevel)(tbCharacterFavorLevel2)).DataList;
					goto IL_029f;
				case 12:
					obj = null;
					goto IL_029f;
				case 15:
					if (list2.Count == 0)
					{
						goto IL_020b;
					}
					num = 4;
					continue;
				case 7:
					obj = null;
					goto IL_029f;
				case 0:
				{
					cfg.ip_character.TbCharacterFavorLevel tbCharacterFavorLevel = ((Tables)(tables)).TbCharacterFavorLevel;
					if (tbCharacterFavorLevel == null)
					{
						tbCharacterFavorLevel2 = tbCharacterFavorLevel;
						num = 7;
					}
					else
					{
						tbCharacterFavorLevel2 = tbCharacterFavorLevel;
						num = 8;
					}
					continue;
				}
				case 2:
					num = ((num2 >= list.Count) ? 10 : 5);
					continue;
				case 1:
					return (byte)(0) != 0;
				case 4:
					list = new List<cfg.ip_character.CCharacterFavorLevel>(list2);
					list.Sort(CompareFavorLevel);
					num2 = 0;
					goto IL_00cb;
				case 10:
					{
						return (byte)(0) != 0;
					}
					IL_020b:
					num = 1;
					continue;
					IL_00cb:
					num = 2;
					continue;
					IL_029f:
					obj2 = obj;
					num = 13;
					continue;
				}
				currentExp = 0;
				requiredExp = 100;
				Tables tables2 = CfgManager.tables;
				if (tables2 == null)
				{
					tables = tables2;
					num = 12;
				}
				else
				{
					tables = tables2;
					num = 0;
				}
			}
		}

		private int CompareFavorLevel(cfg.ip_character.CCharacterFavorLevel left, cfg.ip_character.CCharacterFavorLevel right)
		{
			return ((cfg.ip_character.CCharacterFavorLevel)(left)).LevelID.CompareTo(((cfg.ip_character.CCharacterFavorLevel)(right)).LevelID);
		}

		private string GetCharacterName(cfg.ip_character.IPCharacterEnum ip)
		{
			try
			{
				int num = 7;
				Tables tables = default;
				cfg.ip_character.CIPCharacter cIPCharacter = default;
				object result = default;
				object obj2 = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 0:
						obj = ((Tables)(tables)).TbIPCharacter;
						goto IL_00e6;
					case 1:
						cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
						num = ((cIPCharacter != null) ? 2 : 6);
						break;
					default:
						tables = CfgManager.tables;
						if (tables == null)
						{
							obj = null;
							goto IL_00e6;
						}
						num = 0;
						break;
					case 5:
						return string.Empty;
					case 3:
						return (string)result;
					case 4:
						text = string.Empty;
						goto IL_0100;
					case 8:
						num = ((obj2 != null) ? 1 : 5);
						break;
					case 2:
						text = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
						if (text == null)
						{
							result = text;
							num = 4;
							break;
						}
						goto IL_0100;
					case 6:
						{
							return string.Empty;
						}
						IL_00e6:
						obj2 = obj;
						num = 8;
						break;
						IL_0100:
						result = text;
						num = 3;
						break;
					}
				}
			}
			catch
			{
				return 0 switch
				{
					_ => string.Empty, 
				};
			}
		}

		private void LoadCharacterHeaderIcon(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComHeaderImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((RawImage)(((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComHeaderImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private bool IsCharacterInTeam(cfg.ip_character.IPCharacterEnum ip)
		{
			try
			{
				int num = 2;
				Scene scene = default;
				while (true)
				{
					object obj;
					object obj2;
					switch (num)
					{
					case 3:
						obj = null;
						goto IL_0054;
					case 1:
						obj = ((Entity)(scene)).CultivationComp();
						goto IL_0054;
					case 0:
						{
							return (byte)(0) != 0;
						}
						IL_0054:
						obj2 = obj;
						num = 0;
						continue;
					}
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
				}
			}
			catch
			{
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
		}

		private bool IsTeamLeader(cfg.ip_character.IPCharacterEnum ip)
		{
			try
			{
				int num = 6;
				CultivationScriptComponent cultivationScriptComponent = default;
				object obj2 = default;
				CultivationCharacterData cultivationCharacterData = default;
				Scene scene = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 4:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						cultivationScriptComponent = (CultivationScriptComponent)obj2;
						num = ((cultivationScriptComponent == null) ? 1 : 3);
						continue;
					case 3:
						cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)ip));
						num = ((cultivationCharacterData != null) ? 0 : 4);
						continue;
					case 7:
						obj = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).ScriptComp();
						goto IL_00e9;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 5:
						obj = null;
						goto IL_00e9;
					case 0:
						{
							return cultivationCharacterData.IsLeader;
						}
						IL_00e9:
						obj2 = obj;
						num = 2;
						continue;
					}
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 5;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
				}
			}
			catch
			{
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
		}
	}
}
