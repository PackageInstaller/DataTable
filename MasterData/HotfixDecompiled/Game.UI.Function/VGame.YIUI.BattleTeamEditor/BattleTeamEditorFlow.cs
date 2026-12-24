namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorFlow
	{
		private readonly System.Action _closePanel;

		private bool _isClosing;

		private int _closeCountDownId = -1;

		private int _timeoutCountDownId = -1;

		private bool _pauseCountDownTriggered;

		private double _curResidueTime;

		private bool _enableCloseCountDown;

		private bool _enableTimeoutCountDown;

		private bool _enablePauseCountDown;

		private IDisposable _presentationHold;

		private Scene _backupScene;

		public Action<string> SetCountDownText;

		public Func<double> GetCountDownTotalTime;

		public Func<BattleTeamEditorPageData> GetPageData;

		public Action<bool> SetInputEnabled;

		public bool IsClosing => _isClosing;

		public BattleTeamEditorPageData PageData { get; set; }

		public BattleTeamEditorFlow(System.Action closePanel)
		{
			_closePanel = closePanel;
		}

		public void OnOpen(BattleTeamEditorPageData data)
		{
			int num = 12;
			BattleTeamEditorFlow battleTeamEditorFlow6 = default;
			int enableTimeoutCountDown = default;
			BattleTeamEditorFlow battleTeamEditorFlow2 = default;
			BattleTeamEditorFlow battleTeamEditorFlow3 = default;
			int enablePauseCountDown = default;
			BattleStateComponent battleStateComponent = default;
			BattleTeamEditorFlow battleTeamEditorFlow5 = default;
			Scene scene2 = default;
			while (true)
			{
				BattleTeamEditorFlow battleTeamEditorFlow;
				int num4;
				BattleTeamEditorFlow battleTeamEditorFlow4;
				int num5;
				switch (num)
				{
				case 1:
					battleTeamEditorFlow6._enableTimeoutCountDown = (byte)enableTimeoutCountDown != 0;
					if (data != null)
					{
						battleTeamEditorFlow2 = this;
						num = 6;
					}
					else
					{
						battleTeamEditorFlow2 = this;
						num = 0;
					}
					continue;
				case 8:
					battleTeamEditorFlow3._enablePauseCountDown = (byte)enablePauseCountDown != 0;
					_pauseCountDownTriggered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((YIUI_TacticHudComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>())).SetLocalTacticChangeStatus((ELocalTacticChangeStatus)(ExprUtility.Xor((-2097817526), (-2097817525))));
					if (data == null)
					{
						return;
					}
					num = 13;
					continue;
				case 4:
					if (data.CurRound >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						continue;
					}
					goto IL_00f2;
				case 6:
					battleTeamEditorFlow = battleTeamEditorFlow2;
					num4 = (data.IsInBattle ? 1 : 0);
					goto IL_02d1;
				case 2:
					battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(YIUIComponent.ClientScene));
					if (battleStateComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_00f2;
				case 0:
					battleTeamEditorFlow = battleTeamEditorFlow2;
					num4 = 0;
					goto IL_02d1;
				case 7:
					battleTeamEditorFlow4 = battleTeamEditorFlow5;
					num5 = 0;
					goto IL_02a8;
				case 13:
					if (data.IsInBattle)
					{
						num = 2;
						continue;
					}
					return;
				case 11:
					battleTeamEditorFlow4 = battleTeamEditorFlow5;
					num5 = (data.IsInBattle ? 1 : 0);
					goto IL_02a8;
				case 3:
				{
					scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Scene scene3 = scene2;
					TraceRt.ViewEnter((143267368));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					if (battleWorldSnapshot != null)
					{
						num = 10;
						continue;
					}
					goto IL_00f2;
				}
				case 5:
					if (!((BattleStateComponent)(battleStateComponent)).IsPvpAndNotRecord())
					{
						num = 4;
						continue;
					}
					goto IL_00f2;
				case 10:
				{
					Scene scene = scene2;
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((938264907), (-430037475))));
					BattleAPI.Pause((Scene)(scene), (((byte)num2)) != 0, (((byte)num3)) != 0);
					TraceRt.ViewExit();
					goto IL_00f2;
				}
				case 9:
					{
						((BattleTeamEditorFlow)(this)).StartTimeoutCountDown();
						return;
					}
					IL_02d1:
					enablePauseCountDown = num4;
					battleTeamEditorFlow3 = battleTeamEditorFlow;
					num = 8;
					continue;
					IL_02a8:
					enableTimeoutCountDown = num5;
					battleTeamEditorFlow6 = battleTeamEditorFlow4;
					num = 1;
					continue;
					IL_00f2:
					num = 9;
					continue;
				}
				((BattleTeamEditorFlow)(this)).SetInput((((byte)(1))) != 0);
				((BattleTeamEditorFlow)(this)).StopCloseCountDown();
				((BattleTeamEditorFlow)(this)).StopTimeoutCountDown();
				_isClosing = (byte)(0) != 0;
				_enableCloseCountDown = (byte)(0) != 0;
				if (data != null)
				{
					battleTeamEditorFlow5 = this;
					num = 11;
				}
				else
				{
					battleTeamEditorFlow5 = this;
					num = 7;
				}
			}
		}

		public void OnEnable()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TacticChangeStatusChanged>)(new Action<Evt_TacticChangeStatusChanged>(OnTacticChangeStatusChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				_pauseCountDownTriggered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		public void OnDisable()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_TacticChangeStatusChanged>)(new Action<Evt_TacticChangeStatusChanged>(OnTacticChangeStatusChanged)));
					goto case 0;
				case 0:
					num = 2;
					break;
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					break;
				}
				case 2:
					((BattleTeamEditorFlow)(this)).StopCloseCountDown();
					((BattleTeamEditorFlow)(this)).StopTimeoutCountDown();
					_isClosing = (byte)(0) != 0;
					_pauseCountDownTriggered = (byte)(0) != 0;
					_curResidueTime = 1124146265;
					_enableCloseCountDown = (byte)(0) != 0;
					_enableTimeoutCountDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_enablePauseCountDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((BattleTeamEditorFlow)(this)).ReleasePresentationHold();
					return;
				}
			}
		}

		private void ReleasePresentationHold()
		{
			Scene backupScene = default;
			IDisposable presentationHold = default;
						goto __obf_state_968_default;
			__obf_state_968_1:
				if (!((Entity)(backupScene)).IsDisposed)
				{
					goto __obf_state_968_0;
				}
				goto IL_0042;
			__obf_state_968_default:
				presentationHold = _presentationHold;
				_presentationHold = null;
				backupScene = _backupScene;
				_backupScene = null;
				if (backupScene != null)
				{
					goto __obf_state_968_1;
				}
				goto IL_0042;
			__obf_state_968_0:
				{
					if (BattleBackupResComponentSystem.KeepHolding((Scene)(backupScene), (IDisposable)(presentationHold)))
					{
						return;
					}
					goto IL_0042;
				}
			IL_0042:
				presentationHold?.Dispose();
				return;


		}

		public void Dispose()
		{
			((BattleTeamEditorFlow)(this)).OnDisable();
			SetCountDownText = null;
			GetCountDownTotalTime = null;
			GetPageData = null;
			SetInputEnabled = null;
		}

		private void SetInput(bool enabled)
		{
			int num = 1;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(enabled);
					return;
				}
				Action<bool> setInputEnabled = SetInputEnabled;
				if (setInputEnabled == null)
				{
					action = setInputEnabled;
					num = 0;
				}
				else
				{
					action = setInputEnabled;
					num = 2;
				}
			}
		}

		public void Update()
		{
						goto __obf_state_969_default;
			__obf_state_969_default:
				if (_enablePauseCountDown)
				{
					goto __obf_state_969_0;
				}
				return;
			__obf_state_969_0:
				if (!_pauseCountDownTriggered)
				{
					goto __obf_state_969_1;
				}
				return;
			__obf_state_969_1:
				((BattleTeamEditorFlow)(this)).TryStartPauseCountDown();
				return;


		}

		public void DoClose(bool sendTacticChangeEnd = true)
		{
			int num = 8;
			Scene scene2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Func<BattleTeamEditorPageData> func = default;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			int num2 = default;
			System.Action action = default;
			BattleTeamEditorPageData battleTeamEditorPageData = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 6:
				{
					_isClosing = (byte)(1) != 0;
					((BattleTeamEditorFlow)(this)).SetInput((((byte)(0))) != 0);
					scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Scene scene4 = scene2;
					TraceRt.ViewEnter((6724960));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene4));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (sendTacticChangeEnd && battleWorldSnapshot != null)
					{
						num = 11;
						break;
					}
					goto IL_011c;
				}
				case 5:
					obj = null;
					goto IL_035e;
				case 2:
				{
					Func<BattleTeamEditorPageData> getPageData = GetPageData;
					if (getPageData == null)
					{
						func = getPageData;
						num = 5;
					}
					else
					{
						func = getPageData;
						num = 1;
					}
					break;
				}
				default:
					if (_isClosing)
					{
						return;
					}
					num = 6;
					break;
				case 0:
				{
					((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).SetLocalTacticChangeStatus((ELocalTacticChangeStatus)(2));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = scene2;
					Evt_ChangeTacticEnd evt_ChangeTacticEnd = new Evt_ChangeTacticEnd
					{
						ChangeType = yIUI_TacticHudComponent.TacticChangeType,
						sendMsg = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((451222431));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene3), (evt_ChangeTacticEnd));
					TraceRt.ViewExit();
					goto IL_011c;
				}
				case 19:
					obj2 = ((BattleTeamEditorFlow)(this)).PageData;
					goto IL_037a;
				case 4:
					num2 = 3000;
					if (BattleEntryRequest.Current.DeferCharacterRes)
					{
						num = 3;
						break;
					}
					goto IL_0254;
				case 16:
				{
					_presentationHold = BattleAPI.HoldPresentation((Scene)(scene2), (num2));
					((BattleTeamEditorFlow)(this)).StopCloseCountDown();
					((BattleTeamEditorFlow)(this)).StopTimeoutCountDown();
					System.Action closePanel = _closePanel;
					if (closePanel == null)
					{
						action = closePanel;
						num = 13;
					}
					else
					{
						action = closePanel;
						num = 14;
					}
					break;
				}
				case 12:
					_backupScene = scene2;
					num2 = 10000;
					goto IL_0254;
				case 13:
					return;
				case 15:
					if (battleTeamEditorPageData.CurRound >= (1))
					{
						num = 7;
						break;
					}
					goto IL_02b1;
				case 10:
					battleTeamEditorPageData = (BattleTeamEditorPageData)obj3;
					if (battleWorldSnapshot != null && battleTeamEditorPageData != null)
					{
						num = 15;
						break;
					}
					goto IL_02b1;
				case 18:
					obj2 = obj4;
					if (obj2 == null)
					{
						obj3 = obj2;
						num = 19;
						break;
					}
					goto IL_037a;
				case 7:
					if (!BattleAPI.IsNewbieOutRound((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 17;
						break;
					}
					goto IL_02b1;
				case 3:
					if (BattleBackupResComponentSystem.ArmHold((Scene)(scene2)))
					{
						num = 12;
						break;
					}
					goto IL_0254;
				case 1:
					obj = func();
					goto IL_035e;
				case 11:
					yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					if (_curResidueTime > 1124146265)
					{
						num = 9;
						break;
					}
					goto IL_00ff;
				case 9:
					yIUI_TacticHudComponent.WaitCountDownResidue = _curResidueTime;
					goto IL_00ff;
				case 17:
				{
					Scene scene = scene2;
					TraceRt.ViewEnter((31359485));
					BattleAPI.Resume((Scene)(scene));
					TraceRt.ViewExit();
					goto IL_02b1;
				}
				case 14:
					{
						action();
						return;
					}
					IL_0254:
					num = 16;
					break;
					IL_00ff:
					num = 0;
					break;
					IL_037a:
					obj3 = obj2;
					num = 10;
					break;
					IL_035e:
					obj4 = obj;
					num = 18;
					break;
					IL_02b1:
					num = 4;
					break;
					IL_011c:
					num = 2;
					break;
				}
			}
		}

		public void EnableCloseCountDown(bool enable)
		{
			_enableCloseCountDown = enable;
		}

		public void EnableTimeoutCountDown(bool enable)
		{
			_enableTimeoutCountDown = enable;
		}

		public void EnablePauseCountDown(bool enable)
		{
			_enablePauseCountDown = enable;
		}

		public unsafe void StartCloseCountDown()
		{
			int num = 7;
			Action<string> action = default;
			double num2 = default;
			double num4 = default;
			Func<double> func = default;
			while (true)
			{
				double num3;
				switch (num)
				{
				default:
					if (_enableCloseCountDown)
					{
						num = 4;
						break;
					}
					return;
				case 10:
					num = 6;
					break;
				case 4:
					if (_isClosing)
					{
						return;
					}
					num = 8;
					break;
				case 1:
					action(BattleTeamEditorFlow.FormatResidue((num2)));
					goto case 10;
				case 9:
					num2 = num4;
					if (!(_curResidueTime <= 1124146265))
					{
						num = 5;
						break;
					}
					goto IL_009c;
				case 0:
				{
					_curResidueTime = num2;
					Action<string> setCountDownText = SetCountDownText;
					if (setCountDownText == null)
					{
						action = setCountDownText;
						num = 10;
					}
					else
					{
						action = setCountDownText;
						num = 1;
					}
					break;
				}
				case 3:
					num3 = func();
					goto IL_0126;
				case 8:
				{
					((BattleTeamEditorFlow)(this)).StopCloseCountDown();
					Func<double> getCountDownTotalTime = GetCountDownTotalTime;
					if (getCountDownTotalTime == null)
					{
						func = getCountDownTotalTime;
						num = 2;
					}
					else
					{
						func = getCountDownTotalTime;
						num = 3;
					}
					break;
				}
				case 5:
					if (!(num2 < _curResidueTime))
					{
						goto case 10;
					}
					goto IL_009c;
				case 2:
					num3 = -652000555;
					goto IL_0126;
				case 6:
					{
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _closeCountDownId, (num2), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(CloseCountDownCallback)), (((byte)(0))) != 0);
						return;
					}
					IL_009c:
					num = 0;
					break;
					IL_0126:
					num4 = num3;
					num = 9;
					break;
				}
			}
		}

		public unsafe void StartTimeoutCountDown()
		{
			int num = 2;
			double num2 = default;
			Action<string> action = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					_curResidueTime = num2;
					Action<string> setCountDownText = SetCountDownText;
					if (setCountDownText == null)
					{
						action = setCountDownText;
						num = 1;
					}
					else
					{
						action = setCountDownText;
						num = 5;
					}
					break;
				}
				case 4:
					num2 = BattleTeamEditorFlow.GetStrategyCountdown();
					if (num2 <= 1124146265)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					action(BattleTeamEditorFlow.FormatResidue((num2)));
					goto case 1;
				case 1:
					num = 0;
					break;
				default:
					if (!_enableTimeoutCountDown)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					((BattleTeamEditorFlow)(this)).StopTimeoutCountDown();
					if (!BattleTeamEditorPvp.IsPvpBattle())
					{
						return;
					}
					num = 4;
					break;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _timeoutCountDownId, (num2), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimeoutCountDownCallback)), (((byte)(0))) != 0);
					return;
				}
			}
		}

		private void OnTacticChangeStatusChanged(Evt_TacticChangeStatusChanged evt)
		{
			int num = 4;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((BattleTeamEditorFlow)(this)).StartCloseCountDown();
					return;
				case 1:
					yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					num = (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(8)) ? 3 : 6);
					break;
				default:
					if (!_isClosing)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((BattleTeamEditorFlow)(this)).StopCloseCountDown();
					((BattleTeamEditorFlow)(this)).StopTimeoutCountDown();
					((BattleTeamEditorFlow)(this)).DoClose((((byte)(0))) != 0);
					return;
				case 2:
					if (((YIUI_TacticHudComponent)(yIUI_TacticHudComponent)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(4)))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					if (_closeCountDownId == -1)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					if (_enableCloseCountDown)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		private void CloseCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 6;
			Action<string> action2 = default;
			Action<string> action = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					action2(BattleTeamEditorFlow.FormatResidue((residueTime)));
					return;
				case 7:
					if (!(_curResidueTime > residueTime))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					((BattleTeamEditorFlow)(this)).StopTimeoutCountDown();
					goto IL_00a6;
				case 8:
				{
					_curResidueTime = 1124146265;
					Action<string> setCountDownText2 = SetCountDownText;
					if (setCountDownText2 == null)
					{
						action = setCountDownText2;
						num = 0;
					}
					else
					{
						action = setCountDownText2;
						num = 2;
					}
					break;
				}
				default:
					num = ((!(elapseTime < totalTime)) ? 8 : 7);
					break;
				case 3:
					return;
				case 4:
					if (_timeoutCountDownId != -1)
					{
						num = 1;
						break;
					}
					goto IL_00a6;
				case 5:
				{
					_curResidueTime = residueTime;
					Action<string> setCountDownText = SetCountDownText;
					if (setCountDownText == null)
					{
						action2 = setCountDownText;
						num = 3;
					}
					else
					{
						action2 = setCountDownText;
						num = 9;
					}
					break;
				}
				case 2:
					action(string.Empty);
					goto case 0;
				case 0:
					num = 10;
					break;
				case 10:
					{
						((ETTask)(((BattleTeamEditorFlow)(this)).PlayCountdownHideAndClose())).Coroutine();
						return;
					}
					IL_00a6:
					num = 5;
					break;
				}
			}
		}

		private void TryStartPauseCountDown()
		{
			BattleWorldSnapshot battleWorldSnapshot2 = default;
						goto __obf_state_970_default;
			__obf_state_970_default:
				if (!BattleTeamEditorPvp.IsPvpBattle())
				{
					return;
				}
				goto __obf_state_970_1;
			__obf_state_970_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).WaitPauseTeamId != -1)
				{
					goto __obf_state_970_0;
				}
				return;
			__obf_state_970_1:
				{
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((0x7E672F7E ^ 1882526603));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_970_2;
					}
					return;
				}
			__obf_state_970_0:
				_pauseCountDownTriggered = (byte)(1) != 0;
				((BattleTeamEditorFlow)(this)).StartCloseCountDown();
				return;


		}

		private void TimeoutCountDownCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 8;
			Action<string> action = default;
			Action<string> action2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(elapseTime < totalTime)) ? 0 : 5);
					break;
				case 1:
				{
					_curResidueTime = residueTime;
					Action<string> setCountDownText2 = SetCountDownText;
					if (setCountDownText2 == null)
					{
						action = setCountDownText2;
						num = 2;
					}
					else
					{
						action = setCountDownText2;
						num = 6;
					}
					break;
				}
				case 10:
					((BattleTeamEditorFlow)(this)).StopCloseCountDown();
					goto IL_0040;
				case 7:
					num = 3;
					break;
				case 9:
					action2(string.Empty);
					goto case 7;
				case 5:
					if (_curResidueTime > residueTime)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					return;
				case 4:
					if (_closeCountDownId != -1)
					{
						num = 10;
						break;
					}
					goto IL_0040;
				case 0:
				{
					_curResidueTime = 1124146265;
					Action<string> setCountDownText = SetCountDownText;
					if (setCountDownText == null)
					{
						action2 = setCountDownText;
						num = 7;
					}
					else
					{
						action2 = setCountDownText;
						num = 9;
					}
					break;
				}
				case 6:
					action(BattleTeamEditorFlow.FormatResidue((residueTime)));
					return;
				case 3:
					{
						((ETTask)(((BattleTeamEditorFlow)(this)).PlayCountdownHideAndClose())).Coroutine();
						return;
					}
					IL_0040:
					num = 1;
					break;
				}
			}
		}

		private static double GetStrategyCountdown()
		{
			int num = 7;
			List<CCommon> list = default;
			object obj2 = default;
			TbCommon tbCommon2 = default;
			Tables tables = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					if (((CCommon)(list[0])).StrategyCountdown > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_00e7;
				case 6:
					list = (List<CCommon>)obj2;
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_00e7;
				case 5:
					obj = ((TbCommon)(tbCommon2)).DataList;
					goto IL_011d;
				case 0:
					obj = null;
					goto IL_011d;
				case 3:
					obj = null;
					goto IL_011d;
				case 4:
					if (list.Count > 0)
					{
						num = 2;
						break;
					}
					goto IL_00e7;
				default:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 3;
					}
					else
					{
						tables = tables2;
						num = 1;
					}
					break;
				}
				case 1:
				{
					TbCommon tbCommon = ((Tables)(tables)).TbCommon;
					if (tbCommon == null)
					{
						tbCommon2 = tbCommon;
						num = 0;
					}
					else
					{
						tbCommon2 = tbCommon;
						num = 5;
					}
					break;
				}
				case 8:
					{
						return ((CCommon)(list[ExprUtility.Multiply((-1691519837), (0))])).StrategyCountdown;
					}
					IL_011d:
					obj2 = obj;
					num = 6;
					break;
					IL_00e7:
					return 830779308;
				}
			}
		}

		private static string FormatResidue(double residueTime)
		{
			return ZString.Concat((Mathf.CeilToInt(((float)residueTime))), (string)("S"));
		}

		public ETTask PlayCountdownHideAndClose()
		{
			((BattleTeamEditorFlow)(this)).DoClose((((byte)(1))) != 0);
			return ETTask.CompletedTask;
		}

		private void StopCloseCountDown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_closeCountDownId == -1)
					{
						return;
					}
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_closeCountDownId));
					_closeCountDownId = -1;
					return;
				}
				num = 1;
			}
		}

		private void StopTimeoutCountDown()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_timeoutCountDownId == -1)
					{
						return;
					}
					break;
				case 0:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_timeoutCountDownId));
					_timeoutCountDownId = -1;
					return;
				}
				num = 0;
			}
		}
	}
}
