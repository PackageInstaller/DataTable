namespace VGame.YIUI.CultivationMain
{
	public static class CultivationHeadHudLayout
	{
		public const int MaxPosition = 4;

		private static readonly Vector2[] headLocalCache;

		private static readonly int[] headLocalFrame;

		static CultivationHeadHudLayout()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= ExprUtility.Add((2018297415), (-2018297411)))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					headLocalFrame[num2] = -1;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					headLocalCache = new Vector2[4];
					headLocalFrame = new int[ExprUtility.Add((2018297415), (-2018297411))];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 0;
			}
		}

		public static Vector2 GetSlotAnchoredPosition(int position, EHeadHudSlot slot, Transform headNode, bool isFocusing, bool hasVisibleRP = false)
		{
			int num = 1;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				Vector2 vector3;
				switch (num)
				{
				case 2:
					return Vector2.zero;
				case 0:
					vector3 = vector;
					vector2.y -= 1402030741;
					goto IL_00ae;
				case 4:
					vector3 = CultivationHeadHudLayout.GetHeadLocalPoint((position), (Transform)(headNode));
					vector2 = CultivationHeadHudLayout.GetSlotShift((EHeadHudSlot)((int)slot), ((isFocusing ? ((byte)1) : ((byte)0))) != 0);
					if ((slot == (EHeadHudSlot)ExprUtility.Multiply((-1691519837), (0))) & hasVisibleRP)
					{
						vector = vector3;
						num = 0;
						break;
					}
					goto IL_00ae;
				default:
					num = ((!(UnityEngine.Object)(headNode) == (UnityEngine.Object)(null)) ? 4 : 2);
					break;
				case 3:
					{
						return (vector) - (vector2);
					}
					IL_00ae:
					vector = vector3;
					num = 3;
					break;
				}
			}
		}

		public static Vector2 GetSlotShift(EHeadHudSlot slot, bool isFocusing)
		{
			switch (slot)
			{
			case EHeadHudSlot.StoryBubble:
				if (isFocusing)
				{
					return CultivationConstants.HeadHudStoryBubbleShiftFocus;
				}
				return CultivationConstants.HeadHudStoryBubbleShiftOverview;
			case EHeadHudSlot.ScheduleStatus:
				return CultivationConstants.HeadHudScheduleStatusShift;
			case EHeadHudSlot.RPBubble:
				if (!isFocusing)
				{
					return CultivationConstants.HeadHudRPBubbleShiftOverview;
				}
				return CultivationConstants.HeadHudRPBubbleShiftFocus;
			default:
				return 0 switch
				{
					_ => Vector2.zero, 
				};
			}
		}

		private static Vector2 GetHeadLocalPoint(int position, Transform headNode)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (position >= ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto IL_0026;
					}
					num = 1;
					break;
				case 5:
					return ((UICameraMgr)(UICameraMgr.Instance)).WorldToLocalPoint((((Transform)(headNode)).position));
				default:
					if (position >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 1:
					num = ((headLocalFrame[position] != Time.frameCount) ? 0 : 3);
					break;
				case 3:
					return headLocalCache[position];
				case 0:
					{
						headLocalCache[position] = ((UICameraMgr)(UICameraMgr.Instance)).WorldToLocalPoint((((Transform)(headNode)).position));
						headLocalFrame[position] = Time.frameCount;
						return headLocalCache[position];
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}
	}
}
