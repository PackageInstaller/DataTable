namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextGroupTracker
	{
		private class Entry
		{
			public JumpTextCountDownHandler Handler;

			public int AccumulatedValue;

			public int AccumulateCount;

			public float BaseScaleModifier;

			public float BaseDistanceScale;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public JumpTextGroupTracker <>4__this;

			public (long GroupOwnerId, int GroupSessionId) key;

			public JumpTextCountDownHandler handler;

			internal void <Track>b__0()
			{
				Entry value = default;
								goto __obf_state_1022_default;
				__obf_state_1022_default:
					if (<>4__this.activeGroups.TryGetValue(key, out value))
					{
						goto __obf_state_1022_2;
					}
					return;
				__obf_state_1022_1:
					<>4__this.activeGroups.Remove(key);
					return;
				__obf_state_1022_2:
					if (value.Handler == handler)
					{
						goto __obf_state_1022_1;
					}
					return;


			}
		}

		private readonly Dictionary<(long OwnerId, int SessionId), Entry> activeGroups = new Dictionary<(long, int), Entry>();

		public bool Prepare(JumpTextData data)
		{
			int num = 6;
			(long, int) key = default;
			Entry value = default;
			JumpTextCountDownHandler jumpTextCountDownHandler = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					key = (data.GroupOwnerId, data.GroupSessionId);
					if (activeGroups.TryGetValue(key, out value))
					{
						num = 7;
						break;
					}
					goto IL_01cc;
				case 9:
				{
					JumpTextCountDownHandler handler = value.Handler;
					if (handler == null)
					{
						jumpTextCountDownHandler = handler;
						num = 11;
					}
					else
					{
						jumpTextCountDownHandler = handler;
						num = 2;
					}
					break;
				}
				case 2:
					((JumpTextCountDownHandler)(jumpTextCountDownHandler)).PlayEnd();
					goto case 11;
				case 7:
					data.Value += value.AccumulatedValue;
					data.AccumulateCount = value.AccumulateCount + ExprUtility.Xor((-2097817526), (-2097817525));
					data.ScaleModifier = value.BaseScaleModifier;
					data.CalcDistanceScale = value.BaseDistanceScale;
					if (data.jumpTextDurationType != (JumpTextDurationType)(1))
					{
						num = 0;
						break;
					}
					goto IL_01e6;
				case 5:
					if (((JumpTextCountDownHandler)(value.Handler)).TryAccumulate((JumpTextData)(data)))
					{
						num = 3;
						break;
					}
					goto IL_01e6;
				default:
					num = ((data.GroupSessionId > 0) ? 1 : 10);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					value.AccumulatedValue = data.Value;
					value.AccumulateCount = data.AccumulateCount;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = 8;
					break;
				case 0:
					if (value.Handler != null)
					{
						num = 5;
						break;
					}
					goto IL_01e6;
				case 8:
					activeGroups.Remove(key);
					goto IL_01cc;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_01cc:
					num = 4;
					break;
					IL_01e6:
					num = 9;
					break;
				}
			}
		}

		public void Track(JumpTextData data, JumpTextCountDownHandler handler)
		{
			<>c__DisplayClass3_0 obj = default;
						goto __obf_state_1023_default;
			__obf_state_1023_default:
				obj = new <>c__DisplayClass3_0();
				obj.<>4__this = this;
				obj.handler = handler;
				if (data.GroupSessionId > 0)
				{
					goto __obf_state_1023_1;
				}
				return;
			__obf_state_1023_1:
				if (obj.handler == null)
				{
					return;
				}
				goto __obf_state_1023_0;
			__obf_state_1023_0:
				obj.key = (GroupOwnerId: data.GroupOwnerId, GroupSessionId: data.GroupSessionId);
				obj.handler.OnRecycled = obj.<Track>b__0;
				activeGroups[obj.key] = new Entry
				{
					Handler = obj.handler,
					AccumulatedValue = data.Value,
					AccumulateCount = data.AccumulateCount,
					BaseScaleModifier = data.ScaleModifier,
					BaseDistanceScale = data.CalcDistanceScale
				};
				return;


		}

		public void Reset()
		{
			activeGroups.Clear();
		}
	}
}
