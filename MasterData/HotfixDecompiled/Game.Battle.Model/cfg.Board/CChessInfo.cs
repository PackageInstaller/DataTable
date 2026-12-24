namespace cfg.Board
{
	[Serializable]
	public sealed class CChessInfo : BeanBase
	{
		[CompilerGenerated]
		private sealed class <AllEnableNum>d__1 : IEnumerable<ChessNumGroup>, IEnumerable, IEnumerator<ChessNumGroup>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ChessNumGroup <>2__current;

			private int <>l__initialThreadId;

			public CChessInfo <>4__this;

			ChessNumGroup IEnumerator<ChessNumGroup>.Current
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
			public <AllEnableNum>d__1(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				CChessInfo cChessInfo = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					case 11:
						<>1__state = -1;
						goto IL_01f3;
					case 26:
						if ((((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num3)).AddValue) != ((FP)(0)))
						{
							goto IL_0449;
						}
						goto IL_0518;
					case 5:
						if (((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num4)).Type != EChessNumericType.None)
						{
							num = 17;
							break;
						}
						goto IL_01f3;
					case 7:
						if (((cfg.Board.CChessInfo)(cChessInfo)).Num3 != null)
						{
							num = 12;
							break;
						}
						goto IL_0518;
					case 10:
						if (!(((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num1)).BaseValue) != ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
						{
							num = 24;
							break;
						}
						goto IL_03d6;
					case 21:
						<>1__state = -1;
						if (((cfg.Board.CChessInfo)(cChessInfo)).Num1 != null)
						{
							num = 9;
							break;
						}
						goto IL_050d;
					case 8:
						if (((cfg.Board.CChessInfo)(cChessInfo)).Num4 != null)
						{
							num = 5;
							break;
						}
						goto IL_01f3;
					case 18:
						if (!(((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num2)).BaseValue) != ((FP)(0)))
						{
							num = 22;
							break;
						}
						goto IL_04e2;
					case 19:
						<>2__current = ((cfg.Board.CChessInfo)(cChessInfo)).Num2;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 12:
						if (((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num3)).Type != EChessNumericType.None)
						{
							num = 14;
							break;
						}
						goto IL_0518;
					case 1:
						<>2__current = ((cfg.Board.CChessInfo)(cChessInfo)).Num4;
						<>1__state = 4;
						return (byte)(1) != 0;
					case 13:
						<>1__state = -1;
						goto IL_05a0;
					case 24:
						if ((((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num1)).AddValue) != ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
						{
							goto IL_03d6;
						}
						goto IL_050d;
					case 9:
						if (((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num1)).Type != EChessNumericType.None)
						{
							num = 10;
							break;
						}
						goto IL_050d;
					case 25:
						if (!(((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num4)).AddValue) != ((FP)(0)))
						{
							goto IL_01f3;
						}
						goto IL_0523;
					case 22:
						if ((((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num2)).AddValue) != ((FP)(0)))
						{
							goto IL_04e2;
						}
						goto IL_05a0;
					case 14:
						if (!(((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num3)).BaseValue) != ((FP)(0)))
						{
							num = 26;
							break;
						}
						goto IL_0449;
					default:
					{
						int num2 = <>1__state;
						cChessInfo = <>4__this;
						num = num2 switch
						{
							1 => 3, 
							3 => 15, 
							0 => 21, 
							4 => 11, 
							2 => 13, 
							_ => 2, 
						};
						break;
					}
					case 15:
						<>1__state = -1;
						goto IL_0518;
					case 23:
						<>2__current = ((cfg.Board.CChessInfo)(cChessInfo)).Num3;
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 6:
						<>2__current = ((cfg.Board.CChessInfo)(cChessInfo)).Num1;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 20:
						if (((cfg.Board.CChessInfo)(cChessInfo)).Num2 != null)
						{
							num = 4;
							break;
						}
						goto IL_05a0;
					case 4:
						if (((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num2)).Type != EChessNumericType.None)
						{
							num = 18;
							break;
						}
						goto IL_05a0;
					case 17:
						if (!(((cfg.Board.ChessNumGroup)(((cfg.Board.CChessInfo)(cChessInfo)).Num4)).BaseValue) != ((FP)(0)))
						{
							num = 25;
							break;
						}
						goto IL_0523;
					case 3:
						<>1__state = -1;
						goto IL_050d;
					case 16:
						{
							return (byte)(0) != 0;
						}
						IL_03d6:
						num = 6;
						break;
						IL_01f3:
						num = 16;
						break;
						IL_0523:
						num = 1;
						break;
						IL_05a0:
						num = 7;
						break;
						IL_04e2:
						num = 19;
						break;
						IL_0449:
						num = 23;
						break;
						IL_0518:
						num = 8;
						break;
						IL_050d:
						num = 20;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ChessNumGroup> IEnumerable<ChessNumGroup>.GetEnumerator()
			{
				int num = 0;
				<AllEnableNum>d__1 result;
				while (true)
				{
					switch (num)
					{
					case 1:
						<>1__state = 0;
						result = this;
						break;
					default:
						if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
						{
							num = 2;
							continue;
						}
						goto IL_009a;
					case 2:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 1;
							continue;
						}
						goto IL_009a;
					case 3:
						{
							result = new <AllEnableNum>d__1(0)
							{
								<>4__this = <>4__this
							};
							break;
						}
						IL_009a:
						num = 3;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<cfg.Board.ChessNumGroup>)(this)).GetEnumerator();
			}
		}

		[fsSerializeAs("FeatureIds")]
		[LubanName("FeatureIds")]
		private List<int> __FeatureIds;

		[fsSerializeAs("Num1")]
		[LubanName("Num1")]
		private ChessNumGroup __Num1;

		[fsSerializeAs("Num2")]
		[LubanName("Num2")]
		private ChessNumGroup __Num2;

		[fsSerializeAs("Num3")]
		[LubanName("Num3")]
		private ChessNumGroup __Num3;

		[fsSerializeAs("Num4")]
		[LubanName("Num4")]
		private ChessNumGroup __Num4;

		public const int __ID__ = 1170424563;

		public int CharacterID
		{
			get
			{
								goto __obf_state_1947_default;
				__obf_state_1947_default:
					if (((cfg.Board.CChessInfo)(this)).FeatureIds != null)
					{
						goto __obf_state_1947_2;
					}
					goto IL_0059;
				__obf_state_1947_0:
					return ((cfg.Board.CChessInfo)(this)).FeatureIds[0];
				__obf_state_1947_2:
					if (((cfg.Board.CChessInfo)(this)).FeatureIds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1947_0;
					}
					goto IL_0059;
				__obf_state_1947_3:
					{
						return 0;
					}
				IL_0059:
					goto __obf_state_1947_3;


			}
		}

		public List<int> FeatureIds
		{
			get
			{
				return __FeatureIds;
			}
			set
			{
				__FeatureIds = value;
			}
		}

		public ChessNumGroup Num1
		{
			get
			{
				return __Num1;
			}
			set
			{
				__Num1 = value;
			}
		}

		public ChessNumGroup Num2
		{
			get
			{
				return __Num2;
			}
			set
			{
				__Num2 = value;
			}
		}

		public ChessNumGroup Num3
		{
			get
			{
				return __Num3;
			}
			set
			{
				__Num3 = value;
			}
		}

		public ChessNumGroup Num4
		{
			get
			{
				return __Num4;
			}
			set
			{
				__Num4 = value;
			}
		}

		public CChessInfo()
		{
			((cfg.Board.CChessInfo)(this)).FeatureIds = (List<int>)(new List<int>());
			((cfg.Board.CChessInfo)(this)).Num1 = (cfg.Board.ChessNumGroup)(new ChessNumGroup());
			((cfg.Board.CChessInfo)(this)).Num2 = (cfg.Board.ChessNumGroup)(new ChessNumGroup());
			((cfg.Board.CChessInfo)(this)).Num3 = (cfg.Board.ChessNumGroup)(new ChessNumGroup());
			((cfg.Board.CChessInfo)(this)).Num4 = (cfg.Board.ChessNumGroup)(new ChessNumGroup());
		}

		[IteratorStateMachine(typeof(<AllEnableNum>d__1))]
		public IEnumerable<ChessNumGroup> AllEnableNum()
		{
			return new <AllEnableNum>d__1(-2)
			{
				<>4__this = this
			};
		}

		public CChessInfo(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChessInfo)(this)).FeatureIds = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0036;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CChessInfo)(this)).FeatureIds.Add(item);
					num2 += 1;
					goto IL_0036;
				}
				case 1:
					num = ((num2 < num3) ? 2 : 0);
					break;
				case 0:
					{
						((cfg.Board.CChessInfo)(this)).Num1 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						((cfg.Board.CChessInfo)(this)).Num2 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						((cfg.Board.CChessInfo)(this)).Num3 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						((cfg.Board.CChessInfo)(this)).Num4 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						return;
					}
					IL_0036:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChessInfo)(this)).FeatureIds = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007a;
				case 2:
					num = ((num2 < num3) ? 1 : 0);
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CChessInfo)(this)).FeatureIds.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007a;
				}
				case 0:
					{
						((cfg.Board.CChessInfo)(this)).Num1 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						((cfg.Board.CChessInfo)(this)).Num2 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						((cfg.Board.CChessInfo)(this)).Num3 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						((cfg.Board.CChessInfo)(this)).Num4 = (cfg.Board.ChessNumGroup)(cfg.Board.ChessNumGroup.DeserializeChessNumGroup((ByteBuf)(_buf)));
						return;
					}
					IL_007a:
					num = 2;
					break;
				}
			}
		}

		public static CChessInfo DeserializeCChessInfo(ByteBuf _buf)
		{
			return new CChessInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 1170424563;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 7;
			ChessNumGroup chessNumGroup = default;
			ChessNumGroup chessNumGroup5 = default;
			ChessNumGroup chessNumGroup2 = default;
			ChessNumGroup chessNumGroup3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
				{
					ChessNumGroup chessNumGroup6 = ((cfg.Board.CChessInfo)(this)).Num4;
					if (chessNumGroup6 == null)
					{
						chessNumGroup = chessNumGroup6;
						num = 0;
					}
					else
					{
						chessNumGroup = chessNumGroup6;
						num = 4;
					}
					break;
				}
				case 3:
					((cfg.Board.ChessNumGroup)(chessNumGroup5)).Resolve((Dictionary<string, object>)(_tables));
					goto case 9;
				case 10:
					num = 6;
					break;
				default:
				{
					ChessNumGroup chessNumGroup8 = ((cfg.Board.CChessInfo)(this)).Num1;
					if (chessNumGroup8 == null)
					{
						chessNumGroup2 = chessNumGroup8;
						num = 10;
					}
					else
					{
						chessNumGroup2 = chessNumGroup8;
						num = 8;
					}
					break;
				}
				case 6:
				{
					ChessNumGroup chessNumGroup7 = ((cfg.Board.CChessInfo)(this)).Num2;
					if (chessNumGroup7 == null)
					{
						chessNumGroup3 = chessNumGroup7;
						num = 1;
					}
					else
					{
						chessNumGroup3 = chessNumGroup7;
						num = 5;
					}
					break;
				}
				case 0:
					return;
				case 2:
				{
					ChessNumGroup chessNumGroup4 = ((cfg.Board.CChessInfo)(this)).Num3;
					if (chessNumGroup4 == null)
					{
						chessNumGroup5 = chessNumGroup4;
						num = 9;
					}
					else
					{
						chessNumGroup5 = chessNumGroup4;
						num = 3;
					}
					break;
				}
				case 9:
					num = 11;
					break;
				case 5:
					((cfg.Board.ChessNumGroup)(chessNumGroup3)).Resolve((Dictionary<string, object>)(_tables));
					goto case 1;
				case 1:
					num = 2;
					break;
				case 8:
					((cfg.Board.ChessNumGroup)(chessNumGroup2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 10;
				case 4:
					((cfg.Board.ChessNumGroup)(chessNumGroup)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 8;
			ChessNumGroup chessNumGroup5 = default;
			ChessNumGroup chessNumGroup = default;
			ChessNumGroup chessNumGroup4 = default;
			ChessNumGroup chessNumGroup3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return;
				case 9:
				{
					ChessNumGroup chessNumGroup8 = ((cfg.Board.CChessInfo)(this)).Num2;
					if (chessNumGroup8 == null)
					{
						chessNumGroup5 = chessNumGroup8;
						num = 4;
					}
					else
					{
						chessNumGroup5 = chessNumGroup8;
						num = 1;
					}
					break;
				}
				case 5:
				{
					ChessNumGroup chessNumGroup7 = ((cfg.Board.CChessInfo)(this)).Num4;
					if (chessNumGroup7 == null)
					{
						chessNumGroup = chessNumGroup7;
						num = 6;
					}
					else
					{
						chessNumGroup = chessNumGroup7;
						num = 10;
					}
					break;
				}
				case 7:
					((cfg.Board.ChessNumGroup)(chessNumGroup4)).TranslateText((Func<string, string, string>)(translator));
					goto case 2;
				case 0:
				{
					ChessNumGroup chessNumGroup6 = ((cfg.Board.CChessInfo)(this)).Num3;
					if (chessNumGroup6 == null)
					{
						chessNumGroup4 = chessNumGroup6;
						num = 2;
					}
					else
					{
						chessNumGroup4 = chessNumGroup6;
						num = 7;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				case 3:
					((cfg.Board.ChessNumGroup)(chessNumGroup3)).TranslateText((Func<string, string, string>)(translator));
					goto case 11;
				case 1:
					((cfg.Board.ChessNumGroup)(chessNumGroup5)).TranslateText((Func<string, string, string>)(translator));
					goto case 4;
				default:
				{
					ChessNumGroup chessNumGroup2 = ((cfg.Board.CChessInfo)(this)).Num1;
					if (chessNumGroup2 == null)
					{
						chessNumGroup3 = chessNumGroup2;
						num = 11;
					}
					else
					{
						chessNumGroup3 = chessNumGroup2;
						num = 3;
					}
					break;
				}
				case 4:
					num = 0;
					break;
				case 11:
					num = 9;
					break;
				case 10:
					((cfg.Board.ChessNumGroup)(chessNumGroup)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
			}
		}

		public override string ToString()
		{
			int num = 12;
			string[] array27 = default;
			string[] array26 = default;
			int num15 = default;
			object obj8 = default;
			ChessNumGroup chessNumGroup = default;
			int num4 = default;
			string[] array7 = default;
			string[] array5 = default;
			string[] array16 = default;
			string[] array15 = default;
			int num9 = default;
			ChessNumGroup chessNumGroup3 = default;
			string[] array21 = default;
			string[] array20 = default;
			int num12 = default;
			string[] array9 = default;
			string[] array11 = default;
			int num6 = default;
			ChessNumGroup chessNumGroup6 = default;
			ChessNumGroup chessNumGroup5 = default;
			string[] array18 = default;
			string[] array19 = default;
			int num10 = default;
			object obj5 = default;
			string[] array13 = default;
			string[] array14 = default;
			int num7 = default;
			object obj4 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array22;
				string[] array23;
				int num13;
				object obj6;
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				string[] array24;
				string[] array25;
				int num14;
				object obj7;
				string[] array8;
				string[] array10;
				int num5;
				object obj3;
				switch (num)
				{
				case 9:
				{
					string[] array28 = array27;
					array26[num15] = (string)obj8;
					array28[8] = ",Num4:";
					int num16 = 9;
					ChessNumGroup chessNumGroup7 = ((cfg.Board.CChessInfo)(this)).Num4;
					if (chessNumGroup7 == null)
					{
						chessNumGroup = chessNumGroup7;
						num4 = num16;
						array7 = array28;
						array5 = array28;
						num = 5;
					}
					else
					{
						chessNumGroup = chessNumGroup7;
						num4 = num16;
						array7 = array28;
						array5 = array28;
						num = 10;
					}
					continue;
				}
				case 7:
					array22 = array16;
					array23 = array15;
					num13 = num9;
					obj6 = chessNumGroup3.ToString();
					goto IL_025c;
				case 4:
					array22 = array16;
					array23 = array15;
					num13 = num9;
					obj6 = null;
					goto IL_025c;
				case 5:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_0295;
				case 1:
					array24 = array21;
					array25 = array20;
					num14 = num12;
					obj7 = null;
					goto IL_0223;
				case 0:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = chessNumGroup6.ToString();
					goto IL_01ea;
				case 11:
					array24 = array21;
					array25 = array20;
					num14 = num12;
					obj7 = chessNumGroup5.ToString();
					goto IL_0223;
				case 6:
				{
					string[] array17 = array18;
					array19[num10] = (string)obj5;
					array17[4] = ",Num2:";
					int num11 = 5;
					ChessNumGroup chessNumGroup4 = ((cfg.Board.CChessInfo)(this)).Num2;
					if (chessNumGroup4 == null)
					{
						chessNumGroup5 = chessNumGroup4;
						num12 = num11;
						array20 = array17;
						array21 = array17;
						num = 1;
					}
					else
					{
						chessNumGroup5 = chessNumGroup4;
						num12 = num11;
						array20 = array17;
						array21 = array17;
						num = 11;
					}
					continue;
				}
				case 3:
				{
					string[] array12 = array13;
					array14[num7] = (string)obj4;
					array12[6] = ",Num3:";
					int num8 = 7;
					ChessNumGroup chessNumGroup2 = ((cfg.Board.CChessInfo)(this)).Num3;
					if (chessNumGroup2 == null)
					{
						chessNumGroup3 = chessNumGroup2;
						num9 = num8;
						array15 = array12;
						array16 = array12;
						num = 4;
					}
					else
					{
						chessNumGroup3 = chessNumGroup2;
						num9 = num8;
						array15 = array12;
						array16 = array12;
						num = 7;
					}
					continue;
				}
				case 2:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = null;
					goto IL_01ea;
				case 10:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = chessNumGroup.ToString();
					goto IL_0295;
				case 8:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[10] = ",}";
						return string.Concat(array);
					}
					IL_0295:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 8;
					continue;
					IL_01ea:
					obj5 = obj3;
					num10 = num5;
					array19 = array10;
					array18 = array8;
					num = 6;
					continue;
					IL_0223:
					obj4 = obj7;
					num7 = num14;
					array14 = array25;
					array13 = array24;
					num = 3;
					continue;
					IL_025c:
					obj8 = obj6;
					num15 = num13;
					array26 = array23;
					array27 = array22;
					num = 9;
					continue;
				}
				string[] array29 = new string[11];
				array29[0] = "{ FeatureIds:";
				array29[1] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Board.CChessInfo)(this)).FeatureIds));
				array29[2] = ",Num1:";
				int num17 = 3;
				ChessNumGroup chessNumGroup8 = ((cfg.Board.CChessInfo)(this)).Num1;
				if (chessNumGroup8 == null)
				{
					chessNumGroup6 = chessNumGroup8;
					num6 = num17;
					array11 = array29;
					array9 = array29;
					num = 2;
				}
				else
				{
					chessNumGroup6 = chessNumGroup8;
					num6 = num17;
					array11 = array29;
					array9 = array29;
					num = 0;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
