namespace VGame.FunctionView
{
	internal static class CultivationAnimPlaybackTracker
	{
		private static readonly HashSet<(int characterID, int actionStage, ECultivationAnimState animState)> s_playedKeys = new HashSet<(int, int, ECultivationAnimState)>();

		private static readonly HashSet<(int characterID, int actionStage, ECultivationAnimVariant variant)> s_variantKeys = new HashSet<(int, int, ECultivationAnimVariant)>();

		private static readonly Dictionary<(int characterID, int actionStage), ECultivationAnimVariant> s_lastVariants = new Dictionary<(int, int), ECultivationAnimVariant>();

		public unsafe static bool HasPlayed(ECultivationAnimState animState, int characterID)
		{
			int num = 2;
			(int, int, ECultivationAnimState) tuple = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((HashSet<(int, int, ECultivationAnimState)>)(s_playedKeys)).Contains((tuple));
				}
				num = (CultivationAnimPlaybackTracker.TryGetKey((ECultivationAnimState)((int)animState), (characterID), out *((int characterID, int actionStage, ECultivationAnimState animState)*)((UIntPtr)(&tuple))) ? 0 : 1);
			}
		}

		public unsafe static void MarkPlayed(ECultivationAnimState animState, int characterID)
		{
			int num = 0;
			(int, int, ECultivationAnimState) tuple = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CultivationAnimPlaybackTracker.TryGetKey((ECultivationAnimState)((int)animState), (characterID), out *((int characterID, int actionStage, ECultivationAnimState animState)*)((UIntPtr)(&tuple))))
					{
						break;
					}
					return;
				case 1:
					((HashSet<(int, int, ECultivationAnimState)>)(s_playedKeys)).Add((tuple));
					return;
				}
				num = 1;
			}
		}

		public unsafe static bool HasPlayedVariant(ECultivationAnimVariant variant, int characterID)
		{
			int num = 0;
			(int, int, ECultivationAnimVariant) tuple = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((HashSet<(int, int, ECultivationAnimVariant)>)(s_variantKeys)).Contains((tuple));
				}
				num = ((!CultivationAnimPlaybackTracker.TryGetVariantKey((ECultivationAnimVariant)((int)variant), (characterID), out *((int characterID, int actionStage, ECultivationAnimVariant variant)*)((UIntPtr)(&tuple)))) ? 1 : 2);
			}
		}

		public unsafe static void MarkVariantPlayed(ECultivationAnimVariant variant, int characterID)
		{
			int num = 0;
			(int, int, ECultivationAnimVariant) tuple = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((HashSet<(int, int, ECultivationAnimVariant)>)(s_variantKeys)).Add((tuple));
					return;
				}
				if (CultivationAnimPlaybackTracker.TryGetVariantKey((ECultivationAnimVariant)((int)variant), (characterID), out *((int characterID, int actionStage, ECultivationAnimVariant variant)*)((UIntPtr)(&tuple))))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe static void SetLastVariant(ECultivationAnimVariant variant, int characterID)
		{
			int num = 0;
			(int, int) key = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					s_lastVariants[key] = variant;
					return;
				}
				if (CultivationAnimPlaybackTracker.TryGetStageKey((characterID), out *((int characterID, int actionStage)*)((UIntPtr)(&key))))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe static bool TryGetLastVariant(int characterID, out ECultivationAnimVariant variant)
		{
			int num = 2;
			(int, int) key = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return s_lastVariants.TryGetValue(key, out variant);
				}
				variant = (ECultivationAnimVariant)ExprUtility.Multiply((-1691519837), (0));
				num = ((!CultivationAnimPlaybackTracker.TryGetStageKey((characterID), out *((int characterID, int actionStage)*)((UIntPtr)(&key)))) ? 1 : 0);
			}
		}

		public static void Clear()
		{
			((HashSet<(int, int, ECultivationAnimState)>)(s_playedKeys)).Clear();
			((HashSet<(int, int, ECultivationAnimVariant)>)(s_variantKeys)).Clear();
			s_lastVariants.Clear();
			CultivationShow0Tracker.Clear();
		}

		private static bool TryGetStageKey(int characterID, out (int characterID, int actionStage) key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					key = default;
					num = ((characterID > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
					break;
				case 2:
				{
					int item = (int)CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)CultivationAnimPlaybackTracker.GetScheduleStage()));
					key = (characterID: characterID, actionStage: item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				}
			}
		}

		private static bool TryGetKey(ECultivationAnimState animState, int characterID, out (int characterID, int actionStage, ECultivationAnimState animState) key)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					key = default;
					num = ((characterID > 0) ? 0 : 1);
					break;
				case 0:
				{
					int item = (int)CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)CultivationAnimPlaybackTracker.GetScheduleStage()));
					key = (characterID: characterID, actionStage: item, animState: animState);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				}
			}
		}

		private static bool TryGetVariantKey(ECultivationAnimVariant variant, int characterID, out (int characterID, int actionStage, ECultivationAnimVariant variant) key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					key = default;
					num = ((characterID > 0) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					int item = (int)CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)CultivationAnimPlaybackTracker.GetScheduleStage()));
					key = (characterID: characterID, actionStage: item, variant: variant);
					return (byte)(1) != 0;
				}
				}
			}
		}

		private static cfg.Cultivation.EScheduleStageType GetScheduleStage()
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						return (cfg.Cultivation.EScheduleStageType)-1;
					}
					break;
				case 1:
					return ((IStoryDataProvider)(storyDataProvider)).GetScheduleStage();
				}
				num = 1;
			}
		}
	}
}
