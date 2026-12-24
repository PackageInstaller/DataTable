namespace VGame.Function.Network
{
	[FriendOf(typeof(Reconnector))]
	public static class ReconnectorSystem
	{
		[EntitySystem]
		public class VGame_Model_Network_Reconnector_AwakeSystem : AwakeSystem<Reconnector>
		{
			protected override void Awake(Reconnector self)
			{
				ReconnectorSystem.Awake((Reconnector)(self));
			}
		}

		private const float RECONNECT_INTERVAL = 1f;

		[EntitySystem]
		private static void Awake(this Reconnector self)
		{
		}

		private static void _OnConnected(this Reconnector self, GCloudConnection conn)
		{
			((Reconnector)(self))._EndReconnect((0));
		}

		private static void _OnConnectTimeout(this Reconnector self)
		{
			ReconnectorSystem._DelayReconnect((Reconnector)(self), (1));
		}

		private static void _OnConnectError(this Reconnector self, GCloudConnection connection, int errorNum, NET_ERROR_TYPE errorType, OperationType operation)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Reconnector)(self))._EndReconnect((errorNum));
					return;
				default:
					num = ((!NetErrorUtils.IsTokenError((ConnectorErrorCode)(errorNum))) ? 1 : 0);
					break;
				case 1:
					ReconnectorSystem._DelayReconnect((Reconnector)(self), (errorNum));
					return;
				}
			}
		}

		private static void RegisterConnectionCallbacks(this Reconnector self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._conn == null)
					{
						return;
					}
					break;
				case 0:
				{
					GCloudConnection conn = self._conn;
					((GCloudConnection)(conn)).OnConnectedCallback = (OnConnectedDelegate)((OnConnectedDelegate)Delegate.Combine(((GCloudConnection)(conn)).OnConnectedCallback, new OnConnectedDelegate(self._OnConnected)));
					GCloudConnection conn2 = self._conn;
					((GCloudConnection)(conn2)).OnConnectTimeout = (OnConnectTimeout)((OnConnectTimeout)Delegate.Combine(((GCloudConnection)(conn2)).OnConnectTimeout, new OnConnectTimeout(self._OnConnectTimeout)));
					GCloudConnection conn3 = self._conn;
					((GCloudConnection)(conn3)).OnErrorCallback = (OnConnectErrorDelegate)((OnConnectErrorDelegate)Delegate.Combine(((GCloudConnection)(conn3)).OnErrorCallback, new OnConnectErrorDelegate(self._OnConnectError)));
					return;
				}
				}
				num = 0;
			}
		}

		private static void UnregisterConnectionCallbacks(this Reconnector self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._conn == null)
					{
						return;
					}
					break;
				case 1:
				{
					GCloudConnection conn = self._conn;
					((GCloudConnection)(conn)).OnConnectedCallback = (OnConnectedDelegate)((OnConnectedDelegate)Delegate.Remove(((GCloudConnection)(conn)).OnConnectedCallback, new OnConnectedDelegate(self._OnConnected)));
					GCloudConnection conn2 = self._conn;
					((GCloudConnection)(conn2)).OnConnectTimeout = (OnConnectTimeout)((OnConnectTimeout)Delegate.Remove(((GCloudConnection)(conn2)).OnConnectTimeout, new OnConnectTimeout(self._OnConnectTimeout)));
					GCloudConnection conn3 = self._conn;
					((GCloudConnection)(conn3)).OnErrorCallback = (OnConnectErrorDelegate)((OnConnectErrorDelegate)Delegate.Remove(((GCloudConnection)(conn3)).OnErrorCallback, new OnConnectErrorDelegate(self._OnConnectError)));
					return;
				}
				}
				num = 1;
			}
		}

		private static void _DelayReconnect(this Reconnector self, int errorCode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!self._isWaiting)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					UnityEngine.Debug.Log((ZString.Concat((string)("[Reconnector] 重连"), (string)(self._connName), (string)("失败，等待 错误码 = "), (errorCode))));
					self._isWaiting = (byte)(1) != 0;
					self._waitingtime = ET.Game.realtimeSinceStartup;
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_UnityUpdate>)(new Action<Evt_UnityUpdate>(self._OnTimeupdate)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					Log.Warning((string)(ZString.Concat((string)("[Reconnector] 重连次数已达上限("), (self._maxretrytimes), (string)("次)，结束重连"))));
					((Reconnector)(self))._EndReconnect((ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				default:
					num = ((self._retrytimes >= self._maxretrytimes) ? 2 : 1);
					break;
				}
			}
		}

		private static void _OnTimeupdate(this Reconnector self, Evt_UnityUpdate e)
		{
						goto __obf_state_210_default;
			__obf_state_210_2:
				Log.Info((string)(ZString.Concat((string)("OnTimeUpdate in reconnecting:"), (ET.Game.realtimeSinceStartup), (string)(" _retryTimes"), (self._retrytimes))));
				self._isWaiting = (byte)(0) != 0;
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_UnityUpdate>)(new Action<Evt_UnityUpdate>(self._OnTimeupdate)));
				ReconnectorSystem.Reconnect((Reconnector)(self));
				return;
			__obf_state_210_0:
				if (ET.Game.realtimeSinceStartup - self._waitingtime > 1908845755)
				{
					goto __obf_state_210_2;
				}
				return;
			__obf_state_210_default:
				if (ReconnectorSystem.IsReconnectBlocked((Reconnector)(self)))
				{
					return;
				}
				goto __obf_state_210_0;


		}

		private static bool IsReconnectBlocked(this Reconnector self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Time.realtimeSinceStartup < self._resumeDelayUntil;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = (self._isAppPaused ? 0 : 1);
			}
		}

		private static void WaitForReconnectWindow(this Reconnector self)
		{
			int num = 4;
			IReconnectorFeedback reconnectorFeedback = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IReconnectorFeedback)(reconnectorFeedback)).OnReconnectStarted((Reconnector)(self));
					goto case 6;
				case 2:
					if (self._retrytimes == 0)
					{
						num = 1;
						break;
					}
					goto case 6;
				default:
					if (self._showTip)
					{
						num = 2;
						break;
					}
					goto case 6;
				case 6:
					num = 3;
					break;
				case 1:
				{
					IReconnectorFeedback reconnectorFeedback2 = ((Reconnector)(self)).Feedback;
					if (reconnectorFeedback2 == null)
					{
						reconnectorFeedback = reconnectorFeedback2;
						num = 6;
					}
					else
					{
						reconnectorFeedback = reconnectorFeedback2;
						num = 0;
					}
					break;
				}
				case 3:
					if (!self._isWaiting)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					Log.Info((string)("[Reconnector] 应用在后台或刚回前台，延后发起重连"));
					self._isWaiting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					self._waitingtime = 338362722;
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_UnityUpdate>)(new Action<Evt_UnityUpdate>(self._OnTimeupdate)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static void OnApplicationPause(this Reconnector self)
		{
			self._isAppPaused = (byte)(1) != 0;
			self._pausedWhileReconnecting = ((Reconnector)(self)).IsReconnecting();
		}

		public static void OnApplicationResume(this Reconnector self)
		{
						goto __obf_state_211_default;
			__obf_state_211_3:
				Log.Info((string)(ZString.Concat((string)("[Reconnector] 切后台时正在重连，回前台重置重连次数，原次数:"), (self._retrytimes))));
				self._retrytimes = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0069;
			__obf_state_211_1:
				if (((Reconnector)(self)).IsReconnecting())
				{
					goto __obf_state_211_3;
				}
				goto IL_0069;
			__obf_state_211_default:
				self._isAppPaused = (byte)(0) != 0;
				self._resumeDelayUntil = ExprUtility.Add((Time.realtimeSinceStartup), (1852678144));
				if (self._pausedWhileReconnecting)
				{
					goto __obf_state_211_1;
				}
				goto IL_0069;
			__obf_state_211_2:
				{
					self._pausedWhileReconnecting = (byte)(0) != 0;
					return;
				}
			IL_0069:
				goto __obf_state_211_2;


		}

		public static void ShiftWaitingTime(this Reconnector self, float frozenSeconds)
		{
						goto __obf_state_212_default;
			__obf_state_212_default:
				if (self._isWaiting)
				{
					goto __obf_state_212_2;
				}
				return;
			__obf_state_212_2:
				if (frozenSeconds > 1913848805)
				{
					goto __obf_state_212_0;
				}
				return;
			__obf_state_212_0:
				self._waitingtime += frozenSeconds;
				return;


		}

		public static void _EndReconnect(this Reconnector self, int code)
		{
			int num = ((code != 0) ? 4 : 8);
			Action<int> action = default;
			Action<int> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					((IReconnectorFeedback)(((Reconnector)(self)).Feedback)).OnReconnectStopped((Reconnector)(self));
					((IReconnectorFeedback)(((Reconnector)(self)).Feedback)).OnReconnectFailed((Reconnector)(self), (code));
					return;
				default:
					ReconnectorSystem.UnregisterConnectionCallbacks((Reconnector)(self));
					if (self._isWaiting)
					{
						num = 0;
						break;
					}
					goto IL_00ac;
				case 2:
					return;
				case 8:
				{
					Action<int> callBack = self._callBack;
					((Reconnector)(self)).StopReconnect();
					if (callBack == null)
					{
						action = callBack;
						num = 2;
					}
					else
					{
						action = callBack;
						num = 1;
					}
					break;
				}
				case 7:
				{
					Action<int> callBack2 = self._callBack;
					((Reconnector)(self)).StopReconnect();
					if (callBack2 == null)
					{
						action2 = callBack2;
						num = 9;
					}
					else
					{
						action2 = callBack2;
						num = 3;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_UnityUpdate>)(new Action<Evt_UnityUpdate>(self._OnTimeupdate)));
					self._isWaiting = (byte)(0) != 0;
					goto IL_00ac;
				case 5:
					self._endReconnCode = code;
					Log.Warning((string)(ZString.Concat((string)("[Reconnector] 重连失败, code="), (code))));
					if (((Reconnector)(self)).Feedback != null)
					{
						num = 6;
						break;
					}
					goto IL_00de;
				case 9:
					return;
				case 3:
					action2(code);
					return;
				case 6:
					if (self._conn != null)
					{
						num = 10;
						break;
					}
					goto IL_00de;
				case 1:
					{
						action(code);
						return;
					}
					IL_00de:
					num = 7;
					break;
					IL_00ac:
					num = 5;
					break;
				}
			}
		}

		public static void StartReconnect(this Reconnector self, GCloudConnection conn, Action<int> callback, bool showTip = true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					ReconnectorSystem.UnregisterConnectionCallbacks((Reconnector)(self));
					self._conn = null;
					if (conn == null)
					{
						return;
					}
					break;
				case 0:
					self._conn = conn;
					ReconnectorSystem.RegisterConnectionCallbacks((Reconnector)(self));
					self._showTip = showTip;
					self._callBack = callback;
					self._retrytimes = 0;
					self._endReconnCode = 0;
					self._reconnStartTime = ET.Game.realtimeSinceStartup;
					ReconnectorSystem.Reconnect((Reconnector)(self));
					return;
				}
				num = 0;
			}
		}

		public static void RetryReconnect(this Reconnector self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self._conn == null) ? 1 : 2);
					break;
				case 1:
					((Reconnector)(self))._EndReconnect((1));
					return;
				case 2:
					self._retrytimes = ExprUtility.Multiply((-1691519837), (0));
					self._endReconnCode = ExprUtility.Multiply((-1691519837), (0));
					ReconnectorSystem.RegisterConnectionCallbacks((Reconnector)(self));
					ReconnectorSystem.Reconnect((Reconnector)(self));
					return;
				}
			}
		}

		private static void Reconnect(this Reconnector self)
		{
			int num = 6;
			IReconnectorFeedback reconnectorFeedback2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((IReconnectorFeedback)(reconnectorFeedback2)).OnReconnectStarted((Reconnector)(self));
					goto case 8;
				case 8:
					num = 10;
					break;
				default:
					num = ((self._conn != null) ? 9 : 14);
					break;
				case 2:
					if (!((GCloudConnection)(self._conn)).IsConnecting)
					{
						num = 11;
						break;
					}
					return;
				case 3:
				{
					IReconnectorFeedback reconnectorFeedback = ((Reconnector)(self)).Feedback;
					if (reconnectorFeedback == null)
					{
						reconnectorFeedback2 = reconnectorFeedback;
						num = 8;
					}
					else
					{
						reconnectorFeedback2 = reconnectorFeedback;
						num = 12;
					}
					break;
				}
				case 4:
					ReconnectorSystem.WaitForReconnectWindow((Reconnector)(self));
					return;
				case 7:
					((Reconnector)(self))._EndReconnect((0));
					return;
				case 5:
					num = (ReconnectorSystem.IsReconnectBlocked((Reconnector)(self)) ? 4 : 0);
					break;
				case 0:
					if (self._showTip)
					{
						num = 1;
						break;
					}
					goto case 8;
				case 10:
					self._retrytimes += 1;
					Log.Info((string)(ZString.Concat((string)("[Reconnector] 手动重连第 "), (self._retrytimes), (string)(" 次"))));
					((GCloudConnection)(self._conn)).Connect(((self._IgMSDKLogin ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 14:
					((Reconnector)(self))._EndReconnect((1));
					return;
				case 1:
					if (self._retrytimes == 0)
					{
						num = 3;
						break;
					}
					goto case 8;
				case 11:
					num = ((!((GCloudConnection)(self._conn)).IsConnected) ? 5 : 7);
					break;
				case 9:
					num = ((self._retrytimes < self._maxretrytimes) ? 2 : 13);
					break;
				case 13:
					Log.Warning((string)(ZString.Concat((string)("[Reconnector] 重连次数已达上限("), (self._maxretrytimes), (string)("次)，结束重连"))));
					((Reconnector)(self))._EndReconnect((ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			}
		}

		public static void StopReconnect(this Reconnector self)
		{
			int num = 5;
			IReconnectorFeedback reconnectorFeedback2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IReconnectorFeedback)(reconnectorFeedback2)).OnReconnectStopped((Reconnector)(self));
					goto case 1;
				case 2:
				{
					IReconnectorFeedback reconnectorFeedback = ((Reconnector)(self)).Feedback;
					if (reconnectorFeedback == null)
					{
						reconnectorFeedback2 = reconnectorFeedback;
						num = 1;
					}
					else
					{
						reconnectorFeedback2 = reconnectorFeedback;
						num = 0;
					}
					break;
				}
				case 3:
					((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_UnityUpdate>)(new Action<Evt_UnityUpdate>(self._OnTimeupdate)));
					self._isWaiting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0095;
				case 1:
					num = 4;
					break;
				default:
					ReconnectorSystem.UnregisterConnectionCallbacks((Reconnector)(self));
					self._conn = null;
					if (self._isWaiting)
					{
						num = 3;
						break;
					}
					goto IL_0095;
				case 4:
					{
						self._retrytimes = ExprUtility.Multiply((-1691519837), (0));
						self._callBack = null;
						return;
					}
					IL_0095:
					num = 2;
					break;
				}
			}
		}

		public static void CancelReconnect(this Reconnector self)
		{
			int num = 1;
			Action<int> action = default;
			int endReconnCode = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(endReconnCode);
					return;
				}
				Action<int> callBack = self._callBack;
				endReconnCode = self._endReconnCode;
				((Reconnector)(self)).StopReconnect();
				if (callBack == null)
				{
					action = callBack;
					num = 0;
				}
				else
				{
					action = callBack;
					num = 2;
				}
			}
		}

		public static bool IsReconnecting(this Reconnector self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return self._callBack != null;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((self._conn == null) ? 1 : 2);
			}
		}
	}
}
