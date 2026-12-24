namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_Manual_CardRarity : Item_Manual_CardRarityBase
	{
		private const string AnimClaimableLoop = "ClaimableLoop";

		private const string AnimClaimableStop = "ClaimableStop";

		private NewSevenGuideActivityTaskData m_Data;

		private Action<int> m_OnClaim;

		private bool m_ClaimableLooping;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Manual_CardRarityBase)(this)).u_ComNodeUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnBtnClick)));
			((Item_Manual_CardRarity)(this)).BindCardTipsClick();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			m_ClaimableLooping = (byte)(0) != 0;
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(NewSevenGuideActivityTaskData data, Action<int> onClaim)
		{
			int num = 4;
			int num4 = default;
			int num3 = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 3:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a4;
				case 5:
					((UnityEngine.UI.Slider)(((Item_Manual_CardRarityBase)(this)).u_ComSliderSlider)).minValue = (1913848805);
					((UnityEngine.UI.Slider)(((Item_Manual_CardRarityBase)(this)).u_ComSliderSlider)).maxValue = (1908845755);
					((UnityEngine.UI.Slider)(((Item_Manual_CardRarityBase)(this)).u_ComSliderSlider)).value = (ExprUtility.Divide((num4), (num3)));
					goto IL_0198;
				case 0:
					num5 = ((data.State == (EnumComRewardStatus)3) ? 1 : 0);
					goto IL_01a4;
				case 1:
					flag2 = data.State == (EnumComRewardStatus)(1);
					num = ((data.State != (EnumComRewardStatus)2) ? 0 : 3);
					break;
				default:
					m_Data = data;
					m_OnClaim = onClaim;
					num3 = Math.Max(data.Target, 1);
					num4 = Mathf.Clamp((data.Progress), (ExprUtility.Multiply((-1691519837), (0))), (num3));
					((TMP_Text)(((Item_Manual_CardRarityBase)(this)).u_ComTxt_2TextMeshProUGUI)).text = (string)($"{num4}/{num3}");
					if ((UnityEngine.Object)(((Item_Manual_CardRarityBase)(this)).u_ComSliderSlider) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0198;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						((Item_Manual_CardRarity)(this)).ApplyCardRarityState(((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((Item_Manual_CardRarity)(this)).ApplyRedDot(((flag2 ? ((byte)1) : ((byte)0))) != 0);
						((Item_Active_AssistCard)(((Item_Manual_CardRarityBase)(this)).u_UIItem_Active_AssistCard)).SetData((NewSevenGuideActivityTaskData)(data));
						return;
					}
					IL_0198:
					num = 1;
					break;
					IL_01a4:
					num2 = num5;
					num = 2;
					break;
				}
			}
		}

		private void ApplyCardRarityState(bool canClaim, bool claimed)
		{
			switch (claimed ? 1 : ((!canClaim) ? 0 : 2))
			{
			case 2:
				((Item_Manual_CardRarityBase)(this)).ApplyStateComplete((Item_Manual_CardRarityBase.EComplete)(1));
				((Item_Manual_CardRarity)(this)).SetClaimableLoop((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				break;
			default:
				((Item_Manual_CardRarityBase)(this)).ApplyStateComplete((Item_Manual_CardRarityBase.EComplete)(2));
				((Item_Manual_CardRarity)(this)).SetClaimableLoop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			case 0:
				((Item_Manual_CardRarityBase)(this)).ApplyStateComplete((Item_Manual_CardRarityBase.EComplete)(0));
				((Item_Manual_CardRarity)(this)).SetClaimableLoop((((byte)(0))) != 0);
				break;
			}
		}

		private void SetClaimableLoop(bool on)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_ClaimableLooping = (byte)(0) != 0;
					((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("ClaimableStop")))).Coroutine();
					return;
				case 0:
					((Item_Manual_CardRarity)(this)).PlayClaimableLoop();
					return;
				}
				if (m_ClaimableLooping == on)
				{
					return;
				}
				num = ((!on) ? 1 : 0);
			}
		}

		private void PlayClaimableLoop()
		{
			int num = 6;
			UnityEngine.Animation animation = default;
			UnityEngine.AnimationState animationState = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					m_ClaimableLooping = (byte)(1) != 0;
					animation = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
					if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_012a;
				case 0:
					m_ClaimableLooping = (byte)(0) != 0;
					return;
				case 1:
					animationState = (UnityEngine.AnimationState)obj2;
					if ((TrackedReference)(animationState) != (TrackedReference)(null))
					{
						num = 4;
						break;
					}
					goto IL_0114;
				default:
					if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_011f;
				case 4:
					((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
					goto IL_0114;
				case 7:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 2;
						break;
					}
					goto IL_011f;
				case 3:
					obj = ((UnityEngine.Animation)(animation))[(string)("ClaimableLoop")];
					goto IL_012a;
				case 5:
					{
						((ETTask)(((UIBase)(this)).PlayByCustomAnimEvent((string)("ClaimableLoop")))).Coroutine();
						return;
					}
					IL_011f:
					num = 0;
					break;
					IL_012a:
					obj2 = obj;
					num = 1;
					break;
					IL_0114:
					num = 5;
					break;
				}
			}
		}

		public ETTask StopClaimableLoop()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ETTask.CompletedTask;
				default:
					num = ((!m_ClaimableLooping) ? 1 : 0);
					break;
				case 0:
					m_ClaimableLooping = (byte)(0) != 0;
					return ((UIBase)(this)).PlayByCustomAnimEvent((string)("ClaimableStop"));
				}
			}
		}

		public void ResumeClaimableLoop()
		{
						goto __obf_state_1114_default;
			__obf_state_1114_2:
				if (m_ClaimableLooping)
				{
					return;
				}
				goto __obf_state_1114_3;
			__obf_state_1114_0:
				if (m_Data.State != (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				goto __obf_state_1114_2;
			__obf_state_1114_default:
				if (m_Data == null)
				{
					return;
				}
				goto __obf_state_1114_0;
			__obf_state_1114_3:
				((Item_Manual_CardRarity)(this)).PlayClaimableLoop();
				return;


		}

		private void ApplyRedDot(bool show)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_Manual_CardRarityBase)(this)).u_ComVGameRedDotBindSingleRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_Manual_CardRarityBase)(this)).u_ComVGameRedDotBindSingleRectTransform)).gameObject)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnBtnClick()
		{
			int num = 5;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				default:
					if (m_Data == null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
				{
					Action<int> onClaim = m_OnClaim;
					if (onClaim == null)
					{
						action = onClaim;
						num = 4;
					}
					else
					{
						action = onClaim;
						num = 0;
					}
					break;
				}
				case 0:
					action(m_Data.TaskId);
					return;
				case 3:
					num = ((m_Data.State == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
					break;
				case 2:
					((Item_Manual_CardRarity)(this)).ShowItemTips();
					return;
				}
			}
		}

		private void BindCardTipsClick()
		{
			int num = 2;
			Item_Active_AssistCard item_Active_AssistCard = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(((Item_Active_AssistCardBase)(item_Active_AssistCard)).u_ComImg_BgUIButton) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((UnityEventBase)(((Button)(((Item_Active_AssistCardBase)(item_Active_AssistCard)).u_ComImg_BgUIButton)).onClick)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_Active_AssistCardBase)(item_Active_AssistCard)).u_ComImg_BgUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ShowItemTips)));
					return;
				}
				item_Active_AssistCard = ((Item_Manual_CardRarityBase)(this)).u_UIItem_Active_AssistCard;
				if (item_Active_AssistCard == null)
				{
					return;
				}
				num = 0;
			}
		}

		private void ShowItemTips()
		{
			int num = 12;
			CItemConf cItemConf = default;
			object obj = default;
			string text3 = default;
			string text2 = default;
			int num2 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 5:
					text = ((CItemConf)(cItemConf)).Name;
					if (text == null)
					{
						obj = text;
						num = 3;
						break;
					}
					goto IL_0322;
				case 8:
					text3 = (string)obj;
					text2 = string.Empty;
					num2 = text3.IndexOf((char)ExprUtility.Xor((455652557), (455625687)));
					if (num2 < 0)
					{
						num = 10;
						break;
					}
					goto IL_0187;
				case 11:
					if (m_Data.RewardItemIds[0] <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((m_Data.RewardItemIds[0]));
					if (cItemConf == null)
					{
						return;
					}
					num = 5;
					break;
				case 9:
					if (m_Data.RewardItemIds.Length != 0)
					{
						num = 11;
						break;
					}
					return;
				case 1:
					panel_SmallTipsPanelData.contentList = new List<(string, string)>(1) { (text2, ((CItemConf)(cItemConf)).Desc) };
					goto IL_0282;
				case 4:
					if (num2 > 0)
					{
						num = 2;
						break;
					}
					goto IL_028e;
				case 7:
				{
					Item_Active_AssistCard item_Active_AssistCard = ((Item_Manual_CardRarityBase)(this)).u_UIItem_Active_AssistCard;
					RectTransform target = ((Graphic)(((Item_Active_AssistCardBase)(item_Active_AssistCard)).u_ComImg_CharacterImage)).rectTransform;
					panel_SmallTipsPanelData = new Panel_SmallTipsPanelData
					{
						target = target,
						trigger = ((UnityEngine.Component)(((Item_Active_AssistCardBase)(item_Active_AssistCard)).u_ComImg_BgUIButton)).transform,
						title = text3,
						desc = ((CItemConf)(cItemConf)).Desc,
						corner = (TipsAlignCorner)5,
						dir = (TipsAlignDir)ExprUtility.Xor((-2097817526), (-2097817525)),
						offset = new Vector2(-2021744766, 1913848805),
						pivotOnVisualCorner = ((byte)(1) != 0)
					};
					if (!string.IsNullOrEmpty(text2))
					{
						num = 1;
						break;
					}
					goto IL_0282;
				}
				case 10:
					num2 = text3.IndexOf((char)(58));
					goto IL_0187;
				case 2:
					text2 = text3.Substring(ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))))).ToUpperInvariant();
					text3 = text3.Substring(0, num2);
					goto IL_028e;
				case 3:
					text = string.Empty;
					goto IL_0322;
				default:
					if (m_Data != null)
					{
						num = 9;
						break;
					}
					return;
				case 0:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(panel_SmallTipsPanelData), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_028e:
					num = 7;
					break;
					IL_0282:
					num = 0;
					break;
					IL_0322:
					obj = text;
					num = 8;
					break;
					IL_0187:
					num = 4;
					break;
				}
			}
		}
	}
}
