namespace VGame.FunctionView
{
	public static class BattleInfoToScreenViewSystem
	{
		[Event(SceneType.Current)]
		public class Evt_InitLogShowrOnGUIEvent : AEvent<Evt_InitLogShowrOnGUI>
		{
			protected unsafe override void Run(Scene scene, Evt_InitLogShowrOnGUI argv)
			{
				int num = 4;
				CameraComponent cameraComponent2 = default;
				Camera camera = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 7:
						obj2 = ((CameraComponent)(cameraComponent2)).GetMainCamera();
						goto IL_0139;
					case 3:
						if (((UnityEngine.Component)(camera)).TryGetComponent(out battleCameraBrain))
						{
							num = 5;
							break;
						}
						goto IL_0031;
					case 6:
						camera = (Camera)obj;
						if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0031;
					case 5:
						((UnityEvent<ICinemachineCamera, ICinemachineCamera>)(battleCameraBrain.m_CameraActivatedEvent)).AddListener((UnityAction<ICinemachineCamera, ICinemachineCamera>)(new UnityAction<ICinemachineCamera, ICinemachineCamera>(OnCameraActivated)));
						goto IL_0031;
					case 1:
						obj2 = null;
						goto IL_0139;
					case 2:
					{
						CameraComponent cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
						if (cameraComponent == null)
						{
							cameraComponent2 = cameraComponent;
							num = 1;
						}
						else
						{
							cameraComponent2 = cameraComponent;
							num = 7;
						}
						break;
					}
					default:
						BattleInfoToScreenViewSystem.Release();
						battleScene = scene;
						current = new BattleInfoToScreen();
						((BattleInfoToScreen)(current)).OnEnable();
						((BattleInfoToScreen)(current)).SetEnable((((byte)(0))) != 0);
						if (GameOptions.EnableDebug)
						{
							num = 2;
							break;
						}
						goto IL_0031;
					case 0:
						{
							BattleInfoToScreenViewSystem.Hook();
							return;
						}
						IL_0139:
						obj = obj2;
						num = 6;
						break;
						IL_0031:
						num = 0;
						break;
					}
				}
			}
		}

		[Event(SceneType.Current)]
		public class Evt_UnInitLogShowrOnGUIEvent : AEvent<Evt_UnInitLogShowrOnGUI>
		{
			protected override void Run(Scene scene, Evt_UnInitLogShowrOnGUI argv)
			{
				BattleInfoToScreenViewSystem.Release();
			}
		}

		private static BattleInfoToScreen current;

		private static Scene battleScene;

		private static bool guiHooked;

		private static readonly OnGuiTransponder.ShowLogToScreenDelegate onGui = Draw;

		private static readonly List<string> showLines = new List<string>(20);

		private static CinemachineBrain battleCameraBrain;

		public static BattleInfoToScreen Current => current;

		public static string CameraSwitchText { get; private set; }

		private static void OnCameraActivated(ICinemachineCamera incoming, ICinemachineCamera outgoing)
		{
			if (incoming == null)
			{
				return;
			}
			int num = 3;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 4:
					text = "机位：" + ((ICinemachineCamera)(incoming)).Name;
					goto IL_00b1;
				case 0:
					text = "机位：" + ((ICinemachineCamera)(outgoing)).Name + " → " + ((ICinemachineCamera)(incoming)).Name;
					goto IL_00b1;
				default:
					if (((ICinemachineCamera)(incoming)).IsValid)
					{
						if (outgoing != null)
						{
							num = 2;
							break;
						}
						goto IL_0092;
					}
					return;
				case 2:
					if (((ICinemachineCamera)(outgoing)).IsValid)
					{
						num = 0;
						break;
					}
					goto IL_0092;
				case 1:
					{
						BattleInfoToScreenViewSystem.CameraSwitchText = (string)(obj);
						return;
					}
					IL_00b1:
					obj = text;
					num = 1;
					break;
					IL_0092:
					num = 4;
					break;
				}
			}
		}

		public static void SwitchLogEnable()
		{
			if (current != null)
			{
				switch (0)
				{
				}
				((BattleInfoToScreen)(current)).SwitchMode();
			}
		}

		private static void Hook()
		{
			if (guiHooked)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((OnGuiTransponder)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance)).ShowLogToScreenEvent += (OnGuiTransponder.ShowLogToScreenDelegate)(onGui);
					guiHooked = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		private static void Unhook()
		{
			if (!guiHooked)
			{
				return;
			}
						goto __obf_state_64_default;
			__obf_state_64_1:
				((OnGuiTransponder)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance)).ShowLogToScreenEvent -= (OnGuiTransponder.ShowLogToScreenDelegate)(onGui);
				goto IL_001c;
			__obf_state_64_default:
				if ((UnityEngine.Object)(UnityEngine.ResourceManagement.Util.ComponentSingleton<OnGuiTransponder>.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_64_1;
				}
				goto IL_001c;
			__obf_state_64_0:
				{
					guiHooked = (byte)(0) != 0;
					return;
				}
			IL_001c:
				goto __obf_state_64_0;


		}

		private static void Release()
		{
						goto __obf_state_65_default;
			__obf_state_65_4:
				((BattleInfoToScreen)(current)).OnDisable();
				current = null;
				goto IL_005d;
			__obf_state_65_default:
				if ((UnityEngine.Object)(battleCameraBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_65_1;
				}
				goto IL_0087;
			__obf_state_65_1:
				((UnityEvent<ICinemachineCamera, ICinemachineCamera>)(battleCameraBrain.m_CameraActivatedEvent)).RemoveListener((UnityAction<ICinemachineCamera, ICinemachineCamera>)(new UnityAction<ICinemachineCamera, ICinemachineCamera>(OnCameraActivated)));
				goto IL_0087;
			__obf_state_65_3:
				battleCameraBrain = null;
				BattleInfoToScreenViewSystem.CameraSwitchText = (string)(null);
				BattleInfoToScreenViewSystem.Unhook();
				if (current != null)
				{
					goto __obf_state_65_4;
				}
				goto IL_005d;
			__obf_state_65_0:
				{
					battleScene = null;
					showLines.Clear();
					return;
				}
			IL_005d:
				goto __obf_state_65_0;
			IL_0087:
				goto __obf_state_65_3;


		}

		private static void Draw()
		{
			int num;
			if (battleScene != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0036;
			IL_0036:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					BattleInfoToScreenViewSystem.Release();
					return;
				case 0:
					((BattleInfoToScreen)(current)).OnGUI();
					return;
				}
				if (!((Entity)(battleScene)).IsDisposed)
				{
					if (current != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			goto IL_0036;
		}

		private static BattleWorldSnapshot ReadSnapshot()
		{
			if (battleScene != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Scene scene = battleScene;
						TraceRt.ViewEnter((153555389));
						BattleWorldSnapshot result = BattleWorldView.Read((Scene)(scene));
						TraceRt.ViewExit();
						return result;
					}
					}
					if (((Entity)(battleScene)).IsDisposed)
					{
						break;
					}
					num = 1;
				}
			}
			return null;
		}

		public unsafe static void OnGUI(this BattleInfoToScreen self)
		{
			int num = 1;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = ((self.watchLines.Count > 0) ? 1 : 0);
					goto IL_017b;
				case 3:
					num3 = 0;
					goto IL_017b;
				case 2:
					((GUIStyle)(self.style)).fontSize = (TSMath.Max((10), (self.fontSize)));
					((GUIStyle)(self.style)).richText = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((GUIStyleState)(((GUIStyle)(self.style)).normal)).textColor = (new Color(1913848805, 1908845755, 1913848805, 1908845755));
					((GUIStyle)(self.style)).fontStyle = (FontStyle)(1);
					num = ((self.watchLines == null) ? 3 : 4);
					break;
				case 5:
					self.style = new GUIStyle();
					goto IL_0034;
				default:
					if (self.style == null)
					{
						num = 5;
						break;
					}
					goto IL_0034;
				case 0:
					flag = (byte)num2 != 0;
					if (!self.bEnable && !flag)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						string text;
						Rect rect;
						try
						{
							if (flag)
							{
								num = 1;
								goto IL_01a0;
							}
							goto IL_02ae;
							IL_02ae:
							num = 5;
							goto IL_01a0;
							IL_01a0:
							while (true)
							{
								switch (num)
								{
								case 3:
								{
									BattleWorldSnapshot battleWorldSnapshot = BattleInfoToScreenViewSystem.ReadSnapshot();
									BattleInfoToScreenViewSystem.AppendHeader(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleInfoToScreen)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
									BattleInfoToScreenViewSystem.AppendBattleInfo(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleWorldSnapshot)(battleWorldSnapshot));
									BattleInfoToScreenViewSystem.AppendFiltered(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (BattleInfoToScreen)(self));
									self._logStr = utf16ValueStringBuilder.ToString();
									text = self._logStr;
									rect = new Rect(-649406715, -649406715, -471787818, -686983319);
									goto end_IL_01a0;
								}
								case 5:
									num = ((!self.bEnable) ? 0 : 4);
									continue;
								case 2:
									((BattleInfoToScreen)(self)).FreshFlitterList();
									goto IL_0282;
								case 4:
									if (self.Mode == 3)
									{
										num = 2;
										continue;
									}
									goto IL_0282;
								default:
									BattleInfoToScreenViewSystem.AppendWatch(ref *(Utf16ValueStringBuilder*)((UIntPtr)(&utf16ValueStringBuilder)), (List<string>)(self.watchLines));
									break;
								case 0:
									{
										text = utf16ValueStringBuilder.ToString();
										rect = new Rect(-649406715, -649406715, -471787818, -471787818);
										goto end_IL_01a0;
									}
									IL_0282:
									num = 3;
									continue;
								}
								goto IL_02ae;
								continue;
								end_IL_01a0:
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						GUI.matrix = (Matrix4x4.TRS((Vector3.zero), (Quaternion.identity), (new Vector3(1908845755, 1908845755, 1908845755))));
						GUI.Label((rect), (string)(text), (GUIStyle)(self.style));
						return;
					}
					IL_017b:
					num2 = num3;
					num = 0;
					break;
					IL_0034:
					num = 2;
					break;
				}
			}
		}

		private unsafe static void AppendWatch(ref Utf16ValueStringBuilder sb, List<string> lines)
		{
			int num = 2;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0057;
				default:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<color=#FFD700>"));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0057;
				case 6:
					num = ((num2 < lines.Count) ? 0 : 5);
					break;
				case 4:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(text));
					goto IL_00a7;
				case 7:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)ExprUtility.Add((-201418147), (201418157)))));
					goto IL_009c;
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						break;
					}
					goto IL_009c;
				case 3:
					text = lines[num2];
					if (text != null)
					{
						num = 4;
						break;
					}
					goto IL_00a7;
				case 5:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("</color>\n"));
						return;
					}
					IL_0057:
					num = 6;
					break;
					IL_009c:
					num = 3;
					break;
					IL_00a7:
					num = 1;
					break;
				}
			}
		}

		private unsafe static void AppendHeader(ref Utf16ValueStringBuilder sb, BattleInfoToScreen self, BattleWorldSnapshot snapshot)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(10))));
					return;
				case 4:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("] : "));
					num = ((snapshot == null) ? 0 : 3);
					break;
				case 1:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(self.ModeName));
					goto IL_0079;
				default:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(91))));
					if (self.ModeName != null)
					{
						num = 1;
						break;
					}
					goto IL_0079;
				case 3:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((BattleWorldSnapshot)(snapshot)).ScriptFrame));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(10))));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("Round "));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((BattleWorldSnapshot)(snapshot)).CurRound));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)47)));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((BattleWorldSnapshot)(snapshot)).RoundTotal));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(10))));
						return;
					}
					IL_0079:
					num = 4;
					break;
				}
			}
		}

		private unsafe static void AppendBattleInfo(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot)
		{
			int num;
			if (snapshot != null)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00ef;
			IL_00ef:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount >= 2)
					{
						num = 4;
						continue;
					}
					break;
				default:
					if (((BattleWorldSnapshot)(snapshot)).InBattle)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)ExprUtility.Xor((2107430259), (2107430211)))));
					goto IL_0033;
				case 4:
					BattleInfoToScreenViewSystem.AppendTeamLine(ref sb, (BattleWorldSnapshot)(snapshot), (0));
					BattleInfoToScreenViewSystem.AppendTeamLine(ref sb, (BattleWorldSnapshot)(snapshot), (1));
					break;
				case 5:
					BattleInfoToScreenViewSystem.AppendAttackDistance(ref sb, (BattleWorldSnapshot)(snapshot));
					goto IL_0033;
				case 1:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("Distance : "));
					if (snapshot != null)
					{
						num = 6;
						continue;
					}
					goto IL_0093;
				case 6:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount >= 2)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 3:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)ExprUtility.Add((-201418147), (201418157)))));
						return;
					}
					IL_0093:
					num = 0;
					continue;
					IL_0033:
					num = 3;
					continue;
				}
				break;
			}
			goto IL_00ef;
		}

		private unsafe static void AppendTeamLine(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int teamIndex)
		{
			int num = 1;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			ref BattleWorldTeam reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if ((result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5)).ForceBackStage) > (FP.Zero))
					{
						num = 4;
						break;
					}
					goto IL_018c;
				case 4:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<color=#c3c3c3ff>"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((num4));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("</color> "));
					goto IL_006c;
				case 7:
					num = ((num3 >= reference.MemberCount) ? 5 : 8);
					break;
				case 0:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((num4));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)32)));
					goto IL_006c;
				case 2:
					num5 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num4));
					if (num5 >= 0)
					{
						num = 9;
						break;
					}
					goto IL_018c;
				case 3:
					num2 = num4;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("<color=#ff0000ff>"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((num4));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("</color> "));
					goto IL_006c;
				case 6:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a4;
				case 8:
					num4 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
					num = ((num3 != 0) ? 2 : 3);
					break;
				default:
				{
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((teamIndex));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("Team"));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((reference.TeamId));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(" [HP:"));
					FP fP = reference.Hp;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((FP*)((nint)(&fP)))->AsInt()));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)47)));
					fP = reference.HpMax;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((FP*)((nint)(&fP)))->AsInt()));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(" AP:"));
					fP = reference.Ap;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((FP*)((nint)(&fP)))->AsInt()));
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("] : "));
					num2 = 0;
					num3 = 0;
					goto IL_00a4;
				}
				case 5:
					{
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)("    Dis:"));
						BattleInfoToScreenViewSystem.AppendOriginDistance(ref sb, (BattleWorldSnapshot)(snapshot), (num2));
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)ExprUtility.Add((-201418147), (201418157)))));
						return;
					}
					IL_018c:
					num = 0;
					break;
					IL_00a4:
					num = 7;
					break;
					IL_006c:
					num = 6;
					break;
				}
			}
		}

		private unsafe static void AppendOriginDistance(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot, int logicId)
		{
			int num;
			if (logicId != 0)
			{
				num = 2;
				goto IL_0008;
			}
			int num2 = -1;
			goto IL_008e;
			IL_0008:
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)ExprUtility.Xor((2107430259), (2107430211)))));
					return;
				case 3:
					num3 = num4;
					num = ((num3 < ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
					continue;
				case 1:
				{
					TSVector position = result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3)).Position;
					FP fP = ((TSVector*)((nint)(&position)))->magnitude;
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((FP*)((nint)(&fP)))->AsFloat()));
					return;
				}
				}
				break;
			}
			num2 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
			goto IL_008e;
			IL_008e:
			num4 = num2;
			num = 3;
			goto IL_0008;
		}

		private unsafe static void AppendAttackDistance(ref Utf16ValueStringBuilder sb, BattleWorldSnapshot snapshot)
		{
			int num = 6;
			int num8 = default;
			int num5 = default;
			int num3 = default;
			int num9 = default;
			int num2 = default;
			int num6 = default;
			while (true)
			{
				int num7;
				int num4;
				switch (num)
				{
				default:
					num8 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).TeamAt((0)).TeamId));
					num5 = ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).TeamAt((1)).TeamId));
					if (num8 != 0)
					{
						num = 7;
						break;
					}
					num7 = -1;
					goto IL_0140;
				case 7:
					num7 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num8));
					goto IL_0140;
				case 4:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(2107430259 ^ 0x7D9CD543))));
					return;
				case 3:
					num3 = num9;
					if (num2 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_00c1;
				case 2:
					num2 = num6;
					if (num5 == 0)
					{
						num4 = -1;
						goto IL_014e;
					}
					num = 0;
					break;
				case 0:
					num4 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((num5));
					goto IL_014e;
				case 5:
					if (num3 >= 0)
					{
						num = 1;
						break;
					}
					goto IL_00c1;
				case 1:
					{
						TSVector tSVector = (result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2)).Position) - (result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3)).Position);
						FP fP = ((TSVector*)((nint)(&tSVector)))->magnitude;
						((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((((FP*)((nint)(&fP)))->AsFloat()));
						return;
					}
					IL_014e:
					num9 = num4;
					num = 3;
					break;
					IL_0140:
					num6 = num7;
					num = 2;
					break;
					IL_00c1:
					num = 4;
					break;
				}
			}
		}

		private unsafe static void AppendFiltered(ref Utf16ValueStringBuilder sb, BattleInfoToScreen self)
		{
			int num = 3;
			string text = default;
			int maxLines = default;
			int num3 = default;
			int num2 = default;
			List<string> lines = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					showLines.Add(text);
					if (showLines.Count < maxLines)
					{
						break;
					}
					goto IL_0095;
				case 0:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0044;
				case 2:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((char)(((ushort)(10))));
					goto IL_004d;
				case 6:
					num2 -= 1;
					goto IL_015d;
				default:
					showLines.Clear();
					lines = self._lines;
					maxLines = self.maxLines;
					num3 = ExprUtility.Subtract((lines.Count), (1));
					goto IL_0044;
				case 8:
					num2 = showLines.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015d;
				case 9:
					text = lines[num3];
					if (BattleInfoToScreenViewSystem.PassFilter((BattleInfoToScreen)(self), (string)(text)))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sb)))->Append((string)(showLines[num2]));
					if (num2 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 5:
					if (num3 >= 0)
					{
						num = 9;
						continue;
					}
					goto IL_0095;
				case 7:
					{
						if (num2 >= 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0044:
					num = 5;
					continue;
					IL_0095:
					num = 8;
					continue;
					IL_015d:
					num = 7;
					continue;
					IL_004d:
					num = 6;
					continue;
				}
				num = 0;
			}
		}

		private static bool PassFilter(BattleInfoToScreen self, string line)
		{
			int num;
			if (line != null)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0110;
			IL_0110:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			List<string> flitterList = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0093;
				case 2:
					flitterList = self.flitterList;
					num2 = 0;
					goto IL_0093;
				case 8:
					if (line.StartsWith(text))
					{
						num = 7;
						continue;
					}
					goto IL_0080;
				case 3:
					text = flitterList[num2];
					if (text != null)
					{
						num = 8;
						continue;
					}
					goto IL_0080;
				case 7:
					return (byte)(1) != 0;
				case 6:
					num = ((num2 >= flitterList.Count) ? 1 : 3);
					continue;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0080:
					num = 0;
					continue;
					IL_0093:
					num = 6;
					continue;
				}
				if (self.flitterList != null)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0110;
		}
	}
}
