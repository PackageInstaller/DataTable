namespace VGame.YIUI
{
	public class VGameRedDotBindMultiple : MonoBehaviour
	{
		[SerializeReference]
		public RedDotDict RedDotKeyHandlerDic = new RedDotDict();

		private bool defaultStyleHidden;

		private readonly HashSet<ERedDot> hiddenKeys = new HashSet<ERedDot>();

		private void Awake()
		{
			((VGameRedDotBindMultiple)(this)).SubscribeAll();
		}

		private void OnEnable()
		{
			((VGameRedDotBindMultiple)(this)).SubscribeAll();
		}

		private void SubscribeAll()
		{
			switch (0)
			{
			default:
			{
				List<SerializedKVPair<ERedDot, RedDotBase>>.Enumerator enumerator = RedDotKeyHandlerDic.GetEnumerator();
				try
				{
					RedDotMgr redDotMgr3 = default;
					ERedDot key = default;
					RedDotMgr redDotMgr2 = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 7:
								redDotMgr3.RemoveChanged((int)key, OnRedDotChangeHandler);
								goto case 1;
							case 1:
								num = 3;
								continue;
							case 6:
								break;
							case 4:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								redDotMgr2.AddChanged((int)key, OnRedDotChangeHandler);
								break;
							default:
								key = enumerator.Current.Key;
								if (((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)((int)key)) != null)
								{
									num = 5;
									continue;
								}
								break;
							case 5:
							{
								RedDotMgr redDotMgr4 = YIUIFramework.Singleton<RedDotMgr>.Inst;
								if (redDotMgr4 == null)
								{
									redDotMgr3 = redDotMgr4;
									num = 1;
								}
								else
								{
									redDotMgr3 = redDotMgr4;
									num = 7;
								}
								continue;
							}
							case 3:
							{
								RedDotMgr redDotMgr = YIUIFramework.Singleton<RedDotMgr>.Inst;
								if (redDotMgr == null)
								{
									redDotMgr2 = redDotMgr;
									num = 6;
								}
								else
								{
									redDotMgr2 = redDotMgr;
									num = 0;
								}
								continue;
							}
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

		private void OnDestroy()
		{
			switch (0)
			{
			default:
			{
				List<SerializedKVPair<ERedDot, RedDotBase>>.Enumerator enumerator = RedDotKeyHandlerDic.GetEnumerator();
				try
				{
					RedDotMgr redDotMgr = default;
					SerializedKVPair<ERedDot, RedDotBase> current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 4:
							{
								RedDotMgr redDotMgr2 = YIUIFramework.Singleton<RedDotMgr>.Inst;
								if (redDotMgr2 == null)
								{
									redDotMgr = redDotMgr2;
									num = 1;
								}
								else
								{
									redDotMgr = redDotMgr2;
									num = 3;
								}
								continue;
							}
							default:
								current = enumerator.Current;
								if (SingletonMgr.Disposing)
								{
									return;
								}
								num = 4;
								continue;
							case 3:
								redDotMgr.RemoveChanged((int)current.Key, OnRedDotChangeHandler);
								break;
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

		private unsafe void OnRedDotChangeHandler(int key, int count)
		{
			RedDotBase redDotBase = default;
						goto __obf_state_20_default;
			__obf_state_20_1:
				if (!((YIUISerializedDictionary<ERedDot, RedDotBase>)(RedDotKeyHandlerDic)).TryGetValue((ERedDot)(key), out redDotBase))
				{
					return;
				}
				goto __obf_state_20_3;
			__obf_state_20_default:
				if ((UnityEngine.Object)(this) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_20_1;
			__obf_state_20_3:
				if ((UnityEngine.Object)(redDotBase) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_20_0;
			__obf_state_20_0:
				((RedDotBase)(redDotBase)).SetCount((count));
				((VGameRedDotBindMultiple)(this)).RefreshPriority();
				return;


		}

		private void RefreshPriority()
		{
			switch (0)
			{
			default:
			{
				Scene clientScene = YIUIComponent.ClientScene;
				TraceRt.ViewEnter((393369373));
				UIRedDotComponent uIRedDotComponent = ((Entity)(clientScene)).GetOrAddComponent<UIRedDotComponent>();
				TraceRt.ViewExit();
				UIRedDotComponent uIRedDotComponent2 = uIRedDotComponent;
				ERedDot eRedDot = (ERedDot)(0);
				int num = -2147483648;
				List<SerializedKVPair<ERedDot, RedDotBase>>.Enumerator enumerator = RedDotKeyHandlerDic.GetEnumerator();
				try
				{
					CRedDot cRedDot = default;
					ERedDot key = default;
					while (true)
					{
						IL_016d:
						int num2 = 4;
						while (true)
						{
							switch (num2)
							{
							case 7:
								if (((CRedDot)(cRedDot)).Priority > num)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								num = ((CRedDot)(cRedDot)).Priority;
								eRedDot = key;
								break;
							case 2:
								if (defaultStyleHidden)
								{
									num2 = 3;
									continue;
								}
								goto IL_00f2;
							default:
								key = enumerator.Current.Key;
								cRedDot = ((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)((int)key));
								if (cRedDot != null)
								{
									num2 = 0;
									continue;
								}
								break;
							case 3:
								if (((CRedDot)(cRedDot)).Style == ERedDotStyle.Default)
								{
									break;
								}
								goto IL_00f2;
							case 4:
								if (enumerator.MoveNext())
								{
									num2 = 6;
									continue;
								}
								goto end_IL_0073;
							case 5:
								if (((RedDotData)(((UIRedDotComponent)(uIRedDotComponent2)).GetData(((int)key)))).Count > 0)
								{
									num2 = 7;
									continue;
								}
								break;
							case 0:
								{
									if (!((HashSet<ERedDot>)(hiddenKeys)).Contains((ERedDot)((int)key)))
									{
										num2 = 2;
										continue;
									}
									break;
								}
								IL_00f2:
								num2 = 5;
								continue;
							}
							goto IL_016d;
							continue;
							end_IL_0073:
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
					enumerator = RedDotKeyHandlerDic.GetEnumerator();
					try
					{
						RedDotBase redDotBase4 = default;
						bool flag = default;
						ERedDot key2 = default;
						RedDotBase value = default;
						CRedDot cRedDot2 = default;
						int num5 = default;
						RedDotBase redDotBase = default;
						int num3 = default;
						while (true)
						{
							int num2 = 6;
							while (true)
							{
								RedDotBase redDotBase2;
								int num6;
								int num4;
								switch (num2)
								{
								case 6:
									if (enumerator.MoveNext())
									{
										num2 = 7;
										continue;
									}
									return;
								case 10:
									redDotBase2 = redDotBase4;
									num6 = (((flag ? 1 : 0) == 0) ? 1 : 0);
									goto IL_03c7;
								default:
								{
									SerializedKVPair<ERedDot, RedDotBase> current = enumerator.Current;
									key2 = current.Key;
									value = current.Value;
									if (!(UnityEngine.Object)(value) == (UnityEngine.Object)(null))
									{
										num2 = 2;
										continue;
									}
									break;
								}
								case 2:
									cRedDot2 = ((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)((int)key2));
									if (cRedDot2 != null)
									{
										num2 = 3;
										continue;
									}
									break;
								case 5:
									redDotBase2 = redDotBase4;
									num6 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_03c7;
								case 3:
									if (defaultStyleHidden)
									{
										num2 = 1;
										continue;
									}
									goto IL_02ac;
								case 4:
								{
									flag = (byte)num5 != 0;
									RedDotBase redDotBase3 = value;
									if (key2 == eRedDot)
									{
										redDotBase4 = redDotBase3;
										num2 = 10;
									}
									else
									{
										redDotBase4 = redDotBase3;
										num2 = 5;
									}
									continue;
								}
								case 1:
									if (((CRedDot)(cRedDot2)).Style == ERedDotStyle.Default)
									{
										num2 = 9;
										continue;
									}
									goto IL_02ac;
								case 9:
									num4 = 1;
									goto IL_039d;
								case 0:
									num4 = (((HashSet<ERedDot>)(hiddenKeys)).Contains((ERedDot)((int)key2)) ? 1 : 0);
									goto IL_039d;
								case 8:
									{
										((RedDotBase)(redDotBase)).SetActive((((byte)num3)) != 0);
										break;
									}
									IL_039d:
									num5 = num4;
									num2 = 4;
									continue;
									IL_03c7:
									num3 = num6;
									redDotBase = redDotBase2;
									num2 = 8;
									continue;
									IL_02ac:
									num2 = 0;
									continue;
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
		}

		public void SetKeyHidden(ERedDot key, bool hidden)
		{
			int num = ((!hidden) ? 0 : 1);
			int num2 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				default:
					flag = ((HashSet<ERedDot>)(hiddenKeys)).Remove((ERedDot)((int)key));
					goto IL_0069;
				case 2:
					if (num2 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					flag = ((HashSet<ERedDot>)(hiddenKeys)).Add((ERedDot)((int)key));
					goto IL_0069;
				case 3:
					{
						((VGameRedDotBindMultiple)(this)).RefreshPriority();
						return;
					}
					IL_0069:
					num2 = (flag ? 1 : 0);
					num = 2;
					break;
				}
			}
		}

		public void SetDefaultStyleHidden(bool hidden)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (defaultStyleHidden == hidden)
					{
						return;
					}
					break;
				case 1:
					defaultStyleHidden = hidden;
					((VGameRedDotBindMultiple)(this)).RefreshPriority();
					return;
				}
				num = 1;
			}
		}

		public unsafe void SetExtra(ERedDot key, string extra)
		{
			RedDotBase redDotBase = default;
						goto __obf_state_21_default;
			__obf_state_21_0:
				if ((UnityEngine.Object)(redDotBase) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_21_1;
			__obf_state_21_default:
				if (!((YIUISerializedDictionary<ERedDot, RedDotBase>)(RedDotKeyHandlerDic)).TryGetValue((ERedDot)((int)key), out redDotBase))
				{
					return;
				}
				goto __obf_state_21_0;
			__obf_state_21_1:
				((RedDotBase)(redDotBase)).SetExtra((string)(extra));
				return;


		}
	}
}
