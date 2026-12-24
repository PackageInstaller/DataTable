namespace VGame.Battle.Model
{
	public class PreInputKeyQueue : FixedLengthQueue<SPreInputValue>
	{
		public FP CheckInterval = (FP)(645235676);

		private FP _checkedTimestamp = (FP)(0);

		public bool WaitForCheck => (ET.Game.FixedTime) >= (_checkedTimestamp);

		public PreInputKeyQueue(int length)
			: base(length)
		{
			CheckInterval = ((TbParam)(((Tables)(CfgManager.tables)).TbParam)).JumpCd;
			CheckInterval = (FP)(645235676);
		}

		public void ResetCheckTime(FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 4;
			goto IL_0008;
			IL_0008:
			PreInputKeyQueue preInputKeyQueue3 = default;
			FP fP3 = default;
			FP fP = default;
			PreInputKeyQueue preInputKeyQueue = default;
			while (true)
			{
				PreInputKeyQueue preInputKeyQueue4;
				FP fP4;
				PreInputKeyQueue preInputKeyQueue2;
				FP fP2;
				switch (num)
				{
				case 6:
					preInputKeyQueue3._checkedTimestamp = fP3;
					return;
				case 7:
					preInputKeyQueue4 = this;
					fP4 = (ET.Game.FixedTime) + (time);
					if (TraceRt.On)
					{
						fP = fP4;
						preInputKeyQueue = preInputKeyQueue4;
						num = 1;
						continue;
					}
					goto IL_0155;
				case 3:
					preInputKeyQueue2 = this;
					fP2 = (ET.Game.FixedTime) + (CheckInterval);
					if (TraceRt.On)
					{
						fP3 = fP2;
						preInputKeyQueue3 = preInputKeyQueue2;
						num = 2;
						continue;
					}
					goto IL_013a;
				case 4:
					num = ((!(time) == ((FP)(0))) ? 7 : 3);
					continue;
				case 1:
					preInputKeyQueue4 = preInputKeyQueue;
					fP4 = __TraceHelpers.W_FP((fP), (1012312507 ^ 0x25FFBF83));
					goto IL_0155;
				case 2:
					preInputKeyQueue2 = preInputKeyQueue3;
					fP2 = __TraceHelpers.W_FP((fP3), (252297965));
					goto IL_013a;
				case 0:
					{
						preInputKeyQueue._checkedTimestamp = fP;
						return;
					}
					IL_0155:
					fP = fP4;
					preInputKeyQueue = preInputKeyQueue4;
					num = 0;
					continue;
					IL_013a:
					fP3 = fP2;
					preInputKeyQueue3 = preInputKeyQueue2;
					num = 6;
					continue;
				}
				break;
			}
			int num2 = 33992522;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0068;
		}

		protected override void OnDrop(SPreInputValue item)
		{
			((FixedLengthQueue<SPreInputValue>)(this)).OnDrop((item));
		}
	}
}
