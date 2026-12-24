namespace VGame.Mono
{
	public class UIDOTweenEx : UIBehaviour
	{
		public class AnimeComponentEvent : Animancer.UnityEvent
		{
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public UIDOTweenEx <>4__this;

			public string name;

			internal void <PlayAnime>b__0()
			{
				((UIDOTweenEx)(<>4__this)).CallOnComplete((string)(name));
			}
		}

		[SerializeField]
		public List<UIState> showStates = new List<UIState>();

		[NonSerialized]
		public Dictionary<string, UIState> stateDic = new Dictionary<string, UIState>();

		[SerializeField]
		public List<UIDOTweenContextEx> animeList = new List<UIDOTweenContextEx>();

		[NonSerialized]
		public Dictionary<string, UIDOTweenContextEx> animeDic = new Dictionary<string, UIDOTweenContextEx>();

		[SerializeField]
		private Dictionary<string, AnimeComponentEvent> m_AnimeComplete = new Dictionary<string, AnimeComponentEvent>();

		private bool bInit;

		protected override void Awake()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!bInit)
					{
						break;
					}
					return;
				case 1:
					((UIDOTweenEx)(this)).Init();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			switch (0)
			{
			default:
			{
				((UIBehaviour)(this)).OnDestroy();
				List<UIDOTweenContextEx>.Enumerator enumerator = animeList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((UIDOTweenContextEx)(enumerator.Current)).KillALl((((byte)(0))) != 0);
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

		public void Init()
		{
			switch (0)
			{
			default:
			{
				bInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				stateDic.Clear();
				animeDic.Clear();
				List<UIState>.Enumerator enumerator = showStates.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0087:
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
								goto end_IL_0062;
							}
							UIState current = enumerator.Current;
							stateDic[current.StateName] = current;
							goto IL_0087;
							continue;
							end_IL_0062:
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
				{
					List<UIDOTweenContextEx>.Enumerator enumerator2 = animeList.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							UIDOTweenContextEx current2 = enumerator2.Current;
							animeDic[current2.name] = current2;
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
				}
				}
			}
			}
		}

		public void RegisterCompleteEvent(string name, UnityAction callBack, bool bRemoveAll = false)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnityEngine.Events.UnityEvent)(m_AnimeComplete[name])).AddListener((UnityAction)(callBack));
					return;
				case 5:
					((UnityEventBase)(m_AnimeComplete[name])).RemoveAllListeners();
					goto IL_0036;
				case 6:
					((UIDOTweenEx)(this)).Init();
					goto IL_002e;
				default:
					if (!bInit)
					{
						num = 6;
						break;
					}
					goto IL_002e;
				case 7:
					m_AnimeComplete.Add(name, new AnimeComponentEvent());
					goto IL_0076;
				case 1:
					if (!m_AnimeComplete.ContainsKey(name))
					{
						num = 7;
						break;
					}
					goto IL_0076;
				case 0:
					num = ((!animeDic.ContainsKey(name)) ? 2 : 1);
					break;
				case 2:
					{
						Log.Error((string)("UIDOTweenEx : AnimeName Error " + name));
						return;
					}
					IL_002e:
					num = 0;
					break;
					IL_0076:
					if (bRemoveAll)
					{
						num = 5;
						break;
					}
					goto IL_0036;
					IL_0036:
					num = 4;
					break;
				}
			}
		}

		public void UnRegisterCompleteEvent(string name)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIDOTweenEx)(this)).Init();
					goto IL_00cc;
				case 4:
					m_AnimeComplete.Remove(name);
					return;
				case 5:
					((UnityEventBase)(m_AnimeComplete[name])).RemoveAllListeners();
					goto IL_0083;
				case 1:
					if (m_AnimeComplete.ContainsKey(name))
					{
						num = 5;
						break;
					}
					goto IL_0083;
				case 3:
					num = (animeDic.ContainsKey(name) ? 1 : 6);
					break;
				default:
					if (!bInit)
					{
						num = 2;
						break;
					}
					goto IL_00cc;
				case 6:
					{
						Log.Error((string)("UIDOTweenEx : AnimeName Error " + name));
						return;
					}
					IL_0083:
					num = 4;
					break;
					IL_00cc:
					num = 3;
					break;
				}
			}
		}

		public void KillAnime(string name, bool complete = false)
		{
						goto __obf_state_143_default;
			__obf_state_143_3:
				((UIDOTweenEx)(this)).Init();
				goto IL_0064;
			__obf_state_143_1:
				((UIDOTweenContextEx)(animeDic[name])).KillALl(((complete ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_143_2:
				if (animeDic.ContainsKey(name))
				{
					goto __obf_state_143_1;
				}
				return;
			__obf_state_143_default:
				{
					if (!bInit)
					{
						goto __obf_state_143_3;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_143_2;


		}

		public void KillAllAnime(bool complete = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIDOTweenEx)(this)).Init();
					goto IL_0041;
				default:
					if (!bInit)
					{
						num = 2;
						break;
					}
					goto IL_0041;
				case 0:
					{
						List<UIDOTweenContextEx>.Enumerator enumerator = animeList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								((UIDOTweenContextEx)(enumerator.Current)).KillALl(((complete ? ((byte)1) : ((byte)0))) != 0);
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
					IL_0041:
					num = 0;
					break;
				}
			}
		}

		public void PlayAnimeByName(string name)
		{
			((UIDOTweenEx)(this)).PlayAnime((string)(name), (943836882), (1913848805));
		}

		public void PlayAnime(string name, float targetValue = -1f, float extraDelay = 0f)
		{
			int num = 3;
			<>c__DisplayClass15_0 obj = default;
			UIDOTweenContextEx uIDOTweenContextEx = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIDOTweenEx)(this)).Init();
					goto IL_00ce;
				default:
					obj = new <>c__DisplayClass15_0();
					obj.<>4__this = this;
					obj.name = name;
					if (!bInit)
					{
						num = 1;
						break;
					}
					goto IL_00ce;
				case 4:
					if (stateDic.ContainsKey(uIDOTweenContextEx.initStateName))
					{
						num = 6;
						break;
					}
					goto IL_003c;
				case 6:
					((UIState)(stateDic[uIDOTweenContextEx.initStateName])).Set();
					goto IL_003c;
				case 0:
					uIDOTweenContextEx = animeDic[obj.name];
					if (uIDOTweenContextEx.bNeedInitState)
					{
						num = 4;
						break;
					}
					goto IL_003c;
				case 5:
					if (animeDic.ContainsKey(obj.name))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					{
						List<string>.Enumerator enumerator = uIDOTweenContextEx.abortList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_013e:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0129;
									case 1:
										((UIDOTweenContextEx)(animeDic[current])).KillALl((((byte)(0))) != 0);
										break;
									default:
										current = enumerator.Current;
										if (animeDic.ContainsKey(current))
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_013e;
									continue;
									end_IL_0129:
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
						uIDOTweenContextEx.dynTargetFillAmount = targetValue;
						((UIDOTweenContextEx)(uIDOTweenContextEx)).DoAll((extraDelay)).onComplete = obj.<PlayAnime>b__0;
						return;
					}
					IL_003c:
					num = 2;
					break;
					IL_00ce:
					num = 5;
					break;
				}
			}
		}

		public void CallOnComplete(string name)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_AnimeComplete.ContainsKey(name))
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Events.UnityEvent)(m_AnimeComplete[name])).Invoke();
					return;
				}
				num = 0;
			}
		}

		public void SetState(string name)
		{
						goto __obf_state_144_default;
			__obf_state_144_2:
				((UIDOTweenEx)(this)).Init();
				goto IL_0033;
			__obf_state_144_3:
				if (stateDic.ContainsKey(name))
				{
					goto __obf_state_144_0;
				}
				return;
			__obf_state_144_0:
				((UIState)(stateDic[name])).Set();
				return;
			__obf_state_144_default:
				{
					if (!bInit)
					{
						goto __obf_state_144_2;
					}
					goto IL_0033;
				}
			IL_0033:
				goto __obf_state_144_3;


		}
	}
}
