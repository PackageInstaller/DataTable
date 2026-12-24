namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleTurnResComponent))]
	[FriendOf(typeof(BattleTurnResComponent))]
	public static class BattleTurnResComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleTurnResComponent_AwakeSystem : AwakeSystem<BattleTurnResComponent>
		{
			protected override void Awake(BattleTurnResComponent self)
			{
				BattleTurnResComponentSystem.Awake((BattleTurnResComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleTurnResComponent_DestroySystem : DestroySystem<BattleTurnResComponent>
		{
			protected override void Destroy(BattleTurnResComponent self)
			{
				BattleTurnResComponentSystem.Destroy((BattleTurnResComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public BattleTurnResComponent self;

			internal void <Awake>b__0(string bank)
			{
				BattleTurnResComponentSystem.OnSoundRemoved((BattleTurnResComponent)(self), (string)(bank));
			}
		}

		private const int MaxLoads = 8;

		private const int MaxWarm = 2;

		private const float PoolIdleSeconds = 10f;

		private const int ScanRound = int.MaxValue;

		[EntitySystem]
		private static void Awake(this BattleTurnResComponent self)
		{
			int num = 1;
			<>c__DisplayClass4_0 obj = default;
			VGameAudioManager vGameAudioManager = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass4_0();
					obj.self = self;
					obj.self.Rounds = new Dictionary<int, TurnResRound>(4);
					obj.self.FreeRounds = new Stack<TurnResRound>(ExprUtility.Add((2018297415), (-2018297411)));
					obj.self.Pending = new Queue<TurnResPending>(32);
					obj.self.KnownPaths = new HashSet<string>(64);
					obj.self.PoolRequests = new Dictionary<string, TurnResPoolRequest>(64);
					obj.self.InFlight = new Dictionary<string, int>(32);
					obj.self.Needs = new Dictionary<string, long>(32);
					obj.self.UnreadyPaths = new List<string>(8);
					obj.self.Missing = new HashSet<string>(8);
					obj.self.FailBuf = new List<string>(8);
					obj.self.NeedBuf = new List<string>(8);
					obj.self.OwnedPools = new HashSet<string>(32);
					obj.self.Cutscenes = new HashSet<string>(8);
					obj.self.Warmup = new HashSet<string>(32);
					obj.self.DoneBuf = new List<string>(8);
					obj.self.Scratch = new List<int>(4);
					obj.self.BankRefs = new Dictionary<string, int>(8);
					obj.self.OpenUses = new List<TurnResUse>(64);
					obj.self.DoneUses = new List<TurnResDone>(64);
					obj.self.OpenOwners = new HashSet<object>(32, TurnResRefComparer.Instance);
					obj.self.ScanRefs = new Dictionary<string, TurnResRefCount>(64);
					obj.self.ReleaseOnLoad = new HashSet<string>(16);
					obj.self.PreexistingPools = new HashSet<string>(32);
					obj.self.BankWaits = new HashSet<string>(8);
					obj.self.HurtTemplates = new HashSet<int>(8);
					obj.self.CommonsPrefetched = (byte)(0) != 0;
					obj.self.PrefetchRound = 0;
					obj.self.ReplayedTick = -1;
					obj.self.SoundRemoved = obj.<Awake>b__0;
					GameObjectPoolHelper.CollectPoolNames((ICollection<string>)(obj.self.PreexistingPools));
					vGameAudioManager = VGameAudioManager.Instance;
					if (vGameAudioManager != null)
					{
						break;
					}
					return;
				case 0:
					((VGameAudioManager)(vGameAudioManager)).SoundRemoved += (Action<string>)(obj.self.SoundRemoved);
					return;
				}
				num = 0;
			}
		}

		[EntitySystem]
		private static void Destroy(this BattleTurnResComponent self)
		{
			self.Reader = null;
			BattleTurnResComponentSystem.Finish((BattleTurnResComponent)(self));
		}

		public static void Tick(Scene scene)
		{
			if (scene == null)
			{
				return;
			}
			int num = 5;
			BattleTurnResComponent battleTurnResComponent = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			BattleViewWorldComponent battleViewWorldComponent = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					BattleTurnResComponentSystem.Step((BattleTurnResComponent)(battleTurnResComponent));
					return;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot2)).InBattle)
					{
						num = 20;
						break;
					}
					goto IL_0388;
				case 13:
					battleViewWorldComponent = ((Entity)(scene)).GetComponent<BattleViewWorldComponent>();
					if (battleViewWorldComponent != null)
					{
						num = 0;
						break;
					}
					return;
				case 15:
					if (!BattleTurnResComponentSystem.ExpectLead((Scene)(scene)))
					{
						return;
					}
					num = 2;
					break;
				case 19:
					if (((BattleWorldSnapshot)(battleWorldSnapshot2)).InPreBattle)
					{
						if (battleTurnResComponent != null)
						{
							num = 17;
							break;
						}
						return;
					}
					if (battleTurnResComponent == null)
					{
						num = 15;
						break;
					}
					goto IL_0409;
				case 11:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot2)).BattleEnd)
					{
						num = 19;
						break;
					}
					if (battleTurnResComponent == null)
					{
						return;
					}
					num = 12;
					break;
				default:
					if (((Entity)(scene)).IsDisposed)
					{
						return;
					}
					num = 13;
					break;
				case 10:
					battleTurnResComponent = ((Entity)(battleViewWorldComponent)).GetComponent<BattleTurnResComponent>();
					if (!BattleWorldView.TurnResEnabled((Scene)(scene)) || !RenderManager.isInBattleScene)
					{
						if (battleTurnResComponent == null)
						{
							return;
						}
						num = 1;
					}
					else
					{
						num = 6;
					}
					break;
				case 18:
					if (battleTurnResComponent.BattleRestartPending)
					{
						num = 7;
						break;
					}
					goto IL_0388;
				case 16:
					if (battleTurnResComponent.Reader == null)
					{
						num = 14;
						break;
					}
					goto IL_0087;
				case 2:
				{
					BattleViewWorldComponent battleViewWorldComponent2 = battleViewWorldComponent;
					int num2 = 0;
					TraceRt.ViewEnter((157197014));
					BattleTurnResComponent battleTurnResComponent4 = ((Entity)(battleViewWorldComponent2)).AddComponent<BattleTurnResComponent>((((byte)num2)) != 0);
					TraceRt.ViewExit();
					battleTurnResComponent = battleTurnResComponent4;
					goto IL_0409;
				}
				case 4:
					if (battleTurnResComponent.Finished)
					{
						return;
					}
					num = 16;
					break;
				case 17:
				{
					TraceRt.ViewEnter((127369582));
					BattleAPI.SetAheadReader((Scene)(scene), (IBattleAheadReader)(null));
					TraceRt.ViewExit();
					battleTurnResComponent.Reader = null;
					BattleTurnResComponent battleTurnResComponent3 = battleTurnResComponent;
					TraceRt.ViewEnter((27452975));
					((DisposeObject)(battleTurnResComponent3)).Dispose();
					TraceRt.ViewExit();
					return;
				}
				case 6:
				{
					TraceRt.ViewEnter((370609727));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 == null)
					{
						return;
					}
					num = 11;
					break;
				}
				case 1:
				{
					TraceRt.ViewEnter((ExprUtility.Multiply((-327256171), (1566925807))));
					BattleAPI.SetAheadReader((Scene)(scene), (IBattleAheadReader)(null));
					TraceRt.ViewExit();
					battleTurnResComponent.Reader = null;
					BattleTurnResComponent battleTurnResComponent2 = battleTurnResComponent;
					TraceRt.ViewEnter((381467260));
					((DisposeObject)(battleTurnResComponent2)).Dispose();
					TraceRt.ViewExit();
					return;
				}
				case 8:
					if (battleTurnResComponent.Reader == null)
					{
						return;
					}
					num = 22;
					break;
				case 12:
					battleTurnResComponent.BattleRestartPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (battleTurnResComponent.Finished)
					{
						return;
					}
					num = 8;
					break;
				case 20:
					if (battleTurnResComponent.Reader != null)
					{
						num = 3;
						break;
					}
					goto IL_01b4;
				case 3:
					TraceRt.ViewEnter((104762690));
					BattleAPI.SetAheadReader((Scene)(scene), (IBattleAheadReader)(null));
					TraceRt.ViewExit();
					battleTurnResComponent.Reader = null;
					goto IL_01b4;
				case 0:
					if (((Entity)(battleViewWorldComponent)).IsDisposed)
					{
						return;
					}
					num = 10;
					break;
				case 9:
					BattleTurnResComponentSystem.ResetForBattleRestart((BattleTurnResComponent)(battleTurnResComponent));
					goto IL_0388;
				case 14:
				{
					battleTurnResComponent.Reader = new BattleTurnResReader(battleTurnResComponent);
					IBattleAheadReader reader = battleTurnResComponent.Reader;
					TraceRt.ViewEnter((61328823));
					BattleAPI.SetAheadReader((Scene)(scene), (IBattleAheadReader)(reader));
					TraceRt.ViewExit();
					goto IL_0087;
				}
				case 21:
					{
						BattleTurnResComponentSystem.Step((BattleTurnResComponent)(battleTurnResComponent));
						return;
					}
					IL_0409:
					num = 18;
					break;
					IL_01b4:
					num = 9;
					break;
					IL_0388:
					num = 4;
					break;
					IL_0087:
					num = 21;
					break;
				}
			}
		}

		public static void PrepareForBattleRestart(Scene scene)
		{
			object obj;
			if (scene == null)
			{
				obj = null;
				goto IL_008c;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			object obj4 = default;
			BattleTurnResComponent battleTurnResComponent = default;
			object obj5 = default;
			object obj3 = default;
			while (true)
			{
				object obj6;
				switch (num)
				{
				case 1:
					obj6 = ((Entity)(obj4)).GetComponent<BattleTurnResComponent>();
					goto IL_00b0;
				case 2:
					obj6 = null;
					goto IL_00b0;
				case 6:
					if (((Entity)(battleTurnResComponent)).IsDisposed)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					battleTurnResComponent = (BattleTurnResComponent)obj5;
					if (battleTurnResComponent != null)
					{
						num = 6;
						continue;
					}
					return;
				case 4:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 2;
					}
					else
					{
						obj4 = obj2;
						num = 1;
					}
					continue;
				}
				case 5:
					{
						TraceRt.ViewEnter((498810662));
						BattleAPI.SetAheadReader((Scene)(scene), (IBattleAheadReader)(null));
						TraceRt.ViewExit();
						battleTurnResComponent.Reader = null;
						battleTurnResComponent.BattleRestartPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_00b0:
					obj5 = obj6;
					num = 3;
					continue;
				}
				break;
			}
			obj = ((Entity)(scene)).GetComponent<BattleViewWorldComponent>();
			goto IL_008c;
			IL_008c:
			obj3 = obj;
			num = 4;
			goto IL_0008;
		}

		private static void ResetForBattleRestart(BattleTurnResComponent comp)
		{
			comp.BattleRestartPending = (byte)(0) != 0;
			BattleTurnResComponentSystem.ReleaseAll((BattleTurnResComponent)(comp));
			comp.Finished = (byte)(0) != 0;
		}

		public static bool ExpectLead(Scene battleScene)
		{
			int num;
			if (battleScene != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 2;
			goto IL_0008;
			IL_0008:
			BattleStateComponent battleStateComponent = default;
			BattleEntryRequest battleEntryRequest = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					battleStateComponent = ((Entity)(battleScene)).GetComponent<BattleStateComponent>();
					num = ((battleStateComponent == null) ? 3 : 6);
					continue;
				case 5:
					return battleEntryRequest.EnablePveWorker;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					battleEntryRequest = BattleEntryRequest.Current;
					num = (((BattleStateComponent)(battleStateComponent)).IsPvpAndNotRecord() ? 0 : 5);
					continue;
				case 0:
					return battleEntryRequest.EnablePvpWorker;
				}
				if (!BattleWorldView.TurnResEnabled((Scene)(battleScene)))
				{
					break;
				}
				num = 4;
			}
			goto IL_0080;
		}

		private static void Step(BattleTurnResComponent comp)
		{
						goto __obf_state_291_default;
			__obf_state_291_0:
				BattleTurnResComponentSystem.ProcessBankWaits((BattleTurnResComponent)(comp));
				goto IL_0022;
			__obf_state_291_default:
				BattleTurnResComponentSystem.PollLoaded((BattleTurnResComponent)(comp));
				BattleTurnResComponentSystem.ReleaseDoneUses((BattleTurnResComponent)(comp));
				if (comp.BankWaitDirty)
				{
					goto __obf_state_291_0;
				}
				goto IL_0022;
			__obf_state_291_1:
				{
					BattleTurnResComponentSystem.StartLoads((BattleTurnResComponent)(comp));
					BattleTurnResComponentSystem.Warm((BattleTurnResComponent)(comp));
					return;
				}
			IL_0022:
				goto __obf_state_291_1;


		}

		private static void PollLoaded(BattleTurnResComponent comp)
		{
			int num = 0;
			KeyValuePair<string, int> current = default;
			TurnResRound value = default;
			int num3 = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (comp.InFlight.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					comp.DoneBuf.Clear();
					comp.FailBuf.Clear();
					Dictionary<string, int>.Enumerator enumerator = comp.InFlight.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f6:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 6:
									if (comp.Rounds.TryGetValue(current.Value, out value))
									{
										num = 0;
										continue;
									}
									goto IL_00a2;
								case 0:
									if (value.Loader != null)
									{
										num = 1;
										continue;
									}
									goto IL_00a2;
								case 1:
									if (((ALoader)(value.Loader)).IsLoading)
									{
										break;
									}
									goto IL_00a2;
								case 4:
									comp.DoneBuf.Add(current.Key);
									break;
								default:
									current = enumerator.Current;
									num = ((!AssetCache.HasCachedAsset((string)(current.Key))) ? 6 : 4);
									continue;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_0068;
								case 3:
									{
										comp.FailBuf.Add(current.Key);
										break;
									}
									IL_00a2:
									num = 3;
									continue;
								}
								goto IL_00f6;
								continue;
								end_IL_0068:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 10;
					while (true)
					{
						switch (num)
						{
						case 9:
							num3 += 1;
							goto IL_02ec;
						case 0:
							num2 = 0;
							goto IL_02d4;
						case 2:
							if (num2 < comp.FailBuf.Count)
							{
								num = 7;
								break;
							}
							return;
						case 6:
							text2 = comp.DoneBuf[num3];
							comp.InFlight.Remove(text2);
							if (((HashSet<string>)(comp.ReleaseOnLoad)).Remove((string)(text2)))
							{
								num = 4;
								break;
							}
							goto IL_02a4;
						case 8:
							BattleTurnResComponentSystem.QueueWarm((BattleTurnResComponent)(comp), (string)(text2));
							goto IL_0321;
						case 3:
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_02d4;
						case 1:
							((HashSet<string>)(comp.Missing)).Add((string)(text));
							goto IL_02e0;
						case 4:
							if (!BattleTurnResComponentSystem.ScanSeen((BattleTurnResComponent)(comp), (string)(text2)))
							{
								num = 5;
								break;
							}
							goto IL_02a4;
						case 11:
							num = ((num3 >= comp.DoneBuf.Count) ? 0 : 6);
							break;
						default:
							num3 = 0;
							goto IL_02ec;
						case 5:
							BattleTurnResComponentSystem.UnloadScanLoader((BattleTurnResComponent)(comp), (string)(text2));
							goto IL_0321;
						case 7:
							{
								text = comp.FailBuf[num2];
								int key = comp.InFlight[text];
								comp.InFlight.Remove(text);
								((HashSet<string>)(comp.ReleaseOnLoad)).Remove((string)(text));
								if (comp.Rounds.ContainsKey(key))
								{
									num = 1;
									break;
								}
								goto IL_02e0;
							}
							IL_02ec:
							num = 11;
							break;
							IL_02d4:
							num = 2;
							break;
							IL_02e0:
							num = 3;
							break;
							IL_0321:
							num = 9;
							break;
							IL_02a4:
							num = 8;
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private static void EnqueueScanResource(BattleTurnResComponent comp, string path)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((HashSet<string>)(BattleTurnResComponentSystem.EnsureRound((BattleTurnResComponent)(comp), (2147483647)).Seen)).Add((string)(path))) ? 2 : 0);
					break;
				case 2:
					num = ((!AssetCache.HasCachedAsset((string)(path))) ? 4 : 1);
					break;
				case 6:
					if (!BattleTurnResComponentSystem.IsPending((BattleTurnResComponent)(comp), (2147483647), (string)(path)))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					if (!comp.InFlight.ContainsKey(path))
					{
						num = 6;
						break;
					}
					return;
				case 3:
					comp.Pending.Enqueue(new TurnResPending
					{
						Round = 2147483647,
						Path = path
					});
					return;
				case 1:
					BattleTurnResComponentSystem.QueueWarm((BattleTurnResComponent)(comp), (string)(path));
					return;
				case 0:
					comp.Pending.Enqueue(new TurnResPending
					{
						Round = 2147483647,
						Path = path
					});
					return;
				}
			}
		}

		private static bool IsPending(BattleTurnResComponent comp, int round, string path)
		{
			switch (0)
			{
			default:
			{
				Queue<TurnResPending>.Enumerator enumerator = comp.Pending.GetEnumerator();
				try
				{
					TurnResPending current = default;
					while (true)
					{
						IL_00a0:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 0:
								if (string.Equals(current.Path, path, (StringComparison)(4)))
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								if (current.Round == round)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_00a0;
							continue;
							end_IL_002e:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static void HoldBank(BattleTurnResComponent comp, string key)
		{
						goto __obf_state_292_default;
			__obf_state_292_0:
				if (((HashSet<string>)(comp.BankWaits)).Remove((string)(key)))
				{
					return;
				}
				goto __obf_state_292_2;
			__obf_state_292_1:
				{
					comp.BankRefs.TryGetValue(key, out var value);
					value = ExprUtility.Add((value), (1));
					comp.BankRefs[key] = value;
					if (value != (1))
					{
						return;
					}
					goto __obf_state_292_0;
				}
			__obf_state_292_default:
				if (string.IsNullOrEmpty(key))
				{
					return;
				}
				goto __obf_state_292_1;
			__obf_state_292_2:
				BattleTurnResBanks.Load((string)(key));
				return;


		}

		private static void DropBank(BattleTurnResComponent comp, string key)
		{
			int value = default;
						goto __obf_state_293_default;
			__obf_state_293_0:
				if (comp.BankRefs.TryGetValue(key, out value))
				{
					goto __obf_state_293_2;
				}
				return;
			__obf_state_293_2:
				if (value > 0)
				{
					goto __obf_state_293_4;
				}
				return;
			__obf_state_293_4:
				value -= ExprUtility.Xor((-2097817526), (-2097817525));
				comp.BankRefs[key] = value;
				if (value == 0)
				{
					goto __obf_state_293_1;
				}
				return;
			__obf_state_293_default:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_293_0;
				}
				return;
			__obf_state_293_1:
				BattleTurnResComponentSystem.TryUnloadBank((BattleTurnResComponent)(comp), (string)(key));
				return;


		}

		private static void TryUnloadBank(BattleTurnResComponent comp, string key)
		{
			VGameAudioManager vGameAudioManager = default;
						goto __obf_state_294_default;
			__obf_state_294_default:
				vGameAudioManager = VGameAudioManager.Instance;
				if (vGameAudioManager != null)
				{
					goto __obf_state_294_2;
				}
				goto IL_0046;
			__obf_state_294_2:
				if (BattleTurnResComponentSystem.BankPlaying((VGameAudioManager)(vGameAudioManager), (string)(key)))
				{
					goto __obf_state_294_0;
				}
				goto IL_0046;
			__obf_state_294_0:
				((HashSet<string>)(comp.BankWaits)).Add((string)(key));
				return;
			__obf_state_294_3:
				{
					((HashSet<string>)(comp.BankWaits)).Remove((string)(key));
					BattleTurnResComponentSystem.UnloadBank((BattleTurnResComponent)(comp), (string)(key));
					comp.BankRefs.Remove(key);
					return;
				}
			IL_0046:
				goto __obf_state_294_3;


		}

		private static void UnloadBank(BattleTurnResComponent comp, string key)
		{
			BattleTurnResBanks.Unload((string)(key));
		}

		private unsafe static bool BankPlaying(VGameAudioManager audio, string key)
		{
			switch (0)
			{
			default:
			{
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
						((VGameAudioManager)(audio)).CollectPlayingBanks((ICollection<string>)(list));
						return BattleTurnResComponentSystem.BankListed((List<string>)(list), (string)(key));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static bool BankListed(List<string> banks, string key)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= banks.Count) ? 3 : 5);
					break;
				case 2:
					return (byte)(1) != 0;
				case 5:
					num = (BattleTurnResBanks.SameKey((string)(banks[num2]), (string)(key)) ? 2 : 4);
					break;
				default:
					num2 = 0;
					goto IL_0081;
				case 4:
					num2 += 1;
					goto IL_0081;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0081:
					num = 1;
					break;
				}
			}
		}

		private static TurnResRound EnsureRound(BattleTurnResComponent comp, int round)
		{
			int num = 3;
			TurnResRound turnResRound2 = default;
			while (true)
			{
				TurnResRound turnResRound3;
				switch (num)
				{
				case 2:
					if (comp.FreeRounds.Count <= 0)
					{
						turnResRound3 = new TurnResRound();
						goto IL_0078;
					}
					num = 0;
					break;
				default:
				{
					if (comp.Rounds.TryGetValue(round, out var turnResRound))
					{
						return turnResRound;
					}
					num = 2;
					break;
				}
				case 0:
					turnResRound3 = comp.FreeRounds.Pop();
					goto IL_0078;
				case 1:
					{
						TurnResRound turnResRound = turnResRound2;
						comp.Rounds.Add(round, turnResRound);
						return turnResRound;
					}
					IL_0078:
					turnResRound2 = turnResRound3;
					num = 1;
					break;
				}
			}
		}

		private static void PinCached(TurnResRound roundRes, string path)
		{
			int num = 4;
			ResLoader resLoader = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((HashSet<string>)(roundRes.Pins)).Add((string)(path)))
					{
						return;
					}
					num = 5;
					break;
				case 3:
					((HashSet<string>)(roundRes.Pins)).Remove((string)(path));
					return;
				case 0:
					if (((ResLoader)(resLoader)).ContainsRes((string)(path)))
					{
						num = 2;
						break;
					}
					goto IL_004f;
				case 5:
					resLoader = roundRes.Loader as ResLoader;
					if (resLoader != null)
					{
						num = 0;
						break;
					}
					goto IL_004f;
				case 6:
					num = ((AssetCache.GetCacheObject((string)(path)) != null) ? 1 : 3);
					break;
				case 2:
					((HashSet<string>)(roundRes.Pins)).Remove((string)(path));
					return;
				case 1:
					{
						AssetCache.Borrow((string)(path));
						return;
					}
					IL_004f:
					num = 6;
					break;
				}
			}
		}

		private static bool EnsureLoader(TurnResRound roundRes, int round)
		{
			int num = 1;
			LoaderComponent loaderComponent = default;
			object obj = default;
			ALoader aLoader = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 7:
					if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(roundRes.Loader), (roundRes.LeaseId)))
					{
						num = 4;
						break;
					}
					goto IL_0041;
				case 4:
					return (byte)(1) != 0;
				case 3:
					if (round == 2147483647)
					{
						text = "TurnResScan";
						goto IL_0187;
					}
					num = 9;
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					roundRes.Loader = null;
					roundRes.LeaseId = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ce;
				default:
					loaderComponent = ET.Singleton<LoaderComponent>.Instance;
					if (roundRes.Loader != null)
					{
						if (loaderComponent != null)
						{
							num = 7;
							break;
						}
						goto IL_0041;
					}
					goto IL_00ce;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					string text2 = (string)obj;
					aLoader = ((LoaderComponent)(loaderComponent)).Get((string)(text2), (((byte)(1))) != 0, (((byte)(1))) != 0);
					num = ((aLoader != null) ? 6 : 8);
					break;
				}
				case 9:
					text = ZString.Concat((string)("TurnRes"), (round));
					goto IL_0187;
				case 6:
					{
						roundRes.Loader = aLoader;
						roundRes.LeaseId = aLoader.LeaseId;
						return (byte)(1) != 0;
					}
					IL_0041:
					num = 5;
					break;
					IL_00ce:
					num = ((loaderComponent == null) ? 2 : 3);
					break;
					IL_0187:
					obj = text;
					num = 0;
					break;
				}
			}
		}

		private unsafe static void StartLoads(BattleTurnResComponent comp)
		{
			switch (0)
			{
			default:
			{
				comp.Scratch.Clear();
				int count = comp.Pending.Count;
				int num = 0;
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				List<TurnResPending> list = default;
				VGame.Core.Pool.PooledObject<List<TurnResPending>> pooledObject = VGame.Core.Pool.ListPool<TurnResPending>.Get(out *(List<TurnResPending>*)((UIntPtr)(&list)));
				try
				{
					int num3 = 1;
					TurnResPending item = default;
					int num4 = default;
					TurnResRound turnResRound = default;
					int num5 = default;
					TurnResRound value2 = default;
					bool flag = default;
					TurnResPending item2 = default;
					TurnResRound value = default;
					while (true)
					{
						switch (num3)
						{
						case 0:
							list.Add(item);
							goto IL_0464;
						case 8:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01f3;
						case 21:
							if (num < count)
							{
								num3 = 7;
								break;
							}
							goto IL_03c9;
						case 4:
							if (item.Round == 2147483647)
							{
								num3 = 13;
								break;
							}
							goto IL_032b;
						case 15:
							turnResRound = comp.Rounds[comp.Scratch[num5]];
							if (turnResRound.Loader != null)
							{
								num3 = 14;
								break;
							}
							goto IL_02da;
						case 14:
							((ETTask)(((ALoader)(turnResRound.Loader)).StartLoadTaskAsync((Action<float>)(null)))).Coroutine();
							goto IL_02da;
						case 10:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0261;
						case 6:
							BattleTurnResComponentSystem.EnsureLoader((TurnResRound)(value2), (item.Round));
							BattleTurnResComponentSystem.PinCached((TurnResRound)(value2), (string)(item.Path));
							BattleTurnResComponentSystem.QueueWarm((BattleTurnResComponent)(comp), (string)(item.Path));
							goto IL_0464;
						case 7:
							if (comp.Pending.Count <= 0)
							{
								goto IL_03c9;
							}
							num3 = 2;
							break;
						case 19:
							if (comp.Needs.ContainsKey(item.Path))
							{
								goto IL_00f9;
							}
							goto IL_0470;
						case 16:
							if (num2 < 8)
							{
								num3 = 28;
								break;
							}
							goto IL_01db;
						case 5:
							num4 += 1;
							goto IL_01f3;
						case 22:
							num5 = ExprUtility.Add((num5), (1));
							goto IL_0261;
						case 9:
							if (!BattleTurnResComponentSystem.KickLoad((BattleTurnResComponent)(comp), (TurnResRound)(value2), in *(TurnResPending*)((UIntPtr)(&item)), ref *(int*)((UIntPtr)(&num2))))
							{
								num3 = 11;
								break;
							}
							goto IL_0464;
						case 25:
							if (comp.InFlight.ContainsKey(item.Path))
							{
								num3 = 17;
								break;
							}
							if (flag)
							{
								num3 = 19;
								break;
							}
							goto IL_00f9;
						case 28:
							if (!comp.InFlight.ContainsKey(item2.Path))
							{
								num3 = 18;
								break;
							}
							goto IL_01db;
						case 2:
							num += 1;
							item = comp.Pending.Dequeue();
							if (comp.Rounds.TryGetValue(item.Round, out value2))
							{
								num3 = 4;
								break;
							}
							goto IL_0464;
						case 12:
							if (num5 < comp.Scratch.Count)
							{
								num3 = 15;
								break;
							}
							return;
						case 3:
							num3 = ((num4 >= list.Count) ? 10 : 24);
							break;
						case 13:
							if (((HashSet<string>)(value2.Seen)).Contains((string)(item.Path)))
							{
								goto IL_032b;
							}
							goto IL_0464;
						case 23:
							if (num2 < 8)
							{
								num3 = 9;
								break;
							}
							goto IL_0470;
						case 18:
							if (BattleTurnResComponentSystem.KickLoad((BattleTurnResComponent)(comp), (TurnResRound)(value), in *(TurnResPending*)((UIntPtr)(&item2)), ref *(int*)((UIntPtr)(&num2))))
							{
								goto IL_0152;
							}
							goto IL_01db;
						case 27:
							num3 = ((!AssetCache.HasCachedAsset((string)(item.Path))) ? 25 : 6);
							break;
						default:
							flag = comp.Needs.Count > 0;
							goto IL_0464;
						case 24:
							item2 = list[num4];
							if (comp.Rounds.TryGetValue(item2.Round, out value))
							{
								num3 = 26;
								break;
							}
							goto IL_0152;
						case 17:
							comp.Pending.Enqueue(item);
							goto IL_0464;
						case 29:
							if (!((HashSet<string>)(value.Seen)).Contains((string)(item2.Path)))
							{
								goto IL_0152;
							}
							goto IL_0458;
						case 26:
							if (item2.Round == 2147483647)
							{
								num3 = 29;
								break;
							}
							goto IL_0458;
						case 20:
							comp.Pending.Enqueue(item2);
							goto IL_0152;
						case 11:
							{
								list.Add(item);
								goto IL_0464;
							}
							IL_0458:
							num3 = 16;
							break;
							IL_0152:
							num3 = 5;
							break;
							IL_0261:
							num3 = 12;
							break;
							IL_01f3:
							num3 = 3;
							break;
							IL_02da:
							num3 = 22;
							break;
							IL_032b:
							num3 = 27;
							break;
							IL_0464:
							num3 = 21;
							break;
							IL_03c9:
							num3 = 8;
							break;
							IL_01db:
							num3 = 20;
							break;
							IL_00f9:
							num3 = 23;
							break;
							IL_0470:
							num3 = 0;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static bool KickLoad(BattleTurnResComponent comp, TurnResRound roundRes, in TurnResPending item, ref int started)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					comp.Scratch.Add(item.Round);
					goto IL_0067;
				default:
					num = (BattleTurnResComponentSystem.EnsureLoader((TurnResRound)(roundRes), (item.Round)) ? 2 : 0);
					break;
				case 2:
					((ALoader)(roundRes.Loader)).AddLoadTask((string)(item.Path));
					comp.InFlight.Add(item.Path, item.Round);
					started = ExprUtility.Add((started), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (!comp.Scratch.Contains(item.Round))
					{
						num = 3;
						break;
					}
					goto IL_0067;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0067:
					num = 1;
					break;
				}
			}
		}

		private static bool IsPoolPrefab(string path)
		{
			return path.EndsWith(".prefab", (StringComparison)5);
		}

		private static void QueueWarm(BattleTurnResComponent comp, string path)
		{
			TurnResPoolRequest value = default;
						goto __obf_state_295_default;
			__obf_state_295_2:
				((HashSet<string>)(comp.Warmup)).Add((string)(path));
				return;
			__obf_state_295_default:
				if (!comp.PoolRequests.TryGetValue(path, out value))
				{
					return;
				}
				goto __obf_state_295_1;
			__obf_state_295_4:
				GameObjectPoolHelper.SetPoolEvict((string)(path), (PoolEvictPolicy)(0), (1625819369));
				goto IL_0041;
			__obf_state_295_1:
				if (((HashSet<string>)(comp.OwnedPools)).Contains((string)(path)))
				{
					goto __obf_state_295_4;
				}
				goto IL_0041;
			__obf_state_295_0:
				{
					if (GameObjectPoolHelper.PlannedCount((string)(path)) < value.Count)
					{
						goto __obf_state_295_2;
					}
					return;
				}
			IL_0041:
				goto __obf_state_295_0;


		}

		private unsafe static string NextWarmPath(BattleTurnResComponent comp)
		{
			switch (0)
			{
			default:
			{
				string text = null;
				long num = -1;
				HashSet<string>.Enumerator enumerator = comp.Warmup.GetEnumerator();
				try
				{
					string text2 = default;
					long useTick = default;
					while (true)
					{
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 1:
								text = text2;
								num = useTick;
								break;
							default:
								text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								useTick = comp.PoolRequests[text2].UseTick;
								if (text != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_009a;
							case 3:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num2 = 2;
									continue;
								}
								return text;
							case 0:
								{
									if (useTick >= num)
									{
										break;
									}
									goto IL_009a;
								}
								IL_009a:
								num2 = 1;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void Warm(BattleTurnResComponent comp)
		{
			string text = default;
			int num3 = default;
			TurnResPoolRequest turnResPoolRequest = default;
			bool flag2 = default;
						goto __obf_state_296_default;
			__obf_state_296_1:
				((HashSet<string>)(comp.OwnedPools)).Add((string)(text));
				goto IL_0142;
			__obf_state_296_default:
				num3 = 2;
				goto IL_00b5;
			__obf_state_296_3:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_296_2;
				}
				return;
			__obf_state_296_4:
				((HashSet<string>)(comp.Warmup)).Remove((string)(text));
				goto IL_00b5;
			__obf_state_296_2:
				if (((HashSet<string>)(comp.Warmup)).Count <= 0)
				{
					return;
				}
				goto __obf_state_296_5;
			__obf_state_296_5:
				text = BattleTurnResComponentSystem.NextWarmPath((BattleTurnResComponent)(comp));
				turnResPoolRequest = comp.PoolRequests[text];
				if (!GameObjectPoolHelper.HasPool((string)(text)))
				{
					goto __obf_state_296_1;
				}
				goto IL_0142;
			__obf_state_296_0:
				{
					bool flag = (BattleJumpTextPreloadSetting.PreloadResCountDic.ContainsKey(text) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					int num2 = GameObjectPoolHelper.PrewarmPool((string)(text), (turnResPoolRequest.Count), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0, out *(bool*)((UIntPtr)(&flag2)));
					num3 -= num2;
					if (flag2)
					{
						goto __obf_state_296_4;
					}
					goto IL_00b5;
				}
			IL_00b5:
				goto __obf_state_296_3;
			IL_0142:
				goto __obf_state_296_0;


		}

		private static bool AnyRoundSeen(BattleTurnResComponent comp, string path)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, TurnResRound>.Enumerator enumerator = comp.Rounds.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0097:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							if (((HashSet<string>)(enumerator.Current.Value.Seen)).Contains((string)(path)))
							{
								num = 0;
								continue;
							}
							goto IL_0097;
							continue;
							end_IL_002e:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private unsafe static void ReleaseRound(BattleTurnResComponent comp, int round)
		{
			TurnResRound value = default;
			string text = default;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!comp.Rounds.TryGetValue(round, out value))
					{
						return;
					}
					break;
				case 0:
				{
					comp.Rounds.Remove(round);
					HashSet<string>.Enumerator enumerator = value.Pins.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008a:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_005f;
									}
									num = 1;
									continue;
								}
								AssetCache.Return((string)(((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current));
								goto IL_008a;
								continue;
								end_IL_005f:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						ResLoader resLoader = value.Loader as ResLoader;
						enumerator = value.Seen.GetEnumerator();
						try
						{
							while (true)
							{
								IL_016a:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (resLoader != null)
										{
											num = 4;
											continue;
										}
										goto IL_0193;
									case 0:
										((ResLoader)(resLoader)).Unload((string)(text));
										goto IL_0193;
									case 4:
										if (((ResLoader)(resLoader)).ContainsRes((string)(text)))
										{
											num = 0;
											continue;
										}
										goto IL_0193;
									case 2:
										break;
									case 3:
										{
											if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												goto end_IL_0117;
											}
											num = 1;
											continue;
										}
										IL_0193:
										num = 2;
										continue;
									}
									BattleTurnResComponentSystem.DemoteEffectPool((BattleTurnResComponent)(comp), (string)(text));
									goto IL_016a;
									continue;
									end_IL_0117:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
												goto __obf_state_297_default;
						__obf_state_297_0:
							if (value.Loader != null)
							{
								goto __obf_state_297_3;
							}
							goto IL_023d;
						__obf_state_297_3:
							if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(value.Loader), (value.LeaseId)))
							{
								goto __obf_state_297_2;
							}
							goto IL_023d;
						__obf_state_297_2:
							((LoaderComponent)(loaderComponent)).Release((ALoader)(value.Loader), (value.LeaseId));
							goto IL_023d;
						__obf_state_297_default:
							loaderComponent = ET.Singleton<LoaderComponent>.Instance;
							if (loaderComponent != null)
							{
								goto __obf_state_297_0;
							}
							goto IL_023d;
						__obf_state_297_4:
							{
								value.Loader = null;
								value.LeaseId = 0;
								((HashSet<string>)(value.Seen)).Clear();
								((HashSet<string>)(value.Pins)).Clear();
								comp.FreeRounds.Push(value);
								return;
							}
						IL_023d:
							goto __obf_state_297_4;


					}
					}
				}
				}
				num = 0;
			}
		}

		private static void ReleaseAll(BattleTurnResComponent comp)
		{
			switch (0)
			{
			default:
			{
				comp.Scratch.Clear();
				Dictionary<int, TurnResRound>.Enumerator enumerator = comp.Rounds.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_007a:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0039;
								}
								num = 1;
								continue;
							}
							KeyValuePair<int, TurnResRound> current = enumerator.Current;
							comp.Scratch.Add(current.Key);
							goto IL_007a;
							continue;
							end_IL_0039:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 6;
				List<string> list = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
					{
						comp.Scratch.Clear();
						BattleTurnResComponentSystem.ReleaseBanks((BattleTurnResComponent)(comp));
						comp.Pending.Clear();
						comp.InFlight.Clear();
						((HashSet<string>)(comp.Warmup)).Clear();
						comp.DoneBuf.Clear();
						comp.Needs.Clear();
						List<string> unreadyPaths = comp.UnreadyPaths;
						if (unreadyPaths == null)
						{
							list = unreadyPaths;
							num = 2;
						}
						else
						{
							list = unreadyPaths;
							num = 0;
						}
						break;
					}
					case 5:
						num = ((num2 < comp.Scratch.Count) ? 3 : 4);
						break;
					case 0:
						list.Clear();
						goto case 2;
					default:
						num2 = 0;
						goto IL_01c8;
					case 3:
						BattleTurnResComponentSystem.ReleaseRound((BattleTurnResComponent)(comp), (comp.Scratch[num2]));
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_01c8;
					case 2:
						num = 1;
						break;
					case 1:
						{
							comp.OpenUses.Clear();
							comp.DoneUses.Clear();
							((HashSet<object>)(comp.OpenOwners)).Clear();
							comp.ScanRefs.Clear();
							((HashSet<string>)(comp.ReleaseOnLoad)).Clear();
							((HashSet<string>)(comp.BankWaits)).Clear();
							comp.PoolRequests.Clear();
							((HashSet<int>)(comp.HurtTemplates)).Clear();
							comp.CommonsPrefetched = (byte)(0) != 0;
							comp.PrefetchRound = 0;
							return;
						}
						IL_01c8:
						num = 5;
						break;
					}
				}
			}
			}
		}

		private unsafe static void ReleaseBanks(BattleTurnResComponent comp)
		{
			switch (0)
			{
			}
			HashSet<string>.Enumerator enumerator = comp.BankWaits.GetEnumerator();
			try
			{
				while (true)
				{
					IL_006d:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								goto end_IL_0032;
							}
							num = 1;
							continue;
						}
						string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
						BattleTurnResComponentSystem.UnloadBank((BattleTurnResComponent)(comp), (string)(text));
						comp.BankRefs.Remove(text);
						goto IL_006d;
						continue;
						end_IL_0032:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((HashSet<string>)(comp.BankWaits)).Clear();
			Dictionary<string, int>.Enumerator enumerator2 = comp.BankRefs.GetEnumerator();
			try
			{
				KeyValuePair<string, int> current = default;
				while (true)
				{
					IL_0113:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							BattleTurnResComponentSystem.UnloadBank((BattleTurnResComponent)(comp), (string)(current.Key));
							break;
						default:
							current = enumerator2.Current;
							if (current.Value > 0)
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							if (enumerator2.MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_00fe;
						}
						goto IL_0113;
						continue;
						end_IL_00fe:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			comp.BankRefs.Clear();
		}

		private static void Finish(BattleTurnResComponent comp)
		{
						goto __obf_state_298_default;
			__obf_state_298_1:
				if (comp.Finished)
				{
					return;
				}
				goto __obf_state_298_2;
			__obf_state_298_default:
				if (comp.Rounds == null)
				{
					return;
				}
				goto __obf_state_298_1;
			__obf_state_298_2:
				comp.Finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				BattleTurnResComponentSystem.UnsubscribeSound((BattleTurnResComponent)(comp));
				BattleTurnResComponentSystem.ReleaseAll((BattleTurnResComponent)(comp));
				return;


		}

		private static void UnsubscribeSound(BattleTurnResComponent comp)
		{
			VGameAudioManager vGameAudioManager = default;
						goto __obf_state_299_default;
			__obf_state_299_2:
				vGameAudioManager = VGameAudioManager.Instance;
				if (vGameAudioManager != null)
				{
					goto __obf_state_299_0;
				}
				goto IL_0064;
			__obf_state_299_0:
				((VGameAudioManager)(vGameAudioManager)).SoundRemoved -= (Action<string>)(comp.SoundRemoved);
				goto IL_0064;
			__obf_state_299_default:
				if (comp.SoundRemoved != null)
				{
					goto __obf_state_299_2;
				}
				return;
			__obf_state_299_1:
				{
					comp.SoundRemoved = null;
					return;
				}
			IL_0064:
				goto __obf_state_299_1;


		}

		private static bool ScanSeen(BattleTurnResComponent comp, string path)
		{
			int num = 0;
			TurnResRound value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((HashSet<string>)(value.Seen)).Contains((string)(path));
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (comp.Rounds.TryGetValue(2147483647, out value) ? 2 : 1);
			}
		}

		private static void UnloadScanLoader(BattleTurnResComponent comp, string path)
		{
			TurnResRound value = default;
			ResLoader resLoader = default;
						goto __obf_state_300_default;
			__obf_state_300_default:
				if (comp.Rounds.TryGetValue(2147483647, out value))
				{
					goto __obf_state_300_2;
				}
				return;
			__obf_state_300_0:
				((ResLoader)(resLoader)).Unload((string)(path));
				return;
			__obf_state_300_2:
				resLoader = value.Loader as ResLoader;
				if (resLoader != null)
				{
					goto __obf_state_300_0;
				}
				return;


		}

		private static void ReleaseScanPath(BattleTurnResComponent comp, string path)
		{
			ResLoader resLoader = default;
			int value2 = default;
			TurnResRound value = default;
						goto __obf_state_301_default;
			__obf_state_301_4:
				if (((ResLoader)(resLoader)).ContainsRes((string)(path)))
				{
					goto __obf_state_301_10;
				}
				goto IL_00d4;
			__obf_state_301_8:
				AssetCache.Return((string)(path));
				goto IL_00d4;
			__obf_state_301_2:
				comp.Needs.Remove(path);
				if (comp.InFlight.TryGetValue(path, out value2))
				{
					goto __obf_state_301_0;
				}
				goto IL_0180;
			__obf_state_301_0:
				if (value2 == 2147483647)
				{
					goto __obf_state_301_3;
				}
				goto IL_0180;
			__obf_state_301_6:
				resLoader = value.Loader as ResLoader;
				if (resLoader != null)
				{
					goto __obf_state_301_4;
				}
				goto IL_00d4;
			__obf_state_301_3:
				((HashSet<string>)(comp.ReleaseOnLoad)).Add((string)(path));
				goto IL_00d4;
			__obf_state_301_9:
				((HashSet<string>)(value.Seen)).Remove((string)(path));
				goto IL_012d;
			__obf_state_301_10:
				((ResLoader)(resLoader)).Unload((string)(path));
				goto IL_00d4;
			__obf_state_301_7:
				if (((HashSet<string>)(value.Pins)).Remove((string)(path)))
				{
					goto __obf_state_301_8;
				}
				goto IL_0185;
			__obf_state_301_default:
				value = null;
				if (comp.Rounds.TryGetValue(ExprUtility.Multiply((1818923289), (1456587991)), out value))
				{
					goto __obf_state_301_9;
				}
				goto IL_012d;
			__obf_state_301_1:
				{
					BattleTurnResComponentSystem.DemoteEffectPool((BattleTurnResComponent)(comp), (string)(path));
					return;
				}
			IL_0180:
				if (value != null)
				{
					goto __obf_state_301_7;
				}
				goto IL_0185;
			IL_012d:
				goto __obf_state_301_2;
			IL_0185:
				if (value != null)
				{
					goto __obf_state_301_6;
				}
				goto IL_00d4;
			IL_00d4:
				goto __obf_state_301_1;


		}

		private static void DemoteEffectPool(BattleTurnResComponent comp, string path)
		{
						goto __obf_state_302_default;
			__obf_state_302_6:
				if (!GameObjectPoolHelper.HasPool((string)(path)))
				{
					return;
				}
				goto __obf_state_302_5;
			__obf_state_302_4:
				if (!comp.PoolRequests.Remove(path))
				{
					return;
				}
				goto __obf_state_302_0;
			__obf_state_302_0:
				((HashSet<string>)(comp.Warmup)).Remove((string)(path));
				if (!((HashSet<string>)(comp.OwnedPools)).Contains((string)(path)))
				{
					goto __obf_state_302_6;
				}
				goto IL_003d;
			__obf_state_302_5:
				if (((HashSet<string>)(comp.PreexistingPools)).Contains((string)(path)))
				{
					return;
				}
				goto __obf_state_302_3;
			__obf_state_302_default:
				if (!BattleTurnResComponentSystem.AnyRoundSeen((BattleTurnResComponent)(comp), (string)(path)))
				{
					goto __obf_state_302_4;
				}
				return;
			__obf_state_302_3:
				((HashSet<string>)(comp.OwnedPools)).Add((string)(path));
				goto IL_003d;
			__obf_state_302_2:
				{
					GameObjectPoolHelper.SetPoolEvict((string)(path), (PoolEvictPolicy)(1), (-649406715));
					return;
				}
			IL_003d:
				goto __obf_state_302_2;


		}

		private static void OnSoundRemoved(BattleTurnResComponent comp, string bank)
		{
						goto __obf_state_303_default;
			__obf_state_303_3:
				if (!comp.Finished)
				{
					goto __obf_state_303_1;
				}
				return;
			__obf_state_303_default:
				if (((Entity)(comp)).IsDisposed)
				{
					return;
				}
				goto __obf_state_303_3;
			__obf_state_303_2:
				if (!BattleTurnResComponentSystem.BankWaitMatches((BattleTurnResComponent)(comp), (string)(bank)))
				{
					return;
				}
				goto IL_003b;
			__obf_state_303_1:
				if (((HashSet<string>)(comp.BankWaits)).Count == 0)
				{
					return;
				}
				if (bank != null)
				{
					goto __obf_state_303_2;
				}
				goto IL_003b;
			__obf_state_303_0:
				{
					comp.BankWaitDirty = (byte)(1) != 0;
					return;
				}
			IL_003b:
				goto __obf_state_303_0;


		}

		private unsafe static bool BankWaitMatches(BattleTurnResComponent comp, string bank)
		{
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = comp.BankWaits.GetEnumerator();
				try
				{
					while (true)
					{
						IL_009b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 2:
								if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_002e;
								}
								num = 0;
								continue;
							}
							string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
							if (BattleTurnResBanks.SameKey((string)(bank), (string)(text)))
							{
								num = 1;
								continue;
							}
							goto IL_009b;
							continue;
							end_IL_002e:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private unsafe static void ProcessBankWaits(BattleTurnResComponent comp)
		{
			List<string> list = default;
			VGameAudioManager vGameAudioManager = default;
			List<string> list2 = default;
			string text = default;
			int value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					comp.BankWaitDirty = (byte)(0) != 0;
					if (((HashSet<string>)(comp.BankWaits)).Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((VGameAudioManager)(vGameAudioManager)).CollectPlayingBanks((ICollection<string>)(list));
								goto IL_008b;
							default:
								vGameAudioManager = VGameAudioManager.Instance;
								if (vGameAudioManager != null)
								{
									num = 1;
									break;
								}
								goto IL_008b;
							case 0:
								{
									VGame.Core.Pool.PooledObject<List<string>> pooledObject2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
									try
									{
										switch (0)
										{
										default:
										{
											HashSet<string>.Enumerator enumerator = comp.BankWaits.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0155:
													num = 2;
													while (true)
													{
														switch (num)
														{
														default:
															text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
															if (comp.BankRefs.TryGetValue(text, out value))
															{
																num = 0;
																continue;
															}
															goto IL_017a;
														case 0:
															if (value > ExprUtility.Multiply((-1691519837), (0)))
															{
																break;
															}
															goto IL_017a;
														case 2:
															if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
															{
																goto end_IL_00f2;
															}
															num = 1;
															continue;
														case 3:
															list2.Add(text);
															break;
														case 4:
															{
																if (!BattleTurnResComponentSystem.BankListed((List<string>)(list), (string)(text)))
																{
																	num = 3;
																	continue;
																}
																break;
															}
															IL_017a:
															num = 4;
															continue;
														}
														goto IL_0155;
														continue;
														end_IL_00f2:
														break;
													}
													break;
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											num = 0;
																						goto __obf_state_304_1;
											__obf_state_304_default:
												num2 = 0;
												goto IL_0266;
											__obf_state_304_2:
												{
													string text2 = list2[num2];
													((HashSet<string>)(comp.BankWaits)).Remove((string)(text2));
													BattleTurnResComponentSystem.UnloadBank((BattleTurnResComponent)(comp), (string)(text2));
													comp.BankRefs.Remove(text2);
													num2 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_0266;
												}
											__obf_state_304_1:
												{
													if (num2 < list2.Count)
													{
														goto __obf_state_304_2;
													}
													return;
												}
											IL_0266:
												goto __obf_state_304_1;


										}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_008b:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		internal unsafe static void Read(BattleTurnResComponent comp, in PresentationCommand command, long tick)
		{
			int num = 21;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			object obj = default;
			string text = default;
			SimpleTask simpleTask = default;
			Timeline timeline = default;
			AT_PlayRoundEffect aT_PlayRoundEffect = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					num = ((!Game.Base.UniScript.TL.ActionClip.IsViewEnterCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)))) ? 0 : 20);
					break;
				case 11:
					BattleTurnResComponentSystem.ReadTask((BattleTurnResComponent)(comp), (command.Argument), (tick));
					return;
				case 18:
					BattleTurnResComponentSystem.CloseOwner((BattleTurnResComponent)(comp), (command.Target), (tick));
					return;
				case 12:
					BattleTurnResComponentSystem.ScanEffectKey((BattleTurnResComponent)(comp), (CLIP_PlayAnimation)(cLIP_PlayAnimation), (BattleTurnResComponentSystem.CasterOf((Timeline)(obj as Timeline))), (string)(text), (cLIP_PlayAnimation), (obj), (tick));
					return;
				case 25:
					BattleTurnResComponentSystem.ReadTask((BattleTurnResComponent)(comp), (simpleTask), (tick));
					return;
				case 17:
					num = ((!AActionTaskHandler.IsExecuteCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)))) ? 22 : 11);
					break;
				case 23:
					BattleTurnResComponentSystem.CloseOwner((BattleTurnResComponent)(comp), (command.Argument), (tick));
					return;
				case 27:
					obj = ((Game.Base.UniScript.TL.ActionClip)(cLIP_PlayAnimation)).root;
					if (!((HashSet<object>)(comp.OpenOwners)).Contains((cLIP_PlayAnimation)))
					{
						num = 24;
						break;
					}
					goto IL_026d;
				case 8:
					timeline = command.Target as Timeline;
					if (timeline != null)
					{
						num = 10;
						break;
					}
					goto IL_0434;
				case 3:
				{
					RoundEffectInput roundEffectInput = ASimpleTaskHandler.ExecuteInputOf<RoundEffectInput>(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)));
					BattleTurnResComponentSystem.ReadRoundEffects((BattleTurnResComponent)(comp), in *(RoundEffectInput*)((UIntPtr)(&roundEffectInput)), (aT_PlayRoundEffect.roundOverride), (tick));
					return;
				}
				case 24:
					BattleTurnResComponentSystem.ScanAnimClip((BattleTurnResComponent)(comp), (CLIP_PlayAnimation)(cLIP_PlayAnimation), (BattleTurnResComponentSystem.CasterOf((Timeline)(obj as Timeline))), (cLIP_PlayAnimation), (obj), (tick));
					goto IL_026d;
				case 14:
					if (text.Length != 0)
					{
						num = 12;
						break;
					}
					return;
				case 16:
					num = ((command.Invoker != Timeline.StopCommandInvoker) ? 15 : 4);
					break;
				case 15:
					num = ((!Game.Base.UniScript.TL.ActionClip.IsViewExitCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)))) ? 9 : 1);
					break;
				case 13:
					simpleTask = ASimpleTaskHandler.ExecuteTaskOf(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)));
					aT_PlayRoundEffect = simpleTask as AT_PlayRoundEffect;
					num = ((aT_PlayRoundEffect == null) ? 25 : 3);
					break;
				case 22:
					num = ((!CLIP_PlayAnimationHandler.IsEnterCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)))) ? 19 : 26);
					break;
				case 7:
					BattleTurnResComponentSystem.ReadEntered((BattleTurnResComponent)(comp), (command.Argument), (tick));
					return;
				default:
					if (command.Invoker == Timeline.PlayCommandInvoker)
					{
						num = 8;
						break;
					}
					goto IL_0434;
				case 26:
					cLIP_PlayAnimation = command.Target as CLIP_PlayAnimation;
					if (cLIP_PlayAnimation != null)
					{
						num = 27;
						break;
					}
					return;
				case 10:
					BattleTurnResComponentSystem.CloseRoot((BattleTurnResComponent)(comp), (timeline), (tick));
					BattleTurnResComponentSystem.ScanTimeline((BattleTurnResComponent)(comp), (Timeline)(timeline), (BattleTurnResComponentSystem.CasterOf((Timeline)(timeline))), (timeline), (tick), (0));
					return;
				case 9:
					num = ((!AActionClipHandler.IsExitCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)))) ? 2 : 23);
					break;
				case 20:
					BattleTurnResComponentSystem.ReadEntered((BattleTurnResComponent)(comp), (command.Target), (tick));
					return;
				case 1:
					BattleTurnResComponentSystem.CloseOwner((BattleTurnResComponent)(comp), (command.Target), (tick));
					return;
				case 5:
					num = (ASimpleTaskHandler.IsExecuteCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command))) ? 13 : 17);
					break;
				case 6:
					text = command.Argument as string;
					if (text == null)
					{
						return;
					}
					num = 14;
					break;
				case 4:
					BattleTurnResComponentSystem.CloseRoot((BattleTurnResComponent)(comp), (command.Target), (tick));
					return;
				case 2:
					num = (CLIP_PlayAnimationHandler.IsExitCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command))) ? 18 : 5);
					break;
				case 0:
					{
						if (AActionClipHandler.IsEnterCommand(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command))))
						{
							num = 7;
							break;
						}
						return;
					}
					IL_0434:
					num = 16;
					break;
					IL_026d:
					num = 6;
					break;
				}
			}
		}

		private unsafe static void ReadTask(BattleTurnResComponent comp, object task, long tick)
		{
			int num = 1;
			object obj3 = default;
			string text = default;
			AT_PlayEffect aT_PlayEffect = default;
			bool flag = default;
			BattleViewWorldComponent battleViewWorldComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
				{
					object obj2 = obj3;
					TraceRt.ViewEnter((367153600));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(obj2));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					text = AT_PlayEffectHandler.EffectPathOf((AT_PlayEffect)(aT_PlayEffect), (BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayEffect)).agent))), (BattleWorldSnapshot)(battleWorldSnapshot2), out *(bool*)((UIntPtr)(&flag)));
					if (flag)
					{
						return;
					}
					num = 3;
					continue;
				}
				case 2:
					if (task is IResourceMapping)
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(text), (null), (null), (tick), (((byte)(0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0);
					return;
				default:
					aT_PlayEffect = task as AT_PlayEffect;
					num = ((aT_PlayEffect != null) ? 4 : 2);
					continue;
				case 4:
				{
					BattleViewWorldComponent battleViewWorldComponent2 = ((Entity)(comp)).GetParent<BattleViewWorldComponent>();
					if (battleViewWorldComponent2 == null)
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 6;
					}
					else
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 0;
					}
					continue;
				}
				case 6:
					obj = null;
					break;
				case 0:
					obj = ((Entity)(battleViewWorldComponent)).GetParent<Scene>();
					break;
				case 5:
					BattleTurnResComponentSystem.ReadMapped((BattleTurnResComponent)(comp), (task), (null), (null), (tick));
					return;
				}
				obj3 = obj;
				num = 7;
			}
		}

		internal unsafe static void PrefetchTurnResCommons(BattleTurnResComponent comp, long tick)
		{
			int num = 2;
			BattleViewWorldComponent battleViewWorldComponent = default;
			object obj3 = default;
			List<string> list = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = ((Entity)(battleViewWorldComponent)).GetParent<Scene>();
					goto IL_00c4;
				default:
				{
					BattleViewWorldComponent battleViewWorldComponent2 = ((Entity)(comp)).GetParent<BattleViewWorldComponent>();
					if (battleViewWorldComponent2 == null)
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 1;
					}
					else
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 4;
					}
					break;
				}
				case 1:
					obj = null;
					goto IL_00c4;
				case 3:
				{
					object obj2 = obj3;
					TraceRt.ViewEnter((177783916));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(obj2));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					BattleTurnResComponentSystem.PrefetchRoundEffects((BattleTurnResComponent)(comp), (BattleWorldSnapshot)(battleWorldSnapshot2), (tick));
					BattleTurnResComponentSystem.PrefetchCharacterHurts((BattleTurnResComponent)(comp), (BattleWorldSnapshot)(battleWorldSnapshot2), (tick));
					if (!comp.CommonsPrefetched)
					{
						num = 0;
						break;
					}
					return;
				}
				case 0:
					{
						comp.CommonsPrefetched = (byte)(1) != 0;
						Dictionary<string, int>.Enumerator enumerator = BattleJumpTextPreloadSetting.PreloadResCountDic.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010a:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00f7;
									}
									KeyValuePair<string, int> current = enumerator.Current;
									BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(current.Key), (null), (null), (tick), (((byte)(1))) != 0, (current.Value), (((byte)(1))) != 0);
									goto IL_010a;
									continue;
									end_IL_00f7:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
							try
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (num2 >= list.Count)
										{
											return;
										}
										num = 1;
										continue;
									default:
									{
										IList<string> list2 = list;
										TbEffect.GetAllEffects(in *(IList<string>*)((UIntPtr)(&list2)));
										num2 = 0;
										break;
									}
									case 1:
										BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(list[num2]), (null), (null), (tick), (((byte)(1))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(1))) != 0);
										num2 += 1;
										break;
									}
									num = 0;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					IL_00c4:
					obj3 = obj;
					num = 3;
					break;
				}
			}
		}

		private static void PrefetchRoundEffects(BattleTurnResComponent comp, BattleWorldSnapshot snapshot, long tick)
		{
			if (snapshot == null)
			{
				return;
			}
			int num = 7;
			int num3 = default;
			List<CRoundScoreEffect> list = default;
			int num8 = default;
			int num9 = default;
			CRoundScoreEffect cRoundScoreEffect = default;
			int num7 = default;
			int num4 = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num5;
				switch (num)
				{
				case 12:
					num2 = ((BattleWorldSnapshot)(snapshot)).TotalRoundScore0;
					break;
				default:
					if (((BattleWorldSnapshot)(snapshot)).CurRound <= comp.PrefetchRound)
					{
						return;
					}
					num = 0;
					continue;
				case 10:
					if (num3 >= list.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 11:
					num8 = num9;
					list = ((TbRoundScoreEffect)(((Tables)(CfgManager.tables)).TbRoundScoreEffect)).DataList;
					num3 = 0;
					goto IL_01d1;
				case 6:
					num5 = ((BattleWorldSnapshot)(snapshot)).TotalRoundScore1;
					goto IL_0288;
				case 8:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(((CRoundScoreEffect)(cRoundScoreEffect)).ResPath), (comp.Reader), (null), (tick), (((byte)(0))) != 0, (1), (((byte)(0))) != 0);
					goto IL_009f;
				case 0:
				{
					comp.PrefetchRound = ((BattleWorldSnapshot)(snapshot)).CurRound;
					int num10 = AT_PlayRoundEffectHandler.GetRoundNumber((((BattleWorldSnapshot)(snapshot)).CurRound), (-1));
					BattleTurnResComponentSystem.WantRoundEffectRows((BattleTurnResComponent)(comp), (num10), (tick), (comp.Reader), (((byte)(0))) != 0);
					num7 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((((BattleWorldSnapshot)(snapshot)).MyTeamId));
					if (num7 < 0)
					{
						return;
					}
					num = ((num7 == 0) ? 9 : 6);
					continue;
				}
				case 2:
					if (((CRoundScoreEffect)(cRoundScoreEffect)).LastRight == num8)
					{
						num = 8;
						continue;
					}
					goto IL_009f;
				case 4:
					num3 += 1;
					goto IL_01d1;
				case 3:
					num4 = num6;
					num = ((num7 == 0) ? 5 : 12);
					continue;
				case 9:
					num5 = ((BattleWorldSnapshot)(snapshot)).TotalRoundScore0;
					goto IL_0288;
				case 1:
					cRoundScoreEffect = list[num3];
					if (((CRoundScoreEffect)(cRoundScoreEffect)).LastLeft == num4)
					{
						num = 2;
						continue;
					}
					goto IL_009f;
				case 5:
					{
						num2 = ((BattleWorldSnapshot)(snapshot)).TotalRoundScore1;
						break;
					}
					IL_0288:
					num6 = num5;
					num = 3;
					continue;
					IL_01d1:
					num = 10;
					continue;
					IL_009f:
					num = 4;
					continue;
				}
				num9 = num2;
				num = 11;
			}
		}

		private unsafe static void ReadRoundEffects(BattleTurnResComponent comp, in RoundEffectInput input, int roundOverride, long tick)
		{
			CRoundScoreEffect cRoundScoreEffect = default;
						goto __obf_state_305_default;
			__obf_state_305_0:
				BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(((CRoundScoreEffect)(cRoundScoreEffect)).ResPath), (null), (null), (tick), (((byte)(1))) != 0, (1), (((byte)(0))) != 0);
				goto IL_0029;
			__obf_state_305_1:
				BattleTurnResComponentSystem.CloseOwner((BattleTurnResComponent)(comp), (comp.Reader), (tick));
				comp.PrefetchRound = input.CurrentRound;
				return;
			__obf_state_305_3:
				if (input.CurrentRound >= comp.PrefetchRound)
				{
					goto __obf_state_305_1;
				}
				return;
			__obf_state_305_default:
				{
					int num2 = AT_PlayRoundEffectHandler.GetRoundNumber((input.CurrentRound), (roundOverride));
					BattleTurnResComponentSystem.WantRoundEffectRows((BattleTurnResComponent)(comp), (num2), (tick), (null), (((byte)(1))) != 0);
					cRoundScoreEffect = AT_PlayRoundEffectHandler.GetScoreEffect(in *(RoundEffectInput*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)));
					if (cRoundScoreEffect != null)
					{
						goto __obf_state_305_0;
					}
					goto IL_0029;
				}
			IL_0029:
				goto __obf_state_305_3;


		}

		private static void WantRoundEffectRows(BattleTurnResComponent comp, int roundNum, long tick, object owner, bool waitForReady)
		{
			int num = 3;
			int num2 = default;
			List<CRoundEffect> list = default;
			CRoundEffect cRoundEffect = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 5;
					continue;
				default:
					list = ((TbRoundEffect)(((Tables)(CfgManager.tables)).TbRoundEffect)).DataList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					if (((CRoundEffect)(cRoundEffect)).ConditionList.Count <= 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 5:
					cRoundEffect = list[num2];
					if (((CRoundEffect)(cRoundEffect)).RoundNum == roundNum)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 2:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(((CRoundEffect)(cRoundEffect)).ResPath), (owner), (null), (tick), ((waitForReady ? ((byte)1) : ((byte)0))) != 0, (1), (((byte)(0))) != 0);
					goto IL_002e;
				case 4:
					{
						num2 += 1;
						break;
					}
					IL_002e:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		private unsafe static void PrefetchCharacterHurts(BattleTurnResComponent comp, BattleWorldSnapshot snapshot, long tick)
		{
			if (snapshot == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = default;
				VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
				try
				{
					int num = 9;
					CCharacter cCharacter = default;
					int num5 = default;
					List<CEffectTemplate> list = default;
					int num2 = default;
					int num4 = default;
					CEffectTemplate cEffectTemplate = default;
					KeyValuePair<ESubSkillType, Effect> current = default;
					while (true)
					{
						switch (num)
						{
						case 5:
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num5)).ConfigId));
							if (cCharacter != null)
							{
								num = 3;
								break;
							}
							goto IL_0166;
						case 7:
							list = ((TbEffectTemplate)(((Tables)(CfgManager.tables)).TbEffectTemplate)).DataList;
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0322;
						case 8:
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_018a;
						case 0:
							num = ((num5 < ((BattleWorldSnapshot)(snapshot)).UnitCount) ? 5 : 4);
							break;
						case 3:
							num4 = ((CCharacter)(cCharacter)).EffectTemplate;
							if (!((HashSet<int>)(comp.HurtTemplates)).Contains((num4)))
							{
								num = 1;
								break;
							}
							goto IL_0166;
						default:
							num5 = 0;
							goto IL_018a;
						case 1:
							((HashSet<int>)(hashSet)).Add((num4));
							goto IL_0166;
						case 4:
							if (((HashSet<int>)(hashSet)).Count != 0)
							{
								num = 7;
								break;
							}
							return;
						case 6:
							cEffectTemplate = list[num2];
							if (((HashSet<int>)(hashSet)).Contains((((CEffectTemplate)(cEffectTemplate)).Id)))
							{
								num = 2;
								break;
							}
							goto IL_032b;
						case 2:
							{
								Dictionary<ESubSkillType, Effect>.Enumerator enumerator = ((CEffectTemplate)(cEffectTemplate)).SubSkillEffectMap_Ref.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02b2:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0225;
												}
												num = 0;
												continue;
											default:
												current = enumerator.Current;
												if (current.Value != null)
												{
													num = 1;
													continue;
												}
												break;
											case 1:
												BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(((Effect)(current.Value)).EffectPrefab), (null), (null), (tick), (((byte)(1))) != 0, (1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
												break;
											}
											goto IL_02b2;
											continue;
											end_IL_0225:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								goto IL_032b;
							}
							IL_0322:
							num = 2;
							goto IL_02fe;
							IL_032b:
							num = 1;
							goto IL_02fe;
							IL_02fe:
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								default:
									goto end_IL_02fe;
								case 0:
								{
									HashSet<int>.Enumerator enumerator2 = hashSet.GetEnumerator();
									try
									{
										while (true)
										{
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
													{
														num = 0;
														continue;
													}
													return;
												}
												break;
											}
											int num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->Current;
											((HashSet<int>)(comp.HurtTemplates)).Add((num3));
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
								if (num2 >= list.Count)
								{
									num = 0;
									continue;
								}
								goto IL_011c;
								continue;
								end_IL_02fe:
								break;
							}
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0322;
							IL_0166:
							num = 8;
							break;
							IL_011c:
							num = 6;
							break;
							IL_018a:
							num = 0;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void ReadEntered(BattleTurnResComponent comp, object clip, long tick)
		{
						goto __obf_state_306_default;
			__obf_state_306_0:
				if (!((HashSet<object>)(comp.OpenOwners)).Contains((clip)))
				{
					goto __obf_state_306_1;
				}
				return;
			__obf_state_306_default:
				if (clip is IResourceMapping)
				{
					goto __obf_state_306_0;
				}
				return;
			__obf_state_306_1:
				BattleTurnResComponentSystem.ReadMapped((BattleTurnResComponent)(comp), (clip), (clip), (BattleTurnResComponentSystem.ClipRoot((clip))), (tick));
				return;


		}

		private static object ClipRoot(object clip)
		{
			int num = 1;
			IActionClip actionClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					actionClip = clip as IActionClip;
					if (actionClip != null)
					{
						break;
					}
					return null;
				case 0:
					return ((IActionClip)(actionClip)).root;
				}
				num = 0;
			}
		}

		private static void CloseOwner(BattleTurnResComponent comp, object owner, long tick)
		{
			if (owner == null)
			{
				return;
			}
			int num = 1;
			TurnResUse turnResUse = default;
			int num3 = default;
			List<TurnResUse> openUses = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					comp.DoneUses.Add(new TurnResDone
					{
						Path = turnResUse.Path,
						Bank = turnResUse.Bank,
						Due = tick
					});
					num3 = openUses.Count - (1);
					if (num2 != num3)
					{
						num = 8;
						break;
					}
					goto IL_0198;
				case 0:
					openUses.RemoveAt(num3);
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (num2 == num3)
					{
						num = 2;
						break;
					}
					goto IL_00c5;
				case 7:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00c5;
				case 2:
					num2 -= 1;
					goto IL_00c5;
				case 6:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						if (!flag)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 5;
					}
					break;
				case 3:
					BattleTurnResComponentSystem.RebuildOwners((BattleTurnResComponent)(comp));
					return;
				default:
					((HashSet<object>)(comp.OpenOwners)).Remove((owner));
					openUses = comp.OpenUses;
					flag = (byte)(0) != 0;
					num2 = openUses.Count - (1);
					goto IL_00c5;
				case 8:
					openUses[num2] = openUses[num3];
					goto IL_0198;
				case 5:
					{
						turnResUse = openUses[num2];
						num = ((turnResUse.Owner == owner) ? 4 : 7);
						break;
					}
					IL_0198:
					num = 0;
					break;
					IL_00c5:
					num = 6;
					break;
				}
			}
		}

		private static void RebuildOwners(BattleTurnResComponent comp)
		{
			int num = 0;
			int num2 = default;
			object owner = default;
			List<TurnResUse> openUses = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b8;
				case 3:
					owner = openUses[num2].Owner;
					if (owner != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					((HashSet<object>)(comp.OpenOwners)).Add((owner));
					break;
				default:
					((HashSet<object>)(comp.OpenOwners)).Clear();
					openUses = comp.OpenUses;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b8;
				case 2:
					{
						if (num2 < openUses.Count)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00b8:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		private static void CloseRoot(BattleTurnResComponent comp, object root, long tick)
		{
			if (root == null)
			{
				return;
			}
			int num = 3;
			TurnResUse turnResUse = default;
			int num3 = default;
			List<TurnResUse> openUses = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					comp.DoneUses.Add(new TurnResDone
					{
						Path = turnResUse.Path,
						Bank = turnResUse.Bank,
						Due = tick
					});
					num3 = ExprUtility.Subtract((openUses.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (num2 != num3)
					{
						num = 5;
						break;
					}
					goto IL_0130;
				case 5:
					openUses[num2] = openUses[num3];
					goto IL_0130;
				case 7:
					turnResUse = openUses[num2];
					num = ((turnResUse.Root != root) ? 8 : 0);
					break;
				case 4:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01d2;
				case 2:
					openUses.RemoveAt(num3);
					flag = (byte)(1) != 0;
					if (num2 == num3)
					{
						num = 4;
						break;
					}
					goto IL_01d2;
				case 1:
					if (num2 < 0)
					{
						if (!flag)
						{
							return;
						}
						num = 6;
					}
					else
					{
						num = 7;
					}
					break;
				default:
					openUses = comp.OpenUses;
					flag = (byte)(0) != 0;
					num2 = openUses.Count - (1);
					goto IL_01d2;
				case 6:
					BattleTurnResComponentSystem.RebuildOwners((BattleTurnResComponent)(comp));
					return;
				case 8:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_01d2;
					}
					IL_0130:
					num = 2;
					break;
					IL_01d2:
					num = 1;
					break;
				}
			}
		}

		internal static long FirstUnreadyTick(BattleTurnResComponent comp, long present)
		{
			List<string> unreadyPaths = default;
			Dictionary<string, long> needs = default;
			KeyValuePair<string, long> current = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					unreadyPaths = comp.UnreadyPaths;
					unreadyPaths.Clear();
					needs = comp.Needs;
					if (needs.Count == 0)
					{
						return -1;
					}
					break;
				case 0:
				{
					long num2 = -1;
					List<string> needBuf = comp.NeedBuf;
					needBuf.Clear();
					Dictionary<string, long>.Enumerator enumerator = needs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01aa:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (AssetCache.HasCachedAsset((string)(current.Key)))
									{
										goto IL_00dc;
									}
									num = 5;
									continue;
								case 4:
									num2 = current.Value;
									unreadyPaths.Clear();
									unreadyPaths.Add(current.Key);
									break;
								case 5:
									num = ((current.Value < num2) ? 4 : 7);
									continue;
								case 7:
									if (current.Value == num2)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current.Value > present)
									{
										num = 8;
										continue;
									}
									goto IL_00dc;
								case 3:
									needBuf.Add(current.Key);
									break;
								case 0:
									unreadyPaths.Add(current.Key);
									break;
								case 8:
									if (!((HashSet<string>)(comp.Missing)).Contains((string)(current.Key)))
									{
										num = 2;
										continue;
									}
									goto IL_00dc;
								case 1:
									{
										if (enumerator.MoveNext())
										{
											num = 6;
											continue;
										}
										goto end_IL_0072;
									}
									IL_00dc:
									num = 3;
									continue;
								}
								goto IL_01aa;
								continue;
								end_IL_0072:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 1;
										goto __obf_state_307_default;
					__obf_state_307_default:
						num3 = 0;
						goto IL_0250;
					__obf_state_307_2:
						needs.Remove(needBuf[num3]);
						num3 = ExprUtility.Add((num3), (1));
						goto IL_0250;
					__obf_state_307_0:
						{
							if (num3 < needBuf.Count)
							{
								goto __obf_state_307_2;
							}
							return num2;
						}
					IL_0250:
						goto __obf_state_307_0;


				}
				}
				num = 0;
			}
		}

		private static int CasterOf(Timeline timeline)
		{
			int num;
			if (timeline != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 0;
			goto IL_0008;
			IL_0008:
			SerializableUnit serializableUnit2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
				{
					SerializableUnit serializableUnit = serializableUnit2;
					TraceRt.ViewEnter((100157160));
					int result = ((SerializableUnit)(serializableUnit)).LogicId;
					TraceRt.ViewExit();
					return result;
				}
				}
				serializableUnit2 = ((Timeline)(timeline)).context as SerializableUnit;
				if (serializableUnit2 != null)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0053;
		}

		private static void ScanTimeline(BattleTurnResComponent comp, Timeline timeline, int caster, object root, long tick, int depth)
		{
			if (timeline == null)
			{
				return;
			}
			int num = 16;
			TimelineGroup timelineGroup = default;
			List<TimelineGroup> groups = default;
			int num3 = default;
			IActionClip actionClip = default;
			int num4 = default;
			List<IActionClip> list2 = default;
			int num2 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			CLIP_TimelineReference cLIP_TimelineReference = default;
			TimelineTrack timelineTrack = default;
			List<TimelineTrack> list = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					timelineGroup = groups[num3];
					if (timelineGroup != null)
					{
						num = 13;
						break;
					}
					goto IL_021e;
				case 24:
					if (!((HashSet<object>)(comp.OpenOwners)).Contains((actionClip)))
					{
						num = 9;
						break;
					}
					goto IL_03b5;
				case 1:
					if (num4 >= list2.Count)
					{
						goto IL_0143;
					}
					num = 12;
					break;
				case 22:
					num3 = 0;
					goto IL_01c3;
				case 0:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0268;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0137;
				case 26:
					cLIP_PlayAnimation = actionClip as CLIP_PlayAnimation;
					num = ((cLIP_PlayAnimation == null) ? 23 : 15);
					break;
				case 14:
					if (num3 < groups.Count)
					{
						num = 11;
						break;
					}
					return;
				case 21:
					if (depth < ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_03b5;
				case 2:
					if (((CLIP_TimelineReference)(cLIP_TimelineReference)).LoadedRefTimeline != null)
					{
						num = 17;
						break;
					}
					goto IL_03b5;
				case 12:
					actionClip = list2[num4];
					if (actionClip != null)
					{
						num = 26;
						break;
					}
					goto IL_03b5;
				case 7:
					timelineTrack = list[num2];
					if (timelineTrack != null)
					{
						num = 5;
						break;
					}
					goto IL_0143;
				case 5:
					if (timelineTrack is IResourceMapping)
					{
						num = 8;
						break;
					}
					goto IL_00e0;
				case 9:
					BattleTurnResComponentSystem.ReadMapped((BattleTurnResComponent)(comp), (actionClip), (actionClip), (root), (tick));
					goto IL_03b5;
				case 17:
					BattleTurnResComponentSystem.ScanTimeline((BattleTurnResComponent)(comp), (Timeline)(((CLIP_TimelineReference)(cLIP_TimelineReference)).LoadedRefTimeline), (caster), (root), (tick), (depth + ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_03b5;
				case 15:
					if (!((HashSet<object>)(comp.OpenOwners)).Contains((cLIP_PlayAnimation)))
					{
						num = 3;
						break;
					}
					goto IL_03b5;
				case 13:
					list = ((TimelineGroup)(timelineGroup)).tracks;
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_021e;
				default:
					groups = timeline.groups;
					if (groups != null)
					{
						num = 22;
						break;
					}
					return;
				case 18:
					list2 = ((TimelineTrack)(timelineTrack)).clips;
					if (list2 != null)
					{
						num = 6;
						break;
					}
					goto IL_0143;
				case 8:
					BattleTurnResComponentSystem.ReadMapped((BattleTurnResComponent)(comp), (timelineTrack), (root), (root), (tick));
					goto IL_00e0;
				case 19:
					if (actionClip is IResourceMapping)
					{
						num = 24;
						break;
					}
					goto IL_03b5;
				case 6:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0268;
				case 20:
					num3 += 1;
					goto IL_01c3;
				case 25:
					if (num2 < list.Count)
					{
						num = 7;
						break;
					}
					goto IL_021e;
				case 23:
					cLIP_TimelineReference = actionClip as CLIP_TimelineReference;
					num = ((cLIP_TimelineReference != null) ? 21 : 19);
					break;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0137;
				case 3:
					{
						BattleTurnResComponentSystem.ScanAnimClip((BattleTurnResComponent)(comp), (CLIP_PlayAnimation)(cLIP_PlayAnimation), (caster), (cLIP_PlayAnimation), (root), (tick));
						goto IL_03b5;
					}
					IL_021e:
					num = 20;
					break;
					IL_03b5:
					num = 0;
					break;
					IL_0137:
					num = 25;
					break;
					IL_0268:
					num = 1;
					break;
					IL_00e0:
					num = 18;
					break;
					IL_01c3:
					num = 14;
					break;
					IL_0143:
					num = 10;
					break;
				}
			}
		}

		private static void ScanAnimClip(BattleTurnResComponent comp, CLIP_PlayAnimation clip, int caster, object owner, object root, long tick)
		{
			if (clip == null)
			{
				return;
			}
			CAnimationPrefix cAnimationPrefix = default;
			CAnimation cAnimation = default;
			string text = default;
			string text2 = default;
						goto __obf_state_308_default;
			__obf_state_308_default:
				cAnimationPrefix = ((CLIP_PlayAnimation)(clip)).animPrefixConf;
				cAnimation = ((CLIP_PlayAnimation)(clip)).animConf;
				if (cAnimation != null && cAnimationPrefix != null)
				{
					goto __obf_state_308_6;
				}
				goto IL_014f;
			__obf_state_308_2:
				if (!string.IsNullOrEmpty(((CAnimation)(cAnimation)).AddressableKey))
				{
					goto __obf_state_308_3;
				}
				return;
			__obf_state_308_6:
				if (!string.IsNullOrEmpty(((CAnimation)(cAnimation)).AddressableKey))
				{
					goto __obf_state_308_5;
				}
				goto IL_014f;
			__obf_state_308_3:
				text = ((CAnimation)(cAnimation)).GetAnimFinalKey((CAnimationPrefix)(cAnimationPrefix));
				BattleTurnResComponentSystem.WantAnim((BattleTurnResComponent)(comp), (string)(text), (owner), (root), (tick));
				if (clip.playEffect)
				{
					goto __obf_state_308_0;
				}
				return;
			__obf_state_308_5:
				text2 = ((CAnimation)(cAnimation)).GetAnimFinalKey((CAnimationPrefix)(cAnimationPrefix));
				BattleTurnResComponentSystem.WantAnim((BattleTurnResComponent)(comp), (string)(text2), (owner), (root), (tick));
				if (clip.playEffect)
				{
					goto __obf_state_308_1;
				}
				goto IL_014f;
			__obf_state_308_4:
				cAnimation = ((CLIP_PlayAnimation)(clip)).animConf_enemy;
				if (cAnimation != null && cAnimationPrefix != null)
				{
					goto __obf_state_308_2;
				}
				return;
			__obf_state_308_1:
				BattleTurnResComponentSystem.ScanEffectKey((BattleTurnResComponent)(comp), (CLIP_PlayAnimation)(clip), (caster), (string)(text2), (owner), (root), (tick));
				goto IL_014f;
			__obf_state_308_0:
				{
					BattleTurnResComponentSystem.ScanEffectKey((BattleTurnResComponent)(comp), (CLIP_PlayAnimation)(clip), (caster), (string)(text), (owner), (root), (tick));
					return;
				}
			IL_014f:
				goto __obf_state_308_4;


		}

		private static void WantAnim(BattleTurnResComponent comp, string key, object owner, object root, long tick)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(key))
					{
						return;
					}
					break;
				case 1:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(key), (owner), (root), (tick), (((byte)(1))) != 0, (0), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static void ScanEffectKey(BattleTurnResComponent comp, CLIP_PlayAnimation clip, int caster, string key, object owner, object root, long tick)
		{
			if (clip == null)
			{
				return;
			}
			int num = 4;
			int num4 = default;
			EffectInfo effectInfo2 = default;
			List<EffectGroup> value = default;
			int num2 = default;
			Dictionary<string, List<EffectGroup>> dictionary = default;
			SerializableUnit serializableUnit = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 0:
				{
					EffectInfo effectInfo = BattleTurnResComponentSystem.PlayingEffectInfo((num4));
					if (effectInfo == null)
					{
						effectInfo2 = effectInfo;
						num = 2;
					}
					else
					{
						effectInfo2 = effectInfo;
						num = 3;
					}
					continue;
				}
				case 7:
					BattleTurnResComponentSystem.CollectEffectGroup((BattleTurnResComponent)(comp), (EffectGroup)(value[num2]), (owner), (root), (tick));
					num2 += 1;
					goto IL_00ac;
				case 3:
					obj2 = effectInfo2.effectCache;
					break;
				default:
					if (!string.IsNullOrEmpty(key))
					{
						num = 6;
						continue;
					}
					return;
				case 9:
					if (dictionary.TryGetValue(key, out value) && value != null)
					{
						num = 10;
						continue;
					}
					return;
				case 8:
				{
					SerializableUnit serializableUnit2 = serializableUnit;
					TraceRt.ViewEnter((466610714));
					num3 = ((SerializableUnit)(serializableUnit2)).LogicId;
					TraceRt.ViewExit();
					goto IL_0184;
				}
				case 10:
					num2 = 0;
					goto IL_00ac;
				case 2:
					obj2 = null;
					break;
				case 6:
					serializableUnit = ((Game.Base.UniScript.TL.ActionClip)(clip)).actor as SerializableUnit;
					if (serializableUnit != null)
					{
						num = 8;
						continue;
					}
					num3 = caster;
					goto IL_0184;
				case 5:
					if (num2 >= value.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 1:
					{
						dictionary = (Dictionary<string, List<EffectGroup>>)obj;
						if (dictionary != null)
						{
							num = 9;
							continue;
						}
						return;
					}
					IL_00ac:
					num = 5;
					continue;
					IL_0184:
					num4 = num3;
					num = 0;
					continue;
				}
				obj = obj2;
				num = 1;
			}
		}

		private static EffectInfo PlayingEffectInfo(int actorId)
		{
			if (actorId == 0)
			{
				return null;
			}
			int num = 2;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent2 = default;
			GameObject gameObject = default;
			object obj = default;
			CharacterEffect characterEffect = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 0;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 6;
					}
					break;
				}
				case 6:
					obj2 = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
					goto IL_00fc;
				case 0:
					obj2 = null;
					goto IL_00fc;
				default:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((actorId));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 5;
					}
					else
					{
						unitView = unitView2;
						num = 3;
					}
					break;
				}
				case 5:
					obj2 = null;
					goto IL_00fc;
				case 1:
					gameObject = (GameObject)obj;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					characterEffect = ((GameObject)(gameObject)).GetComponent<CharacterEffect>();
					if (!(UnityEngine.Object)(characterEffect) != (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 7;
					break;
				case 7:
					{
						return characterEffect.effectInfo;
					}
					IL_00fc:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private static void CollectEffectGroup(BattleTurnResComponent comp, EffectGroup group, object owner, object root, long tick)
		{
			if (group == null)
			{
				return;
			}
			int num = 6;
			int num2 = default;
			List<CarrierEffectData> carrierEffectDatas = default;
			EffectAnimationClipData animationClipData = default;
			List<EffectClipData> effectClipDatas = default;
			int num3 = default;
			EffectAnimationClipData effectAnimationClipData = default;
			object obj2 = default;
			EffectSceneClipData sceneClipData = default;
			CarrierEffectData carrierEffectData2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 14:
					num2 = 0;
					goto IL_0291;
				case 2:
					num2 += 1;
					goto IL_0291;
				case 9:
					if (num2 >= carrierEffectDatas.Count)
					{
						return;
					}
					num = 7;
					break;
				case 11:
					if (animationClipData.actionType == (ActionType)(1))
					{
						num = 19;
						break;
					}
					goto IL_0079;
				case 20:
					BattleTurnResComponentSystem.CollectEffectClip((BattleTurnResComponent)(comp), (EffectClipData)(effectClipDatas[num3]), (owner), (root), (tick));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0362;
				case 13:
					num3 = 0;
					goto IL_0362;
				default:
					animationClipData = group.animationClipData;
					if (animationClipData != null)
					{
						num = 11;
						break;
					}
					goto IL_0079;
				case 19:
					if (!string.IsNullOrEmpty(animationClipData.timelineName))
					{
						num = 10;
						break;
					}
					goto IL_0079;
				case 21:
					if (num3 < effectClipDatas.Count)
					{
						num = 20;
						break;
					}
					goto IL_0285;
				case 0:
					if (effectAnimationClipData.actionType == (ActionType)(1))
					{
						num = 17;
						break;
					}
					goto IL_00b5;
				case 5:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(effectAnimationClipData.timelineName), (owner), (root), (tick), (((byte)(0))) != 0, (0), (((byte)(0))) != 0);
					goto IL_00b5;
				case 3:
					effectAnimationClipData = (EffectAnimationClipData)obj2;
					if (effectAnimationClipData != null)
					{
						num = 0;
						break;
					}
					goto IL_00b5;
				case 16:
					if (!string.IsNullOrEmpty(sceneClipData.timelineName))
					{
						num = 12;
						break;
					}
					goto IL_0070;
				case 1:
					sceneClipData = group.sceneClipData;
					if (sceneClipData != null)
					{
						num = 16;
						break;
					}
					goto IL_0070;
				case 10:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(animationClipData.timelineName), (owner), (root), (tick), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0079;
				case 12:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(sceneClipData.timelineName), (owner), (root), (tick), (((byte)(0))) != 0, (0), (((byte)(0))) != 0);
					goto IL_0070;
				case 15:
					effectClipDatas = group.effectClipDatas;
					if (effectClipDatas != null)
					{
						num = 13;
						break;
					}
					goto IL_0285;
				case 17:
					if (!string.IsNullOrEmpty(effectAnimationClipData.timelineName))
					{
						num = 5;
						break;
					}
					goto IL_00b5;
				case 8:
					obj = carrierEffectData2.animationClipData;
					goto IL_03a5;
				case 7:
				{
					CarrierEffectData carrierEffectData = carrierEffectDatas[num2];
					if (carrierEffectData == null)
					{
						carrierEffectData2 = carrierEffectData;
						num = 4;
					}
					else
					{
						carrierEffectData2 = carrierEffectData;
						num = 8;
					}
					break;
				}
				case 4:
					obj = null;
					goto IL_03a5;
				case 18:
					{
						carrierEffectDatas = group.carrierEffectDatas;
						if (carrierEffectDatas != null)
						{
							num = 14;
							break;
						}
						return;
					}
					IL_0291:
					num = 9;
					break;
					IL_03a5:
					obj2 = obj;
					num = 3;
					break;
					IL_0362:
					num = 21;
					break;
					IL_0070:
					num = 18;
					break;
					IL_0079:
					num = 15;
					break;
					IL_00b5:
					num = 2;
					break;
					IL_0285:
					num = 1;
					break;
				}
			}
		}

		private static void CollectEffectClip(BattleTurnResComponent comp, EffectClipData data, object owner, object root, long tick)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(data.addressablePath))
					{
						break;
					}
					return;
				case 0:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(data.addressablePath), (owner), (root), (tick), (((byte)(0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private unsafe static void ReadMapped(BattleTurnResComponent comp, object target, object owner, object root, long tick)
		{
			if (target == null)
			{
				return;
			}
			int num = 4;
			int num3 = default;
			int num2 = default;
			string text = default;
			IList list = default;
			BattleTurnResMembers.Member[] array = default;
			string text2 = default;
			BattleTurnResMembers.Member member = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 = 0;
					goto IL_00c7;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_012e;
				case 10:
					num2 = 0;
					goto IL_012e;
				case 9:
					text = list[num3] as string;
					if (text != null)
					{
						num = 1;
						break;
					}
					goto IL_00bb;
				default:
					array = BattleTurnResMembers.Of((System.Type)(target.GetType()));
					if (array.Length == 0)
					{
						return;
					}
					num = 10;
					break;
				case 2:
					BattleTurnResComponentSystem.TakeMapped((BattleTurnResComponent)(comp), (string)(text2), (EResourceMappingType)((int)member.MappingType), (member.DataType), (owner), (root), (tick));
					goto IL_015e;
				case 12:
					member = array[num2];
					obj = ((BattleTurnResMembers.Member*)((nint)(&member)))->Get((target));
					if (obj != null)
					{
						num = 6;
						break;
					}
					goto IL_015e;
				case 0:
					list = obj as IList;
					if (list != null)
					{
						num = 8;
						break;
					}
					goto IL_015e;
				case 11:
					if (num3 >= list.Count)
					{
						goto IL_015e;
					}
					num = 9;
					break;
				case 1:
					BattleTurnResComponentSystem.TakeMapped((BattleTurnResComponent)(comp), (string)(text), (EResourceMappingType)((int)member.MappingType), (member.DataType), (owner), (root), (tick));
					goto IL_00bb;
				case 6:
					text2 = obj as string;
					num = ((text2 == null) ? 0 : 2);
					break;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c7;
				case 7:
					{
						if (num2 < array.Length)
						{
							num = 12;
							break;
						}
						return;
					}
					IL_00c7:
					num = 11;
					break;
					IL_00bb:
					num = 5;
					break;
					IL_012e:
					num = 7;
					break;
					IL_015e:
					num = 3;
					break;
				}
			}
		}

		private static void TakeMapped(BattleTurnResComponent comp, string path, EResourceMappingType mappingType, int dataType, object owner, object root, long tick)
		{
			int num = 17;
			string text = default;
			BattleViewWorldComponent battleViewWorldComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					text = BattleTurnResBanks.Key((string)(path));
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					num = 11;
					break;
				case 6:
					if (mappingType == (EResourceMappingType)2)
					{
						goto IL_005e;
					}
					goto IL_021d;
				case 4:
					if (mappingType != (EResourceMappingType)(1))
					{
						num = 1;
						break;
					}
					goto IL_02a9;
				case 13:
					if (mappingType == (EResourceMappingType)5)
					{
						num = 2;
						break;
					}
					return;
				case 9:
					obj = ((Entity)(battleViewWorldComponent)).GetParent<Scene>();
					goto IL_02e1;
				case 18:
					if (mappingType != (EResourceMappingType)(1))
					{
						num = 6;
						break;
					}
					goto IL_005e;
				case 0:
					obj = null;
					goto IL_02e1;
				case 1:
					if (mappingType == (EResourceMappingType)2)
					{
						goto IL_02a9;
					}
					num = 13;
					break;
				case 15:
					BattleTurnResComponentSystem.WantAnim((BattleTurnResComponent)(comp), (string)(path), (owner), (root), (tick));
					return;
				case 3:
					BattleCutsceneStreaming.Prefetch((Scene)(obj2), (string)(path));
					return;
				case 12:
					num = ((mappingType != (EResourceMappingType)(4)) ? 18 : 10);
					break;
				case 8:
				{
					BattleViewWorldComponent battleViewWorldComponent2 = ((Entity)(comp)).GetParent<BattleViewWorldComponent>();
					if (battleViewWorldComponent2 == null)
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 0;
					}
					else
					{
						battleViewWorldComponent = battleViewWorldComponent2;
						num = 9;
					}
					break;
				}
				case 16:
					num = ((dataType == 4) ? 5 : 4);
					break;
				case 11:
					BattleTurnResComponentSystem.HoldBank((BattleTurnResComponent)(comp), (string)(text));
					BattleTurnResComponentSystem.AddUse((BattleTurnResComponent)(comp), (string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (owner), (root), (tick));
					return;
				default:
					if (string.IsNullOrEmpty(path))
					{
						return;
					}
					num = 12;
					break;
				case 14:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(path), (owner), (root), (tick), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 7:
					if (dataType == 3)
					{
						num = 15;
						break;
					}
					goto IL_021d;
				case 10:
					BattleTurnResComponentSystem.Want((BattleTurnResComponent)(comp), (string)(path), (owner), (root), (tick), (((byte)(0))) != 0, (1), (((byte)(0))) != 0);
					return;
				case 2:
					{
						if (((HashSet<string>)(comp.Cutscenes)).Add((string)(path)))
						{
							num = 8;
							break;
						}
						return;
					}
					IL_005e:
					num = 7;
					break;
					IL_02e1:
					obj2 = obj;
					num = 3;
					break;
					IL_021d:
					num = 16;
					break;
					IL_02a9:
					num = 14;
					break;
				}
			}
		}

		private static void Want(BattleTurnResComponent comp, string path, object owner, object root, long tick, bool waitForReady, int prewarmCount = 0, bool stay = false)
		{
			int num = 2;
			long val = default;
			long num2 = default;
			TurnResPoolRequest value = default;
			while (true)
			{
				long num3;
				switch (num)
				{
				case 5:
					BattleTurnResComponentSystem.AddUse((BattleTurnResComponent)(comp), (string)(path), (((byte)(0))) != 0, (owner), (root), (tick));
					goto IL_019b;
				case 6:
					if (prewarmCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_023e;
				default:
					if (!((HashSet<string>)(comp.KnownPaths)).Contains((string)(path)))
					{
						num = 7;
						break;
					}
					goto IL_0190;
				case 13:
					BattleTurnResComponentSystem.EnqueueScanResource((BattleTurnResComponent)(comp), (string)(path));
					((HashSet<string>)(comp.ReleaseOnLoad)).Remove((string)(path));
					BattleTurnResComponentSystem.AddScanRef((BattleTurnResComponent)(comp), (string)(path), ((stay ? ((byte)1) : ((byte)0))) != 0);
					if (!stay)
					{
						num = 5;
						break;
					}
					goto IL_019b;
				case 3:
					if (BattleTurnResComponentSystem.IsPoolPrefab((string)(path)))
					{
						if (!stay)
						{
							num = 12;
							break;
						}
						goto IL_022b;
					}
					goto IL_023e;
				case 12:
					if (owner is BattleTurnResReader)
					{
						goto IL_022b;
					}
					num3 = tick;
					goto IL_0263;
				case 1:
					BattleTurnResComponentSystem.Need((BattleTurnResComponent)(comp), (string)(path), (tick));
					return;
				case 11:
					((HashSet<string>)(comp.KnownPaths)).Add((string)(path));
					goto IL_0190;
				case 9:
					val = num2;
					if (!comp.PoolRequests.TryGetValue(path, out value))
					{
						num = 0;
						break;
					}
					goto IL_01ca;
				case 4:
					value.Count = Math.Max(prewarmCount, value.Count);
					value.UseTick = Math.Min(val, value.UseTick);
					comp.PoolRequests[path] = value;
					goto IL_023e;
				case 8:
					if (!((HashSet<string>)(comp.Missing)).Contains((string)(path)))
					{
						num = 10;
						break;
					}
					return;
				case 0:
					value.UseTick = -1;
					goto IL_01ca;
				case 7:
					if (ResLoader.CanPreload((string)(path)))
					{
						num = 11;
						break;
					}
					return;
				case 10:
					{
						if (!AssetCache.HasCachedAsset((string)(path)))
						{
							num = 1;
							break;
						}
						return;
					}
					IL_023e:
					num = 13;
					break;
					IL_01ca:
					num = 4;
					break;
					IL_0190:
					num = 6;
					break;
					IL_019b:
					if (waitForReady)
					{
						num = 8;
						break;
					}
					return;
					IL_022b:
					num3 = -1;
					goto IL_0263;
					IL_0263:
					num2 = num3;
					num = 9;
					break;
				}
			}
		}

		private static void AddUse(BattleTurnResComponent comp, string path, bool bank, object owner, object root, long tick)
		{
			switch ((owner != null) ? 1 : 0)
			{
			default:
				comp.OpenUses.Add(new TurnResUse
				{
					Path = path,
					Owner = owner,
					Root = root,
					Bank = bank
				});
				((HashSet<object>)(comp.OpenOwners)).Add((owner));
				break;
			case 0:
				comp.DoneUses.Add(new TurnResDone
				{
					Path = path,
					Bank = bank,
					Due = tick
				});
				break;
			}
		}

		private static void ReleaseDoneUses(BattleTurnResComponent comp)
		{
			int num = 9;
			List<TurnResDone> doneUses = default;
			int num2 = default;
			int num3 = default;
			TurnResDone turnResDone = default;
			long replayedTick = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					doneUses[num2] = doneUses[num3];
					goto IL_0040;
				default:
					doneUses = comp.DoneUses;
					if (doneUses.Count == 0)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					num3 = doneUses.Count - (1);
					if (num2 != num3)
					{
						num = 2;
						break;
					}
					goto IL_0040;
				case 8:
					turnResDone = doneUses[num2];
					num = ((turnResDone.Due > replayedTick) ? 7 : 11);
					break;
				case 0:
					replayedTick = comp.ReplayedTick;
					num2 = doneUses.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009b;
				case 4:
					BattleTurnResComponentSystem.DropBank((BattleTurnResComponent)(comp), (string)(turnResDone.Path));
					goto IL_009b;
				case 10:
					if (num2 < 0)
					{
						return;
					}
					num = 8;
					break;
				case 5:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_01ab;
				case 1:
					num = (turnResDone.Bank ? 4 : 6);
					break;
				case 3:
					doneUses.RemoveAt(num3);
					if (num2 == num3)
					{
						num = 5;
						break;
					}
					goto IL_01ab;
				case 7:
					num2 -= 1;
					goto IL_009b;
				case 6:
					{
						BattleTurnResComponentSystem.ReleaseScanRef((BattleTurnResComponent)(comp), (string)(turnResDone.Path));
						goto IL_009b;
					}
					IL_0040:
					num = 3;
					break;
					IL_01ab:
					num = 1;
					break;
					IL_009b:
					num = 10;
					break;
				}
			}
		}

		private static void AddScanRef(BattleTurnResComponent comp, string path, bool stay)
		{
			TurnResRefCount value = default;
						goto __obf_state_309_default;
			__obf_state_309_0:
				if (value.HasBattleRef)
				{
					return;
				}
				goto IL_0035;
			__obf_state_309_default:
				comp.ScanRefs.TryGetValue(path, out value);
				if (stay)
				{
					goto __obf_state_309_0;
				}
				goto IL_0035;
			__obf_state_309_2:
				{
					ref bool hasBattleRef = ref value.HasBattleRef;
					hasBattleRef = (byte)ExprUtility.Or((hasBattleRef ? 1 : 0), (stay ? 1 : 0)) != 0;
					value.Count += 1;
					comp.ScanRefs[path] = value;
					return;
				}
			IL_0035:
				goto __obf_state_309_2;


		}

		private static void ReleaseScanRef(BattleTurnResComponent comp, string path)
		{
			int num = 1;
			TurnResRefCount value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (comp.ScanRefs.TryGetValue(path, out value))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (value.Count <= 0)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					value.Count -= ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((value.Count > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
					break;
				case 2:
					comp.ScanRefs[path] = value;
					return;
				case 0:
					comp.ScanRefs.Remove(path);
					BattleTurnResComponentSystem.ReleaseScanPath((BattleTurnResComponent)(comp), (string)(path));
					return;
				}
			}
		}

		private static void Need(BattleTurnResComponent comp, string path, long tick)
		{
			long value = default;
			Dictionary<string, long> needs = default;
						goto __obf_state_310_default;
			__obf_state_310_0:
				if (tick < value)
				{
					goto IL_001a;
				}
				return;
			__obf_state_310_1:
				needs[path] = tick;
				return;
			__obf_state_310_default:
				{
					needs = comp.Needs;
					if (needs.TryGetValue(path, out value))
					{
						goto __obf_state_310_0;
					}
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_310_1;


		}
	}
}
