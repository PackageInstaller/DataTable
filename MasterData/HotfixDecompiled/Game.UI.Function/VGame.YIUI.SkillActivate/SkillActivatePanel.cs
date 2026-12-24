namespace VGame.YIUI.SkillActivate
{
	[PanelEvent]
	public sealed class SkillActivatePanel : SkillActivatePanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00de;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00de:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static string Item_SkillActivateSmallTips = "VGameUI/SkillActivate/Prefabs/DependentRes/Item_SkillActivateSmallTips.prefab";

		public static string Item_SkillActivateSmallTipsRight = "VGameUI/SkillActivate/Prefabs/DependentRes/Item_SkillActivateSmallTipsRight.prefab";

		private const string SmallTipsLeftPath = "AllPopupViewParent/Panel_SkillSmallTips_Left";

		private const string SmallTipsRightPath = "AllPopupViewParent/Panel_SkillSmallTips_Right";

		private const float SmallTipsSpacing = 8f;

		private readonly List<Item_SkillActivateTips> m_SmallTipsLeft = new List<Item_SkillActivateTips>();

		private readonly List<Item_SkillActivateTips> m_SmallTipsRight = new List<Item_SkillActivateTips>();

		private RectTransform m_SmallTipsLeftRoot;

		private RectTransform m_SmallTipsRightRoot;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((SkillActivatePanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add(Item_SkillActivateSmallTips);
			lstRes.Add(Item_SkillActivateSmallTipsRight);
		}

		protected override void Initialize()
		{
						goto __obf_state_227_default;
			__obf_state_227_3:
				if (!(UnityEngine.Object)(m_SmallTipsRightRoot) == (UnityEngine.Object)(null))
				{
					goto IL_004c;
				}
				goto IL_00a9;
			__obf_state_227_1:
				Log.Error((string)("SkillActivatePanel: 找不到策略小Tips挂点 AllPopupViewParent/Panel_SkillSmallTips_Left / AllPopupViewParent/Panel_SkillSmallTips_Right"));
				goto IL_004c;
			__obf_state_227_default:
				m_SmallTipsLeftRoot = ((Transform)(OwnerRectTransform)).Find((string)("AllPopupViewParent/Panel_SkillSmallTips_Left")) as RectTransform;
				m_SmallTipsRightRoot = ((Transform)(OwnerRectTransform)).Find((string)("AllPopupViewParent/Panel_SkillSmallTips_Right")) as RectTransform;
				if (!(UnityEngine.Object)(m_SmallTipsLeftRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_227_3;
				}
				goto IL_00a9;
			__obf_state_227_0:
				{
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BattleSkillUIItemSwitch>)(new Action<Evt_BattleSkillUIItemSwitch>(OnBattleSkillUIItemSwitch)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnRoundEnd)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnBattleEnd)), (((byte)(0))) != 0);
					return;
				}
			IL_004c:
				goto __obf_state_227_0;
			IL_00a9:
				goto __obf_state_227_1;


		}

		private void OnRoundEnd(Evt_OnRoundEnd evt)
		{
			((SkillActivatePanel)(this)).HideTips();
		}

		private void OnBattleEnd(Evt_OnBattleEnd evt)
		{
			((SkillActivatePanel)(this)).HideTips();
		}

		private void HideTips()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTipsRight != null)
					{
						num = 3;
						break;
					}
					goto IL_0031;
				case 3:
					((Item_SkillActivateTips)(((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTipsRight)).ForceHide();
					goto IL_0031;
				default:
					if (((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTips != null)
					{
						num = 0;
						break;
					}
					goto IL_0077;
				case 0:
					((Item_SkillActivateTips)(((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTips)).ForceHide();
					goto IL_0077;
				case 4:
					{
						List<Item_SkillActivateTips>.Enumerator enumerator = m_SmallTipsLeft.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e2:
								num = 1;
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
										goto end_IL_00aa;
									}
									((Item_SkillActivateTips)(enumerator.Current)).ForceHide();
									goto IL_00e2;
									continue;
									end_IL_00aa:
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
							enumerator = m_SmallTipsRight.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										}
										break;
									}
									((Item_SkillActivateTips)(enumerator.Current)).ForceHide();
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
					IL_0031:
					num = 4;
					break;
					IL_0077:
					num = 2;
					break;
				}
			}
		}

		private void OnBattleSkillUIItemSwitch(Evt_BattleSkillUIItemSwitch evt)
		{
			int num = 17;
			CharacterPassiveSkill characterPassiveSkill = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleWorldUnit battleWorldUnit = default;
			bool flag = default;
			int num4 = default;
			int num3 = default;
			Item_SkillActivateTips item_SkillActivateTips = default;
			Item_SkillActivateTips item_SkillActivateTips3 = default;
			int num6 = default;
			int num2 = default;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				int num7;
				Item_SkillActivateTips item_SkillActivateTips2;
				int num5;
				switch (num)
				{
				case 1:
					if (((CharacterPassiveSkill)(characterPassiveSkill)).CharacterUIType == (ECharacterPassiveUIType)(1))
					{
						return;
					}
					num = 4;
					break;
				case 6:
					((SkillActivatePanel)(this)).OnStrategySkillTipsSwitch((evt), (BattleWorldSnapshot)(battleWorldSnapshot), (battleWorldUnit.ConfigId), ((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 18:
					flag = (byte)num4 != 0;
					if (evt.isStrategyTips)
					{
						num = 6;
					}
					else
					{
						num = ((!flag) ? 11 : 19);
					}
					break;
				case 14:
					num7 = ((num3 == ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId) ? 1 : 0);
					goto IL_03a2;
				case 16:
					num = ((evt.state == (1)) ? 20 : 12);
					break;
				case 3:
					if (evt.state == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_019f;
					}
					return;
				case 11:
					item_SkillActivateTips2 = ((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTipsRight;
					goto IL_03b0;
				case 13:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((num3)) < 0)
					{
						return;
					}
					num = 0;
					break;
				case 21:
					item_SkillActivateTips = item_SkillActivateTips3;
					if (item_SkillActivateTips == null)
					{
						return;
					}
					num = 16;
					break;
				case 15:
					num7 = 0;
					goto IL_03a2;
				case 9:
					if (evt.LogicId != 0)
					{
						num = 7;
						break;
					}
					return;
				case 0:
					num = ((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0) ? 15 : 14);
					break;
				case 2:
					num3 = num6;
					if (num3 == 0)
					{
						return;
					}
					num = 13;
					break;
				default:
					if (evt.state != 0)
					{
						num = 3;
						break;
					}
					goto IL_019f;
				case 7:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((20436687));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 8;
						break;
					}
					return;
				}
				case 19:
					item_SkillActivateTips2 = ((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTips;
					goto IL_03b0;
				case 10:
					battleWorldUnit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
					if (battleWorldUnit.TeamId == 0)
					{
						num = 5;
						break;
					}
					num5 = battleWorldUnit.TeamId;
					goto IL_0394;
				case 5:
					num5 = battleWorldUnit.Group;
					goto IL_0394;
				case 12:
					((Item_SkillActivateTips)(item_SkillActivateTips)).SetTipsActive((((byte)(0))) != 0, (evt.skillId), (((byte)(1))) != 0);
					return;
				case 20:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((evt.skillId), (evt.skillLv));
					characterPassiveSkill = passiveSkill as CharacterPassiveSkill;
					if (characterPassiveSkill == null)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((evt.LogicId));
					if (num2 < 0)
					{
						return;
					}
					num = 10;
					break;
				case 4:
					{
						((SkillActivatePanel)(this)).TriggerSkillActive((Item_SkillActivateTips)(item_SkillActivateTips), (PassiveSkill)(passiveSkill), (BattleWorldSnapshot)(battleWorldSnapshot), (evt.LogicId), (battleWorldUnit.ConfigId), (evt.skillId), (evt.showState), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_03b0:
					item_SkillActivateTips3 = item_SkillActivateTips2;
					num = 21;
					break;
					IL_0394:
					num6 = num5;
					num = 2;
					break;
					IL_019f:
					num = 9;
					break;
					IL_03a2:
					num4 = num7;
					num = 18;
					break;
				}
			}
		}

		private void TriggerSkillActive(Item_SkillActivateTips tips, PassiveSkill skillCfg, BattleWorldSnapshot snapshot, int logicId, int configId, int skillId, int showState, bool isMine)
		{
			if (tips == null)
			{
				return;
			}
			int num = 0;
			List<Item_SkillActivateTips> list = default;
			while (true)
			{
				List<Item_SkillActivateTips> list2;
				switch (num)
				{
				default:
				{
					int num2 = ((Item_SkillActivateTips)(tips)).CalculatePriority((PassiveSkill)(skillCfg));
					if (((Item_SkillActivateTips)(tips)).CanReplace((skillId), (num2)))
					{
						if (isMine)
						{
							list2 = m_SmallTipsLeft;
							goto IL_0068;
						}
						num = 1;
						break;
					}
					return;
				}
				case 1:
					list2 = m_SmallTipsRight;
					goto IL_0068;
				case 2:
					{
						SkillActivatePanel.HideSmallTips((List<Item_SkillActivateTips>)(list));
						((Item_SkillActivateTips)(tips)).SetCharacterIcon((configId));
						((Item_SkillActivateTips)(tips)).SetCfg((PassiveSkill)(skillCfg), (BattleWorldSnapshot)(snapshot), (logicId), (showState));
						((Item_SkillActivateTips)(tips)).SetTipsActive((((byte)(1))) != 0, (skillId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0068:
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private void OnStrategySkillTipsSwitch(Evt_BattleSkillUIItemSwitch evt, BattleWorldSnapshot snapshot, int configId, bool isMine)
		{
			List<Item_SkillActivateTips> list;
			if (isMine)
			{
				list = m_SmallTipsLeft;
				goto IL_0222;
			}
			int num = 4;
			goto IL_000c;
			IL_0222:
			List<Item_SkillActivateTips> list2 = list;
			num = 9;
			goto IL_000c;
			IL_000c:
			PassiveSkill passiveSkill = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			Item_SkillActivateTips item_SkillActivateTips5 = default;
			Item_SkillActivateTips item_SkillActivateTips7 = default;
			Item_SkillActivateTips item_SkillActivateTips = default;
			Item_SkillActivateTips item_SkillActivateTips6 = default;
			Item_SkillActivateTips item_SkillActivateTips4 = default;
			List<Item_SkillActivateTips> list3 = default;
			while (true)
			{
				Item_SkillActivateTips item_SkillActivateTips2;
				Item_SkillActivateTips item_SkillActivateTips3;
				switch (num)
				{
				case 8:
					item_SkillActivateTips2 = ((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTipsRight;
					goto IL_024c;
				case 10:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((evt.skillId), (evt.skillLv));
					characterPassiveSkill = passiveSkill as CharacterPassiveSkill;
					if (characterPassiveSkill == null)
					{
						return;
					}
					num = 2;
					continue;
				case 11:
					item_SkillActivateTips5 = item_SkillActivateTips7;
					if (item_SkillActivateTips5 != null)
					{
						num = 0;
						continue;
					}
					goto IL_0201;
				case 7:
					item_SkillActivateTips = item_SkillActivateTips6;
					if (item_SkillActivateTips == null)
					{
						return;
					}
					num = ((!isMine) ? 8 : 1);
					continue;
				case 2:
					if (((CharacterPassiveSkill)(characterPassiveSkill)).CharacterUIType == (ECharacterPassiveUIType)(1))
					{
						return;
					}
					num = 13;
					continue;
				case 13:
					item_SkillActivateTips3 = item_SkillActivateTips4;
					if (item_SkillActivateTips3 == null)
					{
						item_SkillActivateTips6 = item_SkillActivateTips3;
						num = 6;
						continue;
					}
					goto IL_023e;
				case 0:
					if (!((Item_SkillActivateTips)(item_SkillActivateTips5)).IsIdle)
					{
						num = 12;
						continue;
					}
					goto IL_0201;
				case 9:
					list3 = list2;
					item_SkillActivateTips4 = SkillActivatePanel.FindShowingSmallTips((List<Item_SkillActivateTips>)(list3), (evt.LogicId), (evt.skillId));
					if (evt.state != (1))
					{
						if (item_SkillActivateTips4 == null)
						{
							return;
						}
						num = 5;
					}
					else
					{
						num = 10;
					}
					continue;
				case 12:
					((Item_SkillActivateTips)(item_SkillActivateTips5)).ForceHide();
					goto IL_0201;
				case 5:
					((Item_SkillActivateTips)(item_SkillActivateTips4)).SetTipsActive((((byte)(0))) != 0, (evt.skillId), (((byte)(0))) != 0);
					return;
				case 6:
					item_SkillActivateTips3 = ((SkillActivatePanel)(this)).GetIdleSmallTips((List<Item_SkillActivateTips>)(list3), ((isMine ? ((byte)1) : ((byte)0))) != 0);
					goto IL_023e;
				case 1:
					item_SkillActivateTips2 = ((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTips;
					goto IL_024c;
				case 3:
					{
						((Item_SkillActivateTips)(item_SkillActivateTips)).SetCharacterIcon((configId));
						((Item_SkillActivateTips)(item_SkillActivateTips)).SetCfg((PassiveSkill)(passiveSkill), (BattleWorldSnapshot)(snapshot), (evt.LogicId), (evt.showState));
						((Item_SkillActivateTips)(item_SkillActivateTips)).SetTipsActive((((byte)(1))) != 0, (evt.skillId), (((byte)(0))) != 0);
						return;
					}
					IL_0201:
					num = 3;
					continue;
					IL_024c:
					item_SkillActivateTips7 = item_SkillActivateTips2;
					num = 11;
					continue;
					IL_023e:
					item_SkillActivateTips6 = item_SkillActivateTips3;
					num = 7;
					continue;
				}
				break;
			}
			list = m_SmallTipsRight;
			goto IL_0222;
		}

		private static void HideSmallTips(List<Item_SkillActivateTips> list)
		{
			switch (0)
			{
			default:
			{
				List<Item_SkillActivateTips>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					Item_SkillActivateTips current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!((Item_SkillActivateTips)(current)).IsIdle)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								((Item_SkillActivateTips)(current)).ForceHide();
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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

		private static Item_SkillActivateTips FindShowingSmallTips(List<Item_SkillActivateTips> list, int logicId, int skillId)
		{
			switch (0)
			{
			default:
			{
				List<Item_SkillActivateTips>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					Item_SkillActivateTips current = default;
					while (true)
					{
						IL_0069:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 1;
								continue;
							case 0:
								return current;
							}
							current = enumerator.Current;
							if (((Item_SkillActivateTips)(current)).IsShowing((logicId), (skillId)))
							{
								num = 0;
								continue;
							}
							goto IL_0069;
							continue;
							end_IL_0029:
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
				return null;
			}
			}
		}

		private unsafe Item_SkillActivateTips GetIdleSmallTips(List<Item_SkillActivateTips> list, bool isMine)
		{
			int num;
			RectTransform rectTransform;
			Item_SkillActivateTips item_SkillActivateTips = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform3 = default;
			object obj = default;
			switch (0)
			{
			default:
				{
					List<Item_SkillActivateTips>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						Item_SkillActivateTips current = default;
						while (true)
						{
							IL_0069:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_002e;
									}
									num = 1;
									continue;
								case 2:
									return current;
								}
								current = enumerator.Current;
								if (((Item_SkillActivateTips)(current)).IsIdle)
								{
									num = 2;
									continue;
								}
								goto IL_0069;
								continue;
								end_IL_002e:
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
					if (!isMine)
					{
						num = 0;
						goto IL_00c3;
					}
					rectTransform = m_SmallTipsLeftRoot;
					goto IL_01b8;
				}
				IL_00c3:
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						RectTransform ownerRectTransform = item_SkillActivateTips.OwnerRectTransform;
						Vector2 vector = ((RectTransform)(ownerRectTransform)).anchoredPosition;
						float num2 = -list.Count;
						Rect rect = ((RectTransform)(ownerRectTransform)).rect;
						vector.y = ExprUtility.Multiply((num2), (((Rect*)((nint)(&rect)))->height + -2021744766));
						((RectTransform)(ownerRectTransform)).anchoredPosition = (vector);
						list.Add(item_SkillActivateTips);
						return item_SkillActivateTips;
					}
					case 1:
						rectTransform2 = rectTransform3;
						if ((UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
						{
							return null;
						}
						obj = ((!isMine) ? Item_SkillActivateSmallTipsRight : Item_SkillActivateSmallTips);
						num = 3;
						continue;
					case 3:
						item_SkillActivateTips = YIUIFactory.Instantiate<Item_SkillActivateTips>((string)(obj), (RectTransform)(rectTransform2));
						if (item_SkillActivateTips == null)
						{
							return null;
						}
						num = 2;
						continue;
					}
					break;
				}
				rectTransform = m_SmallTipsRightRoot;
				goto IL_01b8;
				IL_01b8:
				rectTransform3 = rectTransform;
				num = 1;
				goto IL_00c3;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((SkillActivatePanel)(this)).HideTips();
		}

		protected override void OnDestroy()
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent8;
				EventDispatcherComponent eventDispatcherComponent2;
				switch (num)
				{
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent11 = eventDispatcherComponent10;
					if (eventDispatcherComponent11 == null)
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						eventDispatcherComponent3 = eventDispatcherComponent11;
						num = 1;
					}
					else
					{
						eventDispatcherComponent12 = eventDispatcherComponent11;
						eventDispatcherComponent3 = eventDispatcherComponent11;
						num = 8;
					}
					break;
				}
				case 5:
					return;
				case 6:
					eventDispatcherComponent8 = eventDispatcherComponent6;
					goto IL_00c6;
				case 8:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					((EventDispatcherComponent)(eventDispatcherComponent12)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(OnRoundEnd)));
					goto IL_00f0;
				case 3:
					eventDispatcherComponent8 = eventDispatcherComponent6;
					((EventDispatcherComponent)(eventDispatcherComponent5)).UnRegisterEvent((Action<Evt_BattleSkillUIItemSwitch>)(new Action<Evt_BattleSkillUIItemSwitch>(OnBattleSkillUIItemSwitch)));
					goto IL_00c6;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent9 = eventDispatcherComponent7;
					if (eventDispatcherComponent9 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent9;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent9;
						num = 2;
					}
					break;
				}
				default:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						eventDispatcherComponent6 = eventDispatcherComponent4;
						num = 6;
					}
					else
					{
						eventDispatcherComponent5 = eventDispatcherComponent4;
						eventDispatcherComponent6 = eventDispatcherComponent4;
						num = 3;
					}
					break;
				}
				case 1:
					eventDispatcherComponent2 = eventDispatcherComponent3;
					goto IL_00f0;
				case 2:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(OnBattleEnd)));
						return;
					}
					IL_00f0:
					eventDispatcherComponent7 = eventDispatcherComponent2;
					num = 7;
					break;
					IL_00c6:
					eventDispatcherComponent10 = eventDispatcherComponent8;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
