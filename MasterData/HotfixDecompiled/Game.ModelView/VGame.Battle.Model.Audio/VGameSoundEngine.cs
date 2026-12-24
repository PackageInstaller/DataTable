namespace VGame.Battle.Model.Audio
{
	public static class VGameSoundEngine
	{
		public const ulong DEFAULT_LISTENER = 0uL;

		public const string RTPC_PAN = "Realtime_Pan";

		public const string RTPC_DB = "Realtime_Volume";

		public const int RTPC_PAN_MIN = -100;

		public const int RTPC_PAN_MAX = 100;

		public const float RTPC_DB_MIN = -96f;

		public const float RTPC_DB_MAX = 48f;

		private static HashSet<ulong> RegisteredGameObjects = new HashSet<ulong>();

		private static readonly Dictionary<string, string> s_stateCache = new Dictionary<string, string>();

		private static readonly Dictionary<string, float> s_globalRtpcCache = new Dictionary<string, float>();

		public static int RegisteredGameObjectCount => ((HashSet<ulong>)(RegisteredGameObjects)).Count;

		public static bool IsInitialized()
		{
			return AkSoundEnginePINVOKE.CSharp_IsInitialized();
		}

		public static bool IsAkGameObjectRegistered(ulong instanceID)
		{
			return ((HashSet<ulong>)(RegisteredGameObjects)).Contains((instanceID));
		}

		public static AKRESULT SetDefaultListeners(params ulong[] listeners)
		{
			AKRESULT aKRESULT = (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDefaultListeners((listeners), ((uint)listeners.Length));
			WwiseLogger.Log((string)("SetDefaultListeners"), (string)(ZString.Format((string)("listeners=[{0}], result={1}"), (string)(ZString.Join((string)(","), (listeners))), (AKRESULT)((int)aKRESULT))));
			return aKRESULT;
		}

		public static AKRESULT RegisterGameObj(ulong instanceID)
		{
			int num = 3;
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					aKRESULT = VGameSoundEngine.RegisterGameObjInternal((instanceID));
					num = ((aKRESULT == (AKRESULT)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
					continue;
				case 2:
					UnityEngine.Debug.LogError((ZString.Concat((string)("RegisterGameObj "), (string)(instanceID.ToString()), (string)(" Failed"))));
					goto IL_004a;
				case 1:
					((HashSet<ulong>)(RegisteredGameObjects)).Add((instanceID));
					goto IL_004a;
				case 0:
					{
						WwiseLogger.Log((string)("RegisterGameObj"), (string)(ZString.Format((string)("instanceID={0}, result={1}"), (instanceID), (AKRESULT)((int)aKRESULT))));
						return aKRESULT;
					}
					IL_004a:
					num = 0;
					continue;
				}
				if (!AkSoundEngine.IsInitialized())
				{
					return (AKRESULT)2;
				}
				num = 4;
			}
		}

		private static AKRESULT RegisterGameObjInternal(ulong in_GameObj)
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal((in_GameObj));
		}

		public static void SetGameObjectOutputBusVolume(ulong instanceID, ulong listener, float volume)
		{
			AkSoundEnginePINVOKE.CSharp_SetGameObjectOutputBusVolume((instanceID), (listener), (volume));
			WwiseLogger.Log((string)("SetGameObjectOutputBusVolume"), (string)(ZString.Format((string)("instanceID={0}, listener={1}, volume={2}"), (instanceID), (listener), (volume))));
		}

		public static AKRESULT UnregisterGameObj(ulong instanceID)
		{
			int num = 2;
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((HashSet<ulong>)(RegisteredGameObjects)).Remove((instanceID));
					goto IL_0030;
				case 3:
					UnityEngine.Debug.LogError((ZString.Concat((string)("UnregisterGameObj "), (string)(instanceID.ToString()), (string)(" Failed"))));
					goto IL_0030;
				case 4:
					aKRESULT = VGameSoundEngine.UnregisterGameObjInternal((instanceID));
					num = ((aKRESULT == (AKRESULT)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 3);
					continue;
				case 1:
					{
						WwiseLogger.Log((string)("UnregisterGameObj"), (string)(ZString.Format((string)("instanceID={0}, result={1}"), (instanceID), (AKRESULT)((int)aKRESULT))));
						return aKRESULT;
					}
					IL_0030:
					num = 1;
					continue;
				}
				if (VGameSoundEngine.IsInitialized())
				{
					num = 4;
					continue;
				}
				return (AKRESULT)2;
			}
		}

		private static AKRESULT UnregisterGameObjInternal(ulong in_GameObj)
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterGameObjInternal((in_GameObj));
		}

		public static void ClearRegisteredGameObjects()
		{
			((HashSet<ulong>)(RegisteredGameObjects)).Clear();
		}

		public static void ReapplyCachedGlobalValues()
		{
			switch (0)
			{
			}
			Dictionary<string, string>.Enumerator enumerator = s_stateCache.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0042:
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
							goto end_IL_0031;
						}
						KeyValuePair<string, string> current = enumerator.Current;
						AkSoundEnginePINVOKE.CSharp_SetState__SWIG_1((string)(current.Key), (string)(current.Value));
						goto IL_0042;
						continue;
						end_IL_0031:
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
			}
			Dictionary<string, float>.Enumerator enumerator2 = s_globalRtpcCache.GetEnumerator();
			try
			{
				while (true)
				{
					IL_012a:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator2.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_00e2;
						}
						KeyValuePair<string, float> current2 = enumerator2.Current;
						AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_9((string)(current2.Key), (current2.Value));
						goto IL_012a;
						continue;
						end_IL_00e2:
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
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			WwiseLogger.Log((string)("ReapplyCachedGlobalValues"), (string)(ZString.Format((string)("states={0}, rtpcs={1}"), (s_stateCache.Count), (s_globalRtpcCache.Count))));
		}

		public static void SetState(string state, string value)
		{
						goto __obf_state_862_default;
			__obf_state_862_2:
				s_stateCache[state] = value;
				goto IL_0030;
			__obf_state_862_default:
				AkSoundEnginePINVOKE.CSharp_SetState__SWIG_1((string)(state), (string)(value));
				if (!string.IsNullOrEmpty(state))
				{
					goto __obf_state_862_2;
				}
				goto IL_0030;
			__obf_state_862_0:
				{
					WwiseLogger.Log((string)("SetState"), (string)(ZString.Format((string)("state={0}, value={1}"), (string)(state), (string)(value))));
					return;
				}
			IL_0030:
				goto __obf_state_862_0;


		}

		public static AKRESULT SetSwitch(string switchGroup, string switchState, ulong gameObjectId)
		{
			VGameSoundEngine.AutoRegisterAkGameObj((gameObjectId));
			AKRESULT aKRESULT = (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_1((string)(switchGroup), (string)(switchState), (gameObjectId));
			WwiseLogger.Log((string)("SetSwitch"), (string)(ZString.Format((string)("switchGroup={0}, switchState={1}, gameObjectId={2}, result={3}"), (string)(switchGroup), (string)(switchState), (gameObjectId), (AKRESULT)((int)aKRESULT))));
			return aKRESULT;
		}

		public static AKRESULT SetSwitch(uint switchGroupId, uint switchStateId, ulong gameObjectId)
		{
			VGameSoundEngine.AutoRegisterAkGameObj((gameObjectId));
			AKRESULT aKRESULT = (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_0((switchGroupId), (switchStateId), (gameObjectId));
			WwiseLogger.Log((string)("SetSwitch"), (string)(ZString.Format((string)("switchGroupId={0}, switchStateId={1}, gameObjectId={2}, result={3}"), (switchGroupId), (switchStateId), (gameObjectId), (AKRESULT)((int)aKRESULT))));
			return aKRESULT;
		}

		public static uint PostEvent(uint in_eventID, ulong instanceID)
		{
			uint num2 = default;
						goto __obf_state_863_default;
			__obf_state_863_default:
				{
					bool flag = VGameSoundEngine.AutoRegisterAkGameObj((instanceID));
					num2 = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_3((in_eventID), (instanceID));
					if (num2 != 0)
					{
						goto __obf_state_863_0;
					}
					if (flag)
					{
						goto __obf_state_863_2;
					}
					goto IL_0074;
				}
			__obf_state_863_2:
				VGameSoundEngine.UnregisterGameObj((instanceID));
				goto IL_0074;
			__obf_state_863_0:
				AkCallbackManager.SetLastAddedPlayingID((num2));
				goto IL_0074;
			__obf_state_863_1:
				{
					WwiseLogger.Log((string)("PostEvent"), (string)(ZString.Format((string)("eventID={0}, instanceID={1}, playingID={2}"), (in_eventID), (instanceID), (num2))));
					return num2;
				}
			IL_0074:
				goto __obf_state_863_1;


		}

		public static uint PostEvent(string in_eventName, ulong instanceID)
		{
			uint num2 = default;
						goto __obf_state_864_default;
			__obf_state_864_1:
				VGameSoundEngine.UnregisterGameObj((instanceID));
				goto IL_002c;
			__obf_state_864_default:
				{
					bool flag = VGameSoundEngine.AutoRegisterAkGameObj((instanceID));
					num2 = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_7((string)(in_eventName), (instanceID));
					if (num2 == 0)
					{
						if (flag)
						{
							goto __obf_state_864_1;
						}
						goto IL_002c;
					}
					goto __obf_state_864_0;
				}
			__obf_state_864_0:
				AkCallbackManager.SetLastAddedPlayingID((num2));
				goto IL_002c;
			__obf_state_864_3:
				{
					WwiseLogger.Log((string)("PostEvent"), (string)(ZString.Format((string)("eventName={0}, instanceID={1}, playingID={2}"), (string)(in_eventName), (instanceID), (num2))));
					return num2;
				}
			IL_002c:
				goto __obf_state_864_3;


		}

		public unsafe static uint PostEvent(uint in_eventID, ulong instanceID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
		{
			int num = 1;
			int num11 = default;
			long num13 = default;
			int num15 = default;
			IntPtr intPtr3 = default;
			int hashCode = default;
			uint num2 = default;
			int num18 = default;
			long num17 = default;
			int num16 = default;
			IntPtr intPtr6 = default;
			IntPtr intPtr5 = default;
			bool flag = default;
			int num4 = default;
			long num6 = default;
			int num8 = default;
			int num20 = default;
			long num22 = default;
			int num24 = default;
			IntPtr intPtr8 = default;
			while (true)
			{
				int num10;
				long num12;
				int num14;
				IntPtr intPtr2;
				IntPtr intPtr4;
				int num3;
				long num5;
				int num7;
				IntPtr intPtr;
				switch (num)
				{
				case 5:
					num10 = num11;
					num12 = num13;
					num14 = num15;
					intPtr2 = intPtr3;
					intPtr4 = (IntPtr)hashCode;
					goto IL_0196;
				case 2:
					num10 = num11;
					num12 = num13;
					num14 = num15;
					intPtr2 = intPtr3;
					intPtr4 = (IntPtr)(0);
					goto IL_0196;
				case 8:
					num2 = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_2(((uint)num18), ((ulong)num17), ((uint)num16), (intPtr6), (intPtr5));
					if (num2 != 0)
					{
						num = 9;
						break;
					}
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_010d;
				case 3:
					VGameSoundEngine.UnregisterGameObj((instanceID));
					goto IL_010d;
				case 9:
					AkCallbackManager.SetLastAddedPlayingID((num2));
					goto IL_010d;
				case 0:
					num3 = num4;
					num5 = num6;
					num7 = num8;
					intPtr = (IntPtr)(0);
					goto IL_015d;
				case 4:
				{
					int num19 = num20;
					long num21 = num22;
					int num23 = num24;
					IntPtr intPtr7 = intPtr8;
					if (hashCode == 0)
					{
						intPtr3 = intPtr7;
						num15 = num23;
						num13 = num21;
						num11 = num19;
						num = 2;
					}
					else
					{
						intPtr3 = intPtr7;
						num15 = num23;
						num13 = num21;
						num11 = num19;
						num = 5;
					}
					break;
				}
				default:
				{
					flag = VGameSoundEngine.AutoRegisterAkGameObj((instanceID));
					hashCode = AkCallbackManager.EventCallbackPackage.Create((AkCallbackManager.EventCallback)(in_pfnCallback), (in_pCookie), ref *(uint*)((UIntPtr)(&in_uFlags))).GetHashCode();
					uint num9 = in_uFlags;
					if (in_uFlags == 0)
					{
						num8 = (int)num9;
						num6 = (long)instanceID;
						num4 = (int)in_eventID;
						num = 0;
					}
					else
					{
						num8 = (int)num9;
						num6 = (long)instanceID;
						num4 = (int)in_eventID;
						num = 6;
					}
					break;
				}
				case 6:
					num3 = num4;
					num5 = num6;
					num7 = num8;
					intPtr = (IntPtr)(1);
					goto IL_015d;
				case 7:
					{
						WwiseLogger.Log((string)("PostEvent(callback)"), (string)(ZString.Format((string)("eventID={0}, instanceID={1}, flags={2}, playingID={3}"), (in_eventID), (instanceID), (in_uFlags), (num2))));
						return num2;
					}
					IL_0196:
					intPtr5 = intPtr4;
					intPtr6 = intPtr2;
					num16 = num14;
					num17 = num12;
					num18 = num10;
					num = 8;
					break;
					IL_010d:
					num = 7;
					break;
					IL_015d:
					intPtr8 = intPtr;
					num24 = num7;
					num22 = num5;
					num20 = num3;
					num = 4;
					break;
				}
			}
		}

		public unsafe static uint PostEvent(string in_eventName, ulong instanceID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
		{
			int num = 2;
			uint num2 = default;
			object obj5 = default;
			long num12 = default;
			int num13 = default;
			IntPtr intPtr5 = default;
			IntPtr intPtr6 = default;
			bool flag = default;
			object obj6 = default;
			long num15 = default;
			int num14 = default;
			IntPtr intPtr7 = default;
			int hashCode = default;
			IntPtr intPtr2 = default;
			int num6 = default;
			long num4 = default;
			object obj2 = default;
			object obj4 = default;
			long num8 = default;
			int num10 = default;
			while (true)
			{
				object obj3;
				long num7;
				int num9;
				IntPtr intPtr4;
				object obj;
				long num3;
				int num5;
				IntPtr intPtr;
				IntPtr intPtr3;
				switch (num)
				{
				case 9:
					VGameSoundEngine.UnregisterGameObj((instanceID));
					goto IL_00c9;
				case 3:
					num2 = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_6((string)(obj5), ((ulong)num12), ((uint)num13), (intPtr5), (intPtr6));
					if (num2 != 0)
					{
						num = 1;
						break;
					}
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_00c9;
				case 7:
				{
					object obj7 = obj6;
					long num16 = num15;
					int num17 = num14;
					IntPtr intPtr8 = intPtr7;
					if (hashCode == 0)
					{
						intPtr2 = intPtr8;
						num6 = num17;
						num4 = num16;
						obj2 = obj7;
						num = 5;
					}
					else
					{
						intPtr2 = intPtr8;
						num6 = num17;
						num4 = num16;
						obj2 = obj7;
						num = 0;
					}
					break;
				}
				case 8:
					obj3 = obj4;
					num7 = num8;
					num9 = num10;
					intPtr4 = (IntPtr)(0);
					goto IL_015d;
				case 1:
					AkCallbackManager.SetLastAddedPlayingID((num2));
					goto IL_00c9;
				case 5:
					obj = obj2;
					num3 = num4;
					num5 = num6;
					intPtr = intPtr2;
					intPtr3 = (IntPtr)(0);
					goto IL_0196;
				default:
				{
					flag = VGameSoundEngine.AutoRegisterAkGameObj((instanceID));
					hashCode = AkCallbackManager.EventCallbackPackage.Create((AkCallbackManager.EventCallback)(in_pfnCallback), (in_pCookie), ref *(uint*)((UIntPtr)(&in_uFlags))).GetHashCode();
					uint num11 = in_uFlags;
					if (in_uFlags == 0)
					{
						num10 = (int)num11;
						num8 = (long)instanceID;
						obj4 = in_eventName;
						num = 8;
					}
					else
					{
						num10 = (int)num11;
						num8 = (long)instanceID;
						obj4 = in_eventName;
						num = 4;
					}
					break;
				}
				case 4:
					obj3 = obj4;
					num7 = num8;
					num9 = num10;
					intPtr4 = (IntPtr)(1);
					goto IL_015d;
				case 0:
					obj = obj2;
					num3 = num4;
					num5 = num6;
					intPtr = intPtr2;
					intPtr3 = (IntPtr)hashCode;
					goto IL_0196;
				case 6:
					{
						WwiseLogger.Log((string)("PostEvent(callback)"), (string)(ZString.Format((string)("eventName={0}, instanceID={1}, flags={2}, playingID={3}"), (string)(in_eventName), (instanceID), (in_uFlags), (num2))));
						return num2;
					}
					IL_00c9:
					num = 6;
					break;
					IL_0196:
					intPtr6 = intPtr3;
					intPtr5 = intPtr;
					num13 = num5;
					num12 = num3;
					obj5 = obj;
					num = 3;
					break;
					IL_015d:
					intPtr7 = intPtr4;
					num14 = num9;
					num15 = num7;
					obj6 = obj3;
					num = 7;
					break;
				}
			}
		}

		public static void PausePlayingID(uint playingID, int fadeout = 0)
		{
			AkSoundEngine.ExecuteActionOnPlayingID((AkActionOnEventType)(1), (playingID), (fadeout), (AkCurveInterpolation)(ExprUtility.Add((2018297415), (-2018297411))));
		}

		public static void ResumPlayingID(uint playingID, int fadein = 0)
		{
			AkSoundEngine.ExecuteActionOnPlayingID((AkActionOnEventType)(2), (playingID), (fadein), (AkCurveInterpolation)(4));
		}

		public static bool PauseEvent(string eventName, ulong instanceID, int fadeout)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = (string.IsNullOrEmpty(eventName) ? 0 : 2);
					break;
				case 2:
				{
					bool flag = VGameSoundEngine.PauseEvent((AkSoundEngine.GetIDFromString((string)(eventName))), (instanceID), (fadeout));
					WwiseLogger.Log((string)("PauseEvent"), (string)(ZString.Format((string)("eventName={0}, instanceID={1}, fadeout={2}, result={3}"), (string)(eventName), (instanceID), (fadeout), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					return flag;
				}
				}
			}
		}

		public static bool PauseEvent(uint eventID, ulong instanceID, int fadeout)
		{
			bool flag = (1) == AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_1((eventID), (1), (instanceID), (fadeout * (1000)), (ExprUtility.Xor((-2097817526), (-2097817525))));
			WwiseLogger.Log((string)("PauseEvent"), (string)(ZString.Format((string)("eventID={0}, instanceID={1}, fadeout={2}, result={3}"), (eventID), (instanceID), (fadeout), ((flag ? ((byte)1) : ((byte)0))) != 0)));
			return flag;
		}

		public static bool ResumeEvent(string eventName, ulong instanceID, int fadeout)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(eventName)) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
				{
					bool flag = VGameSoundEngine.ResumeEvent((AkSoundEngine.GetIDFromString((string)(eventName))), (instanceID), (fadeout));
					WwiseLogger.Log((string)("ResumeEvent"), (string)(ZString.Format((string)("eventName={0}, instanceID={1}, fadeout={2}, result={3}"), (string)(eventName), (instanceID), (fadeout), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					return flag;
				}
				}
			}
		}

		public static bool ResumeEvent(uint eventID, ulong instanceID, int fadeout)
		{
			bool flag = (1) == AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_1((eventID), (2), (instanceID), (fadeout * (1000)), (1));
			WwiseLogger.Log((string)("ResumeEvent"), (string)(ZString.Format((string)("eventID={0}, instanceID={1}, fadeout={2}, result={3}"), (eventID), (instanceID), (fadeout), ((flag ? ((byte)1) : ((byte)0))) != 0)));
			return flag;
		}

		private static bool AutoRegisterAkGameObj(ulong instanceID)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (VGameSoundEngine.IsAkGameObjectRegistered((instanceID)) ? 0 : 1);
					break;
				case 1:
					VGameSoundEngine.RegisterGameObj((instanceID));
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static void SetRtpcValue(string rtpc, float value)
		{
						goto __obf_state_865_default;
			__obf_state_865_default:
				AkSoundEngine.SetRTPCValue((string)(rtpc), (value));
				if (!string.IsNullOrEmpty(rtpc))
				{
					goto __obf_state_865_2;
				}
				goto IL_002a;
			__obf_state_865_2:
				s_globalRtpcCache[rtpc] = value;
				goto IL_002a;
			__obf_state_865_0:
				{
					WwiseLogger.Log((string)("SetRtpcValue"), (string)(ZString.Format((string)("rtpc={0}, value={1}"), (string)(rtpc), (value))));
					return;
				}
			IL_002a:
				goto __obf_state_865_0;


		}

		public static void SetRtpcValue(string rtpc, float value, ulong instanceID)
		{
			AkSoundEngine.SetRTPCValue((string)(rtpc), (value), (instanceID));
			WwiseLogger.Log((string)("SetRtpcValue"), (string)(ZString.Format((string)("rtpc={0}, value={1}, instanceID={2}"), (string)(rtpc), (value), (instanceID))));
		}

		public static void ResetRtpcValue(string rtpc, ulong instanceID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!VGameSoundEngine.IsInitialized())
					{
						return;
					}
					break;
				case 0:
				{
					AKRESULT aKRESULT = AkSoundEngine.ResetRTPCValue((string)(rtpc), (instanceID));
					WwiseLogger.Log((string)("ResetRtpcValue"), (string)(ZString.Format((string)("rtpc={0}, instanceID={1}, result={2}"), (string)(rtpc), (instanceID), (AKRESULT)((int)aKRESULT))));
					return;
				}
				}
				num = 0;
			}
		}

		public static void StopAll()
		{
			AkSoundEnginePINVOKE.CSharp_StopAll__SWIG_1();
			WwiseLogger.Log((string)("StopAll"), (string)(""));
		}

		public unsafe static bool GetSourcePlayPosition(uint playingID, out int positionMs, bool extrapolate = true)
		{
			int num = 3;
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					aKRESULT = (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourcePlayPosition__SWIG_0((playingID), out positionMs, ((extrapolate ? ((byte)1) : ((byte)0))) != 0);
					num = ((aKRESULT != (AKRESULT)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					positionMs = ExprUtility.Multiply((-1691519837), (0));
					num = ((playingID == 0) ? 2 : 1);
					break;
				case 0:
					positionMs = 0;
					WwiseLogger.Log((string)("GetSourcePlayPosition"), (string)(ZString.Format((string)("playingID={0}, result={1}"), (playingID), (AKRESULT)((int)aKRESULT))));
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static void SeekToPercent(string eventName, ulong instanceID, float percent, uint playingID)
		{
			AKRESULT aKRESULT = AkSoundEngine.SeekOnEvent((string)(eventName), (instanceID), (percent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (playingID));
			WwiseLogger.Log((string)("SeekOnEvent"), (string)(ZString.Format((string)("eventName={0}, instanceID={1}, percent={2}, playingID={3}, result={4}"), (string)(eventName), (instanceID), (percent), (playingID), (AKRESULT)((int)aKRESULT))));
		}

		public static void SeekToMs(string eventName, ulong instanceID, int ms, uint playingID)
		{
			AKRESULT aKRESULT = AkSoundEngine.SeekOnEvent((string)(eventName), (instanceID), (ms), (((byte)(0))) != 0, (playingID));
			WwiseLogger.Log((string)("SeekOnEvent"), (string)(ZString.Format((string)("eventName={0}, instanceID={1}, ms={2}, playingID={3}, result={4}"), (string)(eventName), (instanceID), (ms), (playingID), (AKRESULT)((int)aKRESULT))));
		}

		public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
		{
			AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_0((in_playingID), (in_uTransitionDuration), ((int)in_eFadeCurve));
			WwiseLogger.Log((string)("StopPlayingID"), (string)(ZString.Format((string)("playingID={0}, transition={1}, curve={2}"), (in_playingID), (in_uTransitionDuration), (AkCurveInterpolation)((int)in_eFadeCurve))));
		}

		public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration)
		{
			AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_1((in_playingID), (in_uTransitionDuration));
			WwiseLogger.Log((string)("StopPlayingID"), (string)(ZString.Format((string)("playingID={0}, transition={1}"), (in_playingID), (in_uTransitionDuration))));
		}

		public static void StopPlayingID(uint in_playingID)
		{
			AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_2((in_playingID));
			WwiseLogger.Log((string)("StopPlayingID"), (string)(ZString.Format((string)("playingID={0}"), (in_playingID))));
		}

		public static AKRESULT SetObjectPosition(ulong instanceID, Vector3 pos, Vector3 front, Vector3 top)
		{
			return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition((instanceID), (pos), (front), (top));
		}
	}
}
