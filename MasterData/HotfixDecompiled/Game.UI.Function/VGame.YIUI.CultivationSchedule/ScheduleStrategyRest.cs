namespace VGame.YIUI.CultivationSchedule
{
	public class ScheduleStrategyRest : ScheduleStrategyBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnClickRestActionAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScheduleStrategyRest <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScheduleStrategyRest scheduleStrategyRest = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 14);
					ETTask<bool> eTTask = default;
					CultivationCharacterData cultivationCharacterData = default;
					CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData2 = default;
					int num19 = default;
					CultivationLiveData cultivationLiveData = default;
					CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
					CultivationComponent cultivationComponent = default;
					bool flag = default;
					CultivationScheduleComponent cultivationScheduleComponent = default;
					int num13 = default;
					CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData4 = default;
					CultivationTrainingData cultivationTrainingData = default;
					bool flag2 = default;
					CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData5 = default;
					CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData3 = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
						{
							string text6 = Lang.GetText((300669), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num14 = ExprUtility.Multiply((-1691519837), (0));
							int num15 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((90838959));
							UIHelper.ShowTips((string)(text6), (TipsMode)(num14), (num15));
							TraceRt.ViewExit();
							goto IL_0901;
						}
						case 22:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							num2 = (((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(8), out cultivationCharacterScheduleLockData2) ? 20 : 26);
							continue;
						case 10:
							if (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleID == num19)
							{
								num2 = 4;
								continue;
							}
							goto IL_03e9;
						case 17:
							if (((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationLiveData)(cultivationLiveData)).ScheduleType), (((CultivationLiveData)(cultivationLiveData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
							{
								num2 = 23;
								continue;
							}
							goto IL_01ce;
						case 8:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivateArrange((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_05ce;
						case 16:
							flag = (byte)(0) != 0;
							cultivationLiveData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationLiveData>((num13));
							if (cultivationLiveData != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_01ce;
						case 7:
						{
							string text5 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData4), (CultivationCharacterData)(cultivationCharacterData), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleID));
							int num11 = ExprUtility.Multiply((-1691519837), (0));
							int num12 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((301198799));
							UIHelper.ShowTips((string)(text5), (TipsMode)(num11), (num12));
							TraceRt.ViewExit();
							break;
						}
						case 12:
						{
							string text4 = Lang.GetText((300670), (((byte)(0))) != 0);
							int num9 = ExprUtility.Multiply((-1691519837), (0));
							int num10 = 0;
							TraceRt.ViewEnter((91100499));
							UIHelper.ShowTips((string)(text4), (TipsMode)(num9), (num10));
							TraceRt.ViewExit();
							goto IL_0901;
						}
						case 19:
							if (((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((CultivationTrainingData)(cultivationTrainingData)).ScheduleType), (((CultivationTrainingData)(cultivationTrainingData)).ScheduleSubType), out cultivationCharacterScheduleLockData))
							{
								num2 = 24;
								continue;
							}
							goto IL_06bc;
						case 23:
						{
							flag = (byte)(1) != 0;
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							Evt_CultivationSelectLive evt_CultivationSelectLive = new Evt_CultivationSelectLive
							{
								CharacterIP = cultivationCharacterData.IP,
								LiveID = ExprUtility.Multiply((-1691519837), (0)),
								MultiChange = ((byte)(0) != 0),
								TransferAll = ((byte)(0) != 0)
							};
							TraceRt.ViewEnter((ExprUtility.Add((1223668964), (-1009842137))));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (evt_CultivationSelectLive));
							TraceRt.ViewExit();
							goto IL_01ce;
						}
						case 24:
						{
							flag2 = (byte)(1) != 0;
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_CultivationSelectTraining evt_CultivationSelectTraining = new Evt_CultivationSelectTraining
							{
								CharacterIP = cultivationCharacterData.IP,
								TrainingID = 0
							};
							TraceRt.ViewEnter((238144001));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_CultivationSelectTraining));
							TraceRt.ViewExit();
							goto IL_06bc;
						}
						case 4:
							num2 = ((!((CultivationCharacterData)(cultivationCharacterData)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleType), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleSubType), out cultivationCharacterScheduleLockData4)) ? 7 : 15);
							continue;
						case 20:
							((ScheduleStrategyBase)(scheduleStrategyRest)).InvokeClickTopOption();
							num19 = ((CultivationCharacterData)(cultivationCharacterData)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8));
							if (((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_03e9;
						case 27:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CultivationSelectRest evt_CultivationSelectRest2 = new Evt_CultivationSelectRest
							{
								CharacterIP = cultivationCharacterData.IP,
								RestID = ((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleID
							};
							TraceRt.ViewEnter((116421844));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CultivationSelectRest2));
							TraceRt.ViewExit();
							if (flag)
							{
								num2 = 8;
								continue;
							}
							break;
						}
						case 13:
						{
							flag2 = (byte)(0) != 0;
							int num18 = ((CultivationCharacterData)(cultivationCharacterData)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
							cultivationTrainingData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule<CultivationTrainingData>((num18));
							if (cultivationTrainingData != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_06bc;
						}
						case 3:
						{
							string text7 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData5), (CultivationCharacterData)(cultivationCharacterData), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleID));
							int num16 = 0;
							int num17 = 0;
							TraceRt.ViewEnter((502601339));
							UIHelper.ShowTips((string)(text7), (TipsMode)(num16), (num17));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 15:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CultivationSelectRest evt_CultivationSelectRest = new Evt_CultivationSelectRest
							{
								CharacterIP = cultivationCharacterData.IP,
								RestID = 0
							};
							TraceRt.ViewEnter((65708659));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CultivationSelectRest));
							TraceRt.ViewExit();
							break;
						}
						case 9:
							if (((CultivationCharacterData)(cultivationCharacterData)).TryGetRequiredLiveLock(out cultivationCharacterScheduleLockData3))
							{
								num2 = 21;
								continue;
							}
							goto IL_00b3;
						case 6:
							num13 = ((CultivationCharacterData)(cultivationCharacterData)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
							if (num13 != 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_00b3;
						case 25:
							num2 = (((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleType), (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyRest)).Data)).ScheduleSubType), out cultivationCharacterScheduleLockData5) ? 6 : 3);
							continue;
						case 18:
							if (flag & flag2)
							{
								num2 = 12;
								continue;
							}
							if (!flag)
							{
								if (flag2)
								{
									num2 = 11;
									continue;
								}
								goto IL_0901;
							}
							num2 = 0;
							continue;
						case 0:
						{
							string text3 = Lang.GetText((300668), (((byte)(0))) != 0);
							int num7 = 0;
							int num8 = 0;
							TraceRt.ViewEnter((278690345));
							UIHelper.ShowTips((string)(text3), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							goto IL_0901;
						}
						case 21:
						{
							string text2 = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData3), (CultivationCharacterData)(cultivationCharacterData), (((CultivationCharacterData)(cultivationCharacterData)).GetServerScheduleID((cfg.Cultivation.ECharacterScheduleType)(2))));
							int num5 = ExprUtility.Multiply((-1691519837), (0));
							int num6 = 0;
							TraceRt.ViewEnter((120153891));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 26:
						{
							string text = CultivationViewUtil.GetScheduleLockHint((CultivationCharacterScheduleLockData)(cultivationCharacterScheduleLockData2), (CultivationCharacterData)(cultivationCharacterData), (0));
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((ExprUtility.Multiply((-2040273399), (-942215482))));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						default:
							cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetEditingCharacter();
							cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
							if (cultivationCharacterData != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 14:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_05ce;
							}
							IL_03e9:
							num2 = 25;
							continue;
							IL_06bc:
							num2 = 18;
							continue;
							IL_05ce:
							num2 = 5;
							continue;
							IL_00b3:
							num2 = 16;
							continue;
							IL_0901:
							num2 = 27;
							continue;
							IL_01ce:
							num2 = 13;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly ScheduleFreePanelTween _freeTween;

		public ScheduleStrategyRest(Item_ScheduleTopOption owner, IScheduleDetailData data, Action<IScheduleDetailData, RectTransform> clickTopOptionCallback)
			: base(owner, data, clickTopOptionCallback)
		{
			UnityEngine.Animation animation = ((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComPanel_FreeUIAnimationAdapter)).GetOrAddComponent<UnityEngine.Animation>();
			_freeTween = new ScheduleFreePanelTween(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerRectTransform, ((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComPanel_FreeRectTransform, ((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComPanel_FreeUIAnimationAdapter, animation, null, null, FireTopOptionHeightChange);
		}

		public override void Update()
		{
			((ScheduleStrategyBase)(this)).ApplyState();
			((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetScheduleCategoryName((cfg.Cultivation.ECharacterScheduleType)((int)((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType)));
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdatePressure();
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdateEntryEnable();
			((ScheduleStrategyRest)(this)).UpdateRestFree();
		}

		public override void UpdateEntryState()
		{
			((ScheduleStrategyBase)(this)).UpdateEntryState();
			((ScheduleStrategyRest)(this)).UpdateRestFree();
		}

		public override void OnClickAction()
		{
			((ETTask)(((ScheduleStrategyRest)(this)).OnClickRestActionAsync())).Coroutine();
		}

		public unsafe override void UpdateEntryEnable()
		{
			int num = 5;
			bool flag2 = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0109;
				case 1:
					flag2 = ((CultivationCharacterData)(cultivationCharacterData)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(8), out cultivationCharacterScheduleLockData);
					num = (((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)) ? 3 : 4);
					break;
				default:
					cultivationCharacterData = ((ScheduleStrategyBase)(this)).GetEditingCharacter();
					num = ((cultivationCharacterData == null) ? 0 : 1);
					break;
				case 4:
					num3 = (((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(4)) ? 1 : 0);
					goto IL_0109;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive((((((flag2 ? 1 : 0) == 0) | flag) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0109:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private void UpdateRestFree()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter() == null)
					{
						return;
					}
					break;
				case 0:
				{
					bool flag = ((ScheduleStrategyRest)(this)).SetFreeInfo();
					((ScheduleFreePanelTween)(_freeTween)).Apply(((flag ? ((byte)1) : ((byte)0))) != 0, ((((GameObject)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerGameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
					return;
				}
				}
				num = 0;
			}
		}

		public override void CompleteFreeTween()
		{
			((ScheduleFreePanelTween)(_freeTween)).Complete();
		}

		private void FireTopOptionHeightChange(float freeHeight)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationScheduleTopOptionHeightChange
			{
				FreeHeight = freeHeight
			}));
		}

		private bool SetFreeInfo()
		{
			int num = 1;
			int num4 = default;
			CultivationCharacterData cultivationCharacterData = default;
			int num2 = default;
			CTbCharacterFavourSchedule cTbCharacterFavourSchedule = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = num4;
					Log.Error((string)(ZString.Format((string)("[CultivationSchedule][StrategyRest] TbCharacterFavourSchedule 未配置，IP：{0}，日程类型：{1}"), (cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(8))));
					goto IL_018e;
				case 4:
				{
					int num5 = num2;
					((ETTask)(((Image)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComU_Free_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					cTbCharacterFavourSchedule = ((TbCharacterFavourSchedule)(((Tables)(CfgManager.tables)).TbCharacterFavourSchedule)).Get((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP), (cfg.Cultivation.ECharacterScheduleType)(8));
					if (cTbCharacterFavourSchedule != null)
					{
						num4 = num5;
						num = 3;
					}
					else
					{
						num4 = num5;
						num = 0;
					}
					break;
				}
				case 3:
				{
					int result = num4;
					((TMP_Text)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_FreeTextMeshProUGUI)).text = (string)(Lang.GetText((((CTbCharacterFavourSchedule)(cTbCharacterFavourSchedule)).TextID), (((byte)(0))) != 0));
					return (byte)result != 0;
				}
				default:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
					num3 = (CultivationViewUtil.IsScheduleFreeTry((CultivationCharacterData)(cultivationCharacterData), (IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)) ? 1 : 0);
					if (num3 != 0)
					{
						num2 = num3;
						num = 4;
						break;
					}
					goto IL_018e;
				case 2:
					{
						return (byte)num2 != 0;
					}
					IL_018e:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnClickRestActionAsync>d__10))]
		private unsafe ETTask OnClickRestActionAsync()
		{
			<OnClickRestActionAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
