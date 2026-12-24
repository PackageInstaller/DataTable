namespace VGame.Battle.Function
{
	public static class BattleSceneWorkerLifecycle
	{
		public unsafe static bool TryStopBeforeSceneDispose(Scene battleScene)
		{
			int num = ((battleScene != null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = (ThreadBoundary.IsHostWorkerThread() ? 4 : 0);
					break;
				case 9:
				{
					BattleRecordWorker battleRecordWorker = new BattleRecordWorker(((Entity)(battleScene)).GetComponent<BattleRecordComponent>());
					num = ((!((BattleRecordWorker*)((nint)(&battleRecordWorker)))->Stop()) ? 3 : 1);
					break;
				}
				case 5:
					Log.Error((string)("Battle scene disposal blocked: live PVE worker is still running."));
					return (byte)(0) != 0;
				case 6:
					Log.Error((string)("Battle scene disposal blocked: PVP worker is still running."));
					return (byte)(0) != 0;
				case 4:
					Log.Error((string)("Battle scene disposal cannot stop workers from the battle worker thread."));
					return (byte)(0) != 0;
				default:
					return (byte)(1) != 0;
				case 3:
					Log.Error((string)("Battle scene disposal blocked: replay worker is still running."));
					return (byte)(0) != 0;
				case 0:
				{
					PvpBattleWorker pvpBattleWorker = new PvpBattleWorker(((Entity)(battleScene)).GetComponent<LockStepComponent>());
					num = ((!((PvpBattleWorker*)((nint)(&pvpBattleWorker)))->Stop()) ? 6 : 2);
					break;
				}
				case 2:
				{
					LocalBattleWorker localBattleWorker = new LocalBattleWorker(((Entity)(battleScene)).GetComponent<LocalBattleComponent>());
					num = ((!((LocalBattleWorker*)((nint)(&localBattleWorker)))->Stop()) ? 5 : 9);
					break;
				}
				case 1:
					BattleWorldChannel.ClearPreviewChannel((Scene)(battleScene));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}
	}
}
