namespace VGame.YIUI
{
	public static class Item_HudTeamMemberSystem
	{
		public class Item_HudTeamMemberAwakeSystem : AwakeSystem<Item_HudTeamMember>
		{
			protected override void Awake(Item_HudTeamMember self)
			{
				self.idx = -1;
				Item_HudTeamMemberSystem.SetMemberLogicId((Item_HudTeamMember)(self), (0));
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(self.OnUnitGuardChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ManaChange>)(new Action<Evt_ManaChange>(self.OnManaChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamHpChange>)(new Action<Evt_TeamHpChange>(self.OnUpdateHP)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(self.OnTeamSortChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamMemberStateChange>)(new Action<Evt_TeamMemberStateChange>(self.OnTeamMemberStateChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ShowOnStageModeChange>)(new Action<Evt_ShowOnStageModeChange>(self.OnShowOnStageModeChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AddBuffItem>)(new Action<Evt_AddBuffItem>(self.AddBuffItem)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(self.OnChangeExecutant)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PpChange>)(new Action<Evt_PpChange>(self.OnPpChange)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(self.OnUpdateAP)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnRoundEnd)), (((byte)(0))) != 0);
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(self.OnBattleEnd)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		public class Item_HudTeamMemberDestroySystem : DestroySystem<Item_HudTeamMember>
		{
			protected unsafe override void Destroy(Item_HudTeamMember self)
			{
				int num = 1;
				EventDispatcherComponent eventDispatcherComponent = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(self.OnUpdateAP)));
						goto case 0;
					case 0:
						num = 2;
						continue;
					case 2:
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnRoundEnd)));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(self.OnBattleEnd)));
						((Item_HudTeamMember)(self)).ClearUIItems(ref self.buffItemList);
						Item_HudTeamMemberSystem.KillPPProgressTween((Item_HudTeamMember)(self), (((byte)(1))) != 0);
						Item_HudTeamMemberSystem.KillManaProgressTween((Item_HudTeamMember)(self));
						self.Team1ImageMat = null;
						self.Team2ImageMat = null;
						Item_HudTeamMemberSystem.SetMemberLogicId((Item_HudTeamMember)(self), (0));
						UIViewContainer<Item_HudTeamMember, HudTeamMemberItemView>.Remove((Item_HudTeamMember)(self));
						return;
					}
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(self.OnUnitGuardChange)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TeamHpChange>)(new Action<Evt_TeamHpChange>(self.OnUpdateHP)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ManaChange>)(new Action<Evt_ManaChange>(self.OnManaChange)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TeamSortChange>)(new Action<Evt_TeamSortChange>(self.OnTeamSortChange)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TeamMemberStateChange>)(new Action<Evt_TeamMemberStateChange>(self.OnTeamMemberStateChange)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ShowOnStageModeChange>)(new Action<Evt_ShowOnStageModeChange>(self.OnShowOnStageModeChange)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AddBuffItem>)(new Action<Evt_AddBuffItem>(self.AddBuffItem)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(self.OnChangeExecutant)));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PpChange>)(new Action<Evt_PpChange>(self.OnPpChange)));
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
				}
			}
		}

		private static readonly Comparison<BuffViewSourceConf> HandlerDescComparer = CompareHandlerDesc;

		private static readonly int ColorID = Shader.PropertyToID((string)("_Color"));

		private static readonly Color Team1Color = (Color)(new Color32((byte)(40), (byte)(121), (byte)ExprUtility.Xor((-1274468328), (-1274468121)), (byte)(255)));

		private static readonly Color Team2Color = (Color)(new Color32((byte)249, (byte)(2107430259 ^ 0x7D9CD543), (byte)132, (byte)(255)));

		private static int MemberLogicId(Item_HudTeamMember self)
		{
			return self.curLogicId;
		}

		private static void SetMemberLogicId(Item_HudTeamMember self, int logicId)
		{
			self.curLogicId = logicId;
		}

		private static int CompareHandlerDesc(BuffViewSourceConf a, BuffViewSourceConf b)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((a.handler < b.handler) ? 1 : 0);
					break;
				case 1:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					if (a.handler > b.handler)
					{
						return -1;
					}
					num = 3;
					break;
				case 3:
					return 0;
				}
			}
		}

		public static void OnInitialize(this Item_HudTeamMember self)
		{
		}

		public static HudTeamMemberItemView GetView(this Item_HudTeamMember self)
		{
			return UIViewContainer<Item_HudTeamMember, HudTeamMemberItemView>.GetView((Item_HudTeamMember)(self));
		}

		public static void BindTrans(this Item_HudTeamMember self, Transform transform)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 0 : 2);
					break;
				case 0:
					UIViewContainer<Item_HudTeamMember, HudTeamMemberItemView>.Remove((Item_HudTeamMember)(self));
					return;
				case 2:
					UIViewContainer<Item_HudTeamMember, HudTeamMemberItemView>.SetView((Item_HudTeamMember)(self), (HudTeamMemberItemView)(YIUIFactory.GetOrCreateCommon<HudTeamMemberItemView>((GameObject)(((UnityEngine.Component)(transform)).gameObject))));
					return;
				}
			}
		}

		public unsafe static void SetData(this Item_HudTeamMember self, int _teamId, int _idx, bool _bEmpty)
		{
			int num = 4;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			UIDOTweenEx uIDOTweenEx = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamIndexOf((self.teamID));
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_0322;
				case 3:
				{
					FP hp = ((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamAt((num2)).Hp;
					self.curHp = ((FP*)((nint)(&hp)))->AsInt();
					goto IL_0322;
				}
				case 1:
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("MainToLeft1"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("MainToRight1"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("MainToLeft2"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("MainToRight2"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("SubToLeft1"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("SubToRight1"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("SubToLeft2"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("SubToRight2"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("NormalToLeft1"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("NormalToRight1"), (UnityAction)(new UnityAction(self.OnAnimeEnd)), (((byte)(1))) != 0);
					goto IL_034a;
				case 0:
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_EmptyHorizontalLayoutGroup)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					uIDOTweenEx = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewUIDOTweenEx;
					if ((UnityEngine.Object)(uIDOTweenEx))
					{
						num = 1;
						break;
					}
					goto IL_034a;
				default:
					self.teamID = _teamId;
					self.idx = _idx;
					Item_HudTeamMemberSystem.SetMemberLogicId((Item_HudTeamMember)(self), (0));
					self.bEmpty = _bEmpty;
					num = ((!_bEmpty) ? 0 : 6);
					break;
				case 8:
					((Item_HudTeamMember)(self)).FreshAllData((BattleWorldSnapshot)(battleWorldSnapshot2), (((byte)(1))) != 0);
					if (((BattleWorldSnapshot)(battleWorldSnapshot2)).ExecutantTeamId != 0)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					Item_HudTeamMemberSystem.ApplyExecutant((Item_HudTeamMember)(self), (BattleWorldSnapshot)(battleWorldSnapshot2), (((BattleWorldSnapshot)(battleWorldSnapshot2)).ExecutantTeamId));
					return;
				case 5:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((506783649));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						num = 2;
						break;
					}
					return;
				}
				case 6:
					{
						((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_EmptyHorizontalLayoutGroup)).gameObject)).SetActive((((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_034a:
					num = 5;
					break;
					IL_0322:
					num = 8;
					break;
				}
			}
		}

		public static void OnAnimeEnd(this Item_HudTeamMember self)
		{
			((Item_HudTeamMember)(self)).FreshAllData((((byte)(1))) != 0);
		}

		public static void OnUnitGuardChange(this Item_HudTeamMember self, Evt_UnitGuardChange argv)
		{
						goto __obf_state_78_default;
			__obf_state_78_0:
				if (Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)) == argv.UnitId)
				{
					goto __obf_state_78_2;
				}
				return;
			__obf_state_78_default:
				if (self.bEmpty)
				{
					return;
				}
				goto __obf_state_78_1;
			__obf_state_78_1:
				if (Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)) != 0)
				{
					goto __obf_state_78_0;
				}
				return;
			__obf_state_78_2:
				((Item_HudTeamMember)(self)).RefreshGuard((argv.UnitId));
				return;


		}

		public unsafe static void OnManaChange(this Item_HudTeamMember self, Evt_ManaChange argv)
		{
			int num = 4;
			float num2 = default;
			FP fP3 = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 1:
					Item_HudTeamMemberSystem.ManaSetter((Item_HudTeamMember)(self), (num2));
					return;
				case 6:
					fP = (argv.value) / (argv.value_Max);
					goto IL_0186;
				case 5:
					num = (argv.ImmediatelyChange ? 1 : 8);
					break;
				case 0:
					if (Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)) != 0)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (self.bEmpty)
					{
						return;
					}
					num = 0;
					break;
				case 8:
					self.manaProgressTween = DOTween.To((DOGetter<float>)(new DOGetter<float>(self.ManaGetter)), (DOSetter<float>)(new DOSetter<float>(self.ManaSetter)), (num2), (-1530698754));
					return;
				case 9:
					((Tween)(self.manaProgressTween)).Kill((((byte)(1))) != 0);
					goto IL_004c;
				case 7:
				{
					FP fP2 = fP3;
					num2 = ((FP*)((nint)(&fP2)))->AsFloat();
					if (self.manaProgressTween != null)
					{
						num = 9;
						break;
					}
					goto IL_004c;
				}
				case 3:
					if (!(argv.value_Max) == (FP.Zero))
					{
						num = 6;
						break;
					}
					fP = FP.Zero;
					goto IL_0186;
				case 2:
					{
						if (Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)) == argv.EntityId)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_0186:
					fP3 = fP;
					num = 7;
					break;
					IL_004c:
					num = 5;
					break;
				}
			}
		}

		private static float ManaGetter(this Item_HudTeamMember self)
		{
			return ((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_ManaValueImage)).fillAmount;
		}

		private static void ManaSetter(this Item_HudTeamMember self, float value)
		{
			int num = 0;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "0";
					goto IL_0097;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "1";
					goto IL_0097;
				case 1:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0097:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					continue;
				}
				((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_ManaValueImage)).fillAmount = (value);
				TextMeshProUGUI textMeshProUGUI4 = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComTxt_ValueTextMeshProUGUI;
				if (!Mathf.Approximately((value), (1908845755)))
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
			}
		}

		public unsafe static void OnTeamSortChange(this Item_HudTeamMember self, Evt_TeamSortChange argv)
		{
			int num = 13;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num8 = default;
			int num7 = default;
			int num5 = default;
			int num6 = default;
			UIDOTweenEx uIDOTweenEx = default;
			BattleWorldTeam battleWorldTeam = default;
			int num4 = default;
			int num3 = default;
			string text = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 18:
					num = ((!self.bReverse) ? 8 : 17);
					break;
				case 11:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((233963103));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 3;
					break;
				}
				case 22:
				{
					int num9 = num8;
					num7 = Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self));
					if (num9 != num7)
					{
						num = 7;
						break;
					}
					return;
				}
				case 5:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6)).MemberIndex;
					goto IL_011e;
				case 8:
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)(ZString.Concat((string)("SubToRight"), (self.idx))), (943836882), (1913848805));
					return;
				case 21:
					if (self.idx < battleWorldTeam.MemberCount)
					{
						num = 4;
						break;
					}
					goto IL_0276;
				case 12:
					if (argv.TeamId == self.teamID)
					{
						num = 11;
						break;
					}
					return;
				case 20:
					uIDOTweenEx = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewUIDOTweenEx;
					if ((UnityEngine.Object)(uIDOTweenEx))
					{
						num = 1;
						break;
					}
					return;
				case 4:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (self.idx));
					goto IL_0469;
				case 3:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((self.teamID));
					if (num4 >= 0)
					{
						num = 9;
						break;
					}
					return;
				case 1:
					if (self.idx != 0)
					{
						num = ((num5 != 0) ? 19 : 18);
					}
					else
					{
						num = 0;
					}
					break;
				case 16:
					if ((UnityEngine.Object)(((Item_HudTeamMember)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				case 2:
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)(ZString.Concat((string)("MainToLeft"), (num5))), (943836882), (1913848805));
					return;
				case 15:
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)(ZString.Concat((string)("MainToRight"), (num5))), (943836882), (1913848805));
					return;
				case 19:
					num3 = Mathf.Abs((self.idx - num5));
					text = "Left";
					if (self.bReverse ^ (self.idx > num5))
					{
						text = "Right";
					}
					num = 6;
					break;
				case 9:
					battleWorldTeam = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num4));
					if (self.idx >= 0)
					{
						num = 21;
						break;
					}
					goto IL_0276;
				default:
					if (self.bEmpty)
					{
						return;
					}
					num = 12;
					break;
				case 17:
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)(ZString.Concat((string)("SubToLeft"), (self.idx))), (943836882), (1913848805));
					return;
				case 10:
					num5 = -1;
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num7));
					if (num6 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_011e;
				case 0:
					num = ((!self.bReverse) ? 2 : 15);
					break;
				case 7:
					if (((Item_HudTeamMember)(self)).GetView() != null)
					{
						num = 16;
						break;
					}
					return;
				case 6:
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)(ZString.Concat((string)("NormalTo"), (string)(text), (num3))), (943836882), (1913848805));
					return;
				case 14:
					{
						num2 = 0;
						goto IL_0469;
					}
					IL_011e:
					num = 20;
					break;
					IL_0469:
					num8 = num2;
					num = 22;
					break;
					IL_0276:
					num = 14;
					break;
				}
			}
		}

		public static void OnTeamMemberStateChange(this Item_HudTeamMember self, Evt_TeamMemberStateChange argv)
		{
						goto __obf_state_79_default;
			__obf_state_79_0:
				((Item_HudTeamMember)(self)).FreshAllData((((byte)(0))) != 0);
				return;
			__obf_state_79_default:
				if (self.bEmpty)
				{
					return;
				}
				goto __obf_state_79_1;
			__obf_state_79_3:
				if (Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)) == argv.UnitId)
				{
					goto __obf_state_79_0;
				}
				return;
			__obf_state_79_1:
				if (Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)) != 0)
				{
					goto __obf_state_79_3;
				}
				return;


		}

		public static void OnShowOnStageModeChange(this Item_HudTeamMember self, Evt_ShowOnStageModeChange argv)
		{
						goto __obf_state_80_default;
			__obf_state_80_default:
				if (self.bEmpty)
				{
					return;
				}
				goto __obf_state_80_2;
			__obf_state_80_2:
				if (argv.TeamId == self.teamID)
				{
					goto __obf_state_80_1;
				}
				return;
			__obf_state_80_1:
				((Item_HudTeamMember)(self)).FreshAllData((((byte)(0))) != 0);
				return;


		}

		public static void OnUpdateHP(this Item_HudTeamMember self, Evt_TeamHpChange argv)
		{
						goto __obf_state_81_default;
			__obf_state_81_1:
				if (self.idx == 0)
				{
					goto __obf_state_81_2;
				}
				return;
			__obf_state_81_default:
				if (self.bEmpty)
				{
					return;
				}
				goto __obf_state_81_4;
			__obf_state_81_0:
				if (argv.TeamId == self.teamID)
				{
					goto __obf_state_81_1;
				}
				return;
			__obf_state_81_2:
				self.curHp = argv.Hp;
				return;
			__obf_state_81_5:
				if (!(UnityEngine.Object)(((Item_HudTeamMember)(self)).GetView().OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_81_0;
				}
				return;
			__obf_state_81_4:
				if (((Item_HudTeamMember)(self)).GetView() != null)
				{
					goto __obf_state_81_5;
				}
				return;


		}

		public unsafe static void RefreshGuard(this Item_HudTeamMember self, int logicId)
		{
			int num = 2;
			int num8 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			float num4 = default;
			int num6 = default;
			UIDOTweenEx uIDOTweenEx = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				int num9;
				switch (num)
				{
				case 0:
					num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((self.teamID));
					num = ((num8 >= 0) ? 7 : 1);
					continue;
				case 12:
					if (self.curGuard != num5)
					{
						num = 6;
						continue;
					}
					return;
				case 10:
					num4 = Mathf.Max((-982804268), (num4));
					goto IL_00bb;
				case 7:
					num9 = (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num8)).InInit ? 1 : 0);
					break;
				case 4:
					num6 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((logicId));
					if (num6 >= 0)
					{
						num = 9;
						continue;
					}
					return;
				case 6:
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("SetGuard"), (num4), (1913848805));
					self.curGuard = num5;
					return;
				case 8:
					num4 = Mathf.Max((-1812240223), (num4));
					goto IL_00bb;
				case 11:
					num4 = (float)num5 / (float)num7;
					if (num4 != 1913848805)
					{
						num = 13;
						continue;
					}
					goto IL_00bb;
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((1464774019), (560475808))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null && logicId != 0)
					{
						num = 4;
						continue;
					}
					return;
				}
				case 3:
					((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_BloodValueImage)).fillAmount = (num4);
					((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_BloodValueImage)).fillAmount = (num4);
					self.curGuard = num5;
					return;
				case 1:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 13:
					num = ((self.idx == 0) ? 10 : 8);
					continue;
				case 9:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6));
					num5 = ((FP*)((nint)(&battleWorldUnit.Guard)))->AsInt();
					num7 = ((FP*)((nint)(&battleWorldUnit.GuardMax)))->AsInt();
					num4 = 1913848805;
					if (num7 != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00bb;
				}
				case 5:
					{
						int num2 = num3;
						uIDOTweenEx = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewUIDOTweenEx;
						num = ((num2 == 0) ? 12 : 3);
						continue;
					}
					IL_00bb:
					num = 0;
					continue;
				}
				num3 = num9;
				num = 5;
			}
		}

		public static void FreshAllData(this Item_HudTeamMember self, bool bNewCharacter = true)
		{
			Scene scene = ((Entity)(self)).CurrentScene();
			TraceRt.ViewEnter((188436276));
			BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
			((Item_HudTeamMember)(self)).FreshAllData((BattleWorldSnapshot)(battleWorldSnapshot2), ((bNewCharacter ? ((byte)1) : ((byte)0))) != 0);
		}

		public unsafe static void FreshAllData(this Item_HudTeamMember self, BattleWorldSnapshot snapshot, bool bNewCharacter = true)
		{
			if (snapshot == null)
			{
				return;
			}
			int num = 17;
			BattleWorldUnit battleWorldUnit2 = default;
			FP guard = default;
			int num5 = default;
			float num2 = default;
			BattleWorldTeam battleWorldTeam = default;
			int num4 = default;
			int num3 = default;
			UIDOTweenEx uIDOTweenEx = default;
			int num8 = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					((ETTask)(((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_CharaHeadImage)).SetCharacterIconByID((battleWorldUnit2.ConfigId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					((ETTask)(((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_CharaHeadImage)).SetCharacterIconByID((battleWorldUnit2.ConfigId), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(0)))).Coroutine();
					guard = battleWorldUnit2.Guard;
					num5 = ((FP*)((nint)(&battleWorldUnit2.GuardMax)))->AsInt();
					num2 = 1913848805;
					if (num5 != 0)
					{
						num = 14;
						break;
					}
					goto IL_0598;
				case 6:
					if (self.idx >= battleWorldTeam.MemberCount)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_ManaRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_buffGridLayoutGroup)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APHorizontalLayoutGroup)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APHorizontalLayoutGroup)).gameObject)).Active((((byte)(1))) != 0);
					goto IL_02fa;
				case 7:
					((Item_HudTeamMember)(self)).FreshBuffView((BattleWorldSnapshot)(snapshot));
					return;
				case 10:
					Item_HudTeamMemberSystem.SetMemberLogicId((Item_HudTeamMember)(self), (num4));
					if (num4 == 0)
					{
						return;
					}
					num = 18;
					break;
				case 3:
					if (((BattleWorldSnapshot)(snapshot)).ExecutantTeamId == self.teamID)
					{
						num = 9;
						break;
					}
					goto IL_0345;
				case 1:
					if (self.idx < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 6;
					break;
				case 21:
				{
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num3));
					((Item_HudTeamMember)(self)).OnManaChange((new Evt_ManaChange
					{
						EntityId = num4,
						value_Max = battleWorldUnit.ManaMax,
						OldValue = battleWorldUnit.Mana,
						value = battleWorldUnit.Mana,
						ImmediatelyChange = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					}));
					if (battleWorldUnit.MemberIndex == 0)
					{
						num = 3;
						break;
					}
					goto IL_0345;
				}
				case 22:
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_ManaRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_buffGridLayoutGroup)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APHorizontalLayoutGroup)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APHorizontalLayoutGroup)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_02fa;
				case 19:
					num = ((self.idx == 0) ? 16 : 15);
					break;
				case 9:
					Item_HudTeamMemberSystem.OnPpChange((Item_HudTeamMember)(self), (BattleWorldSnapshot)(snapshot), (new Evt_PpChange
					{
						EntityTeamId = self.teamID,
						OldValue = battleWorldTeam.Pp,
						Pp = battleWorldTeam.Pp,
						Pp_Max = battleWorldTeam.PpMax,
						ImmediatelyChange = ((byte)(1) != 0)
					}));
					goto IL_0345;
				case 20:
					((UIDOTweenEx)(uIDOTweenEx)).SetState((string)("Init"));
					goto IL_0339;
				case 8:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num8));
					if (bNewCharacter)
					{
						num = 1;
						break;
					}
					goto IL_0345;
				default:
					num8 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((self.teamID));
					if (num8 < 0)
					{
						return;
					}
					num = 8;
					break;
				case 18:
					num3 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num4));
					if (num3 < 0)
					{
						return;
					}
					num = 21;
					break;
				case 0:
					battleWorldUnit2 = ((BattleWorldSnapshot)(snapshot)).UnitAt((num7));
					uIDOTweenEx = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewUIDOTweenEx;
					if ((UnityEngine.Object)(uIDOTweenEx))
					{
						num = 20;
						break;
					}
					goto IL_0339;
				case 16:
					num2 = Mathf.Max((-982804268), (num2));
					goto IL_0598;
				case 11:
					num7 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num6));
					if (num7 < 0)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					num6 = Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self));
					if (num6 != 0)
					{
						num = 11;
						break;
					}
					return;
				case 15:
					num2 = Mathf.Max((-1812240223), (num2));
					goto IL_0598;
				case 14:
					num2 = (float)(guard) / (float)num5;
					if (num2 != 1913848805)
					{
						num = 19;
						break;
					}
					goto IL_0598;
				case 4:
					num4 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (self.idx));
					if (num4 != Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)))
					{
						num = 10;
						break;
					}
					return;
				case 12:
					{
						((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_BloodValueImage)).fillAmount = (num2);
						((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_BloodValueImage)).fillAmount = (num2);
						self.curGuard = (int)(long)(guard);
						((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_W_InactiveCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						((GameObject)(((UnityEngine.Component)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_W_InactiveCoverRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						num = ((self.idx != 0) ? 2 : 22);
						break;
					}
					IL_02fa:
					if (bNewCharacter)
					{
						num = 7;
						break;
					}
					return;
					IL_0345:
					num = 5;
					break;
					IL_0598:
					num = 12;
					break;
					IL_0339:
					num = 13;
					break;
				}
			}
		}

		public static void FreshBuffView(this Item_HudTeamMember self)
		{
			Scene scene = ((Entity)(self)).CurrentScene();
			TraceRt.ViewEnter((450784930));
			BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
			((Item_HudTeamMember)(self)).FreshBuffView((BattleWorldSnapshot)(battleWorldSnapshot2));
		}

		public unsafe static void FreshBuffView(this Item_HudTeamMember self, BattleWorldSnapshot snapshot)
		{
			int num = 4;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			CToken current = default;
			List<BuffViewSourceConf> list = default;
			List<BuffViewSourceConf> list2 = default;
			int num5 = default;
			int num6 = default;
			int count = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num4));
					num3 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((self.teamID));
					if (num2 >= 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (num3 < 0)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					num4 = Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self));
					if (num4 == 0 || snapshot == null)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (self.bEmpty)
					{
						return;
					}
					num = 0;
					break;
				case 3:
				{
					self.bvSrcList.Clear();
					BattleWorldUnit battleWorldUnit = ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					BattleWorldTeam battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
					List<CToken>.Enumerator enumerator = ((TbToken)(((Tables)(CfgManager.tables)).TbToken)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0144:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									self.bvSrcList.Add(new BuffViewSourceConf
									{
										bToken = ((byte)(1) != 0),
										ownerLogicId = num4,
										ownerTeamId = battleWorldUnit.Group,
										tokenType = ((CToken)(current)).Type,
										isCharacterSpecial = ((CToken)(current)).IsCharacterSpecial
									});
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0123;
								default:
									current = enumerator.Current;
									if (((CToken)(current)).State == 0)
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0144;
								continue;
								end_IL_0123:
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
					switch (0)
					{
					default:
					{
						VGame.Core.Pool.PooledObject<List<BuffViewSourceConf>> pooledObject = VGame.Core.Pool.ListPool<BuffViewSourceConf>.Get(out list);
						try
						{
							switch (0)
							{
							default:
							{
								VGame.Core.Pool.PooledObject<List<BuffViewSourceConf>> pooledObject2 = VGame.Core.Pool.ListPool<BuffViewSourceConf>.Get(out list2);
								try
								{
									num = 6;
									while (true)
									{
										switch (num)
										{
										case 8:
										{
											BattleWorldBuff battleWorldBuff = ((BattleWorldSnapshot)(snapshot)).BuffAt((ExprUtility.Add((battleWorldTeam.BuffStart), (num5))));
											list2.Add(new BuffViewSourceConf
											{
												ownerLogicId = 0,
												ownerTeamId = self.teamID,
												bToken = ((byte)(0) != 0),
												handler = battleWorldBuff.Handler
											});
											num5 += ExprUtility.Xor((-2097817526), (-2097817525));
											goto IL_036d;
										}
										case 5:
											num = ((num6 < battleWorldUnit.BuffCount) ? 3 : 4);
											break;
										case 4:
											num5 = 0;
											goto IL_036d;
										case 3:
										{
											BattleWorldBuff battleWorldBuff2 = ((BattleWorldSnapshot)(snapshot)).BuffAt((ExprUtility.Add((battleWorldUnit.BuffStart), (num6))));
											list.Add(new BuffViewSourceConf
											{
												ownerLogicId = num4,
												ownerTeamId = battleWorldUnit.Group,
												bToken = ((byte)(0) != 0),
												handler = battleWorldBuff2.Handler
											});
											num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_04f3;
										}
										case 1:
											list.Sort(HandlerDescComparer);
											list2.Sort(HandlerDescComparer);
											self.bvSrcList.AddRange(list);
											self.bvSrcList.AddRange(list2);
											count = self.bvSrcList.Count;
											((Item_HudTeamMember)(self)).ResizeUIItems(ref self.buffItemList, (count));
											num7 = 0;
											goto IL_02a7;
										default:
											num6 = 0;
											goto IL_04f3;
										case 7:
											((Item_BuffView)(self.buffItemList[num7])).SetData((self.bvSrcList[num7]), (Item_HudTeamMember)(self));
											num7 += 1;
											goto IL_02a7;
										case 9:
											num = ((num7 >= count) ? 2 : 7);
											break;
										case 0:
											num = ((num5 < battleWorldTeam.BuffCount) ? 8 : 1);
											break;
										case 2:
											{
												((Item_HudTeamMember)(self)).FreshBuffItemShowState((Item_BuffView)(null));
												return;
											}
											IL_036d:
											num = 0;
											break;
											IL_02a7:
											num = 9;
											break;
											IL_04f3:
											num = 5;
											break;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
			}
		}

		public static bool CanShowBuffItem(this Item_HudTeamMember self, Item_BuffView item)
		{
			return ((Item_BuffView)(item)).CanShow();
		}

		public static bool CanSubCharacterShowBuffItem(this Item_HudTeamMember self, Item_BuffView item)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return item.isCharacterSpecial;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!((Item_BuffView)(item)).CanShow()) ? 1 : 0);
			}
		}

		public static void OnRoundEnd(this Item_HudTeamMember self, Evt_OnRoundEnd evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("ActivePoint team {0} disable using ap cause round end"), (self.teamID));
					return;
				}
				Item_HudTeamMemberSystem.DisableUsingAPPoint((Item_HudTeamMember)(self));
				if (self.idx == 0)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void OnBattleEnd(this Item_HudTeamMember self, Evt_OnBattleEnd evt)
		{
			((Item_HudTeamMember)(self)).FreshBuffView();
		}

		public static void OnUpdateAP(this Item_HudTeamMember self, Evt_TeamApChange argv)
		{
			int num = 2;
			int num8 = default;
			RectTransform rectTransform = default;
			int num7 = default;
			int num3 = default;
			bool flag = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				int num9;
				int num10;
				switch (num)
				{
				case 14:
					if (argv.TeamId != self.teamID)
					{
						return;
					}
					num = 10;
					break;
				case 3:
					num9 = num8;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03a6;
				case 12:
					Log.LogInfo((string)("ActivePoint OnUpdateAP team {0} update ap, current: {1}, max: {2}, root count: {3}, is using pp: {4}"), (self.teamID), (argv.Ap), (argv.Ap_Max), (((Transform)(rectTransform)).childCount), (((UnityEngine.Object)(self.UsingAP) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_037e;
				case 8:
					num7 = num3;
					goto IL_0258;
				case 9:
					num3 = ((Transform)(rectTransform)).childCount - ExprUtility.Xor((-2097817526), (-2097817525));
					if ((UnityEngine.Object)(self.UsingAP) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0053;
				case 7:
					num9 = num8;
					num10 = 1;
					goto IL_03a6;
				case 4:
				{
					Transform transform2 = ((Transform)(rectTransform)).GetChild((num7));
					Item_HudTeamMemberSystem.ResetAPPoint((Item_HudTeamMember)(self), (Transform)(transform2));
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((UnityEngine.Component)(transform2)).gameObject), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num7 -= 1;
					goto IL_0258;
				}
				case 5:
					if (num7 < argv.Ap)
					{
						return;
					}
					num = 4;
					break;
				case 13:
				{
					int ap = argv.Ap;
					if (!flag)
					{
						num8 = ap;
						num = 3;
					}
					else
					{
						num8 = ap;
						num = 7;
					}
					break;
				}
				case 0:
					flag = (UnityEngine.Object)(self.UsingAP) != (UnityEngine.Object)(null);
					if (self.idx == 0)
					{
						num = 12;
						break;
					}
					goto IL_037e;
				default:
					if (!self.bEmpty)
					{
						num = 14;
						break;
					}
					return;
				case 15:
					num = ((num2 < num4) ? 11 : 9);
					break;
				case 6:
					num4 = num5 + num6;
					num2 = ((Transform)(rectTransform)).childCount;
					goto IL_01bc;
				case 1:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_0053;
				case 11:
				{
					Transform transform = ((GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)("UI/HUD/Item_ActivePoint.prefab"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (8)))).transform;
					((Transform)(transform)).SetParent((Transform)(rectTransform), (((byte)(0))) != 0);
					((Transform)(transform)).SetAsFirstSibling();
					Item_HudTeamMemberSystem.ResetAPPoint((Item_HudTeamMember)(self), (Transform)(transform));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01bc;
				}
				case 10:
					{
						argv.Ap_Max = Math.Max(argv.Ap_Max, 0);
						argv.Ap = Math.Max(argv.Ap, 0);
						rectTransform = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform;
						if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						return;
					}
					IL_01bc:
					num = 15;
					break;
					IL_0053:
					num = 8;
					break;
					IL_0258:
					num = 5;
					break;
					IL_037e:
					num = 13;
					break;
					IL_03a6:
					num6 = num10;
					num5 = num9;
					num = 6;
					break;
				}
			}
		}

		public static void OnChangeExecutant(this Item_HudTeamMember self, Evt_ChangeExecutant evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.bEmpty)
					{
						return;
					}
					break;
				case 1:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((443327311));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					Item_HudTeamMemberSystem.ApplyExecutant((Item_HudTeamMember)(self), (BattleWorldSnapshot)(battleWorldSnapshot2), (evt.TeamId));
					return;
				}
				}
				num = 1;
			}
		}

		private static void ApplyExecutant(this Item_HudTeamMember self, BattleWorldSnapshot snapshot, int teamId)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (self.PPAnimStart)
					{
						num = 1;
						break;
					}
					goto IL_00ec;
				case 5:
					Log.LogInfo((string)("ActivePoint team {0} enable using ap cause executant change"), (self.teamID));
					goto IL_00ec;
				case 1:
					Item_HudTeamMemberSystem.DisableUsingAPPoint((Item_HudTeamMember)(self));
					if (self.idx == 0)
					{
						num = 3;
						break;
					}
					goto IL_00ec;
				case 2:
					Item_HudTeamMemberSystem.EnableUsingAPPoint((Item_HudTeamMember)(self), (BattleWorldSnapshot)(snapshot), (teamId));
					if (self.idx == 0)
					{
						num = 5;
						break;
					}
					goto IL_00ec;
				case 3:
					Log.LogInfo((string)("ActivePoint team {0} disable using ap cause executant change"), (self.teamID));
					goto IL_00ec;
				case 0:
				{
					bool flag = teamId == self.teamID;
					Log.LogInfo((string)("ActivePoint OnChangeExecutant 当前出手权 {0}"), (teamId));
					num = (flag ? 2 : 7);
					break;
				}
				default:
					if (self.bEmpty)
					{
						return;
					}
					num = 0;
					break;
				case 6:
					{
						Item_HudTeamMemberSystem.KillPPProgressTween((Item_HudTeamMember)(self), (((byte)(1))) != 0);
						return;
					}
					IL_00ec:
					num = 6;
					break;
				}
			}
		}

		public static void OnPpChange(this Item_HudTeamMember self, Evt_PpChange evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.bEmpty)
					{
						return;
					}
					break;
				case 1:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((125887787));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					Item_HudTeamMemberSystem.OnPpChange((Item_HudTeamMember)(self), (BattleWorldSnapshot)(battleWorldSnapshot2), (evt));
					return;
				}
				}
				num = 1;
			}
		}

		private unsafe static void OnPpChange(this Item_HudTeamMember self, BattleWorldSnapshot snapshot, Evt_PpChange evt)
		{
			int num = 7;
			bool flag = default;
			int num4 = default;
			float num2 = default;
			int entityTeamId = default;
			FP fP = default;
			while (true)
			{
				FP fP2;
				int num3;
				switch (num)
				{
				default:
					if (!self.bEmpty)
					{
						num = 10;
						break;
					}
					return;
				case 11:
					flag = (byte)num4 != 0;
					if (!(evt.Pp_Max) == (FP.Zero))
					{
						num = 3;
						break;
					}
					fP2 = FP.Zero;
					goto IL_0347;
				case 13:
					Log.LogInfo((string)("ActivePoint team {0} disable using ap cause pp change end pp {1} ppMax {2}"), (self.teamID), (evt.Pp), (evt.Pp_Max));
					return;
				case 17:
					self.ppProgress = num2;
					num = (evt.ImmediatelyChange ? 5 : 14);
					break;
				case 1:
					Item_HudTeamMemberSystem.DisableUsingAPPoint((Item_HudTeamMember)(self));
					if (self.idx == 0)
					{
						num = 13;
						break;
					}
					return;
				case 5:
					Item_HudTeamMemberSystem.UsingAPSetter((Item_HudTeamMember)(self), (num2));
					goto IL_01a9;
				case 10:
					entityTeamId = evt.EntityTeamId;
					num = ((entityTeamId == 0) ? 16 : 18);
					break;
				case 2:
				{
					FP fP3 = fP;
					num2 = ((FP*)((nint)(&fP3)))->AsFloat();
					if (ExprUtility.And(((self.idx == 0) ? 1 : 0), (flag ? 1 : 0)) != 0)
					{
						num = 19;
						break;
					}
					goto IL_0191;
				}
				case 9:
					if (self.PPAnimStart)
					{
						num = 1;
						break;
					}
					return;
				case 12:
					Log.LogInfo((string)("ActivePoint team {0} enable using ap cause pp change start"), (self.teamID));
					goto IL_01c1;
				case 8:
					Item_HudTeamMemberSystem.KillPPProgressTween((Item_HudTeamMember)(self), ((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 0;
						break;
					}
					goto IL_01c1;
				case 0:
					if (num2 > 1913848805)
					{
						num = 15;
						break;
					}
					goto IL_01c1;
				case 15:
					if (!self.PPAnimStart)
					{
						num = 4;
						break;
					}
					goto IL_01c1;
				case 19:
					Log.LogInfo((string)("OnPpChange ActivePoint team {0} pp {1} ppMax {2} progress {3}"), (self.teamID), (evt.Pp), (evt.Pp_Max), (num2));
					goto IL_0191;
				case 3:
					fP2 = (evt.Pp) / (evt.Pp_Max);
					goto IL_0347;
				case 14:
					self.progressTween = DOTween.To((DOGetter<float>)(new DOGetter<float>(self.UsingAPGetter)), (DOSetter<float>)(new DOSetter<float>(self.UsingAPSetter)), (num2), (-1530698754));
					goto IL_01a9;
				case 4:
					Item_HudTeamMemberSystem.EnableUsingAPPoint((Item_HudTeamMember)(self), (BattleWorldSnapshot)(snapshot), (entityTeamId));
					if (self.idx == 0)
					{
						num = 12;
						break;
					}
					goto IL_01c1;
				case 16:
					num3 = 0;
					goto IL_0339;
				case 18:
					num3 = ((entityTeamId == self.teamID) ? 1 : 0);
					goto IL_0339;
				case 6:
					{
						if (num2 <= 1913848805)
						{
							num = 9;
							break;
						}
						return;
					}
					IL_0347:
					fP = fP2;
					num = 2;
					break;
					IL_0339:
					num4 = num3;
					num = 11;
					break;
					IL_01a9:
					if (flag)
					{
						num = 6;
						break;
					}
					return;
					IL_01c1:
					if (flag)
					{
						num = 17;
						break;
					}
					goto IL_01a9;
					IL_0191:
					num = 8;
					break;
				}
			}
		}

		private static float UsingAPGetter(this Item_HudTeamMember self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(self.UsingAPImage) == (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 1:
					return ((Image)(self.UsingAPImage)).fillAmount;
				}
				num = 1;
			}
		}

		private static void UsingAPSetter(this Item_HudTeamMember self, float value)
		{
						goto __obf_state_82_default;
			__obf_state_82_default:
				if ((UnityEngine.Object)(self.UsingAPImage) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_82_1;
			__obf_state_82_0:
				Log.LogInfo((string)("ActivePoint team {0} disable using ap cause pp change end in tween"), (self.teamID));
				return;
			__obf_state_82_1:
				((Image)(self.UsingAPImage)).fillAmount = (value);
				if (value <= 1913848805)
				{
					goto __obf_state_82_2;
				}
				return;
			__obf_state_82_2:
				Item_HudTeamMemberSystem.DisableUsingAPPoint((Item_HudTeamMember)(self));
				if (self.idx == 0)
				{
					goto __obf_state_82_0;
				}
				return;


		}

		private unsafe static void EnableUsingAPPoint(this Item_HudTeamMember self, BattleWorldSnapshot snapshot, int teamId)
		{
			int num = 8;
			Image image = default;
			float num2 = default;
			float num3 = default;
			int num5 = default;
			BattleWorldTeam battleWorldTeam = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(self.UsingAP) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 4:
					self.PPAnimStart = (byte)(1) != 0;
					self.UsingAP = ((GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)("UI/HUD/Item_ActivePoint.prefab"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (8)))).transform;
					((UnityEngine.Object)(self.UsingAP)).name = (string)("UsingActivePoint");
					image = ((UnityEngine.Component)(((Transform)(self.UsingAP)).Find((string)("Root/pic_AP")))).GetComponent<Image>();
					if ((UnityEngine.Object)(image))
					{
						num = 3;
						break;
					}
					goto IL_023a;
				case 2:
					num2 = num3;
					goto IL_016d;
				case 6:
					num5 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_016d;
				case 9:
					Item_HudTeamMemberSystem.DisableUsingAPPoint((Item_HudTeamMember)(self));
					return;
				default:
					num2 = 1913848805;
					if (snapshot != null)
					{
						num = 6;
						break;
					}
					goto IL_016d;
				case 3:
					((Transform)(((Transform)(((UnityEngine.Component)(image)).transform)).parent)).localScale = (Vector3.one);
					((Image)(image)).fillAmount = (num2);
					self.UsingAPImage = image;
					goto IL_023a;
				case 7:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num5));
					if ((battleWorldTeam.PpMax) == (FP.Zero))
					{
						num4 = 1913848805;
						goto IL_0252;
					}
					num = 1;
					break;
				case 1:
				{
					FP fP = (battleWorldTeam.Pp) / (battleWorldTeam.PpMax);
					num4 = ((FP*)((nint)(&fP)))->AsFloat();
					goto IL_0252;
				}
				case 10:
					num = ((num2 <= 1913848805) ? 9 : 5);
					break;
				case 0:
					{
						RectTransform rectTransform = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform;
						((Transform)(self.UsingAP)).SetParent((Transform)(rectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((Transform)(self.UsingAP)).SetAsLastSibling();
						return;
					}
					IL_023a:
					num = 0;
					break;
					IL_016d:
					num = 10;
					break;
					IL_0252:
					num3 = num4;
					num = 2;
					break;
				}
			}
		}

		private static void DisableUsingAPPoint(this Item_HudTeamMember self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(self.UsingAP) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					self.PPAnimStart = (byte)(0) != 0;
					Item_HudTeamMemberSystem.ResetAPPoint((Item_HudTeamMember)(self), (Transform)(self.UsingAP));
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((UnityEngine.Component)(self.UsingAP)).gameObject), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					self.UsingAPImage = null;
					self.UsingAP = null;
					return;
				}
				num = 0;
			}
		}

		private static void ResetAPPoint(this Item_HudTeamMember self, Transform ap)
		{
			Image image = default;
						goto __obf_state_83_default;
			__obf_state_83_default:
				if (!(UnityEngine.Object)(ap) == (UnityEngine.Object)(null))
				{
					goto __obf_state_83_2;
				}
				return;
			__obf_state_83_2:
				image = ((UnityEngine.Component)(((Transform)(ap)).Find((string)("Root/pic_AP")))).GetComponent<Image>();
				if ((UnityEngine.Object)(image))
				{
					goto __obf_state_83_1;
				}
				return;
			__obf_state_83_1:
				((Transform)(((Transform)(((UnityEngine.Component)(image)).transform)).parent)).localScale = (new Vector3(1831191875, 1831191875, 1831191875));
				((Image)(image)).fillAmount = (1908845755);
				return;


		}

		private static void KillPPProgressTween(this Item_HudTeamMember self, bool complete = true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.progressTween != null)
					{
						break;
					}
					return;
				case 0:
					((Tween)(self.progressTween)).Kill(((complete ? ((byte)1) : ((byte)0))) != 0);
					self.progressTween = null;
					return;
				}
				num = 0;
			}
		}

		private static void KillManaProgressTween(this Item_HudTeamMember self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Tween)(self.manaProgressTween)).Kill((((byte)(1))) != 0);
					self.manaProgressTween = null;
					return;
				}
				if (self.manaProgressTween != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public unsafe static void AddBuffItem(this Item_HudTeamMember self, Evt_AddBuffItem argv)
		{
			int num = 8;
			int num3 = default;
			int count = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.bEmpty)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					if (argv.OwnerTeamId != 0)
					{
						num = 6;
						break;
					}
					return;
				case 10:
					num3 = 0;
					goto IL_0104;
				case 3:
					if (self.idx != 0)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					num = (Item_HudTeamMemberSystem.IsTeamBuff((self.bvSrcList[num3]), (argv.OwnerTeamId)) ? 7 : 11);
					break;
				case 2:
					count = self.bvSrcList.Count;
					num2 = count;
					num = ((argv.OwnerId == 0) ? 0 : 5);
					break;
				case 6:
					if (argv.OwnerTeamId != self.teamID)
					{
						return;
					}
					num = 10;
					break;
				case 11:
					num2 = num3;
					goto IL_007a;
				case 9:
					if (num3 < count)
					{
						num = 4;
						break;
					}
					goto IL_007a;
				case 5:
					if (argv.OwnerId != Item_HudTeamMemberSystem.MemberLogicId((Item_HudTeamMember)(self)))
					{
						return;
					}
					goto IL_007a;
				case 7:
					num3 += 1;
					goto IL_0104;
				case 1:
					{
						Item_BuffView item_BuffView = ((Item_HudTeamMember)(self)).AddUIItemAt(ref self.buffItemList, (num2));
						self.bvSrcList.Insert(num2, new BuffViewSourceConf
						{
							ownerLogicId = argv.OwnerId,
							ownerTeamId = argv.OwnerTeamId,
							handler = argv.handler
						});
						((Item_BuffView)(item_BuffView)).SetData((self.bvSrcList[num2]), (Item_HudTeamMember)(self));
						((Item_HudTeamMember)(self)).FreshBuffItemShowState((Item_BuffView)(item_BuffView));
						return;
					}
					IL_007a:
					num = 1;
					break;
					IL_0104:
					num = 9;
					break;
				}
			}
		}

		private static bool IsTeamBuff(BuffViewSourceConf src, int teamId)
		{
						goto __obf_state_84_default;
			__obf_state_84_default:
				if (!src.bToken)
				{
					goto __obf_state_84_0;
				}
				goto IL_0054;
			__obf_state_84_0:
				if (src.ownerLogicId == 0)
				{
					goto __obf_state_84_1;
				}
				goto IL_0054;
			__obf_state_84_1:
				return src.ownerTeamId == teamId;
			__obf_state_84_3:
				{
					return (byte)(0) != 0;
				}
			IL_0054:
				goto __obf_state_84_3;


		}

		public static void FreshBuffItemShowState(this Item_HudTeamMember self, Item_BuffView newItem = null)
		{
			int num = 10;
			int num3 = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform3 = default;
			int num2 = default;
			while (true)
			{
				RectTransform rectTransform;
				switch (num)
				{
				case 14:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((Item_BuffView)(self.buffItemList[num3])).GetView().OwnerGameObject), (((byte)(1))) != 0);
					((Item_BuffView)(self.buffItemList[num3])).BindTrans((Transform)(null));
					goto IL_0318;
				case 12:
					if (((Item_HudTeamMember)(self)).CanSubCharacterShowBuffItem((Item_BuffView)(self.buffItemList[num3])))
					{
						goto IL_01c6;
					}
					goto IL_0318;
				case 6:
					rectTransform = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_buffRectTransform;
					break;
				case 13:
					if (num3 >= self.buffItemList.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
				{
					Transform transform = ((GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)("VGameUI/Common/HUD/BuffItemView.prefab"), (((byte)(1))) != 0, (5)))).transform;
					((Item_BuffView)(self.buffItemList[num3])).BindTrans((Transform)(transform));
					goto IL_0324;
				}
				case 5:
					if (((Item_HudTeamMember)(self)).CanShowBuffItem((Item_BuffView)(self.buffItemList[num3])))
					{
						num = 8;
						continue;
					}
					goto IL_004f;
				case 4:
					if (((Item_BuffView)(self.buffItemList[num3])).GetView() == null)
					{
						num = 1;
						continue;
					}
					goto IL_0324;
				case 11:
					rectTransform2 = rectTransform3;
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_030c;
				case 3:
					if (((Item_BuffView)(self.buffItemList[num3])).GetView() != null)
					{
						num = 14;
						continue;
					}
					goto IL_0318;
				case 0:
					num3 += 1;
					goto IL_030c;
				case 9:
					((Item_BuffView)(self.buffItemList[num3])).FreshView((((self.buffItemList[num3] == newItem) ? ((byte)1) : ((byte)0))) != 0);
					((Transform)(((Item_BuffView)(self.buffItemList[num3])).GetView().OwnerRectTransform)).SetParent((Transform)(rectTransform2), (((byte)(0))) != 0);
					((Transform)(((Item_BuffView)(self.buffItemList[num3])).GetView().OwnerRectTransform)).SetSiblingIndex((num2));
					num2 += 1;
					goto IL_0318;
				default:
					num = ((self.idx != 0) ? 6 : 7);
					continue;
				case 7:
					rectTransform = ((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComPnl_MasterBuffRectTransform;
					break;
				case 2:
					if (num2 < self.ShowBuffMax)
					{
						num = 5;
						continue;
					}
					goto IL_004f;
				case 8:
					{
						if (self.idx != 0)
						{
							num = 12;
							continue;
						}
						goto IL_01c6;
					}
					IL_0324:
					num = 9;
					continue;
					IL_0318:
					num = 0;
					continue;
					IL_030c:
					num = 13;
					continue;
					IL_01c6:
					num = 4;
					continue;
					IL_004f:
					num = 3;
					continue;
				}
				rectTransform3 = rectTransform;
				num = 11;
			}
		}

		public unsafe static void RemoveBuffItem(this Item_HudTeamMember self, Item_BuffView item)
		{
			int num2 = default;
						goto __obf_state_85_default;
			__obf_state_85_4:
				if ((UnityEngine.Object)(((Item_BuffView)(item)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_85_1;
				}
				return;
			__obf_state_85_7:
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					goto IL_0166;
				}
				goto __obf_state_85_0;
			__obf_state_85_6:
				if (self.bvSrcList[num2].handler == item.handler)
				{
					goto __obf_state_85_5;
				}
				goto IL_0150;
			__obf_state_85_8:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a0;
			__obf_state_85_default:
				if (self.idx != 0)
				{
					return;
				}
				goto __obf_state_85_4;
			__obf_state_85_2:
				((Item_HudTeamMember)(self)).FreshBuffItemShowState((Item_BuffView)(null));
				return;
			__obf_state_85_3:
				if (self.bvSrcList[num2].ownerTeamId == item.ownerTeamId)
				{
					goto __obf_state_85_6;
				}
				goto IL_0150;
			__obf_state_85_0:
				if (self.bvSrcList[num2].ownerLogicId == item.ownerLogicId)
				{
					goto __obf_state_85_3;
				}
				goto IL_0150;
			__obf_state_85_5:
				self.bvSrcList.RemoveAt(num2);
				goto IL_0166;
			__obf_state_85_1:
				{
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((Item_BuffView)(item)).GetView().OwnerGameObject), (((byte)(1))) != 0);
					((Item_BuffView)(item)).BindTrans((Transform)(null));
					((Item_HudTeamMember)(self)).RemoveItem(ref self.buffItemList, (Item_BuffView)(item));
					num2 = self.bvSrcList.Count - (1);
					goto IL_00a0;
				}
			IL_0150:
				goto __obf_state_85_8;
			IL_0166:
				goto __obf_state_85_2;
			IL_00a0:
				goto __obf_state_85_7;


		}

		public static void Forward(this Item_HudTeamMember self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(self.Team1ImageMat) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Bg_HeadImage)).material = (Material)(self.Team1ImageMat);
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_BloodValueImage)).material = (Material)(self.Team1ImageMat);
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMasterBg_HeadImage)).material = (Material)(self.Team1ImageMat);
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_BloodValueImage)).material = (Material)(self.Team1ImageMat);
					return;
				default:
					self.bReverse = (byte)(0) != 0;
					((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewHorizontalLayoutGroup)).reverseArrangement = (((byte)(0))) != 0;
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewHorizontalLayoutGroup)).childAlignment = (TextAnchor)(0);
					((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).reverseArrangement = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).childAlignment = (TextAnchor)(0);
					((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_BloodValueImage)).fillOrigin = (ExprUtility.Multiply((-1691519837), (0)));
					((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_ManaValueImage)).fillOrigin = (0);
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_buffGridLayoutGroup)).childAlignment = (TextAnchor)(0);
					((GridLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_buffGridLayoutGroup)).startCorner = (GridLayoutGroup.Corner)(0);
					((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APHorizontalLayoutGroup)).reverseArrangement = (((byte)(0))) != 0;
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APHorizontalLayoutGroup)).childAlignment = (TextAnchor)(2);
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchoredPosition = (new Vector2(1913848805, ((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchoredPosition.y));
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchorMin = (new Vector2(1908845755, 1908845755));
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).pivot = (new Vector2(1908845755, 1908845755));
					((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_EmptyHorizontalLayoutGroup)).reverseArrangement = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).reverseArrangement = (((byte)(0))) != 0;
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).childAlignment = (TextAnchor)(0);
					((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_BloodValueImage)).fillOrigin = (ExprUtility.Multiply((-1691519837), (0)));
					((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_ManaValueImage)).fillOrigin = (0);
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_buffGridLayoutGroup)).childAlignment = (TextAnchor)(0);
					((GridLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_buffGridLayoutGroup)).startCorner = (GridLayoutGroup.Corner)(0);
					((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APHorizontalLayoutGroup)).reverseArrangement = (((byte)(0))) != 0;
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchoredPosition = (new Vector2(1913848805, ((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchoredPosition.y));
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchorMin = (new Vector2(1908845755, 1908845755));
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).pivot = (new Vector2(1908845755, 1908845755));
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APHorizontalLayoutGroup)).childAlignment = (TextAnchor)(2);
					((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_MasterBuffGridLayoutGroup)).childAlignment = (TextAnchor)(0);
					if ((UnityEngine.Object)(self.Team1ImageMat) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					self.Team1ImageMat = new Material(((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Bg_HeadImage)).material);
					((Material)(self.Team1ImageMat)).SetColor((ColorID), (Team1Color));
					break;
				}
				num = 0;
			}
		}

		public static void Reverse(this Item_HudTeamMember self)
		{
						goto __obf_state_86_default;
			__obf_state_86_default:
				self.bReverse = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewHorizontalLayoutGroup)).reverseArrangement = (((byte)(1))) != 0;
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComHudTeamMemberItemViewHorizontalLayoutGroup)).childAlignment = (TextAnchor)(2);
				((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).reverseArrangement = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_ItemPanelHorizontalLayoutGroup)).childAlignment = (TextAnchor)(2);
				((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_BloodValueImage)).fillOrigin = (1);
				((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_ManaValueImage)).fillOrigin = (1);
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_buffGridLayoutGroup)).childAlignment = (TextAnchor)(2);
				((GridLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_buffGridLayoutGroup)).startCorner = (GridLayoutGroup.Corner)(1);
				((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APHorizontalLayoutGroup)).reverseArrangement = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APHorizontalLayoutGroup)).childAlignment = (TextAnchor)(ExprUtility.Multiply((-1691519837), (0)));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchoredPosition = (new Vector2(1913848805, ((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchoredPosition.y));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pnl_APRectTransform)).pivot = (new Vector2(1913848805, 1908845755));
				((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_EmptyHorizontalLayoutGroup)).reverseArrangement = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).reverseArrangement = (((byte)(1))) != 0;
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComRT_MasterPanelHorizontalLayoutGroup)).childAlignment = (TextAnchor)(2);
				((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_BloodValueImage)).fillOrigin = (ExprUtility.Xor((-2097817526), (-2097817525)));
				((Image)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_ManaValueImage)).fillOrigin = (1);
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_buffGridLayoutGroup)).childAlignment = (TextAnchor)(2);
				((GridLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_buffGridLayoutGroup)).startCorner = (GridLayoutGroup.Corner)(1);
				((HorizontalOrVerticalLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APHorizontalLayoutGroup)).reverseArrangement = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APHorizontalLayoutGroup)).childAlignment = (TextAnchor)(0);
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchoredPosition = (new Vector2(1913848805, ((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchoredPosition.y));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
				((RectTransform)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_APRectTransform)).pivot = (new Vector2(1913848805, 1908845755));
				((LayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_MasterBuffGridLayoutGroup)).childAlignment = (TextAnchor)(2);
				((GridLayoutGroup)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pnl_MasterBuffGridLayoutGroup)).startCorner = (GridLayoutGroup.Corner)(1);
				if ((UnityEngine.Object)(self.Team2ImageMat) == (UnityEngine.Object)(null))
				{
					goto __obf_state_86_0;
				}
				goto IL_05a2;
			__obf_state_86_1:
				if ((UnityEngine.Object)(self.Team2ImageMat) != (UnityEngine.Object)(null))
				{
					goto __obf_state_86_2;
				}
				return;
			__obf_state_86_0:
				self.Team2ImageMat = new Material(((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Bg_HeadImage)).material);
				((Material)(self.Team2ImageMat)).SetColor((ColorID), (Team2Color));
				goto IL_05a2;
			__obf_state_86_2:
				{
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Bg_HeadImage)).material = (Material)(self.Team2ImageMat);
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComItem_Pic_BloodValueImage)).material = (Material)(self.Team2ImageMat);
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMasterBg_HeadImage)).material = (Material)(self.Team2ImageMat);
					((Graphic)(((HudTeamMemberItemViewBase)(((Item_HudTeamMember)(self)).GetView())).u_ComMaster_Pic_BloodValueImage)).material = (Material)(self.Team2ImageMat);
					return;
				}
			IL_05a2:
				goto __obf_state_86_1;


		}
	}
}
