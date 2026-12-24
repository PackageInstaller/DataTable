namespace VGame.YIUI.SelectInstance
{
	public static class CommissionGuideUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureScriptDataForRedDotAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent scenario;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(scenario)).EnsureScriptDataAsync((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f1;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00f1:
							num2 = 2;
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

		public const int GuideId_CommissionEntrance = 3006002;

		public const int UnlockRedPointId = 52;

		public static bool TryTrigger(int guideId)
		{
			int num = ((!Game.Base.Runtime.Config.RuntimeSettings.NewbieGuideEnable) ? 8 : 1);
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					if (((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).IsGuideCompleted((guideId)))
					{
						goto IL_00d7;
					}
					num = 5;
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					if (!((Entity)(clientScene)).IsDisposed)
					{
						num = 9;
						break;
					}
					goto IL_005b;
				case 5:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 7;
						break;
					}
					goto IL_005b;
				case 2:
					if (!GuideTriggerService.IsAnyGuideExecuting)
					{
						num = 4;
						break;
					}
					goto IL_00d7;
				case 1:
					num = ((!CommissionGuideUtil.IsGuideConfigured((guideId))) ? 3 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = clientScene;
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
						{
							Type = (EGuideTriggerType)(4),
							Args = GuideTriggerArgs.ForGuideNotify((guideId), (0))
						};
						TraceRt.ViewEnter((212378759));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
						return (byte)(1) != 0;
					}
					IL_00d7:
					num = 0;
					break;
					IL_005b:
					num = 6;
					break;
				}
			}
		}

		private static bool CanTriggerCommissionEntranceGuide(CultivationCycleScriptDetailData script)
		{
			int num;
			if (script != null)
			{
				num = 15;
				goto IL_000b;
			}
			goto IL_0121;
			IL_0121:
			num = 4;
			goto IL_000b;
			IL_000b:
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			Tables tables2 = default;
			cfg.Cultivation.TbCultivationScript tbCultivationScript2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					if (((CultivationCycleScriptDetailData)(script)).ScriptStatus == (EnumCultivateScriptStatus)2)
					{
						num = 10;
						continue;
					}
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CostItemID != 1002000001) ? 1 : 5);
					continue;
				case 0:
					if (((CultivationCommissionData)(((CultivationCycleScriptDetailData)(script)).Commission)).UnlockState != 0)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					return (byte)(0) != 0;
				case 6:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 11;
					}
					else
					{
						tables2 = tables;
						num = 12;
					}
					continue;
				}
				case 3:
					obj2 = ((cfg.Cultivation.TbCultivationScript)(tbCultivationScript2)).GetOrDefault((((CultivationCycleScriptDetailData)(script)).ScriptID));
					goto IL_0236;
				case 1:
					return CultivationViewUtil.CheckCultivationScriptCostItem((((CultivationCycleScriptDetailData)(script)).ScriptID), (((byte)(0))) != 0);
				case 12:
				{
					cfg.Cultivation.TbCultivationScript tbCultivationScript = ((Tables)(tables2)).TbCultivationScript;
					if (tbCultivationScript == null)
					{
						tbCultivationScript2 = tbCultivationScript;
						num = 14;
					}
					else
					{
						tbCultivationScript2 = tbCultivationScript;
						num = 3;
					}
					continue;
				}
				default:
					if (((CultivationCycleScriptDetailData)(script)).ScriptID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						continue;
					}
					break;
				case 13:
					cCultivationScript = (cfg.Cultivation.CCultivationScript)obj;
					num = ((cCultivationScript == null) ? 9 : 2);
					continue;
				case 11:
					obj2 = null;
					goto IL_0236;
				case 14:
					obj2 = null;
					goto IL_0236;
				case 10:
					if (((CultivationCycleScriptDetailData)(script)).Commission != null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					if (((CultivationCommissionData)(((CultivationCycleScriptDetailData)(script)).Commission)).State == EnumCommissionStatus.ECommissionNone)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					{
						return ((EnergyRecoverTimeUtil.GetDisplayEnergy() < ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).PowerCost) ? 1 : 0) == 0;
					}
					IL_0236:
					obj = obj2;
					num = 13;
					continue;
				}
				break;
			}
			goto IL_0121;
		}

		private static bool CanTriggerEntranceGuide(int scriptID)
		{
			int num = 4;
			NewbieGuideComponent newbieGuideComponent = default;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptID > 0)
					{
						num = 8;
						break;
					}
					goto IL_00b6;
				case 0:
					newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NewbieGuideComponent>();
					num = ((newbieGuideComponent != null) ? 2 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 9:
					scenarioComponent = CommissionGuideUtil.GetScenarioComp();
					if (scenarioComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_0139;
				case 8:
					if (!CommissionGuideUtil.IsGuideConfigured((3006001)))
					{
						goto IL_00b6;
					}
					num = 9;
					break;
				case 7:
					if (!((Entity)(scenarioComponent)).IsDisposed)
					{
						num = 6;
						break;
					}
					goto IL_0139;
				case 2:
					return ((NewbieGuideComponent)(newbieGuideComponent)).GetNewbieGuideComplete((3006001));
				case 1:
					return (byte)(0) != 0;
				case 6:
					if (CommissionGuideUtil.CanTriggerCommissionEntranceGuide((CultivationCycleScriptDetailData)(((ScenarioComponent)(scenarioComponent)).GetCycleScript((scriptID)))))
					{
						num = 0;
						break;
					}
					goto IL_0139;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00b6:
					num = 1;
					break;
					IL_0139:
					num = 3;
					break;
				}
			}
		}

		public static bool TryTriggerEntranceGuide(int scriptID)
		{
						goto __obf_state_249_default;
			__obf_state_249_3:
				if (CommissionGuideUtil.TryTrigger((3006002)))
				{
					goto __obf_state_249_0;
				}
				goto IL_005d;
			__obf_state_249_default:
				if (CommissionGuideUtil.CanTriggerEntranceGuide((scriptID)))
				{
					goto __obf_state_249_3;
				}
				goto IL_005d;
			__obf_state_249_2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_249_0:
				{
					CommissionGuideUtil.DismissCommissionUnlockRedDot();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_005d:
				goto __obf_state_249_2;


		}

		public static void RefreshCommissionUnlockRedDot()
		{
			int num = 5;
			ScenarioComponent scenarioComponent = default;
			Scene clientScene = default;
			int num5 = default;
			int num8 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num7;
				int num4;
				int num6;
				switch (num)
				{
				case 4:
					num7 = (scenarioComponent.CycleScripts.Exists(CanTriggerCommissionEntranceGuide) ? 1 : 0);
					goto IL_0207;
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 15;
						break;
					}
					return;
				case 1:
					num4 = num5;
					num6 = 0;
					goto IL_022e;
				case 9:
					num = ((!scenarioComponent.ScriptInfoLoaded) ? 3 : 0);
					break;
				case 0:
					num = ((scenarioComponent.CycleScripts != null) ? 4 : 8);
					break;
				case 8:
					num7 = 0;
					goto IL_0207;
				case 13:
				{
					bool flag = (byte)num8 != 0;
					int num9 = ExprUtility.Add((582985239), (-582985187));
					if (!flag)
					{
						num5 = num9;
						num = 1;
					}
					else
					{
						num5 = num9;
						num = 7;
					}
					break;
				}
				case 10:
					RedDotHelper.SetCount((52), (0));
					return;
				case 12:
					num = (ScenarioComponentSystem.IsCommissionEntranceGuideDone() ? 10 : 2);
					break;
				case 3:
					((ETTask)(CommissionGuideUtil.EnsureScriptDataForRedDotAsync((ScenarioComponent)(scenarioComponent)))).Coroutine();
					return;
				case 14:
					if (((Entity)(clientScene)).GetComponent<UIRedDotComponent>() != null)
					{
						num = 12;
						break;
					}
					return;
				case 2:
					scenarioComponent = ((Entity)(clientScene)).ScenarioComp();
					if (scenarioComponent == null)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					if (!((Entity)(scenarioComponent)).IsDisposed)
					{
						num = 9;
						break;
					}
					return;
				case 15:
					if (!((Entity)(clientScene)).IsDisposed)
					{
						num = 14;
						break;
					}
					return;
				case 7:
					num4 = num5;
					num6 = 1;
					goto IL_022e;
				case 11:
					{
						RedDotHelper.SetCount((num2), (num3));
						return;
					}
					IL_022e:
					num3 = num6;
					num2 = num4;
					num = 11;
					break;
					IL_0207:
					num8 = num7;
					num = 13;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureScriptDataForRedDotAsync>d__7))]
		private unsafe static ETTask EnsureScriptDataForRedDotAsync(ScenarioComponent scenario)
		{
			<EnsureScriptDataForRedDotAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scenario = scenario;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void DismissCommissionUnlockRedDot()
		{
			RedDotHelper.SetCount((ExprUtility.Add((582985239), (-582985187))), (ExprUtility.Multiply((-1691519837), (0))));
		}

		private static ScenarioComponent GetScenarioComp()
		{
			int num = 2;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((Entity)(clientScene)).IsDisposed)
					{
						num = 0;
						continue;
					}
					break;
				default:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					return ((Entity)(clientScene)).ScenarioComp();
				}
				break;
			}
			return null;
		}

		private static bool IsGuideConfigured(int guideId)
		{
			int num = 6;
			Dictionary<int, CNewbieGuideConf> dictionary = default;
			object obj2 = default;
			TbNewbieGuideConf tbNewbieGuideConf2 = default;
			Tables tables2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					dictionary = (Dictionary<int, CNewbieGuideConf>)obj2;
					num = ((dictionary != null) ? 3 : 2);
					break;
				case 5:
					obj = null;
					goto IL_00bf;
				case 4:
					obj = null;
					goto IL_00bf;
				case 3:
					return dictionary.ContainsKey(guideId);
				case 7:
					obj = ((TbNewbieGuideConf)(tbNewbieGuideConf2)).DataMap;
					goto IL_00bf;
				case 1:
				{
					TbNewbieGuideConf tbNewbieGuideConf = ((Tables)(tables2)).TbNewbieGuideConf;
					if (tbNewbieGuideConf == null)
					{
						tbNewbieGuideConf2 = tbNewbieGuideConf;
						num = 4;
					}
					else
					{
						tbNewbieGuideConf2 = tbNewbieGuideConf;
						num = 7;
					}
					break;
				}
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 5;
					}
					else
					{
						tables2 = tables;
						num = 1;
					}
					break;
				}
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00bf:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}
	}
}
