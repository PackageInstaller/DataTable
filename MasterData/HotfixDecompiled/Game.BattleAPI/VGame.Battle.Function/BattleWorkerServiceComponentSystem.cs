namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattleWorkerServiceComponent))]
	public static class BattleWorkerServiceComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BattleWorkerServiceComponent_DestroySystem : DestroySystem<BattleWorkerServiceComponent>
		{
			protected override void Destroy(BattleWorkerServiceComponent self)
			{
				BattleWorkerServiceComponentSystem.Destroy((BattleWorkerServiceComponent)(self));
			}
		}

		[EntitySystem]
		private static void Destroy(this BattleWorkerServiceComponent self)
		{
			int num = 1;
			IBattleThreadHost battleThreadHost = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)("Battle worker service destroy: worker did not stop; preserving host for later join."));
					((IBattleThreadHost)(battleThreadHost)).AbandonWithoutDispose();
					return;
				case 2:
					num = ((!((IBattleThreadHost)(battleThreadHost)).Stop((5000))) ? 3 : 0);
					continue;
				case 0:
					battleThreadHost.Dispose();
					return;
				}
				battleThreadHost = ((BattleWorkerServiceComponent)(self)).Host;
				self.host = null;
				if (battleThreadHost == null)
				{
					return;
				}
				num = 2;
			}
		}

		public unsafe static bool EnsureRunning(this BattleWorkerServiceComponent self)
		{
			int num;
			if (self != null)
			{
				num = 0;
				goto IL_000b;
			}
			object obj = null;
			goto IL_031c;
			IL_000b:
			IBattleThreadHost battleThreadHost2 = default;
			object obj4 = default;
			object obj5 = default;
			IBattleThreadHost battleThreadHost = default;
			object obj2 = default;
			while (true)
			{
				object obj6;
				object obj3;
				switch (num)
				{
				case 8:
					obj6 = ((BattleWorkerServiceComponent)(self)).Host;
					goto IL_0329;
				case 11:
					if (((IBattleThreadHost)(battleThreadHost2)).Stop((5000)))
					{
						battleThreadHost2.Dispose();
						goto IL_016e;
					}
					num = 6;
					continue;
				case 18:
					if (((IBattleThreadHost)(((BattleWorkerServiceComponent)(self)).Host)).State == (BattleThreadHostState)2)
					{
						num = 4;
						continue;
					}
					goto IL_0116;
				case 1:
					if (((IBattleThreadHost)(((BattleWorkerServiceComponent)(self)).Host)).State == (BattleThreadHostState)2)
					{
						num = 15;
						continue;
					}
					goto IL_020d;
				case 2:
					return (byte)(0) != 0;
				case 5:
					obj3 = ((BattleWorkerServiceComponent)(self)).Host;
					goto IL_0336;
				case 13:
					battleThreadHost2 = (IBattleThreadHost)obj4;
					if (battleThreadHost2 != null)
					{
						num = 11;
						continue;
					}
					goto IL_0072;
				case 14:
					if (obj5 != null)
					{
						num = 1;
						continue;
					}
					goto IL_020d;
				case 17:
					self.host = null;
					goto IL_0072;
				case 16:
					battleThreadHost = new BattleThreadHost(new BattleThreadHostOptions
					{
						InputCapacity = 256,
						OutputCapacity = 256,
						AutonomousMaxCatchUpTicks = 4,
						ThreadName = "BattleLivePveWorker"
					});
					num = ((!((IBattleThreadHost)(battleThreadHost)).Start()) ? 10 : 9);
					continue;
				case 12:
					Log.Warning((string)("Battle shared worker leftover is still alive; starting a replacement."));
					goto IL_012e;
				case 7:
					if (!BattleThreadHost.TryClearLiveWorkers((string)("BattleLivePveWorker"), (5000), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						num = 12;
						continue;
					}
					goto IL_012e;
				case 6:
					Log.Error((string)("Battle shared worker did not stop; abandoning it and starting a replacement."));
					((IBattleThreadHost)(battleThreadHost2)).AbandonWithoutDispose();
					goto IL_016e;
				case 10:
					battleThreadHost.Dispose();
					Log.Error((string)("Battle worker service failed to start its persistent worker."));
					return (byte)(0) != 0;
				case 15:
					if (((IBattleThreadHost)(((BattleWorkerServiceComponent)(self)).Host)).SessionState != BattleWorkerSessionState.Idle)
					{
						num = 2;
						continue;
					}
					goto IL_020d;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					if (obj2 is BattleThreadHost)
					{
						num = 18;
						continue;
					}
					goto IL_0116;
				case 9:
					{
						self.host = battleThreadHost;
						BattleThreadHostSnapshot battleThreadHostSnapshot = ((IBattleThreadHost)(battleThreadHost)).CaptureStatus();
						Log.Info((string)(ZString.Format((string)("[BattleWorkerDiag] service started managedThreadId={0}"), (((BattleThreadHostSnapshot*)((nint)(&battleThreadHostSnapshot)))->WorkerThreadId))));
						return (byte)(1) != 0;
					}
					IL_020d:
					if (self != null)
					{
						num = 5;
						continue;
					}
					obj3 = null;
					goto IL_0336;
					IL_016e:
					num = 17;
					continue;
					IL_0336:
					obj4 = obj3;
					num = 13;
					continue;
					IL_012e:
					num = 16;
					continue;
					IL_0116:
					if (self == null)
					{
						obj6 = null;
						goto IL_0329;
					}
					num = 8;
					continue;
					IL_0072:
					num = 7;
					continue;
					IL_0329:
					obj5 = obj6;
					num = 14;
					continue;
				}
				break;
			}
			obj = ((BattleWorkerServiceComponent)(self)).Host;
			goto IL_031c;
			IL_031c:
			obj2 = obj;
			num = 3;
			goto IL_000b;
		}

		public static bool EnsureInline(this BattleWorkerServiceComponent self)
		{
			int num = ((self == null) ? 7 : 1);
			IBattleThreadHost battleThreadHost = default;
			InlineBattleHost inlineBattleHost = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleWorkerServiceComponent)(self)).Host is InlineBattleHost)
					{
						num = 5;
						break;
					}
					goto IL_01f4;
				case 2:
					battleThreadHost = ((BattleWorkerServiceComponent)(self)).Host;
					if (battleThreadHost != null)
					{
						num = 6;
						break;
					}
					goto IL_01ff;
				default:
					return (byte)(0) != 0;
				case 3:
					self.host = null;
					goto IL_01ff;
				case 14:
					((InlineBattleHost)(inlineBattleHost)).Dispose();
					Log.Error((string)("Battle inline host failed to start."));
					return (byte)(0) != 0;
				case 13:
					inlineBattleHost = new InlineBattleHost(256);
					num = ((!((InlineBattleHost)(inlineBattleHost)).Start()) ? 14 : 8);
					break;
				case 9:
					return (byte)(0) != 0;
				case 4:
					if (((IBattleThreadHost)(((BattleWorkerServiceComponent)(self)).Host)).State == (BattleThreadHostState)2)
					{
						num = 10;
						break;
					}
					goto IL_011e;
				case 11:
					return (byte)(1) != 0;
				case 5:
					if (((IBattleThreadHost)(((BattleWorkerServiceComponent)(self)).Host)).State == (BattleThreadHostState)2)
					{
						num = 11;
						break;
					}
					goto IL_01f4;
				case 10:
					if (((IBattleThreadHost)(((BattleWorkerServiceComponent)(self)).Host)).SessionState != BattleWorkerSessionState.Idle)
					{
						num = 9;
						break;
					}
					goto IL_011e;
				case 6:
					if (((IBattleThreadHost)(battleThreadHost)).Stop((5000)))
					{
						battleThreadHost.Dispose();
						goto IL_009f;
					}
					num = 0;
					break;
				case 12:
					if (((BattleWorkerServiceComponent)(self)).Host != null)
					{
						num = 4;
						break;
					}
					goto IL_011e;
				case 0:
					((IBattleThreadHost)(battleThreadHost)).AbandonWithoutDispose();
					goto IL_009f;
				case 8:
					{
						self.host = inlineBattleHost;
						Log.Info((string)("[BattleWorkerDiag] inline host started on main thread"));
						return (byte)(1) != 0;
					}
					IL_009f:
					num = 3;
					break;
					IL_01f4:
					num = 12;
					break;
					IL_011e:
					num = 2;
					break;
					IL_01ff:
					num = 13;
					break;
				}
			}
		}
	}
}
