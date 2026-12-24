namespace VGame.Battle.Model
{
	public sealed class BattleEntryRequest
	{
		public bool ChangeStartScene;

		public int SceneId;

		public EPreBattleType PreBattleType;

		public bool NeedRecordPve;

		public bool EnablePveWorker = (byte)(1) != 0;

		public bool EnablePvpWorker = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool EnableTurnRes = (byte)(1) != 0;

		public bool DeferCharacterRes = (byte)(1) != 0;

		public bool DeferMainPresentation = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public string FakeSptName;

		public int Seed;

		private const string KeyPveWorker = "VGame.BattleEntryRequest.EnablePveWorker";

		private const string KeyPvpWorker = "VGame.BattleEntryRequest.EnablePvpWorker";

		private const string KeyTurnRes = "VGame.BattleEntryRequest.EnableTurnRes";

		private const string KeyDeferCharacterRes = "VGame.BattleEntryRequest.DeferCharacterRes";

		public static BattleEntryRequest Current { get; } = new BattleEntryRequest();

		public static bool HasLocalOverrides
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				TraceRt.E0((250480802));
				goto IL_002f;
			}
		}

		public void Reset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_01e2;
			IL_01e2:
			num = 8;
			goto IL_000b;
			IL_000b:
			BattleEntryRequest battleEntryRequest8 = default;
			int num7 = default;
			int num3 = default;
			BattleEntryRequest battleEntryRequest2 = default;
			BattleEntryRequest battleEntryRequest = default;
			int num2 = default;
			BattleEntryRequest battleEntryRequest4 = default;
			int num5 = default;
			BattleEntryRequest battleEntryRequest6 = default;
			object obj2 = default;
			BattleEntryRequest battleEntryRequest11 = default;
			int num10 = default;
			while (true)
			{
				BattleEntryRequest battleEntryRequest12;
				int num11;
				BattleEntryRequest battleEntryRequest9;
				int num8;
				BattleEntryRequest battleEntryRequest3;
				int num4;
				BattleEntryRequest battleEntryRequest7;
				int num6;
				BattleEntryRequest battleEntryRequest10;
				int num9;
				BattleEntryRequest battleEntryRequest5;
				object obj;
				switch (num)
				{
				case 12:
					battleEntryRequest8.ChangeStartScene = (byte)num7 != 0;
					battleEntryRequest12 = this;
					num11 = 0;
					if (TraceRt.On)
					{
						num3 = num11;
						battleEntryRequest2 = battleEntryRequest12;
						num = 9;
						continue;
					}
					goto IL_0215;
				case 13:
					battleEntryRequest9 = battleEntryRequest;
					num8 = TraceRt.WI((num2), (1651462076 ^ 0x7FF454BF));
					goto IL_028c;
				case 10:
					battleEntryRequest3 = battleEntryRequest4;
					num4 = TraceRt.WI((num5), (ExprUtility.Xor((554200713), (848321279))));
					goto IL_0232;
				case 11:
					battleEntryRequest6.FakeSptName = (string)obj2;
					battleEntryRequest9 = this;
					num8 = 0;
					if (TraceRt.On)
					{
						num2 = num8;
						battleEntryRequest = battleEntryRequest9;
						num = 13;
						continue;
					}
					goto IL_028c;
				case 0:
					battleEntryRequest7 = battleEntryRequest8;
					num6 = TraceRt.WI((num7), (12925327));
					goto IL_01fa;
				case 6:
					battleEntryRequest10 = battleEntryRequest11;
					num9 = TraceRt.WI((num10), (149002220));
					goto IL_0250;
				case 7:
					battleEntryRequest11.NeedRecordPve = (byte)num10 != 0;
					battleEntryRequest5 = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						battleEntryRequest6 = battleEntryRequest5;
						num = 5;
						continue;
					}
					goto IL_026e;
				case 9:
					battleEntryRequest12 = battleEntryRequest2;
					num11 = TraceRt.WI((num3), (236570441));
					goto IL_0215;
				case 4:
					battleEntryRequest4.PreBattleType = (EPreBattleType)num5;
					battleEntryRequest10 = this;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num10 = num9;
						battleEntryRequest11 = battleEntryRequest10;
						num = 6;
						continue;
					}
					goto IL_0250;
				case 8:
					battleEntryRequest7 = this;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						battleEntryRequest8 = battleEntryRequest7;
						num = 0;
						continue;
					}
					goto IL_01fa;
				case 5:
					battleEntryRequest5 = battleEntryRequest6;
					obj = obj2;
					TraceRt.WO((obj), (400149494));
					goto IL_026e;
				case 3:
					battleEntryRequest2.SceneId = num3;
					battleEntryRequest3 = this;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						battleEntryRequest4 = battleEntryRequest3;
						num = 10;
						continue;
					}
					goto IL_0232;
				case 2:
					{
						battleEntryRequest.Seed = num2;
						return;
					}
					IL_0232:
					num5 = num4;
					battleEntryRequest4 = battleEntryRequest3;
					num = 4;
					continue;
					IL_028c:
					num2 = num8;
					battleEntryRequest = battleEntryRequest9;
					num = 2;
					continue;
					IL_026e:
					obj2 = obj;
					battleEntryRequest6 = battleEntryRequest5;
					num = 11;
					continue;
					IL_0250:
					num10 = num9;
					battleEntryRequest11 = battleEntryRequest10;
					num = 7;
					continue;
					IL_01fa:
					num7 = num6;
					battleEntryRequest8 = battleEntryRequest7;
					num = 12;
					continue;
					IL_0215:
					num3 = num11;
					battleEntryRequest2 = battleEntryRequest12;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((208653392));
			goto IL_01e2;
		}

		public void LoadLocalOverrides()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((220824147));
			}
		}

		public void SaveLocalOverrides()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((30792442));
			}
		}

		public void ClearLocalOverrides()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_011d;
			IL_011d:
			num = 4;
			goto IL_000b;
			IL_000b:
			BattleEntryRequest battleEntryRequest6 = default;
			int num4 = default;
			BattleEntryRequest battleEntryRequest3 = default;
			BattleEntryRequest battleEntryRequest4 = default;
			int num5 = default;
			int num9 = default;
			BattleEntryRequest battleEntryRequest9 = default;
			BattleEntryRequest battleEntryRequest = default;
			int num2 = default;
			while (true)
			{
				BattleEntryRequest battleEntryRequest2;
				int num3;
				BattleEntryRequest battleEntryRequest7;
				int num7;
				BattleEntryRequest battleEntryRequest8;
				int num8;
				BattleEntryRequest battleEntryRequest5;
				int num6;
				switch (num)
				{
				case 4:
					battleEntryRequest6 = new BattleEntryRequest();
					battleEntryRequest2 = this;
					num3 = (battleEntryRequest6.EnablePveWorker ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num3;
						battleEntryRequest3 = battleEntryRequest2;
						num = 6;
						continue;
					}
					goto IL_016f;
				case 5:
					battleEntryRequest7 = battleEntryRequest4;
					num7 = TraceRt.WI((num5), (511576106));
					goto IL_01a9;
				case 0:
					battleEntryRequest3.EnablePveWorker = (byte)num4 != 0;
					battleEntryRequest8 = this;
					num8 = (battleEntryRequest6.EnablePvpWorker ? 1 : 0);
					if (TraceRt.On)
					{
						num9 = num8;
						battleEntryRequest9 = battleEntryRequest8;
						num = 3;
						continue;
					}
					goto IL_018b;
				case 9:
					battleEntryRequest9.EnablePvpWorker = (byte)num9 != 0;
					battleEntryRequest7 = this;
					num7 = (battleEntryRequest6.EnableTurnRes ? 1 : 0);
					if (TraceRt.On)
					{
						num5 = num7;
						battleEntryRequest4 = battleEntryRequest7;
						num = 5;
						continue;
					}
					goto IL_01a9;
				case 1:
					battleEntryRequest5 = battleEntryRequest;
					num6 = TraceRt.WI((num2), (69094540));
					goto IL_01c7;
				case 3:
					battleEntryRequest8 = battleEntryRequest9;
					num8 = TraceRt.WI((num9), (ExprUtility.Multiply((410202903), (-248467732))));
					goto IL_018b;
				case 2:
					battleEntryRequest4.EnableTurnRes = (byte)num5 != 0;
					battleEntryRequest5 = this;
					num6 = (battleEntryRequest6.DeferCharacterRes ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num6;
						battleEntryRequest = battleEntryRequest5;
						num = 1;
						continue;
					}
					goto IL_01c7;
				case 6:
					battleEntryRequest2 = battleEntryRequest3;
					num3 = TraceRt.WI((num4), (460534272));
					goto IL_016f;
				case 8:
					{
						battleEntryRequest.DeferCharacterRes = (byte)num2 != 0;
						return;
					}
					IL_01a9:
					num5 = num7;
					battleEntryRequest4 = battleEntryRequest7;
					num = 2;
					continue;
					IL_01c7:
					num2 = num6;
					battleEntryRequest = battleEntryRequest5;
					num = 8;
					continue;
					IL_016f:
					num4 = num3;
					battleEntryRequest3 = battleEntryRequest2;
					num = 0;
					continue;
					IL_018b:
					num9 = num8;
					battleEntryRequest9 = battleEntryRequest8;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1647889643), (-540670854))));
			goto IL_011d;
		}
	}
}
