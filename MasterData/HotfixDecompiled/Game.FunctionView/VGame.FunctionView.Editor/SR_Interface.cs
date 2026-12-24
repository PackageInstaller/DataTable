namespace VGame.FunctionView.Editor
{
	public static class SR_Interface
	{
		[Invoke(0)]
		[FriendOf(typeof(InputComponent))]
		public class SR_SendFSP : AInvokeHandler<Evt_SR_SendFSP>
		{
			public override void Handle(Evt_SR_SendFSP a)
			{
				((FSPComponent)(((Entity)(((Scene)(SR_Interface.ClientScene())).CurrentScene())).GetComponent<FSPComponent>())).SendFSP(((a.VKey)), (a.ClientFrameID), (a.Args));
			}
		}

		[Invoke(0)]
		[FriendOf(typeof(InputComponent))]
		public class SR_FSPAuth : AInvokeHandler<Evt_SR_FSPAuth>
		{
			public override void Handle(Evt_SR_FSPAuth a)
			{
				((FSPComponent)(((Entity)(((Scene)(SR_Interface.ClientScene())).CurrentScene())).GetComponent<FSPComponent>())).VerifyAuth();
			}
		}

		[Invoke(0)]
		public class SR_FastPVEBattle : AInvokeHandler<Evt_SR_FastPVEBattle>
		{
			public override void Handle(Evt_SR_FastPVEBattle a)
			{
				((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<DungeonComponent>())).SetDebugePVE((ePVEMode)(1), (string)("PV_Self"), (string)("PV_Enemy"), (ExprUtility.Multiply((-1691519837), (0))), (0), (List<int>)(null));
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene clientScene = YIUIComponent.ClientScene;
				Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
				{
					sceneId = (1),
					preBattleType = (EPreBattleType)ExprUtility.Multiply((-1691519837), (0))
				};
				TraceRt.ViewEnter((264201023));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_EnterPVE));
				TraceRt.ViewExit();
			}
		}

		[Invoke(0)]
		public class SR_TriggerAI : AInvokeHandler<Evt_SR_TriggerAI>
		{
			public override void Handle(Evt_SR_TriggerAI a)
			{
				Scene scene = ((Scene)(SR_Interface.ClientScene())).CurrentScene();
				TraceRt.ViewEnter((103591237));
				BattleAPI.ToggleAI((Scene)(scene));
				TraceRt.ViewExit();
			}
		}

		[Invoke(0)]
		public class SR_SendGMCmd : AInvokeHandler<Evt_SR_SendGMCmd>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <RequestGMCmd>d__1 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public string command;

				public bool willDisconnect;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 3 : 13);
						NetworkResult<ZoneGmCmdResp> networkResult = default;
						ZoneGmCmdResp zoneGmCmdResp = default;
						NewbieGuideComponent newbieGuideComponent = default;
						RepeatedField<ItemMsg> repeatedField = default;
						object obj2 = default;
						int num3 = default;
						string text = default;
						Scene scene = default;
						ETTask<NetworkResult<ZoneGmCmdResp>> eTTask = default;
						IResp resp = default;
						AwardNotify awardNotify2 = default;
						while (true)
						{
							object obj;
							switch (num2)
							{
							case 5:
							{
								int num6 = ExprUtility.Multiply((-1691519837), (0));
								int num7 = 0;
								TraceRt.ViewEnter((198029398));
								UIHelper.ShowTips((string)("GM指令发送成功"), (TipsMode)(num6), (num7));
								TraceRt.ViewExit();
								ZoneGmCmdResp zoneGmCmdResp2 = ((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data;
								if (zoneGmCmdResp2 == null)
								{
									zoneGmCmdResp = zoneGmCmdResp2;
									num2 = 17;
								}
								else
								{
									zoneGmCmdResp = zoneGmCmdResp2;
									num2 = 4;
								}
								continue;
							}
							case 1:
								((NewbieGuideComponent)(newbieGuideComponent)).TryApplyServerNewbieGuide((ByteString)(((ZoneGmCmdResp)(((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data)).NewbieGuideCompeteFlag), (IReadOnlyList<NewbieGuideMsg>)(((ZoneGmCmdResp)(((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data)).NewbieGuideList));
								goto case 6;
							case 19:
								repeatedField = (RepeatedField<ItemMsg>)obj2;
								if (repeatedField != null)
								{
									num2 = 15;
									continue;
								}
								goto IL_0437;
							case 7:
							{
								Log.Info((string)(ZString.Format((string)("GM指令发送成功，RetCode: {0}，RetMsg：{1}"), (num3), (string)(text))));
								Scene clientScene3 = YIUIComponent.ClientScene;
								if (clientScene3 == null)
								{
									scene = clientScene3;
									num2 = 6;
								}
								else
								{
									scene = clientScene3;
									num2 = 0;
								}
								continue;
							}
							default:
							{
								ZoneGmCmdReq zoneGmCmdReq = new ZoneGmCmdReq();
								((ZoneGmCmdReq)(zoneGmCmdReq)).LuaString = (string)(command);
								ZoneGmCmdReq zoneGmCmdReq2 = zoneGmCmdReq;
								eTTask = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneGmCmdResp>(((uint)ExprUtility.Add((-625355282), (676739607))), (IMsg)(zoneGmCmdReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0315;
							}
							case 18:
								text = ((RetInfo)(((IResp)(resp)).RetInfo)).RetMsg;
								num3 = ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode;
								goto IL_0454;
							case 0:
							{
								NewbieGuideComponent newbieGuideComponent2 = ((Entity)(scene)).NewbieGuideComp();
								if (newbieGuideComponent2 == null)
								{
									newbieGuideComponent = newbieGuideComponent2;
									num2 = 16;
								}
								else
								{
									newbieGuideComponent = newbieGuideComponent2;
									num2 = 1;
								}
								continue;
							}
							case 2:
								obj = ((AwardNotify)(awardNotify2)).AwardItem;
								goto IL_04c9;
							case 12:
							{
								int num4 = 0;
								int num5 = 0;
								TraceRt.ViewEnter((ExprUtility.Xor((1101638847), (1226491171))));
								UIHelper.ShowTips((string)("GM指令发送失败"), (TipsMode)(num4), (num5));
								TraceRt.ViewExit();
								Log.Error((string)(ZString.Format((string)("GM指令发送失败，RetCode: {0}，RetMsg：{1}"), (num3), (string)(text))));
								goto case 6;
							}
							case 14:
								num2 = (((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 10);
								continue;
							case 10:
								if (!willDisconnect)
								{
									num2 = 12;
									continue;
								}
								goto case 6;
							case 15:
							{
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene2 = YIUIComponent.ClientScene;
								Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
								{
									AwardItems = repeatedField
								};
								TraceRt.ViewEnter((418413921));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowAwardNotifyUI));
								TraceRt.ViewExit();
								((ETTask)(eTTask2)).Coroutine();
								goto IL_0437;
							}
							case 6:
							case 16:
								num2 = 11;
								continue;
							case 20:
								networkResult = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).GetResult();
								num3 = ExprUtility.Multiply((-1691519837), (0));
								text = string.Empty;
								resp = ((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data;
								if (resp != null)
								{
									num2 = 18;
									continue;
								}
								goto IL_0454;
							case 8:
								obj = null;
								goto IL_04c9;
							case 9:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneGmCmdResp>>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 17:
								obj = null;
								goto IL_04c9;
							case 4:
							{
								AwardNotify awardNotify = ((ZoneGmCmdResp)(zoneGmCmdResp)).AwardNotify;
								if (awardNotify == null)
								{
									awardNotify2 = awardNotify;
									num2 = 8;
								}
								else
								{
									awardNotify2 = awardNotify;
									num2 = 2;
								}
								continue;
							}
							case 13:
								eTTask = (ETTask<NetworkResult<ZoneGmCmdResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0315;
							case 11:
								{
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_GMServerCmdResult evt_GMServerCmdResult = new Evt_GMServerCmdResult
									{
										Command = command,
										IsSuccess = ((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess,
										RetMsg = text
									};
									TraceRt.ViewEnter((169816819));
									((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_GMServerCmdResult));
									TraceRt.ViewExit();
									break;
								}
								IL_0437:
								num2 = 7;
								continue;
								IL_0315:
								num2 = 20;
								continue;
								IL_04c9:
								obj2 = obj;
								num2 = 19;
								continue;
								IL_0454:
								num2 = 14;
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

			public override void Handle(Evt_SR_SendGMCmd a)
			{
				((ETTask)(((SR_Interface.SR_SendGMCmd)(this)).RequestGMCmd((string)(a.Command), ((a.WillDisconnect ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
			}

			[AsyncStateMachine(typeof(<RequestGMCmd>d__1))]
			private unsafe ETTask RequestGMCmd(string command, bool willDisconnect)
			{
				<RequestGMCmd>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.command = command;
				obj.willDisconnect = willDisconnect;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SR_Interface.SR_SendGMCmd.<RequestGMCmd>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Invoke(0)]
		public class SR_StartCultivationScript : AInvokeHandler<Evt_SR_StartCultivationScript>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <StartScript>d__1 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public int scriptID;

				public List<int> memoryCards;

				public List<int> characters;

				public int chessBagID;

				public List<int> chessCards;

				public List<int> assistCards;

				public int difficulty;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 5 : 2);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 0 : 3);
								continue;
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
							{
								string text2 = ZString.Format((string)("开始剧本 {0} 失败"), (scriptID));
								int num5 = 0;
								int num6 = 0;
								TraceRt.ViewEnter((118752398));
								UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
								TraceRt.ViewExit();
								break;
							}
							default:
								eTTask = ((ETTask<bool>)(((ScenarioComponent)(((Entity)(SR_Interface.ClientScene())).ScenarioComp())).RequestCultivateScriptSelect((scriptID), (List<int>)(memoryCards), (List<int>)(characters), (chessBagID), (List<int>)(chessCards), (List<int>)(assistCards), (difficulty)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_018d;
							case 5:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_018d;
							case 0:
								{
									string text = ZString.Format((string)("开始剧本 {0} 成功"), (scriptID));
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((ExprUtility.Multiply((1043452229), (-1353770326))));
									UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									break;
								}
								IL_018d:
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

			public override void Handle(Evt_SR_StartCultivationScript a)
			{
				int num = 2;
				int num2 = default;
				string[] array = default;
				int result3 = default;
				List<int> list2 = default;
				IPCharacterEnum result = default;
				List<IPCharacterData> list5 = default;
				object obj18 = default;
				object obj11 = default;
				object obj5 = default;
				object obj16 = default;
				int result4 = default;
				List<int> list4 = default;
				cfg.Cultivation.CCultivationScript cCultivationScript = default;
				object obj = default;
				object obj4 = default;
				object obj15 = default;
				object obj3 = default;
				object obj13 = default;
				List<int> list3 = default;
				List<int> list = default;
				int result2 = default;
				object obj6 = default;
				object obj14 = default;
				object obj9 = default;
				while (true)
				{
					object obj20;
					object obj7;
					object obj17;
					object obj10;
					object obj2;
					object obj19;
					object obj12;
					object obj8;
					switch (num)
					{
					case 25:
						num = ((num2 < array.Length) ? 1 : 29);
						break;
					case 13:
						if (int.TryParse(array[num2], out result3))
						{
							num = 23;
							break;
						}
						goto IL_0431;
					case 6:
						num = ((num2 < array.Length) ? 38 : 12);
						break;
					case 47:
						list2.Add((int)result);
						list5.Add(new IPCharacterData
						{
							IP = result
						});
						goto IL_04c8;
					case 41:
						obj20 = null;
						goto IL_0635;
					case 43:
						obj7 = obj18;
						if (obj7 == null)
						{
							obj11 = obj7;
							num = 27;
							break;
						}
						goto IL_0651;
					case 45:
						obj17 = null;
						goto IL_067b;
					case 36:
						obj10 = Array.Empty<string>();
						goto IL_06dd;
					case 44:
						num = ((num2 >= array.Length) ? 11 : 35);
						break;
					case 10:
						array = (string[])obj5;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_02f6;
					case 3:
						obj2 = null;
						goto IL_0707;
					case 46:
						num2 += 1;
						goto IL_0563;
					case 9:
						obj20 = ((string)obj16).Split(",", (StringSplitOptions)(0));
						goto IL_0635;
					case 38:
						if (int.TryParse(array[num2], out result4))
						{
							num = 24;
							break;
						}
						goto IL_030e;
					default:
						num = ((a.ScriptID != 0) ? 39 : 14);
						break;
					case 42:
						obj19 = Array.Empty<string>();
						goto IL_0723;
					case 23:
						list4.Add(result3);
						goto IL_0431;
					case 30:
						if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type != cfg.Cultivation.EScriptType.Cultivation)
						{
							num = 8;
							break;
						}
						goto IL_0201;
					case 33:
						obj17 = ((string)obj).Split(",", (StringSplitOptions)(0));
						goto IL_067b;
					case 26:
						obj12 = ((string)obj4).Split(",", (StringSplitOptions)(0));
						goto IL_06c1;
					case 22:
						CultivationUtil.GetTeamNameID((List<IPCharacterData>)(list5), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_0106;
					case 28:
						array = (string[])obj15;
						num2 = 0;
						goto IL_0147;
					case 19:
						obj19 = obj3;
						if (obj19 == null)
						{
							obj13 = obj19;
							num = 42;
							break;
						}
						goto IL_0723;
					case 24:
						list3.Add(result4);
						goto IL_030e;
					case 8:
						if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).TeamPresetID != 0)
						{
							num = 32;
							break;
						}
						goto IL_0201;
					case 14:
					{
						int num3 = ExprUtility.Multiply((-1691519837), (0));
						int num4 = 0;
						TraceRt.ViewEnter((489953878));
						UIHelper.ShowTips((string)("非法剧本 ID，无法开始剧本"), (TipsMode)(num3), (num4));
						TraceRt.ViewExit();
						return;
					}
					case 15:
						list.Add(result2);
						goto IL_0449;
					case 12:
					{
						list4 = new List<int>();
						string assistCards = a.AssistCards;
						if (assistCards == null)
						{
							obj6 = assistCards;
							num = 3;
						}
						else
						{
							obj6 = assistCards;
							num = 17;
						}
						break;
					}
					case 39:
					{
						list2 = new List<int>();
						list5 = new List<IPCharacterData>();
						string characters = a.Characters;
						if (characters == null)
						{
							obj16 = characters;
							num = 41;
						}
						else
						{
							obj16 = characters;
							num = 9;
						}
						break;
					}
					case 4:
						obj8 = Array.Empty<string>();
						goto IL_0697;
					case 31:
						num2 += 1;
						goto IL_0147;
					case 5:
						obj10 = obj14;
						if (obj10 == null)
						{
							obj15 = obj10;
							num = 36;
							break;
						}
						goto IL_06dd;
					case 7:
						array = (string[])obj13;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_03b5;
					case 32:
						((cfg.Cultivation.CCultivationScript)(cCultivationScript)).TeamPresetID;
						goto IL_0106;
					case 21:
						num2 += 1;
						goto IL_03b5;
					case 18:
						obj12 = null;
						goto IL_06c1;
					case 0:
						array = (string[])obj11;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0563;
					case 40:
						obj8 = obj9;
						if (obj8 == null)
						{
							obj5 = obj8;
							num = 4;
							break;
						}
						goto IL_0697;
					case 27:
						obj7 = Array.Empty<string>();
						goto IL_0651;
					case 17:
						obj2 = ((string)obj6).Split(",", (StringSplitOptions)(0));
						goto IL_0707;
					case 1:
						if (int.TryParse(array[num2], out result2))
						{
							num = 15;
							break;
						}
						goto IL_0449;
					case 37:
						num = ((num2 >= array.Length) ? 20 : 13);
						break;
					case 29:
					{
						list3 = new List<int>();
						string reflectionCards = a.ReflectionCards;
						if (reflectionCards == null)
						{
							obj4 = reflectionCards;
							num = 18;
						}
						else
						{
							obj4 = reflectionCards;
							num = 26;
						}
						break;
					}
					case 11:
					{
						list = new List<int>();
						string memoryCards = a.MemoryCards;
						if (memoryCards == null)
						{
							obj = memoryCards;
							num = 45;
						}
						else
						{
							obj = memoryCards;
							num = 33;
						}
						break;
					}
					case 20:
						cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((a.ScriptID));
						if (cCultivationScript != null)
						{
							num = 30;
							break;
						}
						goto IL_0201;
					case 35:
						if (Enum.TryParse<IPCharacterEnum>(array[num2], out result))
						{
							num = 47;
							break;
						}
						goto IL_04c8;
					case 34:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_02f6;
					case 16:
						{
							((ETTask)(((SR_Interface.SR_StartCultivationScript)(this)).StartScript((a.ScriptID), (List<int>)(list), (List<int>)(list2), (a.ChessBagID), (List<int>)(list3), (List<int>)(list4), (a.Difficulty)))).Coroutine();
							return;
						}
						IL_0563:
						num = 44;
						break;
						IL_0707:
						obj3 = obj2;
						num = 19;
						break;
						IL_02f6:
						num = 25;
						break;
						IL_0431:
						num = 21;
						break;
						IL_03b5:
						num = 37;
						break;
						IL_06dd:
						obj15 = obj10;
						num = 28;
						break;
						IL_0697:
						obj5 = obj8;
						num = 10;
						break;
						IL_067b:
						obj9 = obj17;
						num = 40;
						break;
						IL_0449:
						num = 34;
						break;
						IL_0651:
						obj11 = obj7;
						num = 0;
						break;
						IL_0147:
						num = 6;
						break;
						IL_0106:
						num = 16;
						break;
						IL_06c1:
						obj14 = obj12;
						num = 5;
						break;
						IL_0635:
						obj18 = obj20;
						num = 43;
						break;
						IL_0201:
						num = 22;
						break;
						IL_0723:
						obj13 = obj19;
						num = 7;
						break;
						IL_04c8:
						num = 46;
						break;
						IL_030e:
						num = 31;
						break;
					}
				}
			}

			[AsyncStateMachine(typeof(<StartScript>d__1))]
			private unsafe ETTask StartScript(int scriptID, List<int> memoryCards, List<int> characters, int chessBagID, List<int> chessCards, List<int> assistCards, int difficulty)
			{
				<StartScript>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.scriptID = scriptID;
				obj.memoryCards = memoryCards;
				obj.characters = characters;
				obj.chessBagID = chessBagID;
				obj.chessCards = chessCards;
				obj.assistCards = assistCards;
				obj.difficulty = difficulty;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SR_Interface.SR_StartCultivationScript.<StartScript>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Invoke(0)]
		public class SR_ForfeitCultivationScript : AInvokeHandler<Evt_SR_ForfeitCultivationScript>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <ForfeitScript>d__1 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public int scriptID;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 3);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(((Entity)(SR_Interface.ClientScene())).CultivationComp())).NetworkComp())).RequestCultivateScriptForfeit((scriptID), (ECultivateScriptForfeitType)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0194;
							case 5:
								num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 1 : 2);
								continue;
							case 1:
							{
								string text2 = ZString.Format((string)("放弃剧本 {0} 失败"), (scriptID));
								int num5 = 0;
								int num6 = 0;
								TraceRt.ViewEnter((498057415));
								UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
								TraceRt.ViewExit();
								break;
							}
							case 3:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0194;
							case 2:
								{
									string text = ZString.Format((string)("放弃剧本 {0} 成功"), (scriptID));
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((ExprUtility.Add((2015552068), (-1562076633))));
									UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									break;
								}
								IL_0194:
								num2 = 5;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

			public override void Handle(Evt_SR_ForfeitCultivationScript a)
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = ((CultivationComponent)(((Entity)(SR_Interface.ClientScene())).CultivationComp())).GetScriptID((((byte)(1))) != 0);
						num = ((num2 != 0) ? 2 : 1);
						break;
					case 1:
					{
						int num3 = ExprUtility.Multiply((-1691519837), (0));
						int num4 = 0;
						TraceRt.ViewEnter((ExprUtility.Add((-232479284), (389699559))));
						UIHelper.ShowTips((string)("不存在正在进行中的副本"), (TipsMode)(num3), (num4));
						TraceRt.ViewExit();
						return;
					}
					case 2:
						((ETTask)(((SR_Interface.SR_ForfeitCultivationScript)(this)).ForfeitScript((num2)))).Coroutine();
						return;
					}
				}
			}

			[AsyncStateMachine(typeof(<ForfeitScript>d__1))]
			private unsafe ETTask ForfeitScript(int scriptID)
			{
				<ForfeitScript>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.scriptID = scriptID;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SR_Interface.SR_ForfeitCultivationScript.<ForfeitScript>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Invoke(0)]
		public class SR_ClearCultivationLocalCache : AInvokeHandler<Evt_SR_ClearCultivationLocalCache>
		{
			public override void Handle(Evt_SR_ClearCultivationLocalCache a)
			{
				((CultivationComponent)(((Entity)(SR_Interface.ClientScene())).CultivationComp())).ClearRunningScriptCache();
			}
		}

		public static Scene ClientScene()
		{
			int num = 1;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return ((Entity)(clientSceneManagerComponent)).GetChild<Scene>((num2));
				}
				num2 = 1;
				ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
				if (instance == null)
				{
					clientSceneManagerComponent = instance;
					num = 2;
				}
				else
				{
					clientSceneManagerComponent = instance;
					num = 0;
				}
			}
		}
	}
}
