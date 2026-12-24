namespace VGame.FunctionView
{
	[FriendOf(typeof(InputComponent))]
	public static class UIController
	{
		public static Vector2 Move;

		public static Vector2 RightStickMove;

		public static Action<bool> OnStart;

		private static readonly List<Dictionary<int, UIInputInfo>> UIInputStack = new List<Dictionary<int, UIInputInfo>>();

		public static NonUIInputMap CurrentNonUIMap = new NonUIInputMap();

		public static bool modalMode;

		public static Dictionary<int, UIInputInfo> modalInput;

		public static bool _uiM_isUIode;

		public static bool _enable;

		public static void Enable()
		{
			_enable = (byte)(1) != 0;
		}

		public static void Disable()
		{
			_enable = (byte)(0) != 0;
		}

		public static void SimulateStart(bool val)
		{
			int num = 0;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(val);
					return;
				}
				Action<bool> onStart = OnStart;
				if (onStart == null)
				{
					action = onStart;
					num = 1;
				}
				else
				{
					action = onStart;
					num = 2;
				}
			}
		}

		public static void Init()
		{
		}

		public static void RegistEvent(InputComponent input)
		{
			input.OnUIInput = OnUIInput;
			input.OnInput = OnInput;
		}

		private unsafe static void OnInput(InputAction.CallbackContext context)
		{
			int num = 26;
			string text = default;
			uint num2 = default;
			System.Action action7 = default;
			System.Action action5 = default;
			System.Action action4 = default;
			System.Action action2 = default;
			System.Action action3 = default;
			Action<int> action6 = default;
			int obj = default;
			System.Action action8 = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 11;
						break;
					}
					return;
				case 43:
					if (!(text == "DDown"))
					{
						return;
					}
					num = 29;
					break;
				case 13:
					if (!(text == "DUp"))
					{
						return;
					}
					num = 39;
					break;
				case 44:
					num = ((num2 > (uint)-1815780655) ? 28 : 45);
					break;
				case 22:
					if (!(text == "ReloadUI"))
					{
						return;
					}
					num = 19;
					break;
				case 15:
				{
					System.Action down = CurrentNonUIMap.Down;
					if (down == null)
					{
						action7 = down;
						num = 12;
					}
					else
					{
						action7 = down;
						num = 34;
					}
					break;
				}
				case 18:
					num = ((num2 != (uint)601901783) ? 30 : 24);
					break;
				case 28:
					num = ((num2 == (uint)-1356614006) ? 47 : 0);
					break;
				case 5:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 37;
						break;
					}
					return;
				case 11:
				{
					System.Action right = CurrentNonUIMap.Right;
					if (right == null)
					{
						action5 = right;
						num = 16;
					}
					else
					{
						action5 = right;
						num = 32;
					}
					break;
				}
				case 3:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 41;
						break;
					}
					return;
				case 0:
					if (num2 != (uint)(-25770423 ^ 0xA2CC97F))
					{
						return;
					}
					num = 22;
					break;
				case 1:
					return;
				case 32:
					action5();
					return;
				case 9:
					return;
				case 41:
				{
					System.Action l = CurrentNonUIMap.L2;
					if (l == null)
					{
						action4 = l;
						num = 9;
					}
					else
					{
						action4 = l;
						num = 10;
					}
					break;
				}
				case 12:
					return;
				case 47:
					if (!(text == "DLeft"))
					{
						return;
					}
					num = 5;
					break;
				case 35:
					return;
				case 33:
					if (text == "L2")
					{
						num = 3;
						break;
					}
					return;
				case 21:
					return;
				case 37:
				{
					System.Action left = CurrentNonUIMap.Left;
					if (left == null)
					{
						action2 = left;
						num = 21;
					}
					else
					{
						action2 = left;
						num = 40;
					}
					break;
				}
				case 16:
					return;
				case 23:
					if (num2 != (uint)-1815780655)
					{
						return;
					}
					num = 38;
					break;
				case 39:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 42;
						break;
					}
					return;
				default:
					text = ((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name;
					if (text.StartsWith("Quick_"))
					{
						num = 4;
						break;
					}
					goto IL_0434;
				case 2:
				{
					System.Action showTerminal = CurrentNonUIMap.ShowTerminal;
					if (showTerminal == null)
					{
						action3 = showTerminal;
						num = 14;
					}
					else
					{
						action3 = showTerminal;
						num = 25;
					}
					break;
				}
				case 7:
					action6(obj);
					return;
				case 46:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 2;
						break;
					}
					return;
				case 45:
					num = ((num2 == (uint)(2022564975)) ? 43 : 23);
					break;
				case 48:
					return;
				case 24:
					if (!(text == "DRight"))
					{
						return;
					}
					num = 6;
					break;
				case 36:
				{
					System.Action reloadUI = CurrentNonUIMap.ReloadUI;
					if (reloadUI == null)
					{
						action8 = reloadUI;
						num = 35;
					}
					else
					{
						action8 = reloadUI;
						num = 27;
					}
					break;
				}
				case 38:
					if (!(text == "Terminal"))
					{
						return;
					}
					num = 46;
					break;
				case 8:
					num2 = <PrivateImplementationDetails>.ComputeStringHash((string)(text));
					num = ((num2 > (uint)937939942) ? 44 : 31);
					break;
				case 31:
					num = ((num2 != (uint)(383896283)) ? 18 : 33);
					break;
				case 27:
					action8();
					return;
				case 34:
					action7();
					return;
				case 14:
					return;
				case 17:
				{
					obj = ExprUtility.Subtract((text[6]), (ExprUtility.Xor((2107430259), (2107430211))));
					Action<int> quick = CurrentNonUIMap.Quick;
					if (quick == null)
					{
						action6 = quick;
						num = 1;
					}
					else
					{
						action6 = quick;
						num = 7;
					}
					break;
				}
				case 29:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 15;
						break;
					}
					return;
				case 4:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 17;
						break;
					}
					goto IL_0434;
				case 10:
					action4();
					return;
				case 42:
				{
					System.Action up = CurrentNonUIMap.Up;
					if (up == null)
					{
						action = up;
						num = 48;
					}
					else
					{
						action = up;
						num = 20;
					}
					break;
				}
				case 25:
					action3();
					return;
				case 40:
					action2();
					return;
				case 20:
					action();
					return;
				case 19:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 36;
						break;
					}
					return;
				case 30:
					{
						if (num2 != (uint)937939942)
						{
							return;
						}
						num = 13;
						break;
					}
					IL_0434:
					num = 8;
					break;
				}
			}
		}

		private static void OnUIInput(InputComponent inputComponent, InputAction.CallbackContext ctx, int actId, float v1, float v2)
		{
			if (!_enable)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			int num3 = default;
			Action<bool> action2 = default;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num = ((v1 > -300083321) ? 50 : 21);
					continue;
				case 49:
					action2((byte)(0) != 0);
					return;
				case 24:
					num = ((!(v2 > -300083321)) ? 22 : 46);
					continue;
				case 42:
					num = (((double)v1 < -717048170) ? 39 : 31);
					continue;
				case 50:
					num2 = 1;
					goto IL_01e1;
				case 5:
					UIController.ProcessUIINputByStack((6), (1913848805), (1913848805), (0), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 13:
					num = (((double)v2 < -717048170) ? 41 : 14);
					continue;
				case 10:
					UIController.ProcessUIINputByStack((20), (1913848805), (1913848805), (0), (0));
					return;
				case 31:
					num = ((!((double)v2 > 1910159818)) ? 48 : 37);
					continue;
				case 2:
					UIController.ProcessUIINputByStack((17), (1913848805), (1913848805), (0), (0));
					return;
				case 19:
					if (!UIController.ProcessUIINputByStack((9), (1913848805), (1913848805), (0), (0)))
					{
						num = 40;
						continue;
					}
					return;
				case 39:
					UIController.ProcessUIINputByStack((ExprUtility.Add((1343776737), (-1343776723))), (1913848805), (1913848805), (0), (0));
					return;
				case 9:
					UIController.ProcessUIINputByStack((ExprUtility.Multiply((-1691519837), (0))), (1913848805), (1913848805), (0), (0));
					return;
				case 16:
					return;
				case 21:
					if (v1 < 302435839)
					{
						num2 = -1;
					}
					goto IL_01e1;
				case 7:
					num = ((!((double)v1 < -717048170)) ? 15 : 18);
					continue;
				case 35:
					Move = new Vector2(v1, v2);
					num = (((double)v1 > 1910159818) ? 25 : 42);
					continue;
				case 11:
				{
					Action<bool> onStart = OnStart;
					if (onStart == null)
					{
						action = onStart;
						num = 34;
					}
					else
					{
						action = onStart;
						num = 3;
					}
					continue;
				}
				case 41:
					UIController.ProcessUIINputByStack((3), (1913848805), (1913848805), (0), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 37:
					UIController.ProcessUIINputByStack((16), (1913848805), (1913848805), (ExprUtility.Multiply((-1691519837), (0))), (0));
					return;
				case 27:
					num = ((v1 != 1913848805) ? 30 : 28);
					continue;
				case 23:
					num = (((double)v2 > 1910159818) ? 38 : 13);
					continue;
				case 45:
					num = ((!((double)v2 < -717048170)) ? 4 : 33);
					continue;
				case 38:
					UIController.ProcessUIINputByStack((2), (1913848805), (1913848805), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 22:
					if (v2 < 302435839)
					{
						num3 = -1;
					}
					goto IL_04ac;
				case 51:
					UIController.ResetNavigationCD((16));
					UIController.ResetNavigationCD((17));
					UIController.ResetNavigationCD((14));
					UIController.ResetNavigationCD((0x7FE0CA88 ^ 2145438343));
					return;
				case 36:
					UIController.ProcessUIINputByStack((1), (1913848805), (1913848805), (ExprUtility.Multiply((-1691519837), (0))), (0));
					return;
				case 32:
					UIController.ProcessUIINputByStack((4), (1913848805), (1913848805), (0), (0));
					return;
				case 14:
					UIController.ResetNavigationCD((2));
					UIController.ResetNavigationCD((3));
					UIController.ResetNavigationCD((0));
					UIController.ResetNavigationCD((1));
					return;
				case 46:
					num3 = 1;
					goto IL_04ac;
				case 4:
					UIController.ResetNavigationCD((20));
					UIController.ResetNavigationCD((21));
					UIController.ResetNavigationCD((18));
					UIController.ResetNavigationCD((19));
					return;
				case 48:
					num = ((!((double)v2 < -717048170)) ? 51 : 2);
					continue;
				case 26:
					UIController.ProcessUIINputByStack((ExprUtility.Add((-603827156), (603827175))), (1913848805), (1913848805), (0), (0));
					return;
				case 28:
					if (!UIController.ProcessUIINputByStack((ExprUtility.Xor((-2121671537), (-2121671549))), (1913848805), (1913848805), (0), (0)))
					{
						num = 11;
						continue;
					}
					return;
				case 20:
					UIController.ProcessUIINputByStack((5), (1913848805), (1913848805), (0), (0));
					return;
				case 12:
					UIController.ProcessUIINputByStack((8), (1913848805), (1913848805), (0), (0));
					return;
				case 29:
					num = ((!((double)v1 > 1910159818)) ? 7 : 26);
					continue;
				case 18:
					UIController.ProcessUIINputByStack((18), (1913848805), (1913848805), (ExprUtility.Multiply((-1691519837), (0))), (0));
					return;
				case 3:
					action((byte)(1) != 0);
					return;
				case 43:
					num = ((!((double)v1 < -717048170)) ? 23 : 9);
					continue;
				case 44:
					UIController.ProcessUIINputByStack((10), (1913848805), (1913848805), (0), (0));
					return;
				case 34:
					return;
				case 17:
					RightStickMove = new Vector2(v1, v2);
					return;
				case 30:
				{
					Action<bool> onStart2 = OnStart;
					if (onStart2 == null)
					{
						action2 = onStart2;
						num = 16;
					}
					else
					{
						action2 = onStart2;
						num = 49;
					}
					continue;
				}
				case 6:
					UIController.ProcessUIINputByStack((13), (v1), (v2), (num2), (num3));
					num = (((double)v1 > 1910159818) ? 36 : 43);
					continue;
				case 15:
					num = (((double)v2 > 1910159818) ? 10 : 45);
					continue;
				case 1:
					UIController.ProcessUIINputByStack((7), (1913848805), (1913848805), (0), (0));
					return;
				case 33:
					UIController.ProcessUIINputByStack((ExprUtility.Add((-225272162), (225272183))), (1913848805), (1913848805), (0), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 25:
					UIController.ProcessUIINputByStack((0x7FE0CA88 ^ 2145438343), (1913848805), (1913848805), (0), (0));
					return;
				case 40:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseLayerTopPanel((EPanelLayer)(3), (EPanelOption)(ExprUtility.Multiply((-1691519837), (0))), (EWindowCloseOption)(0));
					return;
				case 8:
					{
						UIController.ProcessUIINputByStack((11), (1913848805), (1913848805), (0), (0));
						return;
					}
					IL_04ac:
					num = 6;
					continue;
					IL_01e1:
					num = 24;
					continue;
				}
				switch (actId)
				{
				case 9:
					num = 8;
					break;
				default:
					return;
				case 12:
					num = 29;
					break;
				case 6:
					num = 32;
					break;
				case 0:
					num = 47;
					break;
				case 4:
					num = 5;
					break;
				case 1:
					num = 12;
					break;
				case 3:
					num = 19;
					break;
				case 8:
					num = 44;
					break;
				case 10:
					num = 35;
					break;
				case 5:
					num = 1;
					break;
				case 7:
					num = 20;
					break;
				case 11:
					num = 17;
					break;
				case 2:
					num = 27;
					break;
				}
			}
		}

		public static void EnterUIMode(InputComponent inputComponent)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_uiM_isUIode = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (inputComponent != null)
					{
						break;
					}
					return;
				case 0:
					((InputComponent)(inputComponent)).ActivateUI();
					return;
				}
				num = 0;
			}
		}

		public static void ExitUIMode(InputComponent inputComponent)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_uiM_isUIode = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (inputComponent != null)
					{
						break;
					}
					return;
				case 0:
					((InputComponent)(inputComponent)).DeactivateUI((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static void ResetNavigationCD(int key)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = UIInputStack.Count - (1);
					goto IL_005c;
				case 3:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_005c;
				case 1:
					if (UIInputStack[num2].ContainsKey(key))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					{
						UIInputInfo value = UIInputStack[num2][key];
						value.LastTime = 1913848805;
						UIInputStack[num2][key] = value;
						break;
					}
					IL_005c:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		private static bool ProcessUIINputByStack(int key, float rawX = 0f, float rawY = 0f, int x = 0, int y = 0)
		{
			int num = ((!_enable) ? 12 : 14);
			UIInputInfo value = default;
			UIInputInfo value2 = default;
			float num3 = default;
			int num2 = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					value = modalInput[key];
					if (!(value.LastTime <= 1913848805))
					{
						num = 10;
						break;
					}
					goto IL_011b;
				case 4:
				{
					value2.LastTime = num3;
					value2.RawX = rawX;
					value2.RawY = rawY;
					value2.X = x;
					value2.Y = y;
					UIInputStack[num2][key] = value2;
					System.Action action2 = value2.Action;
					if (action2 == null)
					{
						action = action2;
						num = 6;
					}
					else
					{
						action = action2;
						num = 1;
					}
					break;
				}
				case 7:
					return (byte)(1) != 0;
				case 19:
					if (!(ExprUtility.Subtract((num3), (value2.LastTime)) > value2.CD))
					{
						num = 20;
						break;
					}
					goto IL_02c3;
				case 3:
					if (modalInput.ContainsKey(key))
					{
						num = 11;
						break;
					}
					goto IL_0262;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					if (value2.CD <= 1913848805)
					{
						goto IL_02c3;
					}
					goto case 6;
				case 16:
					num2 -= 1;
					goto IL_0233;
				case 10:
					if (!(num3 - value.LastTime > value.CD))
					{
						num = 15;
						break;
					}
					goto IL_011b;
				case 2:
					value2 = UIInputStack[num2][key];
					if (!(value2.LastTime <= 1913848805))
					{
						num = 19;
						break;
					}
					goto IL_02c3;
				case 5:
					return (byte)(1) != 0;
				case 14:
					num3 = Time.realtimeSinceStartup;
					if (modalMode)
					{
						if (modalInput != null)
						{
							num = 3;
							break;
						}
						goto IL_0262;
					}
					num = 8;
					break;
				case 17:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 0 : 13);
					break;
				case 15:
					if (value.CD <= 1913848805)
					{
						goto IL_011b;
					}
					goto IL_0187;
				case 13:
					num = (UIInputStack[num2].ContainsKey(key) ? 2 : 16);
					break;
				case 6:
					num = 5;
					break;
				case 9:
					value.LastTime = num3;
					value.RawX = rawX;
					value.RawY = rawY;
					value.X = x;
					value.Y = y;
					modalInput[key] = value;
					value.Action();
					goto IL_0187;
				case 8:
					num2 = UIInputStack.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				case 1:
					action();
					goto case 6;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_011b:
					num = 9;
					break;
					IL_0187:
					num = 7;
					break;
					IL_0262:
					num = 18;
					break;
					IL_02c3:
					num = 4;
					break;
					IL_0233:
					num = 17;
					break;
				}
			}
		}

		public static void PushUIInput(Dictionary<int, UIInputInfo> uiInputMap)
		{
		}

		public static void PopUIInput(Dictionary<int, UIInputInfo> uiInputMap)
		{
		}

		public static void Clear()
		{
			UIInputStack.Clear();
		}

		public unsafe static void ForceCD(Dictionary<int, UIInputInfo> uiInputMap)
		{
			if (uiInputMap == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<int, UIInputInfo>.KeyCollection.Enumerator enumerator = uiInputMap.Keys.GetEnumerator();
						int num;
						try
						{
							while (true)
							{
								IL_008b:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0064;
										}
										num = 1;
										continue;
									}
									int current = enumerator.Current;
									list.Add(current);
									goto IL_008b;
									continue;
									end_IL_0064:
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
						num = 1;
						int num2 = default;
						float lastTime = default;
						int count = default;
						while (true)
						{
							switch (num)
							{
							case 2:
							{
								UIInputInfo value = uiInputMap[list[num2]];
								value.LastTime = lastTime;
								uiInputMap[list[num2]] = value;
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							}
							default:
								lastTime = Time.realtimeSinceStartup;
								num2 = 0;
								count = list.Count;
								break;
							case 0:
								if (num2 >= count)
								{
									return;
								}
								num = 2;
								continue;
							}
							num = 0;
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
