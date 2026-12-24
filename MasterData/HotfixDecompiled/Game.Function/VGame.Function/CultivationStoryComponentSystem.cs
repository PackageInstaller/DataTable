namespace VGame.Function
{
	[FriendOf(typeof(CultivationStoryComponent))]
	public static class CultivationStoryComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_CultivationStoryComponent_ResetSystem : ResetSystem<CultivationStoryComponent>
		{
			protected override void Reset(CultivationStoryComponent self)
			{
				CultivationStoryComponentSystem.Reset((CultivationStoryComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_CultivationStoryComponent_DestroySystem : DestroySystem<CultivationStoryComponent>
		{
			protected override void Destroy(CultivationStoryComponent self)
			{
				CultivationStoryComponentSystem.Destroy((CultivationStoryComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<int, cfg.ip_character.IPCharacterEnum> <>9__17_0;

			public static Func<int, int> <>9__18_0;

			public static Func<int, cfg.ip_character.IPCharacterEnum> <>9__19_0;

			public static Func<int, cfg.ip_character.IPCharacterEnum> <>9__20_0;

			public static Func<int, cfg.ip_character.IPCharacterEnum> <>9__21_0;

			public static Comparison<VGame.Model.StoryCharacterData> <>9__42_0;

			public static Comparison<VGame.Model.StoryCharacterData> <>9__45_0;

			internal cfg.ip_character.IPCharacterEnum <GetCultivationStageStoryLogicDataFromServer>b__17_0(int x)
			{
				return (cfg.ip_character.IPCharacterEnum)x;
			}

			internal int <GetCultivationStoryUnitDataFromServer>b__18_0(int x)
			{
				return x;
			}

			internal cfg.ip_character.IPCharacterEnum <GetCultivationNightInviteLogicStoryDataFromServer>b__19_0(int x)
			{
				return (cfg.ip_character.IPCharacterEnum)x;
			}

			internal cfg.ip_character.IPCharacterEnum <GetCultivationOptionalLogicStoryDataFromServer>b__20_0(int x)
			{
				return (cfg.ip_character.IPCharacterEnum)x;
			}

			internal cfg.ip_character.IPCharacterEnum <GetCultivationBubbleLogicStoryDataFromServer>b__21_0(int x)
			{
				return (cfg.ip_character.IPCharacterEnum)x;
			}

			internal int <GetStoryCharacters>b__42_0(VGame.Model.StoryCharacterData lhs, VGame.Model.StoryCharacterData rhs)
			{
				return lhs.Position.CompareTo(rhs.Position);
			}

			internal int <GetStoryCharacters>b__45_0(VGame.Model.StoryCharacterData lhs, VGame.Model.StoryCharacterData rhs)
			{
				return lhs.Position.CompareTo(rhs.Position);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			public cfg.ip_character.IPCharacterEnum guestIP;

			internal bool <BuildLiveGuestStoryCharacter>b__0(IPCharacterData x)
			{
				return ((x != null) ? 0 : 1) switch
				{
					1 => (byte)(0) != 0, 
					_ => x.IP == guestIP, 
				};
			}
		}

		[CompilerGenerated]
		private sealed class <GetBubbleLogicStories>d__37 : IEnumerable<CultivationBubbleLogicStoryData>, IEnumerable, IEnumerator<CultivationBubbleLogicStoryData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationBubbleLogicStoryData <>2__current;

			private int <>l__initialThreadId;

			private CultivationStoryComponent self;

			public CultivationStoryComponent <>3__self;

			private Func<CultivationBubbleLogicStoryData, bool> predicate;

			public Func<CultivationBubbleLogicStoryData, bool> <>3__predicate;

			private IEnumerator<CultivationBubbleLogicStoryData> <>7__wrap1;

			CultivationBubbleLogicStoryData IEnumerator<CultivationBubbleLogicStoryData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetBubbleLogicStories>d__37(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0051;
					case 0:
						{
							if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0051;
							}
							return;
						}
						IL_0051:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationStoryComponentSystem.<GetBubbleLogicStories>d__37)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 4;
					IndexedList<CultivationBubbleLogicStoryData> bubbleLogics = default;
					CultivationBubbleLogicStoryData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							num = (<>7__wrap1.MoveNext() ? 1 : 3);
							break;
						case 11:
							<>1__state = -3;
							goto IL_008d;
						case 0:
							<>1__state = -1;
							bubbleLogics = self.BubbleLogics;
							num = ((bubbleLogics != null) ? 10 : 5);
							break;
						case 1:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 8;
								break;
							}
							goto IL_0099;
						case 10:
							<>7__wrap1 = ((IEnumerable<CultivationBubbleLogicStoryData>)bubbleLogics).GetEnumerator();
							<>1__state = -3;
							goto IL_008d;
						case 5:
							return (byte)(0) != 0;
						case 6:
							num = ((num2 == (1)) ? 11 : 2);
							break;
						case 8:
							if (!predicate(current))
							{
								goto IL_008d;
							}
							goto IL_0099;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 0 : 6);
							break;
						case 7:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 2:
							return (byte)(0) != 0;
						case 3:
							{
								((CultivationStoryComponentSystem.<GetBubbleLogicStories>d__37)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)(0) != 0;
							}
							IL_0099:
							num = 7;
							break;
							IL_008d:
							num = 9;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						<>1__state = -1;
						if (<>7__wrap1 != null)
						{
							break;
						}
						return;
					case 0:
						<>7__wrap1.Dispose();
						return;
					}
					num = 0;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationBubbleLogicStoryData> IEnumerable<CultivationBubbleLogicStoryData>.GetEnumerator()
			{
				<GetBubbleLogicStories>d__37 obj = default;
								goto __obf_state_83_default;
				__obf_state_83_3:
					<>1__state = 0;
					obj = this;
					goto IL_004f;
				__obf_state_83_4:
					obj = new <GetBubbleLogicStories>d__37(0);
					goto IL_004f;
				__obf_state_83_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_83_3;
					}
					goto IL_008e;
				__obf_state_83_default:
					if (<>1__state == -2)
					{
						goto __obf_state_83_1;
					}
					goto IL_008e;
				__obf_state_83_0:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_004f:
					goto __obf_state_83_0;
				IL_008e:
					goto __obf_state_83_4;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationBubbleLogicStoryData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetBubbleLogicStories>d__38 : IEnumerable<CultivationBubbleLogicStoryData>, IEnumerable, IEnumerator<CultivationBubbleLogicStoryData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationBubbleLogicStoryData <>2__current;

			private int <>l__initialThreadId;

			private CultivationStoryComponent self;

			public CultivationStoryComponent <>3__self;

			private cfg.ip_character.IPCharacterEnum characterIP;

			public cfg.ip_character.IPCharacterEnum <>3__characterIP;

			private Func<CultivationBubbleLogicStoryData, bool> predicate;

			public Func<CultivationBubbleLogicStoryData, bool> <>3__predicate;

			private IEnumerator<CultivationBubbleLogicStoryData> <>7__wrap1;

			CultivationBubbleLogicStoryData IEnumerator<CultivationBubbleLogicStoryData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetBubbleLogicStories>d__38(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0051;
					case 1:
						{
							if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0051;
							}
							return;
						}
						IL_0051:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationStoryComponentSystem.<GetBubbleLogicStories>d__38)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private unsafe bool MoveNext()
			{
				try
				{
					int num = 4;
					int num2 = default;
					IReadOnlyList<CultivationBubbleLogicStoryData> readOnlyList = default;
					CultivationBubbleLogicStoryData current = default;
					IndexedList<CultivationBubbleLogicStoryData> indexedList = default;
					IGroupIndex<CultivationBubbleLogicStoryData, int> groupIndex = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 1:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 5:
							num = ((num2 == (1)) ? 11 : 2);
							break;
						case 7:
							obj = null;
							goto IL_0281;
						case 13:
							<>7__wrap1 = readOnlyList.GetEnumerator();
							<>1__state = -3;
							goto IL_01c3;
						case 11:
							<>1__state = -3;
							goto IL_01c3;
						case 9:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 10;
								break;
							}
							goto IL_021b;
						case 6:
						{
							<>1__state = -1;
							IndexedList<CultivationBubbleLogicStoryData> bubbleLogics = self.BubbleLogics;
							if (bubbleLogics == null)
							{
								indexedList = bubbleLogics;
								num = 7;
							}
							else
							{
								indexedList = bubbleLogics;
								num = 3;
							}
							break;
						}
						case 12:
							groupIndex = (IGroupIndex<CultivationBubbleLogicStoryData, int>)obj2;
							num = ((groupIndex != null) ? 8 : 1);
							break;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 6 : 5);
							break;
						case 10:
							if (!predicate(current))
							{
								goto IL_01c3;
							}
							goto IL_021b;
						case 15:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 3:
							obj = ((IndexedList<CultivationBubbleLogicStoryData>)(indexedList)).GetGroupIndex<BubbleLogicStoryIPTag, int>();
							goto IL_0281;
						case 14:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 2:
							return (byte)(0) != 0;
						case 0:
							num = ((!<>7__wrap1.MoveNext()) ? 16 : 9);
							break;
						case 8:
							num = ((!((IGroupIndex<CultivationBubbleLogicStoryData, int>)(groupIndex)).TryGet(((int)characterIP), out *(IReadOnlyList<CultivationBubbleLogicStoryData>*)((UIntPtr)(&readOnlyList)))) ? 15 : 13);
							break;
						case 16:
							{
								((CultivationStoryComponentSystem.<GetBubbleLogicStories>d__38)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)(0) != 0;
							}
							IL_021b:
							num = 14;
							break;
							IL_01c3:
							num = 0;
							break;
							IL_0281:
							obj2 = obj;
							num = 12;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						<>1__state = -1;
						if (<>7__wrap1 != null)
						{
							break;
						}
						return;
					case 1:
						<>7__wrap1.Dispose();
						return;
					}
					num = 1;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationBubbleLogicStoryData> IEnumerable<CultivationBubbleLogicStoryData>.GetEnumerator()
			{
				<GetBubbleLogicStories>d__38 obj = default;
								goto __obf_state_84_default;
				__obf_state_84_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_84_3;
					}
					goto IL_0022;
				__obf_state_84_1:
					<>1__state = 0;
					obj = this;
					goto IL_009d;
				__obf_state_84_3:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_84_1;
					}
					goto IL_0022;
				__obf_state_84_4:
					obj = new <GetBubbleLogicStories>d__38(0);
					goto IL_009d;
				__obf_state_84_0:
					{
						obj.self = <>3__self;
						obj.characterIP = <>3__characterIP;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0022:
					goto __obf_state_84_4;
				IL_009d:
					goto __obf_state_84_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationBubbleLogicStoryData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetStageLogicStories>d__33 : IEnumerable<CultivationStageLogicStoryData>, IEnumerable, IEnumerator<CultivationStageLogicStoryData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationStageLogicStoryData <>2__current;

			private int <>l__initialThreadId;

			private CultivationStoryComponent self;

			public CultivationStoryComponent <>3__self;

			private Func<CultivationStageLogicStoryData, bool> predicate;

			public Func<CultivationStageLogicStoryData, bool> <>3__predicate;

			private IEnumerator<CultivationStageLogicStoryData> <>7__wrap1;

			CultivationStageLogicStoryData IEnumerator<CultivationStageLogicStoryData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetStageLogicStories>d__33(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 0:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationStoryComponentSystem.<GetStageLogicStories>d__33)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 5;
					CultivationStageLogicStoryData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							<>7__wrap1 = ((IEnumerable<CultivationStageLogicStoryData>)self.StageLogics).GetEnumerator();
							<>1__state = -3;
							goto IL_0064;
						case 8:
							return (byte)(0) != 0;
						case 6:
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 0:
							<>1__state = -1;
							num = ((self.StageLogics != null) ? 2 : 8);
							break;
						case 4:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 1:
							num = (<>7__wrap1.MoveNext() ? 3 : 11);
							break;
						case 10:
							if (!predicate(current))
							{
								goto IL_0064;
							}
							goto IL_00c0;
						default:
							num2 = <>1__state;
							num = ((num2 != 0) ? 7 : 0);
							break;
						case 7:
							num = ((num2 != (1)) ? 4 : 9);
							break;
						case 9:
							<>1__state = -3;
							goto IL_0064;
						case 3:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 10;
								break;
							}
							goto IL_00c0;
						case 11:
							{
								((CultivationStoryComponentSystem.<GetStageLogicStories>d__33)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0064:
							num = 1;
							break;
							IL_00c0:
							num = 6;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>7__wrap1.Dispose();
						return;
					}
					<>1__state = -1;
					if (<>7__wrap1 != null)
					{
						num = 0;
						continue;
					}
					return;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationStageLogicStoryData> IEnumerable<CultivationStageLogicStoryData>.GetEnumerator()
			{
				<GetStageLogicStories>d__33 obj = default;
								goto __obf_state_85_default;
				__obf_state_85_0:
					obj = new <GetStageLogicStories>d__33(0);
					goto IL_0080;
				__obf_state_85_default:
					if (<>1__state == -2)
					{
						goto __obf_state_85_4;
					}
					goto IL_0035;
				__obf_state_85_2:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_0080;
				__obf_state_85_4:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_85_2;
					}
					goto IL_0035;
				__obf_state_85_1:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0080:
					goto __obf_state_85_1;
				IL_0035:
					goto __obf_state_85_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationStageLogicStoryData>)(this)).GetEnumerator();
			}
		}

		private const int LiveGuestStoryPosition = 100;

		[EntitySystem]
		private static void Reset(this CultivationStoryComponent self)
		{
			self.PlaybackGate = default;
		}

		[EntitySystem]
		private static void Destroy(this CultivationStoryComponent self)
		{
			self.PlaybackGate = default;
		}

		public unsafe static bool TryAcquireBubbleStoryPlayback(this CultivationStoryComponent self, out long playbackToken)
		{
						goto __obf_state_86_default;
			__obf_state_86_3:
				if (((CultivationStoryPlaybackGate*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.PlaybackGate)))->IsBubblePlaybackInProgress)
				{
					goto IL_005d;
				}
				goto __obf_state_86_4;
			__obf_state_86_2:
				if (!((Entity)(self)).IsDisposed)
				{
					goto __obf_state_86_3;
				}
				goto IL_005d;
			__obf_state_86_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_86_default:
				playbackToken = 0;
				if (self != null)
				{
					goto __obf_state_86_2;
				}
				goto IL_005d;
			__obf_state_86_4:
				{
					playbackToken = ((IdGenerater)(Singleton<IdGenerater>.Instance)).GenerateInstanceId();
					self.PlaybackGate.BubbleStoryPlaybackToken = playbackToken;
					return (byte)(1) != 0;
				}
			IL_005d:
				goto __obf_state_86_1;


		}

		public static void ReleaseBubbleStoryPlayback(this CultivationStoryComponent self, long playbackToken)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.PlaybackGate.BubbleStoryPlaybackToken = 0;
					return;
				}
				if (self.PlaybackGate.BubbleStoryPlaybackToken == playbackToken)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		internal static void SyncFromCultivateInfo(this CultivationStoryComponent self, ZoneCultivateInfo info)
		{
			int num = 4;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg5 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField = default;
			object obj6 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField3 = default;
			object obj5 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField2 = default;
			object obj8 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField4 = default;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg7 = default;
			object obj = default;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg3 = default;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg2 = default;
			while (true)
			{
				object obj4;
				object obj2;
				object obj3;
				object obj7;
				switch (num)
				{
				case 0:
					obj4 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg5)).UnorderInfoList;
					goto IL_028e;
				case 7:
					obj2 = null;
					goto IL_023a;
				case 10:
					repeatedField = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj6;
					if (repeatedField != null)
					{
						num = 20;
						break;
					}
					goto IL_0101;
				case 13:
					repeatedField3 = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj5;
					if (repeatedField3 != null)
					{
						num = 18;
						break;
					}
					goto IL_0193;
				case 16:
					repeatedField2 = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj8;
					if (repeatedField2 != null)
					{
						num = 19;
						break;
					}
					goto IL_0136;
				case 6:
					obj3 = null;
					goto IL_0210;
				case 2:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg8 = ((ZoneCultivateInfo)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg8 == null)
					{
						zoneCultivateStoryInfoMsg5 = zoneCultivateStoryInfoMsg8;
						num = 5;
					}
					else
					{
						zoneCultivateStoryInfoMsg5 = zoneCultivateStoryInfoMsg8;
						num = 0;
					}
					break;
				}
				case 9:
					CultivationStoryComponentSystem.UpdateNightInviteLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField4));
					goto IL_011e;
				case 18:
					CultivationStoryComponentSystem.UpdateOptionalLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField3));
					goto IL_0193;
				case 1:
					obj7 = null;
					goto IL_0264;
				case 8:
					obj7 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg7)).BubbleStoryList;
					goto IL_0264;
				case 3:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg6 = ((ZoneCultivateInfo)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg6 == null)
					{
						zoneCultivateStoryInfoMsg7 = zoneCultivateStoryInfoMsg6;
						num = 1;
					}
					else
					{
						zoneCultivateStoryInfoMsg7 = zoneCultivateStoryInfoMsg6;
						num = 8;
					}
					break;
				}
				case 12:
					repeatedField4 = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj;
					if (repeatedField4 != null)
					{
						num = 9;
						break;
					}
					goto IL_011e;
				case 11:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg4 = ((ZoneCultivateInfo)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg4 == null)
					{
						zoneCultivateStoryInfoMsg3 = zoneCultivateStoryInfoMsg4;
						num = 7;
					}
					else
					{
						zoneCultivateStoryInfoMsg3 = zoneCultivateStoryInfoMsg4;
						num = 17;
					}
					break;
				}
				case 19:
					CultivationStoryComponentSystem.UpdateBubbleLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField2));
					goto IL_0136;
				case 17:
					obj2 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg3)).NightInviteStoryList;
					goto IL_023a;
				case 20:
					CultivationStoryComponentSystem.UpdateStageLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField));
					goto IL_0101;
				case 5:
					obj4 = null;
					goto IL_028e;
				case 15:
					obj3 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg2)).StageStoryList;
					goto IL_0210;
				default:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg = ((ZoneCultivateInfo)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg == null)
					{
						zoneCultivateStoryInfoMsg2 = zoneCultivateStoryInfoMsg;
						num = 6;
					}
					else
					{
						zoneCultivateStoryInfoMsg2 = zoneCultivateStoryInfoMsg;
						num = 15;
					}
					break;
				}
				case 14:
					{
						((CultivationStoryComponent)(self)).UpdateInterruptFlag(((((uint)((ZoneCultivateInfo)(info)).HasForceNextStage > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_023a:
					obj = obj2;
					num = 12;
					break;
					IL_0136:
					num = 2;
					break;
					IL_0193:
					num = 14;
					break;
					IL_028e:
					obj5 = obj4;
					num = 13;
					break;
					IL_0264:
					obj8 = obj7;
					num = 16;
					break;
					IL_011e:
					num = 3;
					break;
					IL_0101:
					num = 11;
					break;
					IL_0210:
					obj6 = obj3;
					num = 10;
					break;
				}
			}
		}

		internal static void SyncFromCultivateStage(this CultivationStoryComponent self, ZoneCultivateChangeNextStageResp info)
		{
			int num = 1;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg4 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField3 = default;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg = default;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg2 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField4 = default;
			object obj8 = default;
			object obj7 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField2 = default;
			object obj6 = default;
			ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg5 = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj2;
				object obj;
				object obj5;
				switch (num)
				{
				case 19:
					obj4 = null;
					goto IL_01f7;
				case 14:
					obj2 = null;
					goto IL_0275;
				default:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg7 = ((ZoneCultivateChangeNextStageResp)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg7 == null)
					{
						zoneCultivateStoryInfoMsg4 = zoneCultivateStoryInfoMsg7;
						num = 19;
					}
					else
					{
						zoneCultivateStoryInfoMsg4 = zoneCultivateStoryInfoMsg7;
						num = 7;
					}
					break;
				}
				case 4:
					CultivationStoryComponentSystem.UpdateStageLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField3));
					goto IL_0069;
				case 5:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg3 = ((ZoneCultivateChangeNextStageResp)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg3 == null)
					{
						zoneCultivateStoryInfoMsg = zoneCultivateStoryInfoMsg3;
						num = 15;
					}
					else
					{
						zoneCultivateStoryInfoMsg = zoneCultivateStoryInfoMsg3;
						num = 13;
					}
					break;
				}
				case 12:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg8 = ((ZoneCultivateChangeNextStageResp)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg8 == null)
					{
						zoneCultivateStoryInfoMsg2 = zoneCultivateStoryInfoMsg8;
						num = 14;
					}
					else
					{
						zoneCultivateStoryInfoMsg2 = zoneCultivateStoryInfoMsg8;
						num = 3;
					}
					break;
				}
				case 17:
					CultivationStoryComponentSystem.UpdateOptionalLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField4));
					return;
				case 11:
					repeatedField3 = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj8;
					if (repeatedField3 != null)
					{
						num = 4;
						break;
					}
					goto IL_0069;
				case 0:
					repeatedField4 = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj7;
					if (repeatedField4 != null)
					{
						num = 17;
						break;
					}
					return;
				case 9:
					repeatedField2 = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj6;
					if (repeatedField2 != null)
					{
						num = 10;
						break;
					}
					goto IL_01b0;
				case 18:
				{
					ZoneCultivateStoryInfoMsg zoneCultivateStoryInfoMsg6 = ((ZoneCultivateChangeNextStageResp)(info)).StoryInfo;
					if (zoneCultivateStoryInfoMsg6 == null)
					{
						zoneCultivateStoryInfoMsg5 = zoneCultivateStoryInfoMsg6;
						num = 16;
					}
					else
					{
						zoneCultivateStoryInfoMsg5 = zoneCultivateStoryInfoMsg6;
						num = 6;
					}
					break;
				}
				case 15:
					obj = null;
					goto IL_0221;
				case 6:
					obj5 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg5)).BubbleStoryList;
					goto IL_024b;
				case 8:
					CultivationStoryComponentSystem.UpdateBubbleLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField));
					goto IL_0153;
				case 16:
					obj5 = null;
					goto IL_024b;
				case 7:
					obj4 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg4)).StageStoryList;
					goto IL_01f7;
				case 10:
					CultivationStoryComponentSystem.UpdateNightInviteLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField2));
					goto IL_01b0;
				case 2:
					repeatedField = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj3;
					if (repeatedField != null)
					{
						num = 8;
						break;
					}
					goto IL_0153;
				case 3:
					obj2 = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg2)).UnorderInfoList;
					goto IL_0275;
				case 13:
					{
						obj = ((ZoneCultivateStoryInfoMsg)(zoneCultivateStoryInfoMsg)).NightInviteStoryList;
						goto IL_0221;
					}
					IL_0153:
					num = 12;
					break;
					IL_024b:
					obj3 = obj5;
					num = 2;
					break;
					IL_0221:
					obj6 = obj;
					num = 9;
					break;
					IL_0275:
					obj7 = obj2;
					num = 0;
					break;
					IL_01b0:
					num = 18;
					break;
					IL_0069:
					num = 5;
					break;
					IL_01f7:
					obj8 = obj4;
					num = 11;
					break;
				}
			}
		}

		internal static void SyncFromCultivateNotify(this CultivationStoryComponent self, IReadOnlyList<ZoneCultivatePlotStoryInfoMsg> bubbleStoryList)
		{
			if (bubbleStoryList != null)
			{
				switch (0)
				{
				}
				CultivationStoryComponentSystem.UpdateBubbleLogicStoryList((CultivationStoryComponent)(self), (IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(bubbleStoryList));
			}
		}

		private static void UpdateStageLogicStoryList(this CultivationStoryComponent self, IReadOnlyList<ZoneCultivatePlotStoryInfoMsg> storyList)
		{
			switch (0)
			{
			default:
			{
				self.StageLogics = new IndexedList<CultivationStageLogicStoryData>();
				((IndexedList<CultivationStageLogicStoryData>)(self.StageLogics)).AddUniqueIndex<StageLogicStoryIDTag, int>((IEqualityComparer<int>)(null));
				List<CultivationStageLogicStoryData>.Enumerator enumerator = ServerDataConverter.ToList((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(storyList), (Func<ZoneCultivatePlotStoryInfoMsg, CultivationStageLogicStoryData>)(new Func<ZoneCultivatePlotStoryInfoMsg, CultivationStageLogicStoryData>(GetCultivationStageStoryLogicDataFromServer))).GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						CultivationStageLogicStoryData current = enumerator.Current;
						((IndexedList<CultivationStageLogicStoryData>)(self.StageLogics)).Add((CultivationStageLogicStoryData)(current));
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

		private static void UpdateNightInviteLogicStoryList(this CultivationStoryComponent self, IReadOnlyList<ZoneCultivatePlotStoryInfoMsg> storyList)
		{
			switch (0)
			{
			default:
			{
				self.NightInviteLogics = new IndexedList<CultivationNightInviteLogicStoryData>();
				((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics)).AddUniqueIndex<NightInviteLogicStoryIDTag, int>((IEqualityComparer<int>)(null));
				((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics)).AddUniqueIndex<NightInviteLogicStoryIPTag, int>((IEqualityComparer<int>)(null));
				List<CultivationNightInviteLogicStoryData>.Enumerator enumerator = ServerDataConverter.ToList((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(storyList), (Func<ZoneCultivatePlotStoryInfoMsg, CultivationNightInviteLogicStoryData>)(new Func<ZoneCultivatePlotStoryInfoMsg, CultivationNightInviteLogicStoryData>(GetCultivationNightInviteLogicStoryDataFromServer))).GetEnumerator();
				try
				{
					List<CStoryLogicParam> list = default;
					object obj2 = default;
					CultivationNightInviteLogicStoryData current = default;
					CTbStoryLogic cTbStoryLogic2 = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					CultivationUnitStoryData current2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 4:
								list = (List<CStoryLogicParam>)obj2;
								if (list != null)
								{
									num = 1;
									continue;
								}
								break;
							case 7:
							{
								CTbStoryLogic cTbStoryLogic = ((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).GetOrDefault((((CultivationNightInviteLogicStoryData)(current)).LogicID));
								if (cTbStoryLogic == null)
								{
									cTbStoryLogic2 = cTbStoryLogic;
									num = 3;
								}
								else
								{
									cTbStoryLogic2 = cTbStoryLogic;
									num = 6;
								}
								continue;
							}
							case 3:
								obj = null;
								goto IL_0342;
							case 6:
								obj = ((CTbStoryLogic)(cTbStoryLogic2)).SubStoryLogicParamList;
								goto IL_0342;
							case 0:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_InvokeDateBubble
								{
									StoryId = ((CStoryLogicParam)(list[0])).StoryID
								}));
								break;
							case 1:
								if (list.Count == (1))
								{
									num = 0;
									continue;
								}
								break;
							default:
								if (!((CultivationNightInviteLogicStoryData)(current)).Expanded)
								{
									num = 7;
									continue;
								}
								break;
							case 2:
								{
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											break;
										default:
											goto IL_00cf;
										case 3:
											goto IL_0123;
										case 1:
											goto IL_0135;
										}
										eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
										if (((CultivationNightInviteLogicStoryData)(current)).Stories.Count > 0)
										{
											num = 1;
											continue;
										}
										goto IL_0228;
										IL_0135:
										List<CultivationUnitStoryData>.Enumerator enumerator2 = ((CultivationNightInviteLogicStoryData)(current)).Stories.GetEnumerator();
										try
										{
											while (true)
											{
												IL_019f:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_014f;
														}
														num = 1;
														continue;
													case 2:
														((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_InvokeDateBubble
														{
															StoryId = current2.StoryID
														}));
														break;
													default:
														current2 = enumerator2.Current;
														if (!current2.Completed)
														{
															num = 2;
															continue;
														}
														break;
													}
													goto IL_019f;
													continue;
													end_IL_014f:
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
										break;
										IL_0123:
										if (((CultivationNightInviteLogicStoryData)(current)).Completed)
										{
											break;
										}
										num = 2;
										continue;
										IL_00cf:
										current = enumerator.Current;
										((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics)).Add((CultivationNightInviteLogicStoryData)(current));
										if (!((CultivationNightInviteLogicStoryData)(current)).IsSpecial)
										{
											break;
										}
										num = 3;
									}
									break;
								}
								IL_0342:
								obj2 = obj;
								num = 4;
								continue;
								IL_0228:
								num = 5;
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

		public static void TriggerSpecialNightInviteBubbles(this CultivationStoryComponent self)
		{
			int num = 0;
			List<CStoryLogicParam> list = default;
			CultivationNightInviteLogicStoryData current = default;
			CultivationUnitStoryData current2 = default;
			object obj2 = default;
			CTbStoryLogic cTbStoryLogic = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.NightInviteLogics != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics)).Count != 0)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					using IEnumerator<CultivationNightInviteLogicStoryData> enumerator = ((IEnumerable<CultivationNightInviteLogicStoryData>)self.NightInviteLogics).GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 4:
								if (list.Count == (1))
								{
									num = 6;
									continue;
								}
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										break;
									case 1:
										goto IL_00ce;
									default:
										goto IL_00f7;
									case 3:
										goto IL_011c;
									}
									if (((CultivationNightInviteLogicStoryData)(current)).Stories.Count > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 3;
										continue;
									}
									goto IL_0309;
									IL_011c:
									List<CultivationUnitStoryData>.Enumerator enumerator2 = ((CultivationNightInviteLogicStoryData)(current)).Stories.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0170:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 0:
													((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_InvokeDateBubble
													{
														StoryId = current2.StoryID
													}));
													break;
												default:
													current2 = enumerator2.Current;
													if (!current2.Completed)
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
													goto end_IL_0136;
												}
												goto IL_0170;
												continue;
												end_IL_0136:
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
									break;
									IL_00f7:
									current = enumerator.Current;
									if (!((CultivationNightInviteLogicStoryData)(current)).IsSpecial)
									{
										break;
									}
									num = 1;
									continue;
									IL_00ce:
									if (((CultivationNightInviteLogicStoryData)(current)).Completed)
									{
										break;
									}
									num = 2;
								}
								break;
							case 0:
								list = (List<CStoryLogicParam>)obj2;
								if (list != null)
								{
									num = 4;
									continue;
								}
								break;
							case 3:
							{
								CTbStoryLogic cTbStoryLogic2 = ((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).GetOrDefault((((CultivationNightInviteLogicStoryData)(current)).LogicID));
								if (cTbStoryLogic2 == null)
								{
									cTbStoryLogic = cTbStoryLogic2;
									num = 7;
								}
								else
								{
									cTbStoryLogic = cTbStoryLogic2;
									num = 2;
								}
								continue;
							}
							case 2:
								obj = ((CTbStoryLogic)(cTbStoryLogic)).SubStoryLogicParamList;
								goto IL_0331;
							case 7:
								obj = null;
								goto IL_0331;
							default:
								if (!((CultivationNightInviteLogicStoryData)(current)).Expanded)
								{
									num = 3;
									continue;
								}
								break;
							case 6:
								{
									((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_InvokeDateBubble
									{
										StoryId = ((CStoryLogicParam)(list[ExprUtility.Multiply((-1691519837), (0))])).StoryID
									}));
									break;
								}
								IL_0331:
								obj2 = obj;
								num = 0;
								continue;
								IL_0309:
								num = 5;
								continue;
							}
							break;
						}
					}
				}
				}
			}
		}

		private static void UpdateBubbleLogicStoryList(this CultivationStoryComponent self, IReadOnlyList<ZoneCultivatePlotStoryInfoMsg> storyList)
		{
			switch (0)
			{
			default:
			{
				self.BubbleLogics = new IndexedList<CultivationBubbleLogicStoryData>();
				((IndexedList<CultivationBubbleLogicStoryData>)(self.BubbleLogics)).AddUniqueIndex<BubbleLogicStoryIDTag, int>((IEqualityComparer<int>)(null));
				((IndexedList<CultivationBubbleLogicStoryData>)(self.BubbleLogics)).AddGroupIndex<BubbleLogicStoryIPTag, int>((IEqualityComparer<int>)(null));
				List<CultivationBubbleLogicStoryData>.Enumerator enumerator = ServerDataConverter.ToList((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(storyList), (Func<ZoneCultivatePlotStoryInfoMsg, CultivationBubbleLogicStoryData>)(new Func<ZoneCultivatePlotStoryInfoMsg, CultivationBubbleLogicStoryData>(GetCultivationBubbleLogicStoryDataFromServer))).GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						CultivationBubbleLogicStoryData current = enumerator.Current;
						((IndexedList<CultivationBubbleLogicStoryData>)(self.BubbleLogics)).Add((CultivationBubbleLogicStoryData)(current));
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

		private static void UpdateOptionalLogicStoryList(this CultivationStoryComponent self, IReadOnlyList<ZoneCultivatePlotStoryInfoMsg> storyList)
		{
			switch (0)
			{
			default:
			{
				self.OptionalLogics = new IndexedList<CultivationOptionalLogicStoryData>();
				((IndexedList<CultivationOptionalLogicStoryData>)(self.OptionalLogics)).AddUniqueIndex<OptionalLogicStoryIDTag, int>((IEqualityComparer<int>)(null));
				List<CultivationOptionalLogicStoryData>.Enumerator enumerator = ServerDataConverter.ToList((IEnumerable<ZoneCultivatePlotStoryInfoMsg>)(storyList), (Func<ZoneCultivatePlotStoryInfoMsg, CultivationOptionalLogicStoryData>)(new Func<ZoneCultivatePlotStoryInfoMsg, CultivationOptionalLogicStoryData>(GetCultivationOptionalLogicStoryDataFromServer))).GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						CultivationOptionalLogicStoryData current = enumerator.Current;
						((IndexedList<CultivationOptionalLogicStoryData>)(self.OptionalLogics)).Add((CultivationOptionalLogicStoryData)(current));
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

		internal static void UpdateStoryLogicData(this CultivationStoryComponent self, System.Type logicStoryType, ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 7:
					CultivationStoryComponentSystem.UpdateBubbleLogicStoryData((CultivationStoryComponent)(self), (ZoneCultivatePlotStoryInfoMsg)(info));
					return;
				case 1:
					if (logicStoryType == typeof(CultivationOptionalLogicStoryData))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					CultivationStoryComponentSystem.UpdateStageLogicStoryData((CultivationStoryComponent)(self), (ZoneCultivatePlotStoryInfoMsg)(info));
					return;
				case 0:
					num = ((logicStoryType == typeof(CultivationNightInviteLogicStoryData)) ? 6 : 5);
					break;
				default:
					num = ((!(logicStoryType == typeof(CultivationStageLogicStoryData))) ? 0 : 3);
					break;
				case 5:
					num = ((logicStoryType == typeof(CultivationBubbleLogicStoryData)) ? 7 : 1);
					break;
				case 4:
					CultivationStoryComponentSystem.UpdateOptionalLogicStoryData((CultivationStoryComponent)(self), (ZoneCultivatePlotStoryInfoMsg)(info));
					return;
				case 6:
					CultivationStoryComponentSystem.UpdateNightInviteLogicStoryData((CultivationStoryComponent)(self), (ZoneCultivatePlotStoryInfoMsg)(info));
					return;
				}
			}
		}

		private unsafe static void UpdateStageLogicStoryData(this CultivationStoryComponent self, ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 5;
			IUniqueIndex<CultivationStageLogicStoryData, int> uniqueIndex = default;
			object obj = default;
			IndexedList<CultivationStageLogicStoryData> indexedList = default;
			int num2 = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData2 = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					uniqueIndex = (IUniqueIndex<CultivationStageLogicStoryData, int>)obj;
					if (uniqueIndex == null)
					{
						return;
					}
					num = 0;
					break;
				case 7:
				{
					IndexedList<CultivationStageLogicStoryData> stageLogics = self.StageLogics;
					if (stageLogics == null)
					{
						indexedList = stageLogics;
						num = 6;
					}
					else
					{
						indexedList = stageLogics;
						num = 3;
					}
					break;
				}
				case 4:
					num2 = ((IndexedList<CultivationStageLogicStoryData>)(self.StageLogics)).IndexOf((CultivationStageLogicStoryData)(cultivationStageLogicStoryData2));
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				case 6:
					obj2 = null;
					goto IL_013f;
				default:
					cultivationStageLogicStoryData = CultivationStoryComponentSystem.GetCultivationStageStoryLogicDataFromServer((ZoneCultivatePlotStoryInfoMsg)(info));
					if (cultivationStageLogicStoryData != null)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					obj2 = ((IndexedList<CultivationStageLogicStoryData>)(indexedList)).GetUniqueIndex<StageLogicStoryIDTag, int>();
					goto IL_013f;
				case 0:
					if (!((IUniqueIndex<CultivationStageLogicStoryData, int>)(uniqueIndex)).TryGet((((CultivationStageLogicStoryData)(cultivationStageLogicStoryData)).InstanceID), out *(CultivationStageLogicStoryData*)((UIntPtr)(&cultivationStageLogicStoryData2))))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					if (num2 >= ((IndexedList<CultivationStageLogicStoryData>)(self.StageLogics)).Count)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					{
						((IndexedList<CultivationStageLogicStoryData>)(self.StageLogics))[(num2)] = (CultivationStageLogicStoryData)(cultivationStageLogicStoryData);
						return;
					}
					IL_013f:
					obj = obj2;
					num = 8;
					break;
				}
			}
		}

		private unsafe static void UpdateNightInviteLogicStoryData(this CultivationStoryComponent self, ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 4;
			IUniqueIndex<CultivationNightInviteLogicStoryData, int> uniqueIndex = default;
			CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData = default;
			CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData2 = default;
			int num2 = default;
			object obj = default;
			IndexedList<CultivationNightInviteLogicStoryData> indexedList = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					if (!((IUniqueIndex<CultivationNightInviteLogicStoryData, int>)(uniqueIndex)).TryGet((((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData)).InstanceID), out *(CultivationNightInviteLogicStoryData*)((UIntPtr)(&cultivationNightInviteLogicStoryData2))))
					{
						return;
					}
					num = 7;
					break;
				case 0:
					obj2 = null;
					goto IL_0130;
				case 6:
					if (num2 >= ((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics)).Count)
					{
						return;
					}
					num = 8;
					break;
				case 3:
					uniqueIndex = (IUniqueIndex<CultivationNightInviteLogicStoryData, int>)obj;
					if (uniqueIndex == null)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					obj2 = ((IndexedList<CultivationNightInviteLogicStoryData>)(indexedList)).GetUniqueIndex<NightInviteLogicStoryIDTag, int>();
					goto IL_0130;
				case 7:
					num2 = ((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics)).IndexOf((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData2));
					if (num2 < 0)
					{
						return;
					}
					num = 6;
					break;
				default:
					cultivationNightInviteLogicStoryData = CultivationStoryComponentSystem.GetCultivationNightInviteLogicStoryDataFromServer((ZoneCultivatePlotStoryInfoMsg)(info));
					if (cultivationNightInviteLogicStoryData != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					IndexedList<CultivationNightInviteLogicStoryData> nightInviteLogics = self.NightInviteLogics;
					if (nightInviteLogics == null)
					{
						indexedList = nightInviteLogics;
						num = 0;
					}
					else
					{
						indexedList = nightInviteLogics;
						num = 5;
					}
					break;
				}
				case 8:
					{
						((IndexedList<CultivationNightInviteLogicStoryData>)(self.NightInviteLogics))[(num2)] = (CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData);
						return;
					}
					IL_0130:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private unsafe static void UpdateBubbleLogicStoryData(this CultivationStoryComponent self, ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 0;
			IndexedList<CultivationBubbleLogicStoryData> indexedList = default;
			IUniqueIndex<CultivationBubbleLogicStoryData, int> uniqueIndex = default;
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData = default;
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData2 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = null;
					goto IL_013c;
				case 3:
				{
					IndexedList<CultivationBubbleLogicStoryData> bubbleLogics = self.BubbleLogics;
					if (bubbleLogics == null)
					{
						indexedList = bubbleLogics;
						num = 5;
					}
					else
					{
						indexedList = bubbleLogics;
						num = 1;
					}
					break;
				}
				case 4:
					if (!((IUniqueIndex<CultivationBubbleLogicStoryData, int>)(uniqueIndex)).TryGet((((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).InstanceID), out *(CultivationBubbleLogicStoryData*)((UIntPtr)(&cultivationBubbleLogicStoryData2))))
					{
						return;
					}
					num = 8;
					break;
				case 7:
					if (num2 < ((IndexedList<CultivationBubbleLogicStoryData>)(self.BubbleLogics)).Count)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					obj2 = ((IndexedList<CultivationBubbleLogicStoryData>)(indexedList)).GetUniqueIndex<BubbleLogicStoryIDTag, int>();
					goto IL_013c;
				case 8:
					num2 = ((IndexedList<CultivationBubbleLogicStoryData>)(self.BubbleLogics)).IndexOf((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData2));
					if (num2 < 0)
					{
						return;
					}
					num = 7;
					break;
				default:
					cultivationBubbleLogicStoryData = CultivationStoryComponentSystem.GetCultivationBubbleLogicStoryDataFromServer((ZoneCultivatePlotStoryInfoMsg)(info));
					if (cultivationBubbleLogicStoryData != null)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					uniqueIndex = (IUniqueIndex<CultivationBubbleLogicStoryData, int>)obj;
					if (uniqueIndex != null)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					{
						((IndexedList<CultivationBubbleLogicStoryData>)(self.BubbleLogics))[(num2)] = (CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData);
						return;
					}
					IL_013c:
					obj = obj2;
					num = 6;
					break;
				}
			}
		}

		private unsafe static void UpdateOptionalLogicStoryData(this CultivationStoryComponent self, ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 4;
			CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData = default;
			IndexedList<CultivationOptionalLogicStoryData> indexedList = default;
			IUniqueIndex<CultivationOptionalLogicStoryData, int> uniqueIndex = default;
			CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData2 = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					cultivationOptionalLogicStoryData = CultivationStoryComponentSystem.GetCultivationOptionalLogicStoryDataFromServer((ZoneCultivatePlotStoryInfoMsg)(info));
					if (cultivationOptionalLogicStoryData == null)
					{
						return;
					}
					num = 7;
					break;
				case 7:
				{
					IndexedList<CultivationOptionalLogicStoryData> optionalLogics = self.OptionalLogics;
					if (optionalLogics == null)
					{
						indexedList = optionalLogics;
						num = 5;
					}
					else
					{
						indexedList = optionalLogics;
						num = 3;
					}
					break;
				}
				case 3:
					obj = ((IndexedList<CultivationOptionalLogicStoryData>)(indexedList)).GetUniqueIndex<OptionalLogicStoryIDTag, int>();
					goto IL_0130;
				case 5:
					obj = null;
					goto IL_0130;
				case 1:
					if (((IUniqueIndex<CultivationOptionalLogicStoryData, int>)(uniqueIndex)).TryGet((((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData)).InstanceID), out *(CultivationOptionalLogicStoryData*)((UIntPtr)(&cultivationOptionalLogicStoryData2))))
					{
						num = 8;
						break;
					}
					return;
				case 0:
					uniqueIndex = (IUniqueIndex<CultivationOptionalLogicStoryData, int>)obj2;
					if (uniqueIndex != null)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					if (num2 >= ((IndexedList<CultivationOptionalLogicStoryData>)(self.OptionalLogics)).Count)
					{
						return;
					}
					num = 2;
					break;
				case 8:
					num2 = ((IndexedList<CultivationOptionalLogicStoryData>)(self.OptionalLogics)).IndexOf((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData2));
					if (num2 < 0)
					{
						return;
					}
					num = 6;
					break;
				case 2:
					{
						((IndexedList<CultivationOptionalLogicStoryData>)(self.OptionalLogics))[(num2)] = (CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData);
						return;
					}
					IL_0130:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		private static CultivationStageLogicStoryData GetCultivationStageStoryLogicDataFromServer(ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 0;
			CultivationStageLogicStoryData cultivationStageLogicStoryData4 = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData6 = default;
			RepeatedField<int> repeatedField2 = default;
			Func<int, cfg.ip_character.IPCharacterEnum> func2 = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData8 = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData9 = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData = default;
			CultivationStageLogicStoryData cultivationStageLogicStoryData2 = default;
			int scheduleType = default;
			while (true)
			{
				CultivationStageLogicStoryData cultivationStageLogicStoryData10;
				CultivationStageLogicStoryData cultivationStageLogicStoryData11;
				int num2;
				CultivationStageLogicStoryData cultivationStageLogicStoryData3;
				CultivationStageLogicStoryData cultivationStageLogicStoryData5;
				RepeatedField<int> repeatedField;
				Func<int, cfg.ip_character.IPCharacterEnum> func;
				switch (num)
				{
				case 2:
				{
					CultivationStageLogicStoryData cultivationStageLogicStoryData7 = cultivationStageLogicStoryData4;
					((CultivationStageLogicStoryData)(cultivationStageLogicStoryData6)).Characters = (List<cfg.ip_character.IPCharacterEnum>)(ServerDataConverter.ToList((IEnumerable<int>)(repeatedField2), (Func<int, cfg.ip_character.IPCharacterEnum>)(func2)));
					((CultivationStageLogicStoryData)(cultivationStageLogicStoryData7)).Stories = (List<CultivationUnitStoryData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateOneStoryInfoMsg>)(((ZoneCultivatePlotStoryInfoMsg)(info)).StoryInfoList), (Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>)(new Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>(GetCultivationStoryUnitDataFromServer))));
					cultivationStageLogicStoryData7.IsScheduleWatch = (uint)((ZoneCultivatePlotStoryInfoMsg)(info)).ScheduleType > (uint)(0);
					if (((ZoneCultivatePlotStoryInfoMsg)(info)).ScheduleType == 0)
					{
						cultivationStageLogicStoryData8 = cultivationStageLogicStoryData7;
						cultivationStageLogicStoryData9 = cultivationStageLogicStoryData7;
						num = 1;
					}
					else
					{
						cultivationStageLogicStoryData8 = cultivationStageLogicStoryData7;
						cultivationStageLogicStoryData9 = cultivationStageLogicStoryData7;
						num = 4;
					}
					break;
				}
				case 4:
					cultivationStageLogicStoryData10 = cultivationStageLogicStoryData9;
					cultivationStageLogicStoryData11 = cultivationStageLogicStoryData8;
					num2 = ((ZoneCultivatePlotStoryInfoMsg)(info)).ScheduleType;
					goto IL_01a4;
				case 1:
					cultivationStageLogicStoryData10 = cultivationStageLogicStoryData9;
					cultivationStageLogicStoryData11 = cultivationStageLogicStoryData8;
					num2 = 1;
					goto IL_01a4;
				default:
					cultivationStageLogicStoryData3 = new CultivationStageLogicStoryData();
					((CultivationStageLogicStoryData)(cultivationStageLogicStoryData3)).InstanceID = (((ZoneCultivatePlotStoryInfoMsg)(info)).InstanceId);
					((CultivationStageLogicStoryData)(cultivationStageLogicStoryData3)).LogicID = (((ZoneCultivatePlotStoryInfoMsg)(info)).LogicId);
					((CultivationStageLogicStoryData)(cultivationStageLogicStoryData3)).Expanded = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Expand ? ((byte)1) : ((byte)0))) != 0;
					((CultivationStageLogicStoryData)(cultivationStageLogicStoryData3)).Completed = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Completed ? ((byte)1) : ((byte)0))) != 0;
					cultivationStageLogicStoryData5 = cultivationStageLogicStoryData3;
					repeatedField = ((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList;
					func = <>c.<>9__17_0;
					if (func == null)
					{
						func2 = func;
						repeatedField2 = repeatedField;
						cultivationStageLogicStoryData6 = cultivationStageLogicStoryData5;
						cultivationStageLogicStoryData4 = cultivationStageLogicStoryData3;
						num = 3;
						break;
					}
					goto IL_0176;
				case 3:
					cultivationStageLogicStoryData3 = cultivationStageLogicStoryData4;
					cultivationStageLogicStoryData5 = cultivationStageLogicStoryData6;
					repeatedField = repeatedField2;
					func = (<>c.<>9__17_0 = (int x) => (cfg.ip_character.IPCharacterEnum)x);
					goto IL_0176;
				case 5:
					{
						CultivationStageLogicStoryData result = cultivationStageLogicStoryData;
						cultivationStageLogicStoryData2.ScheduleType = (cfg.Cultivation.ECharacterScheduleType)scheduleType;
						return result;
					}
					IL_0176:
					func2 = func;
					repeatedField2 = repeatedField;
					cultivationStageLogicStoryData6 = cultivationStageLogicStoryData5;
					cultivationStageLogicStoryData4 = cultivationStageLogicStoryData3;
					num = 2;
					break;
					IL_01a4:
					scheduleType = num2;
					cultivationStageLogicStoryData2 = cultivationStageLogicStoryData11;
					cultivationStageLogicStoryData = cultivationStageLogicStoryData10;
					num = 5;
					break;
				}
			}
		}

		private static CultivationUnitStoryData GetCultivationStoryUnitDataFromServer(ZoneCultivateOneStoryInfoMsg info)
		{
			int num = 0;
			Func<int, int> func = default;
			RepeatedField<int> repeatedField = default;
			CultivationUnitStoryData cultivationUnitStoryData2 = default;
			CultivationUnitStoryData cultivationUnitStoryData = default;
			while (true)
			{
				CultivationUnitStoryData cultivationUnitStoryData3;
				CultivationUnitStoryData cultivationUnitStoryData4;
				RepeatedField<int> repeatedField2;
				Func<int, int> func2;
				switch (num)
				{
				default:
					cultivationUnitStoryData3 = new CultivationUnitStoryData
					{
						StoryID = ((ZoneCultivateOneStoryInfoMsg)(info)).StoryId,
						Completed = ((uint)((ZoneCultivateOneStoryInfoMsg)(info)).CompleteState > (uint)(0)),
						SkipTwo = ((uint)((ZoneCultivateOneStoryInfoMsg)(info)).SkipTwo > (uint)(0))
					};
					cultivationUnitStoryData4 = cultivationUnitStoryData3;
					repeatedField2 = ((ZoneCultivateOneStoryInfoMsg)(info)).RandomChoicesList;
					func2 = <>c.<>9__18_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationUnitStoryData2 = cultivationUnitStoryData4;
						cultivationUnitStoryData = cultivationUnitStoryData3;
						num = 1;
						break;
					}
					goto IL_00b8;
				case 1:
					cultivationUnitStoryData3 = cultivationUnitStoryData;
					cultivationUnitStoryData4 = cultivationUnitStoryData2;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__18_0 = (int x) => x);
					goto IL_00b8;
				case 2:
					{
						CultivationUnitStoryData result = cultivationUnitStoryData;
						cultivationUnitStoryData2.RandomChoiceList = ServerDataConverter.ToList((IEnumerable<int>)(repeatedField), (Func<int, int>)(func));
						return result;
					}
					IL_00b8:
					func = func2;
					repeatedField = repeatedField2;
					cultivationUnitStoryData2 = cultivationUnitStoryData4;
					cultivationUnitStoryData = cultivationUnitStoryData3;
					num = 2;
					break;
				}
			}
		}

		private static CultivationNightInviteLogicStoryData GetCultivationNightInviteLogicStoryDataFromServer(ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 2;
			CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData2 = default;
			CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData3 = default;
			RepeatedField<int> repeatedField = default;
			int num2 = default;
			Func<int, cfg.ip_character.IPCharacterEnum> func = default;
			while (true)
			{
				CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData4;
				CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData5;
				RepeatedField<int> repeatedField2;
				Func<int, cfg.ip_character.IPCharacterEnum> func2;
				switch (num)
				{
				case 1:
					if (((RepeatedField<int>)(((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList)).Count == 0)
					{
						goto IL_0022;
					}
					num = 3;
					break;
				default:
					if (((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList != null)
					{
						num = 1;
						break;
					}
					goto IL_0022;
				case 4:
					cultivationNightInviteLogicStoryData4 = cultivationNightInviteLogicStoryData2;
					cultivationNightInviteLogicStoryData5 = cultivationNightInviteLogicStoryData3;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__19_0 = (int x) => (cfg.ip_character.IPCharacterEnum)x);
					goto IL_012e;
				case 3:
					num2 = ((RepeatedField<int>)(((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList))[(0)];
					cultivationNightInviteLogicStoryData4 = new CultivationNightInviteLogicStoryData();
					((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData4)).InstanceID = (((ZoneCultivatePlotStoryInfoMsg)(info)).InstanceId);
					((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData4)).LogicID = (((ZoneCultivatePlotStoryInfoMsg)(info)).LogicId);
					((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData4)).Expanded = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Expand ? ((byte)1) : ((byte)0))) != 0;
					((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData4)).Completed = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Completed ? ((byte)1) : ((byte)0))) != 0;
					cultivationNightInviteLogicStoryData5 = cultivationNightInviteLogicStoryData4;
					repeatedField2 = ((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList;
					func2 = <>c.<>9__19_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationNightInviteLogicStoryData3 = cultivationNightInviteLogicStoryData5;
						cultivationNightInviteLogicStoryData2 = cultivationNightInviteLogicStoryData4;
						num = 4;
						break;
					}
					goto IL_012e;
				case 0:
					{
						CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData = cultivationNightInviteLogicStoryData2;
						((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData3)).Characters = (List<cfg.ip_character.IPCharacterEnum>)(ServerDataConverter.ToList((IEnumerable<int>)(repeatedField), (Func<int, cfg.ip_character.IPCharacterEnum>)(func)));
						((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData)).Stories = (List<CultivationUnitStoryData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateOneStoryInfoMsg>)(((ZoneCultivatePlotStoryInfoMsg)(info)).StoryInfoList), (Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>)(new Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>(GetCultivationStoryUnitDataFromServer))));
						((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData)).Owner = (cfg.ip_character.IPCharacterEnum)(num2);
						((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData)).IsSpecial = ((((uint)((ZoneCultivatePlotStoryInfoMsg)(info)).HealthInviteSpecial > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0;
						return cultivationNightInviteLogicStoryData;
					}
					IL_012e:
					func = func2;
					repeatedField = repeatedField2;
					cultivationNightInviteLogicStoryData3 = cultivationNightInviteLogicStoryData5;
					cultivationNightInviteLogicStoryData2 = cultivationNightInviteLogicStoryData4;
					num = 0;
					break;
					IL_0022:
					return null;
				}
			}
		}

		private static CultivationOptionalLogicStoryData GetCultivationOptionalLogicStoryDataFromServer(ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 2;
			CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData2 = default;
			CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData3 = default;
			RepeatedField<int> repeatedField = default;
			Func<int, cfg.ip_character.IPCharacterEnum> func = default;
			while (true)
			{
				CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData4;
				CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData5;
				RepeatedField<int> repeatedField2;
				Func<int, cfg.ip_character.IPCharacterEnum> func2;
				switch (num)
				{
				case 0:
					cultivationOptionalLogicStoryData4 = cultivationOptionalLogicStoryData2;
					cultivationOptionalLogicStoryData5 = cultivationOptionalLogicStoryData3;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__20_0 = (int x) => (cfg.ip_character.IPCharacterEnum)x);
					goto IL_00c6;
				default:
					cultivationOptionalLogicStoryData4 = new CultivationOptionalLogicStoryData();
					((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData4)).InstanceID = (((ZoneCultivatePlotStoryInfoMsg)(info)).InstanceId);
					((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData4)).LogicID = (((ZoneCultivatePlotStoryInfoMsg)(info)).LogicId);
					((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData4)).Expanded = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Expand ? ((byte)1) : ((byte)0))) != 0;
					((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData4)).Completed = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Completed ? ((byte)1) : ((byte)0))) != 0;
					cultivationOptionalLogicStoryData5 = cultivationOptionalLogicStoryData4;
					repeatedField2 = ((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList;
					func2 = <>c.<>9__20_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationOptionalLogicStoryData3 = cultivationOptionalLogicStoryData5;
						cultivationOptionalLogicStoryData2 = cultivationOptionalLogicStoryData4;
						num = 0;
						break;
					}
					goto IL_00c6;
				case 1:
					{
						CultivationOptionalLogicStoryData cultivationOptionalLogicStoryData = cultivationOptionalLogicStoryData2;
						((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData3)).Characters = (List<cfg.ip_character.IPCharacterEnum>)(ServerDataConverter.ToList((IEnumerable<int>)(repeatedField), (Func<int, cfg.ip_character.IPCharacterEnum>)(func)));
						((CultivationOptionalLogicStoryData)(cultivationOptionalLogicStoryData)).Stories = (List<CultivationUnitStoryData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateOneStoryInfoMsg>)(((ZoneCultivatePlotStoryInfoMsg)(info)).StoryInfoList), (Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>)(new Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>(GetCultivationStoryUnitDataFromServer))));
						return cultivationOptionalLogicStoryData;
					}
					IL_00c6:
					func = func2;
					repeatedField = repeatedField2;
					cultivationOptionalLogicStoryData3 = cultivationOptionalLogicStoryData5;
					cultivationOptionalLogicStoryData2 = cultivationOptionalLogicStoryData4;
					num = 1;
					break;
				}
			}
		}

		internal static CultivationBubbleLogicStoryData GetCultivationBubbleLogicStoryDataFromServer(ZoneCultivatePlotStoryInfoMsg info)
		{
			int num = 2;
			Func<int, cfg.ip_character.IPCharacterEnum> func = default;
			RepeatedField<int> repeatedField = default;
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData3 = default;
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData2 = default;
			int num2 = default;
			cfg.Cultivation.BubbleStory bubbleStory = default;
			while (true)
			{
				CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData4;
				CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData5;
				RepeatedField<int> repeatedField2;
				Func<int, cfg.ip_character.IPCharacterEnum> func2;
				switch (num)
				{
				case 5:
					cultivationBubbleLogicStoryData4 = new CultivationBubbleLogicStoryData();
					((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData4)).InstanceID = (((ZoneCultivatePlotStoryInfoMsg)(info)).InstanceId);
					((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData4)).LogicID = (((ZoneCultivatePlotStoryInfoMsg)(info)).LogicId);
					((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData4)).Completed = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Completed ? ((byte)1) : ((byte)0))) != 0;
					cultivationBubbleLogicStoryData5 = cultivationBubbleLogicStoryData4;
					repeatedField2 = ((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList;
					func2 = <>c.<>9__21_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationBubbleLogicStoryData3 = cultivationBubbleLogicStoryData5;
						cultivationBubbleLogicStoryData2 = cultivationBubbleLogicStoryData4;
						num = 4;
						break;
					}
					goto IL_0160;
				case 1:
					if (((RepeatedField<int>)(((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList)).Count == 0)
					{
						goto IL_0132;
					}
					num = 0;
					break;
				case 0:
					num2 = ((RepeatedField<int>)(((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList))[(0)];
					bubbleStory = CultivationUtil.GetBubbleStoryCfg((((ZoneCultivatePlotStoryInfoMsg)(info)).BubblePoolId), (((ZoneCultivatePlotStoryInfoMsg)(info)).BubbleRowId));
					if (bubbleStory == null)
					{
						return null;
					}
					num = 5;
					break;
				case 4:
					cultivationBubbleLogicStoryData4 = cultivationBubbleLogicStoryData2;
					cultivationBubbleLogicStoryData5 = cultivationBubbleLogicStoryData3;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__21_0 = (int x) => (cfg.ip_character.IPCharacterEnum)x);
					goto IL_0160;
				default:
					if (((ZoneCultivatePlotStoryInfoMsg)(info)).IpIdList != null)
					{
						num = 1;
						break;
					}
					goto IL_0132;
				case 3:
					{
						CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData = cultivationBubbleLogicStoryData2;
						((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData3)).Characters = (List<cfg.ip_character.IPCharacterEnum>)(ServerDataConverter.ToList((IEnumerable<int>)(repeatedField), (Func<int, cfg.ip_character.IPCharacterEnum>)(func)));
						((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Owner = (cfg.ip_character.IPCharacterEnum)(num2);
						cultivationBubbleLogicStoryData.TextID = ((cfg.Cultivation.BubbleStory)(bubbleStory)).Description;
						cultivationBubbleLogicStoryData.IconPath = ((cfg.Cultivation.BubbleStory)(bubbleStory)).Icon;
						cultivationBubbleLogicStoryData.EmojiID = ((cfg.Cultivation.BubbleStory)(bubbleStory)).Emoji;
						((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).BubbleType = (cfg.Cultivation.EBubbleType)((int)((cfg.Cultivation.BubbleStory)(bubbleStory)).BubbleType);
						((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Expanded = ((((ZoneCultivatePlotStoryInfoMsg)(info)).Expand ? ((byte)1) : ((byte)0))) != 0;
						((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Stories = (List<CultivationUnitStoryData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateOneStoryInfoMsg>)(((ZoneCultivatePlotStoryInfoMsg)(info)).StoryInfoList), (Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>)(new Func<ZoneCultivateOneStoryInfoMsg, CultivationUnitStoryData>(GetCultivationStoryUnitDataFromServer))));
						return cultivationBubbleLogicStoryData;
					}
					IL_0132:
					return null;
					IL_0160:
					func = func2;
					repeatedField = repeatedField2;
					cultivationBubbleLogicStoryData3 = cultivationBubbleLogicStoryData5;
					cultivationBubbleLogicStoryData2 = cultivationBubbleLogicStoryData4;
					num = 3;
					break;
				}
			}
		}

		public static T GetOrCreateStoryPlayer<T>(this CultivationStoryComponent self) where T : class, ICultivationStoryPlayer
		{
			if (self.StoryPlayers == null)
			{
				self.StoryPlayers = new Dictionary<System.Type, ICultivationStoryPlayer>();
			}
			System.Type typeFromHandle = typeof(T);
			T val;
			if (self.StoryPlayers.TryGetValue(typeFromHandle, out var value))
			{
				val = value as T;
				if (val != null)
				{
					goto IL_008b;
				}
			}
			val = Activator.CreateInstance(typeFromHandle) as T;
			if (val == null)
			{
				return null;
			}
			((ICultivationStoryPlayer)(val)).Owner = (CultivationStoryComponent)(self);
			self.StoryPlayers[typeFromHandle] = val;
			goto IL_008b;
			IL_008b:
			((ICultivationStoryPlayer)(val)).Init();
			return val;
		}

		public static T GetStoryPlayer<T>(this CultivationStoryComponent self) where T : class, ICultivationStoryPlayer
		{
			if (self.StoryPlayers == null)
			{
				return null;
			}
			if (!self.StoryPlayers.TryGetValue(typeof(T), out var value) || !(value is T result))
			{
				return null;
			}
			return result;
		}

		internal static void UpdatePlayingStoryData(this CultivationStoryComponent self, int logicID, int storyID)
		{
			self.PlaybackGate.PlayingLogicID = logicID;
			self.PlaybackGate.PlayingStoryID = storyID;
		}

		public static bool IsPlayingLogicStory(this CultivationStoryComponent self, int logicID)
		{
			return self.PlaybackGate.PlayingLogicID == logicID;
		}

		internal static void UpdateInterruptFlag(this CultivationStoryComponent self, bool forceNextStage)
		{
			self.ForceNextStage = forceNextStage;
		}

		public static void ClearInterruptFlag(this CultivationStoryComponent self)
		{
			self.ForceNextStage = (byte)(0) != 0;
		}

		public static bool IsInterruptedByServer(this CultivationStoryComponent self)
		{
			return ((CultivationStoryComponent)(self)).IsForceNextStage();
		}

		public static bool IsForceNextStage(this CultivationStoryComponent self)
		{
			return self.ForceNextStage;
		}

		public unsafe static ICultivationLogicStoryData GetLogicStoryByInstanceID(this CultivationStoryComponent self, int instanceID)
		{
			int num = 16;
			IndexedList<CultivationNightInviteLogicStoryData> indexedList2 = default;
			IndexedList<CultivationOptionalLogicStoryData> indexedList3 = default;
			IUniqueIndex<CultivationBubbleLogicStoryData, int> uniqueIndex2 = default;
			CultivationBubbleLogicStoryData result4 = default;
			IndexedList<CultivationStageLogicStoryData> indexedList4 = default;
			IUniqueIndex<CultivationOptionalLogicStoryData, int> uniqueIndex3 = default;
			CultivationOptionalLogicStoryData result2 = default;
			IUniqueIndex<CultivationNightInviteLogicStoryData, int> uniqueIndex = default;
			CultivationNightInviteLogicStoryData result = default;
			IUniqueIndex<CultivationStageLogicStoryData, int> uniqueIndex4 = default;
			object obj7 = default;
			object obj6 = default;
			IndexedList<CultivationBubbleLogicStoryData> indexedList = default;
			CultivationStageLogicStoryData result3 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj8;
				object obj5;
				object obj4;
				switch (num)
				{
				case 1:
				{
					IndexedList<CultivationNightInviteLogicStoryData> nightInviteLogics = self.NightInviteLogics;
					if (nightInviteLogics == null)
					{
						indexedList2 = nightInviteLogics;
						num = 15;
					}
					else
					{
						indexedList2 = nightInviteLogics;
						num = 11;
					}
					continue;
				}
				case 14:
					obj3 = ((IndexedList<CultivationOptionalLogicStoryData>)(indexedList3)).GetUniqueIndex<OptionalLogicStoryIDTag, int>();
					goto IL_0290;
				case 9:
					if (((IUniqueIndex<CultivationBubbleLogicStoryData, int>)(uniqueIndex2)).TryGet((instanceID), out *(CultivationBubbleLogicStoryData*)((UIntPtr)(&result4))))
					{
						return result4;
					}
					goto IL_0098;
				default:
				{
					IndexedList<CultivationStageLogicStoryData> stageLogics = self.StageLogics;
					if (stageLogics == null)
					{
						indexedList4 = stageLogics;
						num = 5;
					}
					else
					{
						indexedList4 = stageLogics;
						num = 2;
					}
					continue;
				}
				case 4:
					if (((IUniqueIndex<CultivationOptionalLogicStoryData, int>)(uniqueIndex3)).TryGet((instanceID), out *(CultivationOptionalLogicStoryData*)((UIntPtr)(&result2))))
					{
						return result2;
					}
					break;
				case 8:
					if (((IUniqueIndex<CultivationNightInviteLogicStoryData, int>)(uniqueIndex)).TryGet((instanceID), out *(CultivationNightInviteLogicStoryData*)((UIntPtr)(&result))))
					{
						return result;
					}
					goto IL_01d1;
				case 15:
					obj8 = null;
					goto IL_023c;
				case 13:
					uniqueIndex4 = (IUniqueIndex<CultivationStageLogicStoryData, int>)obj7;
					if (uniqueIndex4 != null)
					{
						num = 17;
						continue;
					}
					goto IL_01df;
				case 11:
					obj8 = ((IndexedList<CultivationNightInviteLogicStoryData>)(indexedList2)).GetUniqueIndex<NightInviteLogicStoryIDTag, int>();
					goto IL_023c;
				case 6:
					obj5 = null;
					goto IL_0266;
				case 5:
					obj4 = null;
					goto IL_0212;
				case 10:
					uniqueIndex = (IUniqueIndex<CultivationNightInviteLogicStoryData, int>)obj6;
					if (uniqueIndex != null)
					{
						num = 8;
						continue;
					}
					goto IL_01d1;
				case 0:
					obj5 = ((IndexedList<CultivationBubbleLogicStoryData>)(indexedList)).GetUniqueIndex<BubbleLogicStoryIDTag, int>();
					goto IL_0266;
				case 2:
					obj4 = ((IndexedList<CultivationStageLogicStoryData>)(indexedList4)).GetUniqueIndex<StageLogicStoryIDTag, int>();
					goto IL_0212;
				case 7:
					obj3 = null;
					goto IL_0290;
				case 19:
				{
					IndexedList<CultivationOptionalLogicStoryData> optionalLogics = self.OptionalLogics;
					if (optionalLogics == null)
					{
						indexedList3 = optionalLogics;
						num = 7;
					}
					else
					{
						indexedList3 = optionalLogics;
						num = 14;
					}
					continue;
				}
				case 17:
					if (((IUniqueIndex<CultivationStageLogicStoryData, int>)(uniqueIndex4)).TryGet((instanceID), out *(CultivationStageLogicStoryData*)((UIntPtr)(&result3))))
					{
						return result3;
					}
					goto IL_01df;
				case 12:
					uniqueIndex3 = (IUniqueIndex<CultivationOptionalLogicStoryData, int>)obj2;
					if (uniqueIndex3 != null)
					{
						num = 4;
						continue;
					}
					break;
				case 18:
					uniqueIndex2 = (IUniqueIndex<CultivationBubbleLogicStoryData, int>)obj;
					if (uniqueIndex2 != null)
					{
						num = 9;
						continue;
					}
					goto IL_0098;
				case 3:
					{
						IndexedList<CultivationBubbleLogicStoryData> bubbleLogics = self.BubbleLogics;
						if (bubbleLogics == null)
						{
							indexedList = bubbleLogics;
							num = 6;
						}
						else
						{
							indexedList = bubbleLogics;
							num = 0;
						}
						continue;
					}
					IL_01d1:
					num = 3;
					continue;
					IL_0098:
					num = 19;
					continue;
					IL_0290:
					obj2 = obj3;
					num = 12;
					continue;
					IL_0212:
					obj7 = obj4;
					num = 13;
					continue;
					IL_0266:
					obj = obj5;
					num = 18;
					continue;
					IL_01df:
					num = 1;
					continue;
					IL_023c:
					obj6 = obj8;
					num = 10;
					continue;
				}
				break;
			}
			return null;
		}

		public static CultivationStageLogicStoryData GetLogicStageStory(this CultivationStoryComponent self, Func<CultivationStageLogicStoryData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationStageLogicStoryData> enumerator = CultivationStoryComponentSystem.GetStageLogicStories((CultivationStoryComponent)(self), (Func<CultivationStageLogicStoryData, bool>)(predicate)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 0:
							if (!enumerator.MoveNext())
							{
								break;
							}
							num = 1;
							continue;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		public static List<ICultivationLogicStoryData> GetStageLogicStoryList(this CultivationStoryComponent self, Func<CultivationStageLogicStoryData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				List<ICultivationLogicStoryData> list = new List<ICultivationLogicStoryData>();
				using IEnumerator<CultivationStageLogicStoryData> enumerator = CultivationStoryComponentSystem.GetStageLogicStories((CultivationStoryComponent)(self), (Func<CultivationStageLogicStoryData, bool>)(predicate)).GetEnumerator();
				while (true)
				{
					int num = 1;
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
							return list;
						}
						break;
					}
					CultivationStageLogicStoryData current = enumerator.Current;
					list.Add(current);
				}
			}
			}
		}

		[IteratorStateMachine(typeof(<GetStageLogicStories>d__33))]
		private static IEnumerable<CultivationStageLogicStoryData> GetStageLogicStories(this CultivationStoryComponent self, Func<CultivationStageLogicStoryData, bool> predicate = null)
		{
			return new <GetStageLogicStories>d__33(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public unsafe static CultivationNightInviteLogicStoryData GetNightInviteLogicStory(this CultivationStoryComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			IUniqueIndex<CultivationNightInviteLogicStoryData, int> uniqueIndex = default;
			CultivationNightInviteLogicStoryData result = default;
			IndexedList<CultivationNightInviteLogicStoryData> indexedList = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = null;
					goto IL_007f;
				case 4:
					if (!((IUniqueIndex<CultivationNightInviteLogicStoryData, int>)(uniqueIndex)).TryGet(((int)characterIP), out *(CultivationNightInviteLogicStoryData*)((UIntPtr)(&result))))
					{
						return null;
					}
					return result;
				case 1:
					obj2 = ((IndexedList<CultivationNightInviteLogicStoryData>)(indexedList)).GetUniqueIndex<NightInviteLogicStoryIPTag, int>();
					goto IL_007f;
				case 3:
					{
						uniqueIndex = (IUniqueIndex<CultivationNightInviteLogicStoryData, int>)obj;
						if (uniqueIndex == null)
						{
							return null;
						}
						num = 4;
						continue;
					}
					IL_007f:
					obj = obj2;
					num = 3;
					continue;
				}
				IndexedList<CultivationNightInviteLogicStoryData> nightInviteLogics = self.NightInviteLogics;
				if (nightInviteLogics == null)
				{
					indexedList = nightInviteLogics;
					num = 0;
				}
				else
				{
					indexedList = nightInviteLogics;
					num = 1;
				}
			}
		}

		public static CultivationOptionalLogicStoryData GetOptionalLogicStory(this CultivationStoryComponent self, EnumZoneCultiavteStoryOriginType originType)
		{
			int num = 0;
			CultivationOptionalLogicStoryData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.OptionalLogics == null)
					{
						return null;
					}
					break;
				case 1:
				{
					using (IEnumerator<CultivationOptionalLogicStoryData> enumerator = ((IEnumerable<CultivationOptionalLogicStoryData>)self.OptionalLogics).GetEnumerator())
					{
						while (true)
						{
							IL_0064:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0046;
									}
									num = 0;
									continue;
								case 2:
									return current;
								}
								current = enumerator.Current;
								if (((CultivationOptionalLogicStoryData)(current)).InstanceID >> 16 == (int)originType)
								{
									num = 2;
									continue;
								}
								goto IL_0064;
								continue;
								end_IL_0046:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
				num = 1;
			}
		}

		public static CultivationBubbleLogicStoryData GetBubbleLogicStory(this CultivationStoryComponent self, cfg.ip_character.IPCharacterEnum characterIP, Func<CultivationBubbleLogicStoryData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationBubbleLogicStoryData> enumerator = CultivationStoryComponentSystem.GetBubbleLogicStories((CultivationStoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP), (Func<CultivationBubbleLogicStoryData, bool>)(predicate)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								break;
							}
							goto end_IL_0035;
						default:
							return enumerator.Current;
						}
						num = 1;
						continue;
						end_IL_0035:
						break;
					}
				}
				return null;
			}
			}
		}

		[IteratorStateMachine(typeof(<GetBubbleLogicStories>d__37))]
		public static IEnumerable<CultivationBubbleLogicStoryData> GetBubbleLogicStories(this CultivationStoryComponent self, Func<CultivationBubbleLogicStoryData, bool> predicate = null)
		{
			return new <GetBubbleLogicStories>d__37(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		[IteratorStateMachine(typeof(<GetBubbleLogicStories>d__38))]
		private static IEnumerable<CultivationBubbleLogicStoryData> GetBubbleLogicStories(this CultivationStoryComponent self, cfg.ip_character.IPCharacterEnum characterIP, Func<CultivationBubbleLogicStoryData, bool> predicate = null)
		{
			return new <GetBubbleLogicStories>d__38(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__characterIP = characterIP,
				<>3__predicate = predicate
			};
		}

		public static cfg.Cultivation.SceneSubLevel GetSceneSubLevel(this CultivationStoryComponent self)
		{
			int num = 9;
			int? num4 = default;
			int valueOrDefault = default;
			CultivationComponent cultivationComponent = default;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			CultivationCalendarDateData cultivationCalendarDateData2 = default;
			CultivationArchiveComponent cultivationArchiveComponent2 = default;
			int num9 = default;
			CCultivationStandby cCultivationStandby = default;
			int num10 = default;
			cfg.Cultivation.ScheduleStandby scheduleStandby = default;
			cfg.Cultivation.EActionStage eActionStage = default;
			int num11 = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			int num7 = default;
			while (true)
			{
				int? num5;
				int num8;
				int num2;
				switch (num)
				{
				case 19:
					num5 = null;
					goto IL_02f2;
				case 13:
					return (cfg.Cultivation.SceneSubLevel)(0);
				case 8:
				{
					int? num3 = num4;
					valueOrDefault = num3.GetValueOrDefault();
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					if (cultivationScriptComponent == null)
					{
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 2;
					}
					else
					{
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 15;
					}
					break;
				}
				case 14:
					num5 = cultivationCalendarDateData2.WeatherID;
					goto IL_02f2;
				case 7:
					return (cfg.Cultivation.SceneSubLevel)ExprUtility.Multiply((-1691519837), (0));
				case 15:
					num8 = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetScheduleRegionID();
					goto IL_031c;
				case 4:
				{
					CultivationCalendarDateData cultivationCalendarDateData = ((CultivationArchiveComponent)(cultivationArchiveComponent2)).GetCalendarDate((num9));
					if (cultivationCalendarDateData == null)
					{
						cultivationCalendarDateData2 = cultivationCalendarDateData;
						num = 19;
					}
					else
					{
						cultivationCalendarDateData2 = cultivationCalendarDateData;
						num = 14;
					}
					break;
				}
				case 2:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_031c;
				case 10:
					cCultivationStandby = ((TbCultivationStandby)(((Tables)(CfgManager.tables)).TbCultivationStandby)).GetOrDefault((num10));
					num = ((cCultivationStandby != null) ? 18 : 7);
					break;
				case 1:
					num2 = ((cfg.Cultivation.ScheduleStandby)(scheduleStandby)).NightStandbyID;
					goto IL_032a;
				case 12:
					num = ((eActionStage == (cfg.Cultivation.EActionStage)(1)) ? 3 : 1);
					break;
				case 16:
					num10 = num11;
					num = ((num10 == 0) ? 17 : 10);
					break;
				case 5:
					num5 = null;
					goto IL_02f2;
				default:
					cultivationComponent = ((CultivationStoryComponent)(self)).CultivationComp();
					num9 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((num9));
					num = ((cCultivationSchedule != null) ? 0 : 13);
					break;
				case 11:
				{
					int num6 = num7;
					scheduleStandby = ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).GetRegionStandby((num6), (valueOrDefault));
					num = ((scheduleStandby == null) ? 6 : 12);
					break;
				}
				case 6:
					return (cfg.Cultivation.SceneSubLevel)ExprUtility.Multiply((-1691519837), (0));
				case 0:
				{
					eActionStage = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage()));
					CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
					if (cultivationArchiveComponent == null)
					{
						cultivationArchiveComponent2 = cultivationArchiveComponent;
						num = 5;
					}
					else
					{
						cultivationArchiveComponent2 = cultivationArchiveComponent;
						num = 4;
					}
					break;
				}
				case 17:
					return (cfg.Cultivation.SceneSubLevel)(0);
				case 3:
					num2 = ((cfg.Cultivation.ScheduleStandby)(scheduleStandby)).DayStandbyID;
					goto IL_032a;
				case 18:
					{
						return ((CCultivationStandby)(cCultivationStandby)).SceneSubLevelType;
					}
					IL_02f2:
					num4 = num5;
					num = 8;
					break;
					IL_031c:
					num7 = num8;
					num = 11;
					break;
					IL_032a:
					num11 = num2;
					num = 16;
					break;
				}
			}
		}

		public static cfg.Cultivation.ScheduleStandby GetRegionStandby(this cfg.Cultivation.CCultivationSchedule scheduleCfg, int regionID, int weatherID)
		{
			int num;
			if (scheduleCfg != null)
			{
				num = 3;
				goto IL_0009;
			}
			object obj = null;
			goto IL_006e;
			IL_0009:
			object obj2 = default;
			cfg.Cultivation.ScheduleStandby current = default;
			cfg.Cultivation.ScheduleStandby result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0046;
				case 2:
					if (((cfg.Cultivation.CCultivationSchedule)(scheduleCfg)).StandbyList.Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 0:
					{
						cfg.Cultivation.ScheduleStandby scheduleStandby = null;
						cfg.Cultivation.ScheduleStandby scheduleStandby2 = null;
						List<cfg.Cultivation.ScheduleStandby>.Enumerator enumerator = ((cfg.Cultivation.CCultivationSchedule)(scheduleCfg)).StandbyList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0135:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (((cfg.Cultivation.ScheduleStandby)(current)).WeatherID == weatherID)
										{
											num = 7;
											continue;
										}
										goto IL_00fc;
									default:
										current = enumerator.Current;
										if (((cfg.Cultivation.ScheduleStandby)(current)).RegionID == regionID)
										{
											num = 5;
											continue;
										}
										goto IL_00fc;
									case 0:
										if (((cfg.Cultivation.ScheduleStandby)(current)).WeatherID == 0)
										{
											scheduleStandby = current;
										}
										goto IL_0115;
									case 7:
										return current;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0097;
										}
										num = 1;
										continue;
									case 3:
										if (((cfg.Cultivation.ScheduleStandby)(current)).RegionID == regionID)
										{
											num = 0;
											continue;
										}
										goto IL_0115;
									case 6:
										if (((cfg.Cultivation.ScheduleStandby)(current)).RegionID == 0)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										{
											if (((cfg.Cultivation.ScheduleStandby)(current)).WeatherID == 0)
											{
												scheduleStandby2 = current;
											}
											break;
										}
										IL_0115:
										if (scheduleStandby2 == null)
										{
											num = 6;
											continue;
										}
										break;
										IL_00fc:
										if (scheduleStandby == null)
										{
											num = 3;
											continue;
										}
										goto IL_0115;
									}
									goto IL_0135;
									continue;
									end_IL_0097:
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
						while (true)
						{
							cfg.Cultivation.ScheduleStandby scheduleStandby3;
							switch (num)
							{
							case 3:
								return result;
							default:
								scheduleStandby3 = scheduleStandby;
								if (scheduleStandby3 == null)
								{
									result = scheduleStandby3;
									num = 2;
									continue;
								}
								break;
							case 0:
								scheduleStandby3 = ((cfg.Cultivation.CCultivationSchedule)(scheduleCfg)).StandbyList[0];
								break;
							case 2:
								scheduleStandby3 = scheduleStandby2;
								if (scheduleStandby3 == null)
								{
									result = scheduleStandby3;
									num = 0;
									continue;
								}
								break;
							}
							result = scheduleStandby3;
							num = 3;
						}
					}
					IL_0046:
					return null;
				}
				break;
			}
			obj = ((cfg.Cultivation.CCultivationSchedule)(scheduleCfg)).StandbyList;
			goto IL_006e;
			IL_006e:
			obj2 = obj;
			num = 1;
			goto IL_0009;
		}

		public static List<VGame.Model.StoryCharacterData> GetStoryCharacters(this CultivationStoryComponent self, Func<CultivationCharacterData, bool> predicate = null)
		{
			CultivationScriptComponent cultivationScriptComponent = ((CultivationStoryComponent)(self)).ScriptComp();
			return ((CultivationStoryComponent)(self)).GetStoryCharacters((IEnumerable<CultivationCharacterData>)(((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(predicate))));
		}

		public static List<VGame.Model.StoryCharacterData> GetStoryCharacters(this CultivationStoryComponent self, IEnumerable<cfg.ip_character.IPCharacterEnum> characterIPList)
		{
			switch (0)
			{
			default:
			{
				List<VGame.Model.StoryCharacterData> list = new List<VGame.Model.StoryCharacterData>();
				CultivationComponent cultivationComponent = ((CultivationStoryComponent)(self)).CultivationComp();
				CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
				cfg.Cultivation.EScriptType eScriptType = ((CultivationComponent)(cultivationComponent)).GetScriptType();
				CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
				bool flag = CultivationUtil.IsCycleScriptType((cfg.Cultivation.EScriptType)((int)eScriptType));
				cfg.ip_character.IPCharacterEnum iPCharacterEnum = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetLiveGuestCharacterIP();
				bool flag2 = (byte)(0) != 0;
				int num;
				using (IEnumerator<cfg.ip_character.IPCharacterEnum> enumerator = characterIPList.GetEnumerator())
				{
					CultivationCharacterData cultivationCharacterData = default;
					cfg.ip_character.IPCharacterEnum current = default;
					while (true)
					{
						IL_00a9:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0086;
								}
								num = 4;
								continue;
							case 3:
							{
								VGame.Model.StoryCharacterData storyCharacterData = new VGame.Model.StoryCharacterData();
								((VGame.Model.StoryCharacterData)(storyCharacterData)).ConvertFrom((CultivationCharacterData)(cultivationCharacterData), ((flag ? ((byte)1) : ((byte)0))) != 0);
								list.Add(storyCharacterData);
								break;
							}
							case 5:
								flag2 = (byte)(1) != 0;
								break;
							case 1:
								if (current == iPCharacterEnum)
								{
									num = 5;
									continue;
								}
								goto IL_015b;
							default:
								current = enumerator.Current;
								cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)current));
								if (cultivationCharacterData != null)
								{
									num = 3;
									continue;
								}
								if (iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
								{
									num = 1;
									continue;
								}
								goto IL_015b;
							case 2:
								{
									Log.LogWarning((string)("[Cultivation][Story] 剧情角色 {0} 不在队伍中且非直播外援，已跳过"), (cfg.ip_character.IPCharacterEnum)((int)current));
									break;
								}
								IL_015b:
								num = 2;
								continue;
							}
							goto IL_00a9;
							continue;
							end_IL_0086:
							break;
						}
						break;
					}
				}
				num = 3;
				List<VGame.Model.StoryCharacterData> list3 = default;
				Comparison<VGame.Model.StoryCharacterData> comparison2 = default;
				while (true)
				{
					List<VGame.Model.StoryCharacterData> list2;
					Comparison<VGame.Model.StoryCharacterData> comparison;
					switch (num)
					{
					case 1:
						list.Add(CultivationStoryComponentSystem.BuildLiveGuestStoryCharacter((CultivationStoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)));
						break;
					case 2:
						list2 = list3;
						comparison = (<>c.<>9__42_0 = (VGame.Model.StoryCharacterData lhs, VGame.Model.StoryCharacterData rhs) => lhs.Position.CompareTo(rhs.Position));
						goto IL_020c;
					case 0:
						list3.Sort(Comparer<VGame.Model.StoryCharacterData>.Create(comparison2));
						if (flag2)
						{
							num = 1;
							continue;
						}
						break;
					default:
						{
							list2 = list;
							comparison = <>c.<>9__42_0;
							if (comparison == null)
							{
								comparison2 = comparison;
								list3 = list2;
								num = 2;
								continue;
							}
							goto IL_020c;
						}
						IL_020c:
						comparison2 = comparison;
						list3 = list2;
						num = 0;
						continue;
					}
					break;
				}
				return list;
			}
			}
		}

		private static VGame.Model.StoryCharacterData BuildLiveGuestStoryCharacter(this CultivationStoryComponent self, cfg.ip_character.IPCharacterEnum guestIP)
		{
			int num = 8;
			int num2 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			<>c__DisplayClass44_0 obj = default;
			IPCharacterData iPCharacterData = default;
			object obj3 = default;
			CharacterComponent characterComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					num2 = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList[0];
					goto IL_0131;
				case 10:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj.guestIP));
					if (cIPCharacter != null)
					{
						num = 4;
						continue;
					}
					goto IL_0131;
				case 3:
					iPCharacterData = (IPCharacterData)obj3;
					if (iPCharacterData != null)
					{
						num = 9;
						continue;
					}
					goto IL_01e4;
				case 9:
					num2 = iPCharacterData.StoryCharacterID;
					goto IL_01e4;
				case 0:
					Log.LogError((string)("[Cultivation][Story] 直播外援 {0} 无可用文戏 ID"), (cfg.ip_character.IPCharacterEnum)((int)obj.guestIP));
					goto IL_017f;
				case 2:
					if (num2 <= 0)
					{
						num = 10;
						continue;
					}
					goto IL_0131;
				case 7:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_0131;
				case 11:
					obj2 = ((CharacterComponent)(characterComponent)).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj.<BuildLiveGuestStoryCharacter>b__0)));
					goto IL_022b;
				case 4:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).AppearanceList != null)
					{
						num = 7;
						continue;
					}
					goto IL_0131;
				case 12:
					obj2 = null;
					goto IL_022b;
				case 5:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_017f;
				case 6:
					{
						return new VGame.Model.StoryCharacterData
						{
							CharacterEnum = obj.guestIP,
							CharacterID = num2,
							Position = ExprUtility.Add((-2060908889), (2060908989)),
							IsLeader = ((byte)(0) != 0),
							FormInTeam = (cfg.Cultivation.EFormInTeam)ExprUtility.Multiply((-1691519837), (0)),
							PendantUnlocked = ((byte)(0) != 0)
						};
					}
					IL_022b:
					obj3 = obj2;
					num = 3;
					continue;
					IL_01e4:
					num = 2;
					continue;
					IL_0131:
					num = 5;
					continue;
					IL_017f:
					num = 6;
					continue;
				}
				obj = new <>c__DisplayClass44_0();
				obj.guestIP = guestIP;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				CharacterComponent characterComponent2 = ((Entity)(((Entity)(self)).ClientScene())).CharacterComp();
				if (characterComponent2 == null)
				{
					characterComponent = characterComponent2;
					num = 12;
				}
				else
				{
					characterComponent = characterComponent2;
					num = 11;
				}
			}
		}

		public static List<VGame.Model.StoryCharacterData> GetStoryCharacters(this CultivationStoryComponent self, IEnumerable<CultivationCharacterData> characters)
		{
			switch (0)
			{
			default:
			{
				List<VGame.Model.StoryCharacterData> list = new List<VGame.Model.StoryCharacterData>();
				bool flag = CultivationUtil.IsCycleScriptType((cfg.Cultivation.EScriptType)((int)((CultivationComponent)(((CultivationStoryComponent)(self)).CultivationComp())).GetScriptType()));
				int num;
				using (IEnumerator<CultivationCharacterData> enumerator = characters.GetEnumerator())
				{
					while (true)
					{
						IL_0064:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0053;
								}
								num = 0;
								continue;
							}
							CultivationCharacterData current = enumerator.Current;
							VGame.Model.StoryCharacterData storyCharacterData = new VGame.Model.StoryCharacterData();
							((VGame.Model.StoryCharacterData)(storyCharacterData)).ConvertFrom((CultivationCharacterData)(current), ((flag ? ((byte)1) : ((byte)0))) != 0);
							list.Add(storyCharacterData);
							goto IL_0064;
							continue;
							end_IL_0053:
							break;
						}
						break;
					}
				}
				num = 1;
				List<VGame.Model.StoryCharacterData> list2 = default;
				Comparison<VGame.Model.StoryCharacterData> comparison = default;
				while (true)
				{
					List<VGame.Model.StoryCharacterData> list3;
					Comparison<VGame.Model.StoryCharacterData> comparison2;
					switch (num)
					{
					case 2:
						list3 = list2;
						comparison2 = (<>c.<>9__45_0 = (VGame.Model.StoryCharacterData lhs, VGame.Model.StoryCharacterData rhs) => lhs.Position.CompareTo(rhs.Position));
						goto IL_0112;
					default:
						list3 = list;
						comparison2 = <>c.<>9__45_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list2 = list3;
							num = 2;
							break;
						}
						goto IL_0112;
					case 0:
						{
							list2.Sort(Comparer<VGame.Model.StoryCharacterData>.Create(comparison));
							return list;
						}
						IL_0112:
						comparison = comparison2;
						list2 = list3;
						num = 0;
						break;
					}
				}
			}
			}
		}
	}
}
