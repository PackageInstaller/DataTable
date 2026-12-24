namespace VGame.Battle.Model
{
	public class BuffViewInfo
	{
		public int id;

		public int level;

		public int value_int;

		public FP value_fp;

		public EBuffViewState viewState;

		public EBuffValueState valueState;

		public PassiveSkillInstance pSkill;

		public BuffViewInfo(int _id, int _level, FP Value, EBuffViewState newViewState, EBuffValueState newValueState, PassiveSkillInstance _pSkill)
		{
			id = _id;
			level = _level;
			value_int = (int)(long)(Value);
			value_fp = Value;
			viewState = newViewState;
			valueState = newValueState;
			pSkill = _pSkill;
		}

		public void SetViewState(EBuffViewState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			BuffViewInfo buffViewInfo = default;
			while (true)
			{
				BuffViewInfo buffViewInfo2;
				int num3;
				switch (num)
				{
				case 2:
					buffViewInfo2 = this;
					num3 = (int)newState;
					if (TraceRt.On)
					{
						num2 = num3;
						buffViewInfo = buffViewInfo2;
						num = 1;
						continue;
					}
					goto IL_0094;
				case 1:
					buffViewInfo2 = buffViewInfo;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((823131786), (-374850377))));
					goto IL_0094;
				case 3:
					{
						buffViewInfo.viewState = (EBuffViewState)num2;
						return;
					}
					IL_0094:
					num2 = num3;
					buffViewInfo = buffViewInfo2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-344781590), (-151314869))));
			goto IL_0076;
		}

		public void SetValueState(EBuffValueState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0059;
			IL_0059:
			num = 0;
			goto IL_0008;
			IL_0008:
			BuffViewInfo buffViewInfo = default;
			int num2 = default;
			while (true)
			{
				BuffViewInfo buffViewInfo2;
				int num3;
				switch (num)
				{
				case 2:
					buffViewInfo2 = buffViewInfo;
					num3 = TraceRt.WI((num2), (267530701));
					goto IL_0073;
				case 0:
					buffViewInfo2 = this;
					num3 = (int)newState;
					if (TraceRt.On)
					{
						num2 = num3;
						buffViewInfo = buffViewInfo2;
						num = 2;
						continue;
					}
					goto IL_0073;
				case 1:
					{
						buffViewInfo.valueState = (EBuffValueState)num2;
						return;
					}
					IL_0073:
					num2 = num3;
					buffViewInfo = buffViewInfo2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((321776763));
			goto IL_0059;
		}

		public void ChangeValue(int newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 0;
			goto IL_0008;
			IL_0008:
			BuffViewInfo buffViewInfo = default;
			int num2 = default;
			while (true)
			{
				BuffViewInfo buffViewInfo2;
				int num3;
				switch (num)
				{
				case 3:
					buffViewInfo2 = buffViewInfo;
					num3 = TraceRt.WI((num2), (265539220));
					goto IL_0074;
				case 0:
					buffViewInfo2 = this;
					num3 = newValue;
					if (TraceRt.On)
					{
						num2 = num3;
						buffViewInfo = buffViewInfo2;
						num = 3;
						continue;
					}
					goto IL_0074;
				case 1:
					{
						buffViewInfo.value_int = num2;
						return;
					}
					IL_0074:
					num2 = num3;
					buffViewInfo = buffViewInfo2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((419197142), (newValue));
			goto IL_0062;
		}

		public void ChangeValue(FP newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 0;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			BuffViewInfo buffViewInfo = default;
			while (true)
			{
				BuffViewInfo buffViewInfo2;
				FP fP2;
				switch (num)
				{
				case 0:
					buffViewInfo2 = this;
					fP2 = newValue;
					if (TraceRt.On)
					{
						fP = fP2;
						buffViewInfo = buffViewInfo2;
						num = 3;
						continue;
					}
					goto IL_0088;
				case 3:
					buffViewInfo2 = buffViewInfo;
					fP2 = __TraceHelpers.W_FP((fP), (531042953));
					goto IL_0088;
				case 1:
					{
						buffViewInfo.value_fp = fP;
						return;
					}
					IL_0088:
					fP = fP2;
					buffViewInfo = buffViewInfo2;
					num = 1;
					continue;
				}
				break;
			}
			int num2 = 241159268;
			long serializedValue = newValue._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_004f;
		}

		public void ChangeBuff(int _id, int _level, FP Value, EBuffViewState newState, EBuffValueState newValueState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_006c;
			IL_006c:
			num = 3;
			goto IL_000b;
			IL_000b:
			BuffViewInfo buffViewInfo = default;
			int num2 = default;
			BuffViewInfo buffViewInfo3 = default;
			int num4 = default;
			int num11 = default;
			BuffViewInfo buffViewInfo12 = default;
			BuffViewInfo buffViewInfo8 = default;
			int num7 = default;
			BuffViewInfo buffViewInfo7 = default;
			FP fP2 = default;
			int num6 = default;
			BuffViewInfo buffViewInfo5 = default;
			while (true)
			{
				BuffViewInfo buffViewInfo10;
				int num9;
				BuffViewInfo buffViewInfo11;
				int num10;
				BuffViewInfo buffViewInfo9;
				int num8;
				BuffViewInfo buffViewInfo4;
				int num5;
				BuffViewInfo buffViewInfo6;
				FP fP;
				BuffViewInfo buffViewInfo2;
				int num3;
				switch (num)
				{
				case 8:
					buffViewInfo10 = buffViewInfo;
					num9 = TraceRt.WI((num2), (464994536));
					goto IL_028f;
				case 12:
					buffViewInfo3.level = num4;
					buffViewInfo11 = this;
					num10 = (int)(long)(Value);
					if (TraceRt.On)
					{
						num11 = num10;
						buffViewInfo12 = buffViewInfo11;
						num = 9;
						continue;
					}
					goto IL_0235;
				case 2:
					buffViewInfo9 = buffViewInfo8;
					num8 = TraceRt.WI((num7), (0x3CBA6EE6 ^ 565143771));
					goto IL_01fd;
				case 1:
					buffViewInfo7.value_fp = fP2;
					buffViewInfo4 = this;
					num5 = (int)newState;
					if (TraceRt.On)
					{
						num6 = num5;
						buffViewInfo5 = buffViewInfo4;
						num = 5;
						continue;
					}
					goto IL_0271;
				case 3:
					buffViewInfo9 = this;
					num8 = _id;
					if (TraceRt.On)
					{
						num7 = num8;
						buffViewInfo8 = buffViewInfo9;
						num = 2;
						continue;
					}
					goto IL_01fd;
				case 6:
					buffViewInfo12.value_int = num11;
					buffViewInfo6 = this;
					fP = Value;
					if (TraceRt.On)
					{
						fP2 = fP;
						buffViewInfo7 = buffViewInfo6;
						num = 0;
						continue;
					}
					goto IL_0253;
				case 9:
					buffViewInfo11 = buffViewInfo12;
					num10 = TraceRt.WI((num11), (1746159116 ^ 0x647588FF));
					goto IL_0235;
				case 10:
					buffViewInfo5.viewState = (EBuffViewState)num6;
					buffViewInfo10 = this;
					num9 = (int)newValueState;
					if (TraceRt.On)
					{
						num2 = num9;
						buffViewInfo = buffViewInfo10;
						num = 8;
						continue;
					}
					goto IL_028f;
				case 11:
					buffViewInfo8.id = num7;
					buffViewInfo2 = this;
					num3 = _level;
					if (TraceRt.On)
					{
						num4 = num3;
						buffViewInfo3 = buffViewInfo2;
						num = 13;
						continue;
					}
					goto IL_0218;
				case 0:
					buffViewInfo6 = buffViewInfo7;
					fP = __TraceHelpers.W_FP((fP2), (283324268));
					goto IL_0253;
				case 5:
					buffViewInfo4 = buffViewInfo5;
					num5 = TraceRt.WI((num6), (322035609));
					goto IL_0271;
				case 13:
					buffViewInfo2 = buffViewInfo3;
					num3 = TraceRt.WI((num4), (ExprUtility.Add((-716488064), (844482759))));
					goto IL_0218;
				case 4:
					{
						buffViewInfo.valueState = (EBuffValueState)num2;
						return;
					}
					IL_01fd:
					num7 = num8;
					buffViewInfo8 = buffViewInfo9;
					num = 11;
					continue;
					IL_0218:
					num4 = num3;
					buffViewInfo3 = buffViewInfo2;
					num = 12;
					continue;
					IL_028f:
					num2 = num9;
					buffViewInfo = buffViewInfo10;
					num = 4;
					continue;
					IL_0253:
					fP2 = fP;
					buffViewInfo7 = buffViewInfo6;
					num = 1;
					continue;
					IL_0235:
					num11 = num10;
					buffViewInfo12 = buffViewInfo11;
					num = 6;
					continue;
					IL_0271:
					num6 = num5;
					buffViewInfo5 = buffViewInfo4;
					num = 10;
					continue;
				}
				break;
			}
			int num12 = ExprUtility.Multiply((1335142553), (-781990442));
			long serializedValue = Value._serializedValue;
			TraceRt.E3((num12), (_id), (_level), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_006c;
		}
	}
}
