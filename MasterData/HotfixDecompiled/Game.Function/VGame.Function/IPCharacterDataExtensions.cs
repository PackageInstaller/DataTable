namespace VGame.Function
{
	public static class IPCharacterDataExtensions
	{
		[CompilerGenerated]
		private sealed class <GetBattleCharacters>d__8 : IEnumerable<BattleCharacterData>, IEnumerable, IEnumerator<BattleCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private BattleCharacterData <>2__current;

			private int <>l__initialThreadId;

			private IPCharacterData self;

			public IPCharacterData <>3__self;

			private Func<BattleCharacterData, bool> predicate;

			public Func<BattleCharacterData, bool> <>3__predicate;

			private List<BattleCharacterData>.Enumerator <>7__wrap1;

			BattleCharacterData IEnumerator<BattleCharacterData>.Current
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
			public <GetBattleCharacters>d__8(int <>1__state)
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
						goto IL_0048;
					case 1:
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
								((IPCharacterDataExtensions.<GetBattleCharacters>d__8)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 6;
					BattleCharacterData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 1;
								break;
							}
							goto IL_01cd;
						case 10:
							<>7__wrap1 = self.BattleCharacters.GetEnumerator();
							<>1__state = -3;
							goto IL_0195;
						case 3:
							num = ((!<>7__wrap1.MoveNext()) ? 2 : 9);
							break;
						case 7:
							<>1__state = -3;
							goto IL_0195;
						case 8:
							<>1__state = -1;
							num = ((self.BattleCharacters == null) ? 4 : 10);
							break;
						default:
							num2 = <>1__state;
							num = ((num2 != 0) ? 5 : 8);
							break;
						case 5:
							num = ((num2 == (1)) ? 7 : 0);
							break;
						case 11:
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						case 4:
							Log.LogError((string)("[Character] 武戏角色列表为空"));
							return (byte)(0) != 0;
						case 1:
							if (!predicate(current))
							{
								goto IL_0195;
							}
							goto IL_01cd;
						case 0:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 2:
							{
								((IPCharacterDataExtensions.<GetBattleCharacters>d__8)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_01cd:
							num = 11;
							break;
							IL_0195:
							num = 3;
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
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<BattleCharacterData> IEnumerable<BattleCharacterData>.GetEnumerator()
			{
				<GetBattleCharacters>d__8 obj = default;
								goto __obf_state_24_default;
				__obf_state_24_0:
					<>1__state = 0;
					obj = this;
					goto IL_0076;
				__obf_state_24_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_24_0;
					}
					goto IL_006e;
				__obf_state_24_3:
					obj = new <GetBattleCharacters>d__8(0);
					goto IL_0076;
				__obf_state_24_default:
					if (<>1__state == -2)
					{
						goto __obf_state_24_2;
					}
					goto IL_006e;
				__obf_state_24_1:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0076:
					goto __obf_state_24_1;
				IL_006e:
					goto __obf_state_24_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<BattleCharacterData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetStoryCharacters>d__3 : IEnumerable<VGame.Model.Biz.Character.StoryCharacterData>, IEnumerable, IEnumerator<VGame.Model.Biz.Character.StoryCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private VGame.Model.Biz.Character.StoryCharacterData <>2__current;

			private int <>l__initialThreadId;

			private IPCharacterData self;

			public IPCharacterData <>3__self;

			private Func<VGame.Model.Biz.Character.StoryCharacterData, bool> predicate;

			public Func<VGame.Model.Biz.Character.StoryCharacterData, bool> <>3__predicate;

			private List<VGame.Model.Biz.Character.StoryCharacterData>.Enumerator <>7__wrap1;

			VGame.Model.Biz.Character.StoryCharacterData IEnumerator<VGame.Model.Biz.Character.StoryCharacterData>.Current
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
			public <GetStoryCharacters>d__3(int <>1__state)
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
								((IPCharacterDataExtensions.<GetStoryCharacters>d__3)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 6;
					VGame.Model.Biz.Character.StoryCharacterData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 5:
							<>7__wrap1 = self.StoryCharacters.GetEnumerator();
							<>1__state = -3;
							goto IL_0074;
						case 4:
							num = ((!<>7__wrap1.MoveNext()) ? 0 : 1);
							break;
						case 1:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 10;
								break;
							}
							goto IL_00b7;
						case 2:
							Log.LogError((string)("[Character] 文戏角色列表为空"));
							return (byte)(0) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 != 0) ? 3 : 8);
							break;
						case 3:
							num = ((num2 != (1)) ? 9 : 7);
							break;
						case 7:
							<>1__state = -3;
							goto IL_0074;
						case 9:
							return (byte)(0) != 0;
						case 10:
							if (!predicate(current))
							{
								goto IL_0074;
							}
							goto IL_00b7;
						case 8:
							<>1__state = -1;
							num = ((self.StoryCharacters != null) ? 5 : 2);
							break;
						case 11:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 0:
							{
								((IPCharacterDataExtensions.<GetStoryCharacters>d__3)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0074:
							num = 4;
							break;
							IL_00b7:
							num = 11;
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
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<VGame.Model.Biz.Character.StoryCharacterData> IEnumerable<VGame.Model.Biz.Character.StoryCharacterData>.GetEnumerator()
			{
				<GetStoryCharacters>d__3 obj = default;
								goto __obf_state_25_default;
				__obf_state_25_0:
					<>1__state = 0;
					obj = this;
					goto IL_002a;
				__obf_state_25_2:
					obj = new <GetStoryCharacters>d__3(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_002a;
				__obf_state_25_3:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_25_0;
					}
					goto IL_0082;
				__obf_state_25_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_25_3;
					}
					goto IL_0082;
				__obf_state_25_1:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_002a:
					goto __obf_state_25_1;
				IL_0082:
					goto __obf_state_25_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<VGame.Model.Biz.Character.StoryCharacterData>)(this)).GetEnumerator();
			}
		}

		public static VGame.Model.Biz.Character.StoryCharacterData GetCurrentStoryCharacter(this IPCharacterData self)
		{
			return ((IPCharacterData)(self)).GetStoryCharacter((self.StoryCharacterID));
		}

		public static VGame.Model.Biz.Character.StoryCharacterData GetStoryCharacter(this IPCharacterData self, int characterID)
		{
			return ((IPCharacterData)(self)).GetStoryCharacter((Func<VGame.Model.Biz.Character.StoryCharacterData, bool>)((Func<VGame.Model.Biz.Character.StoryCharacterData, bool>)((VGame.Model.Biz.Character.StoryCharacterData x) => x.CharacterID == characterID)));
		}

		public static VGame.Model.Biz.Character.StoryCharacterData GetStoryCharacter(this IPCharacterData self, Func<VGame.Model.Biz.Character.StoryCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<VGame.Model.Biz.Character.StoryCharacterData> enumerator = ((IPCharacterData)(self)).GetStoryCharacters((Func<VGame.Model.Biz.Character.StoryCharacterData, bool>)(predicate)).GetEnumerator())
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
							goto end_IL_0034;
						default:
							return enumerator.Current;
						}
						num = 1;
						continue;
						end_IL_0034:
						break;
					}
				}
				return null;
			}
			}
		}

		[IteratorStateMachine(typeof(<GetStoryCharacters>d__3))]
		public static IEnumerable<VGame.Model.Biz.Character.StoryCharacterData> GetStoryCharacters(this IPCharacterData self, Func<VGame.Model.Biz.Character.StoryCharacterData, bool> predicate = null)
		{
			return new <GetStoryCharacters>d__3(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static void GetStoryCharacters(this IPCharacterData self, List<VGame.Model.Biz.Character.StoryCharacterData> characterList, Func<VGame.Model.Biz.Character.StoryCharacterData, bool> predicate = null)
		{
			switch ((characterList != null) ? 0 : 1)
			{
			default:
				Log.LogError((string)("[Character] 待填充的角色列表为空"));
				break;
			case 0:
				characterList.Clear();
				characterList.AddRange(((IPCharacterData)(self)).GetStoryCharacters((Func<VGame.Model.Biz.Character.StoryCharacterData, bool>)(predicate)));
				break;
			}
		}

		public static BattleCharacterData GetCurrentBattleCharacter(this IPCharacterData self)
		{
			return ((IPCharacterData)(self)).GetBattleCharacter((self.BattleCharacterID));
		}

		public static BattleCharacterData GetBattleCharacter(this IPCharacterData self, int characterID)
		{
			return ((IPCharacterData)(self)).GetBattleCharacter((Func<BattleCharacterData, bool>)((Func<BattleCharacterData, bool>)((BattleCharacterData x) => x.CharacterID == characterID)));
		}

		public static BattleCharacterData GetBattleCharacter(this IPCharacterData self, Func<BattleCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<BattleCharacterData> enumerator = ((IPCharacterData)(self)).GetBattleCharacters((Func<BattleCharacterData, bool>)(predicate)).GetEnumerator())
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		[IteratorStateMachine(typeof(<GetBattleCharacters>d__8))]
		public static IEnumerable<BattleCharacterData> GetBattleCharacters(this IPCharacterData self, Func<BattleCharacterData, bool> predicate = null)
		{
			return new <GetBattleCharacters>d__8(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static void GetBattleCharacters(this IPCharacterData self, List<BattleCharacterData> characterList, Func<BattleCharacterData, bool> predicate = null)
		{
			switch ((characterList == null) ? 0 : 1)
			{
			default:
				Log.LogError((string)("[Character] 待填充的角色列表为空"));
				break;
			case 1:
				characterList.Clear();
				characterList.AddRange(((IPCharacterData)(self)).GetBattleCharacters((Func<BattleCharacterData, bool>)(predicate)));
				break;
			}
		}
	}
}
