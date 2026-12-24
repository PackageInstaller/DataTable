namespace VGame.YIUI.BattleJumpText
{
	[FriendOf(typeof(YIUI_BattleJumpTextComponent))]
	public static class YIUI_BattleJumpTextComponentSystem
	{
		private struct RectResolveResult
		{
			public bool isOverlap;

			public Vector2 separateOffset;
		}

		[EntitySystem]
		public class VGame_YIUI_BattleJumpText_YIUI_BattleJumpTextComponent_AwakeSystem : AwakeSystem<YIUI_BattleJumpTextComponent>
		{
			protected override void Awake(YIUI_BattleJumpTextComponent self)
			{
				YIUI_BattleJumpTextComponentSystem.Awake((YIUI_BattleJumpTextComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_YIUI_BattleJumpText_YIUI_BattleJumpTextComponent_DestroySystem : DestroySystem<YIUI_BattleJumpTextComponent>
		{
			protected override void Destroy(YIUI_BattleJumpTextComponent self)
			{
				YIUI_BattleJumpTextComponentSystem.Destroy((YIUI_BattleJumpTextComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this YIUI_BattleJumpTextComponent self)
		{
			((MultipleBindableProperty<Evt_HurtHitJumpText, Evt_BattlePointJumpText>)(self.JumpTextReactiveProperty)).Register((Action<Evt_HurtHitJumpText, Evt_BattlePointJumpText>)(new Action<Evt_HurtHitJumpText, Evt_BattlePointJumpText>(self.OnJumpTextReactivePropertyChange)));
		}

		[EntitySystem]
		private static void Destroy(this YIUI_BattleJumpTextComponent self)
		{
			((MultipleBindableProperty<Evt_HurtHitJumpText, Evt_BattlePointJumpText>)(self.JumpTextReactiveProperty)).UnRegister((Action<Evt_HurtHitJumpText, Evt_BattlePointJumpText>)(new Action<Evt_HurtHitJumpText, Evt_BattlePointJumpText>(self.OnJumpTextReactivePropertyChange)));
		}

		private static void OnJumpTextReactivePropertyChange(this YIUI_BattleJumpTextComponent self, Evt_HurtHitJumpText evt_HurtHitJumpText, Evt_BattlePointJumpText evt_BattlePointJumpText)
		{
			YIUI_BattleJumpTextComponentSystem.ShowHurtDamgeJumpText((YIUI_BattleJumpTextComponent)(self), (evt_HurtHitJumpText), (JumpTextType)((int)evt_BattlePointJumpText.jumpTextType));
		}

		private unsafe static void ShowHurtDamgeJumpText(YIUI_BattleJumpTextComponent self, Evt_HurtHitJumpText hurt, JumpTextType jumpTextType)
		{
			int num = 2;
			UnitView unitView2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			Vector3 vector2 = default;
			UnitView unitView = default;
			DamageJumpTextInfo durationInfo = default;
			BattleHitJumpText jumpText = default;
			float calcDistanceScale = default;
			Vector3 vector = default;
			Camera camera = default;
			Vector2 spawnReferencePosition = default;
			TSVector tSVector3 = default;
			TSVector tSVector = default;
			TSVector tSVector4 = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent2 = default;
			object obj3 = default;
			int defenderId = default;
			int attackerId = default;
			JumpTextData jumpTextData = default;
			object obj = default;
			while (true)
			{
				TSVector tSVector2;
				object obj2;
				object obj4;
				switch (num)
				{
				case 17:
					tSVector2 = ((UnitView)(unitView2)).AttackHeadPos;
					goto IL_05b4;
				case 16:
					if (!YIUI_BattleJumpTextComponentSystem.TryAttackerBodyOrWorld((BattleWorldSnapshot)(battleWorldSnapshot), (hurt.RootAttackerId), (VirtualSkeletonPointComponent)(virtualSkeletonPointComponent), out vector2))
					{
						return;
					}
					goto IL_0084;
				case 8:
					obj2 = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_0598;
				case 24:
					durationInfo = jumpText.DurationInfo;
					if (durationInfo.bSet)
					{
						num = 14;
						break;
					}
					goto IL_0287;
				case 20:
					calcDistanceScale = ((YIUI_BattleJumpTextComponent)(self)).CalculateSize((vector), (((Transform)(((UnityEngine.Component)(camera)).transform)).position));
					goto IL_04c1;
				case 22:
					if (jumpTextType == (JumpTextType)5)
					{
						goto IL_00a1;
					}
					num = 19;
					break;
				case 11:
					spawnReferencePosition = ((YIUI_BattleJumpTextComponent)(self)).CalcRelativeScreenPos((vector), (vector2), (JumpTextType)((int)jumpTextType));
					camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
					calcDistanceScale = 1908845755;
					if ((UnityEngine.Object)(camera))
					{
						num = 20;
						break;
					}
					goto IL_04c1;
				case 5:
					vector = new Vector3(((FP*)((nint)(&tSVector3.x)))->AsFloat(), ((FP*)((nint)(&tSVector3.y)))->AsFloat(), ((FP*)((nint)(&tSVector3.z)))->AsFloat());
					goto IL_023c;
				case 15:
					tSVector = tSVector4;
					if (unitView2 != null)
					{
						num = 23;
						break;
					}
					goto IL_0118;
				case 1:
					virtualSkeletonPointComponent2 = (VirtualSkeletonPointComponent)obj3;
					if (virtualSkeletonPointComponent2 == null)
					{
						return;
					}
					num = 9;
					break;
				case 0:
					defenderId = hurt.DefenderId;
					attackerId = hurt.AttackerId;
					unitView = UnitViewRegistry.ViewOf((defenderId));
					if (unitView == null)
					{
						obj2 = null;
						goto IL_0598;
					}
					num = 8;
					break;
				case 9:
					unitView2 = UnitViewRegistry.ViewOf((attackerId));
					if (unitView2 != null)
					{
						num = 21;
						break;
					}
					obj4 = null;
					goto IL_05a6;
				case 21:
					obj4 = ((Entity)(unitView2)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_05a6;
				case 10:
				{
					JumpTextData jumpTextData2 = new JumpTextData();
					((JumpTextData)(jumpTextData2)).Type = (JumpTextType)((int)jumpTextType);
					jumpTextData2.GroupSessionId = jumpText.AttackSessionId;
					jumpTextData2.GroupOwnerId = hurt.RootAttackerId;
					jumpTextData2.SpawnReferencePosition = spawnReferencePosition;
					jumpTextData2.Value = TSMath.RoundToInt(((jumpText.HpDamage) + (jumpText.GuardDamage)));
					jumpTextData2.ModSourceCount = jumpText.ModSources.Count;
					jumpTextData2.CalcDistanceScale = calcDistanceScale;
					jumpTextData2.ModificationIndicator = jumpText.ModificationIndicator;
					jumpTextData2.FollowTargetDuration = 1913848805;
					jumpTextData2.FollowLogicId = defenderId;
					jumpTextData2.IsMyTeam = YIUI_BattleJumpTextComponentSystem.GetIsMyTeam((BattleWorldSnapshot)(battleWorldSnapshot), (attackerId));
					jumpTextData2.Icon = YIUI_BattleJumpTextComponentSystem.GetModSourceIcon((jumpText));
					jumpTextData = jumpTextData2;
					if (jumpTextType != (JumpTextType)5)
					{
						num = 6;
						break;
					}
					goto IL_0287;
				}
				case 19:
					tSVector3 = ((UnitView)(unitView)).HurtHitPos;
					num = ((!(tSVector3) == (default)) ? 5 : 25);
					break;
				default:
					if (hurt.AttackResult == (EAttackResult)6)
					{
						num = 18;
						break;
					}
					goto IL_0267;
				case 18:
					jumpTextType = (JumpTextType)ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0267;
				case 12:
					tSVector2 = default;
					goto IL_05b4;
				case 14:
					jumpTextData.jumpTextDurationType = durationInfo.JumpTextDurationType;
					jumpTextData.DurationModifier = ((FP*)((nint)(&durationInfo.jumpTextDuration)))->AsFloat();
					jumpTextData.ScaleModifier = ((FP*)((nint)(&durationInfo.jumpTextScale)))->AsFloat();
					jumpTextData.FollowTargetDuration = ((FP*)((nint)(&durationInfo.FollowTargetDuration)))->AsFloat();
					goto IL_0287;
				case 6:
					if (jumpTextType != (JumpTextType)6)
					{
						num = 24;
						break;
					}
					goto IL_0287;
				case 3:
					vector = YIUI_BattleJumpTextComponentSystem.GetJumpVPPos((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent2), (JumpTextSetting.BodyVP));
					if (!YIUI_BattleJumpTextComponentSystem.TryAttackerBodyOrWorld((BattleWorldSnapshot)(battleWorldSnapshot), (hurt.RootAttackerId), (VirtualSkeletonPointComponent)(virtualSkeletonPointComponent), out vector2))
					{
						return;
					}
					goto IL_0084;
				case 7:
					vector2 = new Vector3(((FP*)((nint)(&tSVector.x)))->AsFloat(), ((FP*)((nint)(&tSVector.y)))->AsFloat(), ((FP*)((nint)(&tSVector.z)))->AsFloat());
					goto IL_0084;
				case 25:
					vector = YIUI_BattleJumpTextComponentSystem.GetJumpVPPos((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent2), (JumpTextSetting.BodyVP));
					goto IL_023c;
				case 23:
					if (!(tSVector) == (default))
					{
						num = 7;
						break;
					}
					goto IL_0118;
				case 13:
					virtualSkeletonPointComponent = (VirtualSkeletonPointComponent)obj;
					battleWorldSnapshot = YIUI_BattleJumpTextComponentSystem.ReadWorld();
					jumpText = hurt.JumpText;
					if (jumpTextType != (JumpTextType)6)
					{
						num = 22;
						break;
					}
					goto IL_00a1;
				case 4:
					{
						((YIUI_BattleJumpTextComponent)(self)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData));
						return;
					}
					IL_0287:
					num = 4;
					break;
					IL_0598:
					obj3 = obj2;
					num = 1;
					break;
					IL_0267:
					num = 0;
					break;
					IL_00a1:
					if (attackerId == 0 || defenderId == 0)
					{
						return;
					}
					num = 3;
					break;
					IL_0084:
					num = 11;
					break;
					IL_05a6:
					obj = obj4;
					num = 13;
					break;
					IL_04c1:
					num = 10;
					break;
					IL_05b4:
					tSVector4 = tSVector2;
					num = 15;
					break;
					IL_0118:
					num = 16;
					break;
					IL_023c:
					num = ((unitView2 == null) ? 12 : 17);
					break;
				}
			}
		}

		private unsafe static string GetModSourceIcon(BattleHitJumpText jump)
		{
			int num2 = default;
			CNumericSkill cNumericSkill = default;
						goto __obf_state_1028_default;
			__obf_state_1028_2:
				{
					BattleModSource battleModSource = (*(BattleModSources*)((nint)(&jump.ModSources)))[(num2)];
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((battleModSource.SkillId));
					if (cNumericSkill != null)
					{
						goto __obf_state_1028_4;
					}
					goto IL_010a;
				}
			__obf_state_1028_1:
				num2 += 1;
				goto IL_00ff;
			__obf_state_1028_5:
				num2 = 0;
				goto IL_00ff;
			__obf_state_1028_0:
				return ((CNumericSkill)(cNumericSkill)).Icon;
			__obf_state_1028_default:
				if ((jump.ModificationIndicator) == ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
				{
					return null;
				}
				goto __obf_state_1028_5;
			__obf_state_1028_6:
				if (num2 < jump.ModSources.Count)
				{
					goto __obf_state_1028_2;
				}
				return null;
			__obf_state_1028_4:
				{
					if (!string.IsNullOrEmpty(((CNumericSkill)(cNumericSkill)).Icon))
					{
						goto __obf_state_1028_0;
					}
					goto IL_010a;
				}
			IL_00ff:
				goto __obf_state_1028_6;
			IL_010a:
				goto __obf_state_1028_1;


		}

		public static void RegisterEvent(this YIUI_BattleJumpTextComponent self)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_HurtHitJumpText>)(new Action<Evt_HurtHitJumpText>(self.OnHurtHitJumpText)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_HealJumpText>)(new Action<Evt_HealJumpText>(self.JumpHealText)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnEvt_OnTokenAdd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AddBuffItem>)(new Action<Evt_AddBuffItem>(self.OnEvt_AddBuffItem)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SetSkllBuffJumpTextPos>)(new Action<Evt_SetSkllBuffJumpTextPos>(self.OnEvt_SetSkllBuffJumpTextPos)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SetBuffJumpTextPos>)(new Action<Evt_SetBuffJumpTextPos>(self.OnEvt_SetBuffJumpTextPos)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SetUnitHeadPos>)(new Action<Evt_SetUnitHeadPos>(self.OnEvt_SetUnitHeadPos)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_SetJumpBlockArea>)(new Action<Evt_SetJumpBlockArea>(self.OnEvt_SetBlockArea)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ClearUnitHeadPosDic>)(new Action<Evt_ClearUnitHeadPosDic>(self.OnEvt_ClearUnitHeadPosDic)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ClearJumpTextBlockArea>)(new Action<Evt_ClearJumpTextBlockArea>(self.OnEvt_ClearBlockAreaDic)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(self.OnUpdateAP)), (((byte)(0))) != 0);
		}

		public static void UnRegisterEvent(this YIUI_BattleJumpTextComponent self)
		{
			int num = 8;
			EventDispatcherComponent eventDispatcherComponent20 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			EventDispatcherComponent eventDispatcherComponent19 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			EventDispatcherComponent eventDispatcherComponent17 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					((EventDispatcherComponent)(eventDispatcherComponent20)).UnRegisterEvent((Action<Evt_AddBuffItem>)(new Action<Evt_AddBuffItem>(self.OnEvt_AddBuffItem)));
					goto case 18;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent11 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent11 == null)
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						num = 3;
					}
					else
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						num = 6;
					}
					break;
				}
				case 9:
				{
					EventDispatcherComponent eventDispatcherComponent18 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent18 == null)
					{
						eventDispatcherComponent19 = eventDispatcherComponent18;
						num = 23;
					}
					else
					{
						eventDispatcherComponent19 = eventDispatcherComponent18;
						num = 14;
					}
					break;
				}
				case 11:
				{
					EventDispatcherComponent eventDispatcherComponent22 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent22 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent22;
						num = 22;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent22;
						num = 24;
					}
					break;
				}
				case 17:
					num = 0;
					break;
				case 16:
				{
					EventDispatcherComponent eventDispatcherComponent15 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent15 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent15;
						num = 17;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent15;
						num = 25;
					}
					break;
				}
				case 2:
					num = 9;
					break;
				case 31:
					num = 13;
					break;
				case 10:
					return;
				case 26:
					num = 11;
					break;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent5;
						num = 10;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent5;
						num = 12;
					}
					break;
				}
				case 25:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterEvent((Action<Evt_ClearJumpTextBlockArea>)(new Action<Evt_ClearJumpTextBlockArea>(self.OnEvt_ClearBlockAreaDic)));
					goto case 17;
				case 14:
					((EventDispatcherComponent)(eventDispatcherComponent19)).UnRegisterEvent((Action<Evt_HealJumpText>)(new Action<Evt_HealJumpText>(self.JumpHealText)));
					goto case 23;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent21 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent21 == null)
					{
						eventDispatcherComponent20 = eventDispatcherComponent21;
						num = 18;
					}
					else
					{
						eventDispatcherComponent20 = eventDispatcherComponent21;
						num = 20;
					}
					break;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent12)).UnRegisterEvent((Action<Evt_SetSkllBuffJumpTextPos>)(new Action<Evt_SetSkllBuffJumpTextPos>(self.OnEvt_SetSkllBuffJumpTextPos)));
					goto case 3;
				case 32:
					num = 5;
					break;
				case 23:
					num = 27;
					break;
				case 7:
					((EventDispatcherComponent)(eventDispatcherComponent17)).UnRegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnEvt_OnTokenAdd)));
					goto case 32;
				case 27:
				{
					EventDispatcherComponent eventDispatcherComponent16 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent16 == null)
					{
						eventDispatcherComponent17 = eventDispatcherComponent16;
						num = 32;
					}
					else
					{
						eventDispatcherComponent17 = eventDispatcherComponent16;
						num = 7;
					}
					break;
				}
				case 13:
				{
					EventDispatcherComponent eventDispatcherComponent14 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent14 == null)
					{
						eventDispatcherComponent8 = eventDispatcherComponent14;
						num = 4;
					}
					else
					{
						eventDispatcherComponent8 = eventDispatcherComponent14;
						num = 28;
					}
					break;
				}
				case 3:
					num = 29;
					break;
				case 21:
					((EventDispatcherComponent)(eventDispatcherComponent10)).UnRegisterEvent((Action<Evt_SetBuffJumpTextPos>)(new Action<Evt_SetBuffJumpTextPos>(self.OnEvt_SetBuffJumpTextPos)));
					goto case 26;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent13 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent13 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent13;
						num = 2;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent13;
						num = 15;
					}
					break;
				}
				case 19:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_SetJumpBlockArea>)(new Action<Evt_SetJumpBlockArea>(self.OnEvt_SetBlockArea)));
					goto case 31;
				case 29:
				{
					EventDispatcherComponent eventDispatcherComponent9 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent10 = eventDispatcherComponent9;
						num = 26;
					}
					else
					{
						eventDispatcherComponent10 = eventDispatcherComponent9;
						num = 21;
					}
					break;
				}
				case 4:
					num = 16;
					break;
				case 22:
					num = 30;
					break;
				case 18:
					num = 1;
					break;
				case 28:
					((EventDispatcherComponent)(eventDispatcherComponent8)).UnRegisterEvent((Action<Evt_ClearUnitHeadPosDic>)(new Action<Evt_ClearUnitHeadPosDic>(self.OnEvt_ClearUnitHeadPosDic)));
					goto case 4;
				case 15:
					((EventDispatcherComponent)(eventDispatcherComponent7)).UnRegisterEvent((Action<Evt_HurtHitJumpText>)(new Action<Evt_HurtHitJumpText>(self.OnHurtHitJumpText)));
					goto case 2;
				case 24:
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_SetUnitHeadPos>)(new Action<Evt_SetUnitHeadPos>(self.OnEvt_SetUnitHeadPos)));
					goto case 22;
				case 30:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 31;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 19;
					}
					break;
				}
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(self.OnUpdateAP)));
					return;
				}
			}
		}

		private static void OnUpdateAP(this YIUI_BattleJumpTextComponent self, Evt_TeamApChange evt)
		{
			int num = 0;
			int num5 = default;
			int num2 = default;
			int num4 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			JumpTextData jumpTextData7 = default;
			JumpTextData jumpTextData5 = default;
			YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent4 = default;
			YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent2 = default;
			JumpTextData jumpTextData2 = default;
			JumpTextData jumpTextData3 = default;
			int isMyTeam = default;
			while (true)
			{
				YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent3;
				JumpTextData jumpTextData4;
				JumpTextData jumpTextData6;
				int num3;
				switch (num)
				{
				case 1:
					self.firstShowAPRound = num5;
					self.firstShowAP = 2;
					goto IL_0132;
				case 11:
				{
					JumpTextData jumpTextData8 = new JumpTextData
					{
						FollowLogicId = num2,
						BindHeadMount = ((byte)(1) != 0),
						IsOnStage = ((byte)(0) != 0)
					};
					((JumpTextData)(jumpTextData8)).Type = (JumpTextType)(7);
					jumpTextData8.Value = num4;
					jumpTextData8.ModificationIndicator = (FP)(1);
					jumpTextData8.FollowTargetDuration = 1913848805;
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						jumpTextData7 = jumpTextData8;
						jumpTextData5 = jumpTextData8;
						yIUI_BattleJumpTextComponent4 = self;
						num = 8;
					}
					else
					{
						jumpTextData7 = jumpTextData8;
						jumpTextData5 = jumpTextData8;
						yIUI_BattleJumpTextComponent4 = self;
						num = 7;
					}
					break;
				}
				case 7:
					yIUI_BattleJumpTextComponent3 = yIUI_BattleJumpTextComponent4;
					jumpTextData4 = jumpTextData5;
					jumpTextData6 = jumpTextData7;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0262;
				case 6:
					battleWorldSnapshot = YIUI_BattleJumpTextComponentSystem.ReadWorld();
					if (battleWorldSnapshot != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (evt.TeamId == 0)
					{
						return;
					}
					num = 10;
					break;
				case 9:
					self.firstShowAP -= 1;
					return;
				case 5:
					num = ((self.firstShowAP > 0) ? 9 : 4);
					break;
				case 2:
					num5 = Mathf.Max((((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (self.firstShowAPRound != num5)
					{
						num = 1;
						break;
					}
					goto IL_0132;
				case 10:
					num4 = evt.Ap - evt.OldValue;
					if (num4 <= 0)
					{
						return;
					}
					num = 6;
					break;
				case 8:
					yIUI_BattleJumpTextComponent3 = yIUI_BattleJumpTextComponent4;
					jumpTextData4 = jumpTextData5;
					jumpTextData6 = jumpTextData7;
					num3 = ((evt.TeamId == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId) ? 1 : 0);
					goto IL_0262;
				case 4:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((evt.TeamId));
					if (num2 != 0)
					{
						num = 11;
						break;
					}
					return;
				case 3:
					{
						YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent = yIUI_BattleJumpTextComponent2;
						JumpTextData jumpTextData = jumpTextData2;
						jumpTextData3.IsMyTeam = (byte)isMyTeam != 0;
						((YIUI_BattleJumpTextComponent)(yIUI_BattleJumpTextComponent)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData));
						return;
					}
					IL_0132:
					num = 5;
					break;
					IL_0262:
					isMyTeam = num3;
					jumpTextData3 = jumpTextData6;
					jumpTextData2 = jumpTextData4;
					yIUI_BattleJumpTextComponent2 = yIUI_BattleJumpTextComponent3;
					num = 3;
					break;
				}
			}
		}

		private static void OnEvt_SetUnitHeadPos(this YIUI_BattleJumpTextComponent self, Evt_SetUnitHeadPos evt)
		{
			((YIUI_BattleJumpTextComponent)(self)).SetUnitHeadPosDic((evt.characterId), (evt.Pos));
		}

		private static void OnEvt_SetBlockArea(this YIUI_BattleJumpTextComponent self, Evt_SetJumpBlockArea evt)
		{
			int num = 2;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				default:
					rect = ((YIUI_BattleJumpTextComponent)(self)).GetUIScreenRect((RectTransform)(evt.rect));
					num = ((!evt.IsOn) ? 1 : 0);
					break;
				case 0:
					((YIUI_BattleJumpTextComponent)(self)).SetBlockArea((string)(evt.key), (rect));
					return;
				case 1:
					((YIUI_BattleJumpTextComponent)(self)).RemoveBlockArea((string)(evt.key));
					return;
				}
			}
		}

		private static void OnEvt_ClearUnitHeadPosDic(this YIUI_BattleJumpTextComponent self, Evt_ClearUnitHeadPosDic evt_ClearUnitHeadPosDic)
		{
			((YIUI_BattleJumpTextComponent)(self)).ClearUnitHeadPosDic();
		}

		private static void OnEvt_ClearBlockAreaDic(this YIUI_BattleJumpTextComponent self, Evt_ClearJumpTextBlockArea evt_ClearJumpTextBlockArea)
		{
			self.BlockArea.Clear();
		}

		public static void OnEvt_SetSkllBuffJumpTextPos(this YIUI_BattleJumpTextComponent self, Evt_SetSkllBuffJumpTextPos evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!evt.IsMine) ? 2 : 1);
					break;
				case 1:
					self.MySkillBuffSourcePosPosDic[evt.SkillId] = evt.Pos;
					return;
				case 2:
					self.EnemySkillBuffSourcePosPosDic[evt.SkillId] = evt.Pos;
					return;
				}
			}
		}

		public static void OnEvt_SetBuffJumpTextPos(this YIUI_BattleJumpTextComponent self, Evt_SetBuffJumpTextPos evt)
		{
			self.BuffSourcePosDic[evt.buffSource] = (evt.Pos) + (((UICameraMgr)(UICameraMgr.Instance)).ScreenPosToCanvasPos((self.BuffSourceOffsetDic[evt.buffSource])));
		}

		public unsafe static void OnEvt_AddBuffItem(this YIUI_BattleJumpTextComponent self, Evt_AddBuffItem evt_AddBuffItem)
		{
			int num = 11;
			bool? flag = default;
			Icon icon = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int ownerId = default;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num6 = default;
			CBuffView cBuffView = default;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent2 = default;
			int num2 = default;
			while (true)
			{
				int num7;
				bool? flag2;
				switch (num)
				{
				case 2:
					num7 = (((int?)flag == (1)) ? 1 : 0);
					goto IL_02a5;
				case 5:
					flag2 = null;
					goto IL_0297;
				case 1:
					if (!((Icon)(icon)).BuffSource.HasValue)
					{
						goto IL_01da;
					}
					num = 0;
					break;
				case 13:
					if (!YIUI_BattleJumpTextComponentSystem.TryUnitBuff((BattleWorldSnapshot)(battleWorldSnapshot), (ownerId), (evt_AddBuffItem.handler), out num4, out num5))
					{
						return;
					}
					num = 3;
					break;
				case 7:
					num3 = YIUI_BattleJumpTextComponentSystem.UnitTeamId(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num6)))));
					cBuffView = ((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((num4), (num5));
					if (cBuffView == null)
					{
						return;
					}
					num = 9;
					break;
				default:
					ownerId = evt_AddBuffItem.OwnerId;
					if (ownerId == 0)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					battleWorldSnapshot = YIUI_BattleJumpTextComponentSystem.ReadWorld();
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 13;
					break;
				case 0:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((ownerId));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 14;
					}
					else
					{
						unitView = unitView2;
						num = 10;
					}
					break;
				}
				case 3:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((ownerId), out num6))
					{
						return;
					}
					num = 7;
					break;
				case 12:
					Log.LogError((string)(ZString.Format((string)("BuffID {0} JumpText OnEvt_OnTokenAdd: icon.BuffSource is null"), (num4))));
					return;
				case 14:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a5;
				case 9:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(((CBuffView)(cBuffView)).Icon));
					if (icon != null)
					{
						num = 1;
						break;
					}
					goto IL_01da;
				case 6:
					flag2 = ((GameObjectComponent)(gameObjectComponent2)).IsLogicActive((((byte)(1))) != 0);
					goto IL_0297;
				case 10:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 5;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 6;
					}
					break;
				}
				case 8:
					{
						bool isOnStage = (byte)num2 != 0;
						JumpTextData jumpTextData = new JumpTextData
						{
							FollowLogicId = ownerId,
							BuffSource = JumpTextDataHelper.GetBuffSource((EPSkillSourceType)((int)evt_AddBuffItem.SourceType), (num3), (BattleWorldSnapshot)(battleWorldSnapshot)),
							BuffSourceSkillId = evt_AddBuffItem.SourceSkillId,
							IsOnStage = isOnStage
						};
						((JumpTextData)(jumpTextData)).Type = (JumpTextType)(ExprUtility.Add((-201418147), (201418157)));
						jumpTextData.Icon = ((CBuffView)(cBuffView)).Icon;
						jumpTextData.BuffCount = 1;
						jumpTextData.BuffId = num4;
						jumpTextData.BuffLevel = num5;
						jumpTextData.CalcDistanceScale = 1908845755;
						jumpTextData.ModificationIndicator = (FP)(0);
						jumpTextData.IsMyTeam = YIUI_BattleJumpTextComponentSystem.GetIsMyTeam((BattleWorldSnapshot)(battleWorldSnapshot), (ownerId));
						((YIUI_BattleJumpTextComponent)(self)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData));
						return;
					}
					IL_0297:
					flag = flag2;
					num = 2;
					break;
					IL_01da:
					num = 12;
					break;
					IL_02a5:
					num2 = num7;
					num = 8;
					break;
				}
			}
		}

		private static BattleWorldSnapshot ReadWorld()
		{
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			TraceRt.ViewEnter((ExprUtility.Multiply((-348030331), (1294148458))));
			BattleWorldSnapshot result = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			return result;
		}

		private static int UnitTeamId(in BattleWorldUnit unit)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return unit.Group;
				case 1:
					return unit.TeamId;
				}
				num = ((unit.TeamId == 0) ? 2 : 1);
			}
		}

		private unsafe static bool GetIsMyTeam(BattleWorldSnapshot snapshot, int logicId)
		{
			int num;
			if (snapshot != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleWorldSnapshot)(snapshot)).MyTeamId != 0 && logicId != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out num2))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return YIUI_BattleJumpTextComponentSystem.UnitTeamId(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2))))) == ((BattleWorldSnapshot)(snapshot)).MyTeamId;
				}
				break;
			}
			goto IL_002f;
		}

		private unsafe static bool TryWorldPos(BattleWorldSnapshot snapshot, int logicId, out Vector3 pos)
		{
			int num2 = default;
						goto __obf_state_1029_default;
			__obf_state_1029_default:
				pos = default;
				if (snapshot != null && logicId != 0)
				{
					goto __obf_state_1029_0;
				}
				goto IL_005d;
			__obf_state_1029_2:
				return (byte)(0) != 0;
			__obf_state_1029_0:
				if (!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out num2))
				{
					goto IL_005d;
				}
				goto __obf_state_1029_1;
			__obf_state_1029_1:
				{
					pos = (((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).Position).ToVector3();
					return (byte)(1) != 0;
				}
			IL_005d:
				goto __obf_state_1029_2;


		}

		private unsafe static bool TryAttackerBodyOrWorld(BattleWorldSnapshot snapshot, int rootLogicId, VirtualSkeletonPointComponent attackerPoint, out Vector3 attackerPos)
		{
			switch ((attackerPoint == null) ? 0 : 1)
			{
			default:
				attackerPos = YIUI_BattleJumpTextComponentSystem.GetJumpVPPos((VirtualSkeletonPointComponent)(attackerPoint), (JumpTextSetting.BodyVP));
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			case 0:
				return YIUI_BattleJumpTextComponentSystem.TryWorldPos((BattleWorldSnapshot)(snapshot), (rootLogicId), out attackerPos);
			}
		}

		private unsafe static bool TryUnitBuff(BattleWorldSnapshot snapshot, int logicId, long handler, out int buffId, out int level)
		{
			int num = 6;
			int num3 = default;
			ref BattleWorldUnit reference = default;
			ref BattleWorldBuff reference2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 += 1;
					goto IL_0043;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((num3 < reference.BuffCount) ? 3 : 5);
					break;
				case 3:
					reference2 = ref ((BattleWorldSnapshot)(snapshot)).BuffAt((reference.BuffStart + num3));
					num = ((reference2.Handler != handler) ? 1 : 4);
					break;
				case 4:
					buffId = reference2.BuffId;
					level = reference2.Level;
					return (byte)(1) != 0;
				default:
					buffId = ExprUtility.Multiply((-1691519837), (0));
					level = 0;
					num = ((!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out num2)) ? 0 : 2);
					break;
				case 2:
					reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0043;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0043:
					num = 7;
					break;
				}
			}
		}

		private unsafe static bool TryOwnerSkill(BattleWorldSnapshot snapshot, int logicId, int skillId, out BattleWorldSkill skill)
		{
			int num = 6;
			int num4 = default;
			ref BattleWorldUnit reference2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (!((BattleWorldSnapshot)(snapshot)).TryGetUnitIndex((logicId), out num4))
					{
						goto IL_00d0;
					}
					num = 5;
					break;
				case 5:
					reference2 = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num4));
					num = (YIUI_BattleJumpTextComponentSystem.TrySkillRange((BattleWorldSnapshot)(snapshot), (reference2.SkillStart), (reference2.SkillCount), (skillId), out skill) ? 2 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num3 = YIUI_BattleJumpTextComponentSystem.UnitTeamId(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)));
					num = ((num3 != 0) ? 9 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					skill = default;
					if (skillId != 0)
					{
						num = 8;
						break;
					}
					goto IL_00d0;
				case 9:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((num3));
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					{
						ref BattleWorldTeam reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
						return YIUI_BattleJumpTextComponentSystem.TrySkillRange((BattleWorldSnapshot)(snapshot), (reference.FeatureSkillStart), (reference.FeatureSkillCount), (skillId), out skill);
					}
					IL_00d0:
					num = 7;
					break;
				}
			}
		}

		private static bool TrySkillRange(BattleWorldSnapshot snapshot, int start, int count, int skillId, out BattleWorldSkill skill)
		{
			int num = 2;
			int num2 = default;
			ref BattleWorldSkill reference = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00aa;
				case 3:
					reference = ref ((BattleWorldSnapshot)(snapshot)).SkillAt((ExprUtility.Add((start), (num2))));
					num = ((reference.SkillId == skillId) ? 0 : 5);
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00aa;
				case 1:
					num = ((num2 >= count) ? 4 : 3);
					break;
				case 0:
					skill = reference;
					return (byte)(1) != 0;
				case 4:
					{
						skill = default;
						return (byte)(0) != 0;
					}
					IL_00aa:
					num = 1;
					break;
				}
			}
		}

		public unsafe static void OnEvt_OnTokenAdd(this YIUI_BattleJumpTextComponent self, Evt_TokenCommon evtOnTokenModify)
		{
			int num = 19;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int ownerId = default;
			int num7 = default;
			bool? flag = default;
			EPSkillSourceType ePSkillSourceType = default;
			BattleWorldSkill battleWorldSkill = default;
			PassiveSkill passiveSkill = default;
			int num4 = default;
			bool flag2 = default;
			int num6 = default;
			float calcDistanceScale = default;
			Vector2 spawnReferencePosition = default;
			object obj2 = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent3 = default;
			JumpTextData jumpTextData6 = default;
			JumpTextData jumpTextData5 = default;
			CToken cToken = default;
			object obj3 = default;
			int num5 = default;
			YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent2 = default;
			JumpTextData jumpTextData2 = default;
			JumpTextData jumpTextData3 = default;
			object icon = default;
			while (true)
			{
				int num3;
				object obj;
				int num2;
				bool? flag3;
				YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent4;
				JumpTextData jumpTextData7;
				JumpTextData jumpTextData8;
				object obj4;
				switch (num)
				{
				case 14:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((ownerId), out num7))
					{
						num = 6;
						break;
					}
					goto IL_008c;
				case 22:
					num3 = (((int?)flag == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_0441;
				case 9:
					Log.LogError((string)("JumpText OnEvt_OnTokenAdd: target is null"));
					return;
				case 24:
					ePSkillSourceType = battleWorldSkill.SourceType;
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((battleWorldSkill.SkillId), (battleWorldSkill.Level));
					goto IL_02e3;
				case 4:
					battleWorldSnapshot = YIUI_BattleJumpTextComponentSystem.ReadWorld();
					ePSkillSourceType = (EPSkillSourceType)(0);
					num4 = 0;
					passiveSkill = null;
					if (battleWorldSnapshot != null)
					{
						num = 16;
						break;
					}
					goto IL_02e3;
				case 15:
					flag2 = (byte)num6 != 0;
					calcDistanceScale = 1908845755;
					spawnReferencePosition = Vector2.zero;
					if (flag2)
					{
						num = 0;
						break;
					}
					goto IL_01b0;
				case 3:
					obj = obj2;
					num2 = (int)((PassiveSkill)(passiveSkill)).Type;
					goto IL_0407;
				case 16:
					if (YIUI_BattleJumpTextComponentSystem.TryOwnerSkill((BattleWorldSnapshot)(battleWorldSnapshot), (ownerId), (evtOnTokenModify.PSkillId), out battleWorldSkill))
					{
						num = 24;
						break;
					}
					goto IL_02e3;
				case 2:
					YIUI_BattleJumpTextComponentSystem.CalcHeadVPScreenPos((YIUI_BattleJumpTextComponent)(self), (VirtualSkeletonPointComponent)(virtualSkeletonPointComponent), out spawnReferencePosition, out calcDistanceScale);
					goto IL_01b0;
				case 18:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 10;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 13;
					}
					break;
				}
				case 8:
					ownerId = evtOnTokenModify.OwnerId;
					num = ((ownerId == 0) ? 9 : 4);
					break;
				case 10:
					flag3 = null;
					goto IL_0433;
				case 1:
					yIUI_BattleJumpTextComponent4 = yIUI_BattleJumpTextComponent3;
					jumpTextData7 = jumpTextData6;
					jumpTextData8 = jumpTextData5;
					obj4 = null;
					goto IL_0473;
				case 23:
					num3 = 0;
					goto IL_0441;
				case 21:
					yIUI_BattleJumpTextComponent4 = yIUI_BattleJumpTextComponent3;
					jumpTextData7 = jumpTextData6;
					jumpTextData8 = jumpTextData5;
					obj4 = ((CToken)(cToken)).Icon;
					goto IL_0473;
				case 5:
					Log.LogInfo((string)(ZString.Format((string)(obj3), (num5))));
					unitView = UnitViewRegistry.ViewOf((ownerId));
					num = ((unitView == null) ? 23 : 18);
					break;
				case 13:
					flag3 = ((GameObjectComponent)(gameObjectComponent)).IsLogicActive((((byte)(1))) != 0);
					goto IL_0433;
				case 0:
					virtualSkeletonPointComponent = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					if (virtualSkeletonPointComponent != null)
					{
						num = 2;
						break;
					}
					goto IL_01b0;
				default:
					if (evtOnTokenModify.Num <= 0)
					{
						return;
					}
					num = 17;
					break;
				case 6:
					num4 = YIUI_BattleJumpTextComponentSystem.UnitTeamId(in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num7)))));
					goto IL_008c;
				case 12:
				{
					cToken = ((ETokenType)((int)evtOnTokenModify.Type)).GetTokenCfg((evtOnTokenModify.TokenState));
					JumpTextData jumpTextData4 = new JumpTextData
					{
						FollowLogicId = ownerId,
						BuffSource = JumpTextDataHelper.GetBuffSource((EPSkillSourceType)((int)ePSkillSourceType), (num4), (BattleWorldSnapshot)(battleWorldSnapshot)),
						IsOnStage = flag2
					};
					((JumpTextData)(jumpTextData4)).Type = (JumpTextType)(10);
					if (cToken == null)
					{
						jumpTextData5 = jumpTextData4;
						jumpTextData6 = jumpTextData4;
						yIUI_BattleJumpTextComponent3 = self;
						num = 1;
					}
					else
					{
						jumpTextData5 = jumpTextData4;
						jumpTextData6 = jumpTextData4;
						yIUI_BattleJumpTextComponent3 = self;
						num = 21;
					}
					break;
				}
				case 20:
					if (passiveSkill == null)
					{
						obj2 = "JumpText OnEvt_OnTokenAdd: skillType: {0}";
						num = 7;
					}
					else
					{
						obj2 = "JumpText OnEvt_OnTokenAdd: skillType: {0}";
						num = 3;
					}
					break;
				case 7:
					obj = obj2;
					num2 = -1;
					goto IL_0407;
				case 17:
					if (evtOnTokenModify.PSkillId == 0)
					{
						return;
					}
					num = 8;
					break;
				case 11:
					{
						YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent = yIUI_BattleJumpTextComponent2;
						JumpTextData jumpTextData = jumpTextData2;
						jumpTextData3.Icon = (string)icon;
						jumpTextData.DurationModifier = -1492999995;
						jumpTextData.SpawnReferencePosition = spawnReferencePosition;
						jumpTextData.Value = evtOnTokenModify.Num;
						jumpTextData.TokenCount = 1;
						jumpTextData.TokenValue = (int)evtOnTokenModify.Type;
						jumpTextData.TokenState = evtOnTokenModify.TokenState;
						jumpTextData.CalcDistanceScale = calcDistanceScale;
						jumpTextData.ModificationIndicator = (FP)(0);
						jumpTextData.BuffSourceSkillId = evtOnTokenModify.PSkillId;
						jumpTextData.FlyToPosition = Vector2.zero;
						jumpTextData.FlyAnimationDuration = 1913848805;
						jumpTextData.FlyAnimationDelay = 1913848805;
						jumpTextData.ScaleModifier = -1719887780;
						jumpTextData.IsMyTeam = YIUI_BattleJumpTextComponentSystem.GetIsMyTeam((BattleWorldSnapshot)(battleWorldSnapshot), (ownerId));
						((YIUI_BattleJumpTextComponent)(yIUI_BattleJumpTextComponent)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData));
						return;
					}
					IL_0407:
					num5 = num2;
					obj3 = obj;
					num = 5;
					break;
					IL_0441:
					num6 = num3;
					num = 15;
					break;
					IL_01b0:
					num = 12;
					break;
					IL_0473:
					icon = obj4;
					jumpTextData3 = jumpTextData8;
					jumpTextData2 = jumpTextData7;
					yIUI_BattleJumpTextComponent2 = yIUI_BattleJumpTextComponent4;
					num = 11;
					break;
					IL_0433:
					flag = flag3;
					num = 22;
					break;
					IL_02e3:
					if (battleWorldSnapshot != null)
					{
						num = 14;
						break;
					}
					goto IL_008c;
					IL_008c:
					num = 20;
					break;
				}
			}
		}

		public static void SetNewJumpTextDataProp(this YIUI_BattleJumpTextComponent self, JumpTextData jumpTextData)
		{
						goto __obf_state_1030_default;
			__obf_state_1030_default:
				YIUI_BattleJumpTextComponentSystem.TryBindHeadJumpText((JumpTextData)(jumpTextData));
				if ((UnityEngine.Object)(jumpTextData.SpawnParent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1030_1;
				}
				goto IL_010b;
			__obf_state_1030_1:
				if (!jumpTextData.IsOnStage)
				{
					return;
				}
				goto IL_010b;
			__obf_state_1030_7:
				if (((JumpTextData)(jumpTextData)).Type == (JumpTextType)(10))
				{
					goto __obf_state_1030_0;
				}
				goto IL_005a;
			__obf_state_1030_0:
				if (jumpTextData.TokenCount <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1030_4;
				}
				goto IL_002e;
			__obf_state_1030_4:
				YIUI_BattleJumpTextComponentSystem.TrySetBuffJumpTextSpawnPosition((YIUI_BattleJumpTextComponent)(self), (JumpTextData)(jumpTextData));
				goto IL_002e;
			__obf_state_1030_2:
				if ((jumpTextData.SpawnReferencePosition) == (Vector2.zero))
				{
					return;
				}
				goto IL_005a;
			__obf_state_1030_5:
				if ((UnityEngine.Object)(jumpTextData.SpawnParent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1030_2;
				}
				goto IL_005a;
			__obf_state_1030_6:
				{
					((BindableProperty<JumpTextData>)(self.NewJumpTextDataProp)).SetValueAndForceNotify((JumpTextData)(jumpTextData));
					return;
				}
			IL_002e:
				goto __obf_state_1030_5;
			IL_010b:
				goto __obf_state_1030_7;
			IL_005a:
				goto __obf_state_1030_6;


		}

		private unsafe static void TryBindHeadJumpText(JumpTextData jumpTextData)
		{
			RectTransform spawnParent = default;
						goto __obf_state_1031_default;
			__obf_state_1031_2:
				if (!HeadJumpTextMount.TryGet((jumpTextData.FollowLogicId), out spawnParent))
				{
					return;
				}
				goto __obf_state_1031_4;
			__obf_state_1031_0:
				if (jumpTextData.TokenCount <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto IL_0090;
			__obf_state_1031_default:
				if (jumpTextData.FollowLogicId != 0)
				{
					goto __obf_state_1031_3;
				}
				return;
			__obf_state_1031_3:
				if (!jumpTextData.BindHeadMount)
				{
					goto __obf_state_1031_0;
				}
				goto IL_0090;
			__obf_state_1031_4:
				{
					jumpTextData.SpawnParent = spawnParent;
					jumpTextData.CalcDistanceScale = 1908845755;
					jumpTextData.ScaleModifier = 1908845755;
					jumpTextData.FollowTargetDuration = 1913848805;
					jumpTextData.FlyAnimationDuration = 1913848805;
					return;
				}
			IL_0090:
				goto __obf_state_1031_2;


		}

		private static void TrySetBuffJumpTextSpawnPosition(this YIUI_BattleJumpTextComponent self, JumpTextData jumpTextData)
		{
			int num = 3;
			Vector2 value2 = default;
			Vector2 value3 = default;
			Vector2 value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					jumpTextData.SpawnReferencePosition = value2;
					return;
				case 5:
					if (self.EnemySkillBuffSourcePosPosDic.TryGetValue(jumpTextData.BuffSourceSkillId, out value3))
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					if (self.BuffSourcePosDic.TryGetValue(jumpTextData.BuffSource, out value))
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					jumpTextData.SpawnReferencePosition = value3;
					return;
				case 1:
					if (self.MySkillBuffSourcePosPosDic.TryGetValue(jumpTextData.BuffSourceSkillId, out value2))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					jumpTextData.SpawnReferencePosition = value;
					return;
				}
				switch (jumpTextData.BuffSource)
				{
				case BuffSource.MySkill:
					num = 1;
					break;
				case BuffSource.MyTactic:
				case BuffSource.EnemyTactic:
				case BuffSource.BoomPoint:
					num = 6;
					break;
				case BuffSource.EnemySkill:
					num = 5;
					break;
				default:
					return;
				case BuffSource.None:
					return;
				}
			}
		}

		private static Vector3 GetJumpVPPos(VirtualSkeletonPointComponent virtualSkeletonPointComponent, int point)
		{
			int num = 2;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Vector3.zero;
				case 0:
					return ((Transform)(transform)).position;
				}
				transform = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetHurtPointByID((point));
				num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 0 : 1);
			}
		}

		private static float CalcVPOffsetWithCameraDistance(float baseOffset, Vector3 worldPos, float distanceFactor)
		{
			int num = 1;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				default:
					camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
					if (!(UnityEngine.Object)(camera))
					{
						return 1913848805;
					}
					break;
				case 0:
				{
					Vector3 vector = ((Transform)(((UnityEngine.Component)(camera)).transform)).position;
					float num2 = Vector3.Distance((worldPos), (vector));
					return ExprUtility.Multiply((baseOffset), (Mathf.Clamp01((ExprUtility.Multiply((num2), (distanceFactor))))));
				}
				}
				num = 0;
			}
		}

		private static void CalcHeadVPScreenPos(this YIUI_BattleJumpTextComponent self, VirtualSkeletonPointComponent vsp, out Vector2 screenPosition, out float scale)
		{
			int num = 0;
			Vector3 vector = default;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					scale = ((YIUI_BattleJumpTextComponent)(self)).CalculateSize((vector), (((Transform)(((UnityEngine.Component)(camera)).transform)).position));
					scale = ExprUtility.Multiply((scale), (1149508428));
					return;
				}
				vector = YIUI_BattleJumpTextComponentSystem.GetJumpVPPos((VirtualSkeletonPointComponent)(vsp), (JumpTextSetting.HeadVP));
				vector.y += YIUI_BattleJumpTextComponentSystem.CalcVPOffsetWithCameraDistance((1908845755), (vector), (1657413863));
				screenPosition = ((UICameraMgr)(UICameraMgr.Instance)).WorldToScreenPos((vector));
				float num2 = UnityEngine.Random.Range((1913848805), (1151386240));
				float num3 = UnityEngine.Random.Range((1913848805), (((JumpTextType)(ExprUtility.Add((-201418147), (201418157)))).GetMinRadius()));
				screenPosition = (screenPosition) + ((new Vector2(Mathf.Cos((num2 * -290689601)), Mathf.Sin((num2 * -290689601)))) * (num3));
				scale = 1908845755;
				camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if ((UnityEngine.Object)(camera))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void OnHurtHitJumpText(this YIUI_BattleJumpTextComponent self, Evt_HurtHitJumpText evt_HurtHitJumpText)
		{
			((MultipleBindableProperty<Evt_HurtHitJumpText, Evt_BattlePointJumpText>)(self.JumpTextReactiveProperty)).SetValue((evt_HurtHitJumpText));
		}

		public static void SendHurtHitJumpText(this YIUI_BattleJumpTextComponent self, Evt_BattlePointJumpText evt_BattlePointJumpText)
		{
			int num = 8;
			bool flag = default;
			EAttackResult attackResult = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (evt_BattlePointJumpText.Tags.Contains((EBPTag)3))
					{
						num = 17;
						break;
					}
					goto IL_0231;
				case 13:
					flag = (byte)(1) != 0;
					goto IL_0340;
				case 4:
					((MultipleBindableProperty<Evt_HurtHitJumpText, Evt_BattlePointJumpText>)(self.JumpTextReactiveProperty)).SetValue((evt_BattlePointJumpText));
					return;
				case 7:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)(1);
					if ((evt_BattlePointJumpText.GuardDamage) == ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 19;
						break;
					}
					goto IL_028f;
				case 10:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)(4);
					goto IL_0338;
				case 16:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)2;
					goto IL_028f;
				case 9:
					flag = (byte)(0) != 0;
					if (evt_BattlePointJumpText.Tags.Contains((EBPTag)(1)))
					{
						num = 7;
						break;
					}
					goto IL_0340;
				case 1:
					if (evt_BattlePointJumpText.TeamId != 0)
					{
						num = 5;
						break;
					}
					goto IL_0338;
				case 15:
					if (evt_BattlePointJumpText.Tags.Contains((EBPTag)5))
					{
						num = 12;
						break;
					}
					goto IL_00b7;
				default:
					if (evt_BattlePointJumpText.Tags == null)
					{
						return;
					}
					num = 0;
					break;
				case 18:
					if ((((evt_BattlePointJumpText.jumpTextType == (JumpTextType)5) ? 1 : 0) == 0) & flag)
					{
						num = 1;
						break;
					}
					goto IL_0338;
				case 5:
					attackResult = evt_BattlePointJumpText.AttackResult;
					num = ((attackResult != (EAttackResult)ExprUtility.Add((2018297415), (-2018297411))) ? 3 : 2);
					break;
				case 3:
					if (attackResult == (EAttackResult)5)
					{
						num = 10;
						break;
					}
					goto IL_0338;
				case 14:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)2;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0173;
				case 11:
					if (evt_BattlePointJumpText.Tags.Contains((EBPTag)2))
					{
						num = 14;
						break;
					}
					goto IL_0173;
				case 12:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)5;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00b7;
				case 2:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)3;
					goto IL_0338;
				case 19:
					if ((evt_BattlePointJumpText.HpDamage) > ((FP)(0)))
					{
						num = 16;
						break;
					}
					goto IL_028f;
				case 17:
					evt_BattlePointJumpText.jumpTextType = (JumpTextType)6;
					flag = (byte)(1) != 0;
					goto IL_0231;
				case 0:
					{
						if (evt_BattlePointJumpText.Tags.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 9;
							break;
						}
						return;
					}
					IL_0340:
					num = 11;
					break;
					IL_0173:
					num = 15;
					break;
					IL_0338:
					if (flag)
					{
						num = 4;
						break;
					}
					return;
					IL_0231:
					num = 18;
					break;
					IL_028f:
					num = 13;
					break;
					IL_00b7:
					num = 6;
					break;
				}
			}
		}

		public unsafe static void JumpHealText(this YIUI_BattleJumpTextComponent self, Evt_HealJumpText args)
		{
			int num = 16;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			object obj2 = default;
			UnitView unitView = default;
			int targetId = default;
			int num2 = default;
			bool flag2 = default;
			int num6 = default;
			RectTransform rectTransform = default;
			float calcDistanceScale = default;
			Vector2 spawnReferencePosition = default;
			GameObjectComponent gameObjectComponent2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			bool flag = default;
			int num5 = default;
			while (true)
			{
				int num3;
				object obj;
				int num4;
				switch (num)
				{
				case 13:
					virtualSkeletonPointComponent = (VirtualSkeletonPointComponent)obj2;
					num = ((unitView != null) ? 6 : 5);
					break;
				default:
					targetId = args.TargetId;
					num2 = TSMath.RoundToInt((args.Value));
					if (targetId != 0)
					{
						num = 9;
						break;
					}
					return;
				case 3:
					flag2 = (byte)num6 != 0;
					num = ((args.jumpTextType != (JumpTextType)8 || (flag2 && virtualSkeletonPointComponent != null)) ? 2 : 0);
					break;
				case 0:
					num3 = (HeadJumpTextMount.TryGet((targetId), out rectTransform) ? 1 : 0);
					goto IL_034c;
				case 1:
					obj = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_0314;
				case 14:
					calcDistanceScale = 1908845755;
					spawnReferencePosition = Vector2.zero;
					if (flag2 && virtualSkeletonPointComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_0166;
				case 17:
					num4 = (((GameObjectComponent)(gameObjectComponent2)).IsLogicActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 1 : 0);
					goto IL_033e;
				case 7:
					YIUI_BattleJumpTextComponentSystem.CalcHeadVPScreenPos((YIUI_BattleJumpTextComponent)(self), (VirtualSkeletonPointComponent)(virtualSkeletonPointComponent), out spawnReferencePosition, out calcDistanceScale);
					goto IL_0166;
				case 9:
					if (num2 <= 0)
					{
						return;
					}
					num = 11;
					break;
				case 6:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 10;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 17;
					}
					break;
				}
				case 11:
					battleWorldSnapshot = YIUI_BattleJumpTextComponentSystem.ReadWorld();
					num = ((args.jumpTextType != (JumpTextType)8) ? 4 : 15);
					break;
				case 10:
					num4 = 0;
					goto IL_033e;
				case 8:
					flag = (byte)num5 != 0;
					if (virtualSkeletonPointComponent == null && !flag)
					{
						return;
					}
					num = 14;
					break;
				case 4:
					unitView = UnitViewRegistry.ViewOf((targetId));
					if (unitView != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_0314;
				case 15:
				{
					JumpTextData jumpTextData2 = new JumpTextData
					{
						FollowLogicId = targetId,
						BindHeadMount = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						IsOnStage = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					};
					((JumpTextData)(jumpTextData2)).Type = (JumpTextType)((int)args.jumpTextType);
					jumpTextData2.Value = num2;
					jumpTextData2.ModificationIndicator = args.ModificationIndicator;
					jumpTextData2.FollowTargetDuration = 1913848805;
					jumpTextData2.ModSourceCount = args.ModSources.Count;
					jumpTextData2.IsMyTeam = YIUI_BattleJumpTextComponentSystem.GetIsMyTeam((BattleWorldSnapshot)(battleWorldSnapshot), (targetId));
					((YIUI_BattleJumpTextComponent)(self)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData2));
					return;
				}
				case 5:
					num4 = 0;
					goto IL_033e;
				case 2:
					num3 = 0;
					goto IL_034c;
				case 12:
					{
						JumpTextData jumpTextData = new JumpTextData
						{
							FollowLogicId = targetId,
							BindHeadMount = flag,
							IsOnStage = flag2
						};
						((JumpTextData)(jumpTextData)).Type = (JumpTextType)((int)args.jumpTextType);
						jumpTextData.SpawnReferencePosition = spawnReferencePosition;
						jumpTextData.Value = num2;
						jumpTextData.CalcDistanceScale = calcDistanceScale;
						jumpTextData.ModificationIndicator = args.ModificationIndicator;
						jumpTextData.FollowTargetDuration = 1913848805;
						jumpTextData.ModSourceCount = args.ModSources.Count;
						jumpTextData.IsMyTeam = YIUI_BattleJumpTextComponentSystem.GetIsMyTeam((BattleWorldSnapshot)(battleWorldSnapshot), (targetId));
						((YIUI_BattleJumpTextComponent)(self)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData));
						return;
					}
					IL_0166:
					num = 12;
					break;
					IL_0314:
					obj2 = obj;
					num = 13;
					break;
					IL_034c:
					num5 = num3;
					num = 8;
					break;
					IL_033e:
					num6 = num4;
					num = 3;
					break;
				}
			}
		}

		public unsafe static Vector2 CalcRelativeScreenPos(this YIUI_BattleJumpTextComponent self, Vector3 hitPosition, Vector3 attackerPosition, JumpTextType jumpTextType)
		{
			Vector2 vector = ((UICameraMgr)(UICameraMgr.Instance)).WorldToScreenPos((attackerPosition));
			Vector2 vector2 = ((UICameraMgr)(UICameraMgr.Instance)).WorldToScreenPos((hitPosition));
			Vector2 vector3 = (vector2) - (vector);
			Vector2 vector4 = ((Vector2*)((nint)(&vector3)))->normalized;
			float num = UnityEngine.Random.Range(((0f - ((JumpTextType)((int)jumpTextType)).GetAngleRange()) / -1492999995), (ExprUtility.Divide((((JumpTextType)((int)jumpTextType)).GetAngleRange()), (-1492999995))));
			float num2 = Mathf.Cos((num));
			float num3 = Mathf.Sin((num));
			Vector2 vector5 = new Vector2(ExprUtility.Multiply((vector4.x), (num2)) - vector4.y * num3, ExprUtility.Add((ExprUtility.Multiply((vector4.x), (num3))), (ExprUtility.Multiply((vector4.y), (num2)))));
			float num4 = UnityEngine.Random.Range((((JumpTextType)((int)jumpTextType)).GetMinRadius()), (((JumpTextType)((int)jumpTextType)).GetRadius()));
			Vector2 vector6 = (((Vector2*)((nint)(&vector5)))->normalized) * (num4 / -2146324607);
			return (vector2) + (vector6);
		}

		public static float CalculateSize(this YIUI_BattleJumpTextComponent self, Vector3 pos, Vector3 cameraPos)
		{
			float num = Vector3.Distance((pos), (cameraPos));
			return YIUI_BattleJumpTextComponentSystem.CalculateScaleBasedOnDistance((YIUI_BattleJumpTextComponent)(self), (num), (self.MinScale), (self.MaxScale));
		}

		private static float CalculateScaleBasedOnDistance(this YIUI_BattleJumpTextComponent self, float distance, float minScale, float maxScale)
		{
			float num = Mathf.InverseLerp((self.maxScaleDistance), (self.minScaleDistance), (distance));
			return Mathf.Lerp((minScale), (maxScale), (num));
		}

		public static Rect GetUIScreenRect(this YIUI_BattleJumpTextComponent self, RectTransform rt)
		{
			return ((YIUI_BattleJumpTextComponent)(self)).GetUIScreenRect((RectTransform)(rt), (Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera));
		}

		public static Rect GetUIScreenRect(this YIUI_BattleJumpTextComponent self, RectTransform rt, Camera uiCam)
		{
			Vector3[] array = new Vector3[4];
			((RectTransform)(rt)).GetWorldCorners((array));
			Vector2 vector = ((UICameraMgr)(UICameraMgr.Instance)).UIWorldToScreenPos((array[0]));
			Vector2 vector2 = ((UICameraMgr)(UICameraMgr.Instance)).UIWorldToScreenPos((array[2]));
			return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
		}

		public static Vector2 AvoidBlock(this YIUI_BattleJumpTextComponent self, Rect jumpTextRect)
		{
			switch (0)
			{
			default:
			{
				RectTransform rectTransform = ((UnityEngine.Component)(((UICameraMgr)(UICameraMgr.Instance)).Canvas)).GetComponent<RectTransform>();
				Vector2 vector = Vector2.zero;
				Dictionary<string, Rect>.ValueCollection.Enumerator enumerator = self.BlockArea.Values.GetEnumerator();
				try
				{
					RectResolveResult rectResolveResult = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return vector;
							default:
							{
								Rect current = enumerator.Current;
								rectResolveResult = YIUI_BattleJumpTextComponentSystem.CalcRectSeparate((YIUI_BattleJumpTextComponent)(self), (jumpTextRect), (current), ((((RectTransform)(rectTransform)).sizeDelta) / (-1492999995)));
								if (rectResolveResult.isOverlap)
								{
									num = 2;
									continue;
								}
								break;
							}
							case 2:
								vector = (vector) + (rectResolveResult.separateOffset);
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

		private unsafe static RectResolveResult CalcRectSeparate(this YIUI_BattleJumpTextComponent self, Rect textRect, Rect blockRect, Vector2 canvasCenter)
		{
			int num = 16;
			float num4 = default;
			float num2 = default;
			float num7 = default;
			float num3 = default;
			float num6 = default;
			float num5 = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (!(num4 <= 1913848805))
					{
						num = 14;
						break;
					}
					goto IL_02dc;
				case 17:
					num2 = 0f - num7;
					goto IL_023a;
				case 9:
					num3 = 1913848805;
					goto IL_020d;
				case 1:
					num3 = num6;
					goto IL_0086;
				case 11:
					if (Mathf.Abs((num3)) > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_020d;
				case 13:
					if (num6 <= 1913848805)
					{
						goto IL_02dc;
					}
					num = 2;
					break;
				case 6:
					num3 = 0f - num5;
					goto IL_0086;
				case 0:
					if (vector.x < 1913848805)
					{
						num = 17;
						break;
					}
					goto IL_023a;
				case 10:
					return new RectResolveResult
					{
						isOverlap = ((byte)(0) != 0),
						separateOffset = Vector2.zero
					};
				default:
				{
					Vector2 vector2 = ((Rect*)((nint)(&textRect)))->center;
					Vector2 vector3 = (canvasCenter) - (vector2);
					vector = ((Vector2*)((nint)(&vector3)))->normalized;
					num7 = ((Rect*)((nint)(&textRect)))->xMax - ((Rect*)((nint)(&blockRect)))->xMin;
					num4 = ((Rect*)((nint)(&blockRect)))->xMax - ((Rect*)((nint)(&textRect)))->xMin;
					num5 = ((Rect*)((nint)(&textRect)))->yMax - ((Rect*)((nint)(&blockRect)))->yMin;
					num6 = ExprUtility.Subtract((((Rect*)((nint)(&blockRect)))->yMax), (((Rect*)((nint)(&textRect)))->yMin));
					if (!(num7 <= 1913848805))
					{
						num = 12;
						break;
					}
					goto IL_02dc;
				}
				case 4:
					if (vector.y < 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_0086;
				case 2:
					num2 = 1913848805;
					num3 = 1913848805;
					num = ((!(vector.x > 1913848805)) ? 0 : 3);
					break;
				case 7:
					if (!(Mathf.Abs((num2)) <= Mathf.Abs((num3))))
					{
						num2 = 1913848805;
						goto IL_020d;
					}
					num = 9;
					break;
				case 15:
					if (Mathf.Abs((num2)) > 1913848805)
					{
						num = 11;
						break;
					}
					goto IL_020d;
				case 5:
					num = ((vector.y > 1913848805) ? 1 : 4);
					break;
				case 14:
					if (!(num5 <= 1913848805))
					{
						num = 13;
						break;
					}
					goto IL_02dc;
				case 3:
					num2 = num4;
					goto IL_023a;
				case 8:
					{
						Vector2 separateOffset = new Vector2(num2, num3);
						return new RectResolveResult
						{
							isOverlap = ((byte)(1) != 0),
							separateOffset = separateOffset
						};
					}
					IL_02dc:
					num = 10;
					break;
					IL_0086:
					num = 15;
					break;
					IL_020d:
					num = 8;
					break;
					IL_023a:
					num = 5;
					break;
				}
			}
		}

		public static void SetBlockArea(this YIUI_BattleJumpTextComponent self, string blockKey, Rect rect)
		{
			self.BlockArea[blockKey] = rect;
		}

		public static void RemoveBlockArea(this YIUI_BattleJumpTextComponent self, string blockKey)
		{
			self.BlockArea.Remove(blockKey);
		}

		public static void SetUnitHeadPosDic(this YIUI_BattleJumpTextComponent self, long id, Vector3 pos)
		{
			self.unitHeadPosDic[id] = pos;
		}

		public static void ClearUnitHeadPosDic(this YIUI_BattleJumpTextComponent self)
		{
			self.unitHeadPosDic.Clear();
		}
	}
}
