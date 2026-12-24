namespace VGame.FunctionView
{
	[FriendOf(typeof(UIRedDotComponent))]
	public static class UIRedDotComponentSystem
	{
		[Event(SceneType.Client)]
		public class SetRedDotCountEvent : AEvent<Evt_SetRedDotCount>
		{
			protected override void Run(Scene scene, Evt_SetRedDotCount evt)
			{
				UIRedDotComponent uIRedDotComponent = ((Entity)(scene)).GetComponent<UIRedDotComponent>();
				Log.LogInfo((string)("[RedDotDebug][Evt] Evt_SetRedDotCount 到达: scene={0} tree={1} key={2} count={3}"), (scene.GetHashCode()), (uIRedDotComponent.GetHashCode()), (evt.Key), (evt.Count));
				((UIRedDotComponent)(uIRedDotComponent)).SetCount((evt.Key), (evt.Count));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_UIRedDotComponent_AwakeSystem : AwakeSystem<UIRedDotComponent>
		{
			protected override void Awake(UIRedDotComponent self)
			{
				UIRedDotComponentSystem.Awake((UIRedDotComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this UIRedDotComponent self)
		{
			((UIRedDotComponent)(self)).LoadConfigAsset();
			YIUIFramework.Singleton<RedDotMgr>.Inst.AddChanged = self.AddChanged;
			YIUIFramework.Singleton<RedDotMgr>.Inst.RemoveChanged = self.RemoveChanged;
			Log.LogInfo((string)("[RedDotDebug][Tree] Awake 树创建: hash={0}"), (self.GetHashCode()));
		}

		public static void LoadConfigAsset(this UIRedDotComponent self)
		{
			UIRedDotComponentSystem.InitNewAllData((UIRedDotComponent)(self));
			UIRedDotComponentSystem.InitLinkData((UIRedDotComponent)(self));
		}

		private static void InitNewAllData(this UIRedDotComponent self)
		{
			switch (0)
			{
			default:
			{
				self.m_AllRedDotData.Clear();
				Dictionary<int, RedDotData> allRedDotData = self.m_AllRedDotData;
				int key = 0;
				RedDotConfigData redDotConfigData = new RedDotConfigData();
				((RedDotConfigData)(redDotConfigData)).Key = (ExprUtility.Multiply((-1691519837), (0)));
				allRedDotData.Add(key, new RedDotData(redDotConfigData));
				Dictionary<ERedDot, CRedDot>.Enumerator enumerator = ((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).DataMap.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						KeyValuePair<ERedDot, CRedDot> current = enumerator.Current;
						CRedDot value = current.Value;
						RedDotConfigData redDotConfigData2 = new RedDotConfigData();
						((RedDotConfigData)(redDotConfigData2)).Key = ((int)current.Key);
						((RedDotConfigData)(redDotConfigData2)).Priority = (((CRedDot)(value)).Priority);
						((RedDotConfigData)(redDotConfigData2)).Style = ((int)((CRedDot)(value)).Style);
						RedDotData value2 = new RedDotData(redDotConfigData2);
						self.m_AllRedDotData.Add((int)current.Key, value2);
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

		private static void InitLinkData(this UIRedDotComponent self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, RedDotData>.Enumerator enumerator = self.m_AllRedDotData.GetEnumerator();
				try
				{
					KeyValuePair<int, RedDotData> current = default;
					ERedDot key = default;
					ERedDot? eRedDot = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								key = (ERedDot)current.Key;
								if (((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).GetOrDefault((ERedDot)((int)key)) != null)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
							{
								RedDotData redDotData = ((UIRedDotComponent)(self)).GetData(((int)eRedDot.Value));
								((RedDotData)(current.Value)).AddParent((RedDotData)(redDotData));
								break;
							}
							case 3:
								eRedDot = UIRedDotComponentSystem.GetParentRedDotKey((string)(((CRedDot)(((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot))[(ERedDot)((int)key)])).Path));
								if (eRedDot.HasValue)
								{
									num = 1;
									continue;
								}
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

		public static ERedDot? GetParentRedDotKey(string childPath)
		{
			int num = 0;
			string text = default;
			CRedDot value = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = UIRedDotComponentSystem.GetParentPath((string)(childPath));
					num = ((text == null) ? 1 : 2);
					break;
				case 1:
					return null;
				case 2:
				{
					Dictionary<ERedDot, CRedDot>.Enumerator enumerator = ((TbRedDot)(((Tables)(CfgManager.tables)).TbRedDot)).DataMap.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0094:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007f;
									}
									num = 2;
									continue;
								case 1:
									return ((CRedDot)(value)).Id;
								}
								value = enumerator.Current.Value;
								if (((CRedDot)(value)).Path == text)
								{
									num = 1;
									continue;
								}
								goto IL_0094;
								continue;
								end_IL_007f:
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
					return 0 switch
					{
						_ => (ERedDot?)null, 
					};
				}
				}
			}
		}

		public static string GetParentPath(string path)
		{
			int num2 = default;
						goto __obf_state_340_default;
			__obf_state_340_0:
				num2 = path.LastIndexOf((char)47);
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return null;
				}
				goto __obf_state_340_2;
			__obf_state_340_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_340_0;
				}
				return null;
			__obf_state_340_2:
				return path.Substring(0, num2);


		}

		public static RedDotData GetData(this UIRedDotComponent self, int key)
		{
			int num = 1;
			RedDotData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)(ZString.Format((string)("没有获取到这个红点数据 {0}"), (key))));
					break;
				default:
					self.m_AllRedDotData.TryGetValue(key, out value);
					if (value == null)
					{
						goto IL_004e;
					}
					break;
				}
				break;
				IL_004e:
				num = 0;
			}
			return value;
		}

		public static bool AddChanged(this UIRedDotComponent self, int key, Action<int, int> action)
		{
			int num = 0;
			RedDotData redDotData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((RedDotData)(redDotData)).AddOnChanged((Action<int, int>)(action));
					return (byte)(1) != 0;
				}
				Log.LogInfo((string)("[RedDotDebug][Subscribe] AddChanged: tree={0} key={1} target={2}"), (self.GetHashCode()), (key), (action.Target));
				redDotData = ((UIRedDotComponent)(self)).GetData((key));
				num = ((redDotData == null) ? 1 : 2);
			}
		}

		public static bool RemoveChanged(this UIRedDotComponent self, int key, Action<int, int> action)
		{
			int num = 1;
			RedDotData redDotData = default;
			while (true)
			{
				switch (num)
				{
				default:
					redDotData = ((UIRedDotComponent)(self)).GetData((key));
					num = ((redDotData != null) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					((RedDotData)(redDotData)).RemoveChanged((Action<int, int>)(action));
					return (byte)(1) != 0;
				}
			}
		}

		public static bool SetCount(this UIRedDotComponent self, int key, int count)
		{
			int num = 6;
			OneShotRedDotComponent oneShotRedDotComponent = default;
			ShopBuyRedDotComponent shopBuyRedDotComponent = default;
			RedDotData redDotData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogError((string)(ZString.Format((string)("没有获取到这个红点数据 {0}"), (key))));
					return (byte)(0) != 0;
				case 5:
					oneShotRedDotComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<OneShotRedDotComponent>();
					if (oneShotRedDotComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0038;
				case 3:
					count = ((ShopBuyRedDotComponent)(shopBuyRedDotComponent)).ResolveDisplayCount((key), (count));
					goto IL_00c3;
				case 4:
					count = ((OneShotRedDotComponent)(oneShotRedDotComponent)).ResolveDisplayCount((key), (count));
					goto IL_0038;
				case 2:
					shopBuyRedDotComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<ShopBuyRedDotComponent>();
					if (shopBuyRedDotComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_00c3;
				default:
					redDotData = ((UIRedDotComponent)(self)).GetData((key));
					num = ((redDotData != null) ? 5 : 1);
					break;
				case 0:
					{
						int num2 = ((RedDotData)(redDotData)).RealCount;
						bool flag = ((RedDotData)(redDotData)).TrySetCount((count));
						Log.Info((string)(ZString.Format((string)("[RedDotDebug][SetCount] tree={0} key={1} set={2} before={3} after={4} result={5}"), (self.GetHashCode()), (key), (count), (num2), (((RedDotData)(redDotData)).RealCount), ((flag ? ((byte)1) : ((byte)0))) != 0)));
						return flag;
					}
					IL_0038:
					num = 2;
					break;
					IL_00c3:
					num = 0;
					break;
				}
			}
		}

		public static int GetCount(this UIRedDotComponent self, int key, bool isReal = false)
		{
			int num = 0;
			RedDotData redDotData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((RedDotData)(redDotData)).Count;
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return ((RedDotData)(redDotData)).RealCount;
				}
				redDotData = ((UIRedDotComponent)(self)).GetData((key));
				if (redDotData != null)
				{
					num = (isReal ? 1 : 2);
				}
				else
				{
					num = 3;
				}
			}
		}

		public static bool SetTips(this UIRedDotComponent self, int key, bool tips)
		{
			int num = 1;
			RedDotData redDotData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((RedDotData)(redDotData)).SetTips(((tips ? ((byte)1) : ((byte)0))) != 0);
				case 0:
					return (byte)(0) != 0;
				}
				redDotData = ((UIRedDotComponent)(self)).GetData((key));
				num = ((redDotData == null) ? 0 : 2);
			}
		}

		public static void DeletePlayerTipsPrefs(this UIRedDotComponent self, int key)
		{
			int num = 0;
			RedDotData redDotData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((RedDotData)(redDotData)).DeletePlayerTipsPrefs();
					return;
				}
				RedDotData redDotData2 = ((UIRedDotComponent)(self)).GetData((key));
				if (redDotData2 == null)
				{
					redDotData = redDotData2;
					num = 2;
				}
				else
				{
					redDotData = redDotData2;
					num = 1;
				}
			}
		}
	}
}
