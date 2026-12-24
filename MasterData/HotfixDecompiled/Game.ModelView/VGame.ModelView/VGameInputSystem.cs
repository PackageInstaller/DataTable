namespace VGame.ModelView
{
	public class VGameInputSystem
	{
		public Dictionary<int, List<LongPressInfo>> LongPressInfos = new Dictionary<int, List<LongPressInfo>>();

		private Dictionary<int, bool> _holdingState;

		public List<List<int>> CombineButtons;

		public ET.Scene ClientScene;

		public VGameInputSystem(ET.Scene scene)
		{
			ClientScene = scene;
		}

		public void Create(List<List<int>> combineButtons)
		{
			_holdingState = new Dictionary<int, bool>();
			CombineButtons = combineButtons;
		}

		public void Reset()
		{
			_holdingState.Clear();
		}

		public void Clear()
		{
			_holdingState.Clear();
			_holdingState = null;
		}

		public void ClearHoldingState()
		{
			_holdingState.Clear();
		}

		public bool IsHolding(int key)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return _holdingState[key];
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (_holdingState.ContainsKey(key) ? 0 : 1);
			}
		}

		public unsafe void UpdateInputData(InputAction.CallbackContext context, Dictionary<string, skillKeyInputConf> vKeyDic, skillKeyInputConf changeSkill, skillKeyInputConf bonusScene, bool blockInput = false)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name.StartsWith("Atk"))
					{
						num = 6;
						break;
					}
					goto IL_01a1;
				case 1:
					((VGameInputSystem)(this)).Process((context), (vKeyDic[((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name].value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((vKeyDic[((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name].bEnemy ? ((byte)1) : ((byte)0))) != 0, (-1));
					return;
				case 0:
					if (vKeyDic.ContainsKey(((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					((VGameInputSystem)(this)).Process((context), (ExprUtility.Add((-603827156), (603827175))), ((blockInput ? ((byte)1) : ((byte)0))) != 0, ((changeSkill.bEnemy ? ((byte)1) : ((byte)0))) != 0, (-1));
					return;
				case 7:
					num = ((((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name == "Change") ? 2 : 5);
					break;
				case 3:
					((VGameInputSystem)(this)).Process((context), (35), ((blockInput ? ((byte)1) : ((byte)0))) != 0, ((bonusScene.bEnemy ? ((byte)1) : ((byte)0))) != 0, (bonusScene.value));
					return;
				case 6:
					if (!((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name.StartsWith("Ms"))
					{
						num = 7;
						break;
					}
					goto IL_01a1;
				case 5:
					{
						if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).name == "BonusScene")
						{
							num = 3;
							break;
						}
						return;
					}
					IL_01a1:
					num = 0;
					break;
				}
			}
		}

		public bool IsCombineButton(int key1, int key2)
		{
			int num = 6;
			List<int> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (list.Contains(key2))
					{
						num = 5;
						break;
					}
					goto IL_00b9;
				case 2:
					num2 += 1;
					goto IL_00cf;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					list = CombineButtons[num2];
					if (list.Contains(key1))
					{
						num = 4;
						break;
					}
					goto IL_00b9;
				default:
					num2 = 0;
					goto IL_00cf;
				case 0:
					num = ((num2 < CombineButtons.Count) ? 3 : 1);
					break;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00cf:
					num = 0;
					break;
					IL_00b9:
					num = 2;
					break;
				}
			}
		}

		public unsafe void Process(InputAction.CallbackContext context, int key, bool blockTap = false, bool bEnemy = false, int extraInfo = -1)
		{
			int num = 15;
			bool flag2 = default;
			List<LongPressInfo> value2 = default;
			List<LongPressInfo> value = default;
			int num3 = default;
			bool flag = default;
			int num2 = default;
			KeyValuePair<int, bool> current = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					((EventDispatcherComponent)(((Entity)(ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnEnemyBeginHold
					{
						Key = key
					}));
					goto IL_012f;
				case 8:
					if (((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).WasReleasedThisFrame())
					{
						num = 11;
						break;
					}
					return;
				case 14:
					if (((InputAction.CallbackContext*)((nint)(&context)))->interaction is TapInteraction)
					{
						num = 6;
						break;
					}
					return;
				case 2:
					_holdingState[key] = flag2;
					return;
				case 18:
					if (LongPressInfos.TryGetValue(key, out value2))
					{
						num = 0;
						break;
					}
					goto IL_006b;
				case 13:
					value[num3].press = (byte)(0) != 0;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c0;
				default:
					num = ((!(((InputAction.CallbackContext*)((nint)(&context)))->interaction is PressInteraction)) ? 14 : 4);
					break;
				case 4:
					flag2 = ((InputAction)(((InputAction.CallbackContext*)((nint)(&context)))->action)).IsPressed();
					flag = (byte)(0) != 0;
					if (_holdingState.ContainsKey(key))
					{
						num = 3;
						break;
					}
					goto IL_026f;
				case 7:
					if (num3 < value.Count)
					{
						num = 13;
						break;
					}
					goto IL_006b;
				case 20:
					((EventDispatcherComponent)(((Entity)(ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnBeginHold
					{
						Key = key
					}));
					goto IL_012f;
				case 0:
					num2 = 0;
					goto IL_0387;
				case 16:
					if (((InputAction.CallbackContext*)((nint)(&context)))->performed)
					{
						num = 8;
						break;
					}
					return;
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c0;
				case 6:
					if (((InputAction.CallbackContext*)((nint)(&context)))->duration > 1124146265)
					{
						num = 16;
						break;
					}
					return;
				case 9:
					if (num2 >= value2.Count)
					{
						goto IL_006b;
					}
					num = 19;
					break;
				case 12:
					((EventDispatcherComponent)(((Entity)(ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnEndHold
					{
						Key = key
					}));
					goto IL_03c9;
				case 17:
					if (ExprUtility.And((((flag ? 1 : 0) == 0) ? 1 : 0), (flag2 ? 1 : 0)) != 0)
					{
						num = (bEnemy ? 21 : 20);
						break;
					}
					if (flag && !flag2)
					{
						num = (bEnemy ? 1 : 12);
						break;
					}
					goto IL_006b;
				case 10:
					if (LongPressInfos.TryGetValue(key, out value))
					{
						num = 5;
						break;
					}
					goto IL_006b;
				case 1:
					((EventDispatcherComponent)(((Entity)(ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnEnemyEndHold
					{
						Key = key
					}));
					goto IL_03c9;
				case 3:
					flag = _holdingState[key];
					goto IL_026f;
				case 19:
					value2[num2].press = (byte)(1) != 0;
					value2[num2].time = 1913848805;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0387;
				case 11:
					{
						Dictionary<int, bool>.Enumerator enumerator = _holdingState.GetEnumerator();
						try
						{
							while (true)
							{
								IL_048f:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((VGameInputSystem)(this)).IsCombineButton((current.Key), (key)))
										{
											return;
										}
										break;
									case 0:
										if (current.Value)
										{
											num = 3;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.Key != key)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_045f;
									}
									goto IL_048f;
									continue;
									end_IL_045f:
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
						if (!bEnemy)
						{
							if (blockTap)
							{
								return;
							}
							num = 1;
						}
						else
						{
							if (blockTap)
							{
								return;
							}
							num = 0;
						}
						switch (num)
						{
						default:
							((EventDispatcherComponent)(((Entity)(ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnTap
							{
								Key = key,
								ExtraInfo = extraInfo
							}));
							break;
						case 0:
							((EventDispatcherComponent)(((Entity)(ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnEnemyTap
							{
								Key = key,
								ExtraInfo = extraInfo
							}));
							break;
						}
						return;
					}
					IL_0387:
					num = 9;
					break;
					IL_006b:
					num = 2;
					break;
					IL_026f:
					num = 17;
					break;
					IL_01c0:
					num = 7;
					break;
					IL_03c9:
					num = 10;
					break;
					IL_012f:
					num = 18;
					break;
				}
			}
		}
	}
}
