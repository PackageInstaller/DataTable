namespace VGame.Battle.Function
{
	public static class BattleExternalCalls
	{
		public static void TickFrameLog(BattleScriptComponent battleSpt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					TraceRt.ExternalExit();
					return;
				case 2:
					num = ((!UnityUtil.IsEditor && !Log.EnableStateLog) ? 1 : 0);
					continue;
				case 0:
				{
					int num2 = 1;
					TraceRt.ExternalEnter((252457955));
					BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)num2)));
					try
					{
						switch (0)
						{
						default:
							((BattleScriptComponent)(battleSpt)).TickFrameLog();
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					TraceRt.ExternalExit();
					return;
				}
				}
				break;
			}
			TraceRt.E0((203585934));
			goto IL_003c;
		}

		public static void RecordBattleInfo(BattleScriptComponent battleSpt)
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
			{
				int num2 = 1;
				TraceRt.ExternalEnter((98636496));
				BattleCallContext.ContextScope contextScope = BattleCallContext.Push((EBattleCallContext)(((byte)num2)));
				try
				{
					switch (0)
					{
					default:
						((BattleScriptComponent)(battleSpt)).RecordBattleInfo();
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)contextScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				TraceRt.ExternalExit();
				return;
			}
			}
			TraceRt.E0((289058513));
			goto IL_002f;
		}
	}
}
