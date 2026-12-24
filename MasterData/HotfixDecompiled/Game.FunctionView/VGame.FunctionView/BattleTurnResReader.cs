namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleTurnResComponent))]
	public sealed class BattleTurnResReader : IBattleAheadReader
	{
		private readonly BattleTurnResComponent comp;

		public BattleTurnResReader(BattleTurnResComponent comp)
		{
			this.comp = comp;
		}

		public void ReadBatch(long tick)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((BattleTurnResReader)(this)).Live())
					{
						break;
					}
					return;
				case 1:
					BattleTurnResComponentSystem.PrefetchTurnResCommons((BattleTurnResComponent)(comp), (tick));
					return;
				}
				num = 1;
			}
		}

		public unsafe void Read(in PresentationCommand command, long tick)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleTurnResReader)(this)).Live())
					{
						return;
					}
					break;
				case 0:
					BattleTurnResComponentSystem.Read((BattleTurnResComponent)(comp), in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)), (tick));
					return;
				}
				num = 0;
			}
		}

		public void Replayed(long tick)
		{
						goto __obf_state_311_default;
			__obf_state_311_0:
				if (tick > comp.ReplayedTick)
				{
					goto __obf_state_311_2;
				}
				return;
			__obf_state_311_2:
				comp.ReplayedTick = tick;
				return;
			__obf_state_311_default:
				if (((BattleTurnResReader)(this)).Live())
				{
					goto __obf_state_311_0;
				}
				return;


		}

		public long FirstUnreadyTick(long presentTick)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleTurnResReader)(this)).Live())
					{
						return -1;
					}
					break;
				case 1:
					return BattleTurnResComponentSystem.FirstUnreadyTick((BattleTurnResComponent)(comp), (presentTick));
				}
				num = 1;
			}
		}

		public int UnreadyPathCount()
		{
						goto __obf_state_312_default;
			__obf_state_312_default:
				if (((BattleTurnResReader)(this)).Live())
				{
					goto __obf_state_312_1;
				}
				goto IL_0035;
			__obf_state_312_3:
				return 0;
			__obf_state_312_1:
				if (comp.UnreadyPaths != null)
				{
					goto __obf_state_312_0;
				}
				goto IL_0035;
			__obf_state_312_0:
				{
					return comp.UnreadyPaths.Count;
				}
			IL_0035:
				goto __obf_state_312_3;


		}

		public string UnreadyPathAt(int index)
		{
						goto __obf_state_313_default;
			__obf_state_313_default:
				if (((BattleTurnResReader)(this)).Live())
				{
					goto __obf_state_313_0;
				}
				goto IL_0048;
			__obf_state_313_0:
				if (comp.UnreadyPaths != null)
				{
					goto __obf_state_313_2;
				}
				goto IL_0048;
			__obf_state_313_4:
				if (index >= comp.UnreadyPaths.Count)
				{
					goto IL_0048;
				}
				goto __obf_state_313_1;
			__obf_state_313_2:
				if (index >= 0)
				{
					goto __obf_state_313_4;
				}
				goto IL_0048;
			__obf_state_313_1:
				{
					return comp.UnreadyPaths[index];
				}
			IL_0048:
				return null;


		}

		private bool Live()
		{
						goto __obf_state_314_default;
			__obf_state_314_1:
				if (!((Entity)(comp)).IsDisposed)
				{
					goto __obf_state_314_4;
				}
				goto IL_0022;
			__obf_state_314_4:
				if (!comp.Finished)
				{
					goto __obf_state_314_2;
				}
				goto IL_0022;
			__obf_state_314_2:
				return comp.Reader == this;
			__obf_state_314_default:
				if (comp != null)
				{
					goto __obf_state_314_1;
				}
				goto IL_0022;
			__obf_state_314_0:
				{
					return (byte)(0) != 0;
				}
			IL_0022:
				goto __obf_state_314_0;


		}

		unsafe void IBattleAheadReader.Read(in PresentationCommand command, long tick)
		{
			((BattleTurnResReader)(this)).Read(in *(PresentationCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)), (tick));
		}
	}
}
