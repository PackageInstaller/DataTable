namespace VGame.YIUI.BattleJumpText
{
	public static class HeadJumpTextMount
	{
		private static readonly Dictionary<long, RectTransform> Mounts = new Dictionary<long, RectTransform>();

		public static Transform FallbackParent { get; set; }

		public static void Set(long unitId, RectTransform root)
		{
			if (unitId == 0L)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(root))
					{
						return;
					}
					break;
				case 1:
					Mounts[unitId] = root;
					return;
				}
				num = 1;
			}
		}

		public static void Remove(long unitId, RectTransform root, bool detachChildren)
		{
			int num;
			if (unitId != 0L)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_002e;
			IL_002e:
			if (detachChildren)
			{
				num = 0;
				goto IL_0008;
			}
			return;
			IL_0008:
			RectTransform value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Mounts.Remove(unitId);
					break;
				case 2:
					if ((UnityEngine.Object)(value) == (UnityEngine.Object)(root))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					HeadJumpTextMount.DetachChildren((RectTransform)(root));
					return;
				default:
					if (Mounts.TryGetValue(unitId, out value))
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			goto IL_002e;
		}

		public static bool TryGet(long unitId, out RectTransform root)
		{
						goto __obf_state_1015_default;
			__obf_state_1015_2:
				root = null;
				if (Mounts.ContainsKey(unitId))
				{
					goto __obf_state_1015_4;
				}
				goto IL_0064;
			__obf_state_1015_default:
				if (Mounts.TryGetValue(unitId, out root))
				{
					goto __obf_state_1015_5;
				}
				goto IL_0082;
			__obf_state_1015_1:
				return (byte)(1) != 0;
			__obf_state_1015_4:
				Mounts.Remove(unitId);
				goto IL_0064;
			__obf_state_1015_5:
				if ((UnityEngine.Object)(root))
				{
					goto __obf_state_1015_1;
				}
				goto IL_0082;
			__obf_state_1015_3:
				{
					return (byte)(0) != 0;
				}
			IL_0064:
				goto __obf_state_1015_3;
			IL_0082:
				goto __obf_state_1015_2;


		}

		private static void DetachChildren(RectTransform root)
		{
			int num2 = default;
			RectTransform rectTransform = default;
						goto __obf_state_1016_default;
			__obf_state_1016_4:
				if (num2 >= 0)
				{
					goto __obf_state_1016_2;
				}
				return;
			__obf_state_1016_2:
				rectTransform = ((Transform)(root)).GetChild((num2)) as RectTransform;
				if ((UnityEngine.Object)(rectTransform))
				{
					goto __obf_state_1016_1;
				}
				goto IL_002d;
			__obf_state_1016_5:
				num2 = ExprUtility.Subtract((((Transform)(root)).childCount), (1));
				goto IL_003d;
			__obf_state_1016_1:
				((Transform)(rectTransform)).SetParent((Transform)(HeadJumpTextMount.FallbackParent), (((byte)(0))) != 0);
				((RectTransform)(rectTransform)).anchoredPosition = ((Vector2.one) * (-606114301));
				goto IL_002d;
			__obf_state_1016_0:
				num2 -= 1;
				goto IL_003d;
			__obf_state_1016_default:
				if (!(UnityEngine.Object)(root))
				{
					return;
				}
				goto __obf_state_1016_3;
			__obf_state_1016_3:
				{
					if ((UnityEngine.Object)(HeadJumpTextMount.FallbackParent))
					{
						goto __obf_state_1016_5;
					}
					return;
				}
			IL_002d:
				goto __obf_state_1016_0;
			IL_003d:
				goto __obf_state_1016_4;


		}
	}
}
