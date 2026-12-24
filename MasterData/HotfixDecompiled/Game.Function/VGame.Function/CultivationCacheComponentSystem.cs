namespace VGame.Function
{
	[FriendOf(typeof(CultivationCacheComponent))]
	public static class CultivationCacheComponentSystem
	{
		public static bool IsMatchTypeChangeNotified(this CultivationCacheComponent self)
		{
			return (uint)((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("CultivationMatchTypeChange"), (ExprUtility.Multiply((-1691519837), (0)))) > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static void MarkMatchTypeChangeNotified(this CultivationCacheComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("CultivationMatchTypeChange"), (1), (string)("default"));
		}

		public static bool IsLeaderStatusWithScheduleChangeNotified(this CultivationCacheComponent self)
		{
			return (uint)((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("dongaili_tempkey"), (0)) > (uint)(0);
		}

		public static void MarkLeaderStatusWithScheduleChangeNotified(this CultivationCacheComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("dongaili_tempkey"), (1), (string)("default"));
		}

		public static void ResetLeaderStatusWithScheduleChangeNotified(this CultivationCacheComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("dongaili_tempkey"), (0), (string)("default"));
		}

		public static bool IsLeaderStatusWithScriptChangeNotified(this CultivationCacheComponent self)
		{
			return (uint)((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("dongaili_key"), (ExprUtility.Multiply((-1691519837), (0)))) > (uint)(0);
		}

		public static void MarkLeaderStatusWithScriptChangeNotified(this CultivationCacheComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("dongaili_key"), (1), (string)("default"));
		}

		public static bool IsSkipTwoPopupShown(this CultivationCacheComponent self)
		{
			return (uint)((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("CultivationSkipTwoPopupShown"), (ExprUtility.Multiply((-1691519837), (0)))) > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static void MarkSkipTwoPopupShown(this CultivationCacheComponent self)
		{
			((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("CultivationSkipTwoPopupShown"), (ExprUtility.Xor((-2097817526), (-2097817525))), (string)("default"));
		}

		public static void ClearTips(this CultivationCacheComponent self)
		{
			int num = 3;
			HashSet<IStoryTipsData> hashSet = default;
			Dictionary<int, List<System.Action>> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((HashSet<IStoryTipsData>)(hashSet)).Clear();
					goto case 5;
				default:
				{
					HashSet<IStoryTipsData> notifiedStoryTips = self.NotifiedStoryTips;
					if (notifiedStoryTips == null)
					{
						hashSet = notifiedStoryTips;
						num = 5;
					}
					else
					{
						hashSet = notifiedStoryTips;
						num = 2;
					}
					break;
				}
				case 5:
					num = 0;
					break;
				case 0:
				{
					Dictionary<int, List<System.Action>> stashedStoryTips = self.StashedStoryTips;
					if (stashedStoryTips == null)
					{
						dictionary = stashedStoryTips;
						num = 1;
					}
					else
					{
						dictionary = stashedStoryTips;
						num = 4;
					}
					break;
				}
				case 4:
					dictionary.Clear();
					return;
				}
			}
		}

		internal static void SetNotifiedStoryTips(this CultivationCacheComponent self, List<IStoryTipsData> notifiedTips)
		{
			CultivationCacheComponent cultivationCacheComponent = default;
						goto __obf_state_36_default;
			__obf_state_36_default:
				cultivationCacheComponent = self;
				if (cultivationCacheComponent.NotifiedStoryTips == null)
				{
					goto __obf_state_36_2;
				}
				goto IL_0036;
			__obf_state_36_2:
				cultivationCacheComponent.NotifiedStoryTips = new HashSet<IStoryTipsData>();
				goto IL_0036;
			__obf_state_36_0:
				{
					VGame.LinqExtensions.AddRange((HashSet<IStoryTipsData>)(self.NotifiedStoryTips), (IEnumerable<IStoryTipsData>)(notifiedTips));
					return;
				}
			IL_0036:
				goto __obf_state_36_0;


		}

		public static HashSet<IStoryTipsData> GetNotifiedStoryTips(this CultivationCacheComponent self)
		{
			return self.NotifiedStoryTips;
		}

		public static void StashStoryTips(this CultivationCacheComponent self, int logicID, System.Action tipsAction)
		{
			CultivationCacheComponent cultivationCacheComponent = default;
			List<System.Action> value = default;
						goto __obf_state_37_default;
			__obf_state_37_default:
				cultivationCacheComponent = self;
				if (cultivationCacheComponent.StashedStoryTips == null)
				{
					goto __obf_state_37_1;
				}
				goto IL_002a;
			__obf_state_37_2:
				value = (self.StashedStoryTips[logicID] = new List<System.Action>());
				goto IL_0022;
			__obf_state_37_1:
				cultivationCacheComponent.StashedStoryTips = new Dictionary<int, List<System.Action>>();
				goto IL_002a;
			__obf_state_37_4:
				if (!self.StashedStoryTips.TryGetValue(logicID, out value))
				{
					goto __obf_state_37_2;
				}
				goto IL_0022;
			__obf_state_37_3:
				{
					value.Add(tipsAction);
					return;
				}
			IL_002a:
				goto __obf_state_37_4;
			IL_0022:
				goto __obf_state_37_3;


		}

		public static bool TryGetStashedStoryTips(this CultivationCacheComponent self, int logicID, out List<System.Action> tips)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (tips == null)
					{
						goto IL_008a;
					}
					num = 0;
					break;
				case 3:
					if (self.StashedStoryTips.TryGetValue(logicID, out tips))
					{
						num = 1;
						break;
					}
					goto IL_008a;
				case 5:
					return (byte)(0) != 0;
				default:
					tips = null;
					num = ((self.StashedStoryTips == null) ? 4 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_008a:
					num = 5;
					break;
				}
			}
		}
	}
}
