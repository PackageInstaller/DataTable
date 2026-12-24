namespace Cfg.Board
{
	public sealed class CChessInfo : IMessage<CChessInfo>, IMessage, IEquatable<CChessInfo>, IDeepCloneable<CChessInfo>, IBufferMessage
	{
		private static readonly MessageParser<CChessInfo> _parser = new MessageParser<CChessInfo>(() => new CChessInfo());

		private UnknownFieldSet _unknownFields;

		public const int FeatureIdsFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_featureIds_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> featureIds_;

		public const int Num1FieldNumber = 2;

		private ChessNumGroup num1_;

		public const int Num2FieldNumber = 3;

		private ChessNumGroup num2_;

		public const int Num3FieldNumber = 4;

		private ChessNumGroup num3_;

		public const int Num4FieldNumber = 5;

		private ChessNumGroup num4_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> FeatureIds => featureIds_;

		[DebuggerNonUserCode]
		public ChessNumGroup Num1
		{
			get
			{
				return num1_;
			}
			set
			{
				num1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessNumGroup Num2
		{
			get
			{
				return num2_;
			}
			set
			{
				num2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessNumGroup Num3
		{
			get
			{
				return num3_;
			}
			set
			{
				num3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessNumGroup Num4
		{
			get
			{
				return num4_;
			}
			set
			{
				num4_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessInfo()
		{
			featureIds_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public CChessInfo(CChessInfo other)
		{
			int num = 12;
			CChessInfo cChessInfo5 = default;
			CChessInfo cChessInfo10 = default;
			CChessInfo cChessInfo3 = default;
			CChessInfo cChessInfo8 = default;
			CChessInfo cChessInfo11 = default;
			object obj7 = default;
			CChessInfo cChessInfo7 = default;
			object obj5 = default;
			CChessInfo cChessInfo2 = default;
			object obj2 = default;
			CChessInfo cChessInfo = default;
			object obj = default;
			while (true)
			{
				CChessInfo cChessInfo4;
				object obj3;
				CChessInfo cChessInfo9;
				object obj6;
				CChessInfo cChessInfo6;
				object obj4;
				CChessInfo cChessInfo12;
				object obj8;
				switch (num)
				{
				case 1:
					cChessInfo4 = cChessInfo5;
					obj3 = ((Cfg.Board.ChessNumGroup)(other.num1_)).Clone();
					goto IL_0152;
				case 11:
					cChessInfo4 = cChessInfo5;
					obj3 = null;
					goto IL_0152;
				case 4:
					cChessInfo9 = cChessInfo10;
					obj6 = ((Cfg.Board.ChessNumGroup)(other.num3_)).Clone();
					goto IL_01a2;
				case 2:
					cChessInfo6 = cChessInfo3;
					obj4 = null;
					goto IL_01cb;
				case 5:
					cChessInfo12 = cChessInfo8;
					obj8 = ((Cfg.Board.ChessNumGroup)(other.num2_)).Clone();
					goto IL_0179;
				case 7:
					cChessInfo12 = cChessInfo8;
					obj8 = null;
					goto IL_0179;
				case 6:
					cChessInfo9 = cChessInfo10;
					obj6 = null;
					goto IL_01a2;
				case 8:
					cChessInfo11.num2_ = (ChessNumGroup)obj7;
					if (other.num3_ == null)
					{
						cChessInfo10 = this;
						num = 6;
					}
					else
					{
						cChessInfo10 = this;
						num = 4;
					}
					continue;
				case 3:
					cChessInfo7.num1_ = (ChessNumGroup)obj5;
					if (other.num2_ == null)
					{
						cChessInfo8 = this;
						num = 7;
					}
					else
					{
						cChessInfo8 = this;
						num = 5;
					}
					continue;
				case 0:
					cChessInfo6 = cChessInfo3;
					obj4 = ((Cfg.Board.ChessNumGroup)(other.num4_)).Clone();
					goto IL_01cb;
				case 9:
					cChessInfo2.num3_ = (ChessNumGroup)obj2;
					if (other.num4_ == null)
					{
						cChessInfo3 = this;
						num = 2;
					}
					else
					{
						cChessInfo3 = this;
						num = 0;
					}
					continue;
				case 10:
					{
						cChessInfo.num4_ = (ChessNumGroup)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0152:
					obj5 = obj3;
					cChessInfo7 = cChessInfo4;
					num = 3;
					continue;
					IL_01a2:
					obj2 = obj6;
					cChessInfo2 = cChessInfo9;
					num = 9;
					continue;
					IL_0179:
					obj7 = obj8;
					cChessInfo11 = cChessInfo12;
					num = 8;
					continue;
					IL_01cb:
					obj = obj4;
					cChessInfo = cChessInfo6;
					num = 10;
					continue;
				}
				this..ctor();
				featureIds_ = ((RepeatedField<int>)(other.featureIds_)).Clone();
				if (other.num1_ == null)
				{
					cChessInfo5 = this;
					num = 11;
				}
				else
				{
					cChessInfo5 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public CChessInfo Clone()
		{
			return new CChessInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessInfo)(this)).Equals((Cfg.Board.CChessInfo)(other as CChessInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessInfo other)
		{
			int num = ((other != null) ? 4 : 13);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<int>)(featureIds_)).Equals((RepeatedField<int>)(other.featureIds_))) ? 3 : 9);
					break;
				case 7:
					return (byte)(0) != 0;
				case 12:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (object.Equals(((Cfg.Board.CChessInfo)(this)).Num3, ((Cfg.Board.CChessInfo)(other)).Num3) ? 6 : 0);
					break;
				case 6:
					num = ((!object.Equals(((Cfg.Board.CChessInfo)(this)).Num4, ((Cfg.Board.CChessInfo)(other)).Num4)) ? 7 : 2);
					break;
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((Cfg.Board.CChessInfo)(this)).Num1, ((Cfg.Board.CChessInfo)(other)).Num1)) ? 11 : 5);
					break;
				case 5:
					num = ((!object.Equals(((Cfg.Board.CChessInfo)(this)).Num2, ((Cfg.Board.CChessInfo)(other)).Num2)) ? 10 : 8);
					break;
				case 4:
					num = ((other == this) ? 12 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessInfo)(this)).Num1.GetHashCode()));
					goto IL_0084;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessInfo)(this)).Num2.GetHashCode()));
					goto IL_0165;
				case 6:
					if (num2_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0165;
				default:
					num2 = 1;
					num2 ^= featureIds_.GetHashCode();
					if (num1_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0084;
				case 4:
					num2 ^= ((Cfg.Board.CChessInfo)(this)).Num4.GetHashCode();
					goto IL_008f;
				case 3:
					if (num4_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_008f;
				case 0:
					num2 ^= ((Cfg.Board.CChessInfo)(this)).Num3.GetHashCode();
					goto IL_007c;
				case 8:
					if (num3_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0165:
					num = 8;
					continue;
					IL_007c:
					num = 3;
					continue;
					IL_008f:
					num = 2;
					continue;
					IL_0084:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_1408_default;
			__obf_state_1408_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num1));
				goto IL_003e;
			__obf_state_1408_default:
				((RepeatedField<int>)(featureIds_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_featureIds_codec));
				if (num1_ != null)
				{
					goto __obf_state_1408_6;
				}
				goto IL_003e;
			__obf_state_1408_8:
				if (num3_ != null)
				{
					goto __obf_state_1408_0;
				}
				goto IL_0099;
			__obf_state_1408_3:
				if (num2_ != null)
				{
					goto __obf_state_1408_9;
				}
				goto IL_019e;
			__obf_state_1408_1:
				if (num4_ != null)
				{
					goto __obf_state_1408_2;
				}
				goto IL_0104;
			__obf_state_1408_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num2));
				goto IL_019e;
			__obf_state_1408_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1408_7;
				}
				return;
			__obf_state_1408_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num4));
				goto IL_0104;
			__obf_state_1408_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num3));
				goto IL_0099;
			__obf_state_1408_7:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0099:
				goto __obf_state_1408_1;
			IL_0104:
				goto __obf_state_1408_4;
			IL_003e:
				goto __obf_state_1408_3;
			IL_019e:
				goto __obf_state_1408_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num4_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_00e9;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Board.CChessInfo)(this)).Num3))));
					goto IL_01c8;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(featureIds_)).CalculateSize((FieldCodec<int>)(_repeated_featureIds_codec));
					if (num1_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0046;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Board.CChessInfo)(this)).Num2))));
					goto IL_01d3;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Board.CChessInfo)(this)).Num1))));
					goto IL_0046;
				case 1:
					if (num3_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_01c8;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Board.CChessInfo)(this)).Num4))));
					goto IL_00e9;
				case 8:
					{
						if (num2_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_01d3;
					}
					IL_00e9:
					num = 5;
					continue;
					IL_01d3:
					num = 1;
					continue;
					IL_0046:
					num = 8;
					continue;
					IL_01c8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1409_default;
			__obf_state_1409_default:
				((RepeatedField<int>)(featureIds_)).Add((IEnumerable<int>)(other.featureIds_));
				if (other.num1_ != null)
				{
					goto __obf_state_1409_10;
				}
				goto IL_0130;
			__obf_state_1409_1:
				((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(this)).Num2)).MergeFrom((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(other)).Num2));
				goto IL_01ca;
			__obf_state_1409_8:
				if (other.num2_ != null)
				{
					goto __obf_state_1409_9;
				}
				goto IL_01ca;
			__obf_state_1409_11:
				if (num4_ == null)
				{
					goto __obf_state_1409_7;
				}
				goto IL_025e;
			__obf_state_1409_14:
				if (num3_ == null)
				{
					goto __obf_state_1409_12;
				}
				goto IL_00ed;
			__obf_state_1409_2:
				((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(this)).Num1)).MergeFrom((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(other)).Num1));
				goto IL_0130;
			__obf_state_1409_13:
				((Cfg.Board.CChessInfo)(this)).Num1 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
				goto IL_0248;
			__obf_state_1409_10:
				if (num1_ == null)
				{
					goto __obf_state_1409_13;
				}
				goto IL_0248;
			__obf_state_1409_4:
				if (other.num3_ != null)
				{
					goto __obf_state_1409_14;
				}
				goto IL_0188;
			__obf_state_1409_15:
				((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(this)).Num3)).MergeFrom((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(other)).Num3));
				goto IL_0188;
			__obf_state_1409_5:
				((Cfg.Board.CChessInfo)(this)).Num2 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
				goto IL_00a2;
			__obf_state_1409_0:
				((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(this)).Num4)).MergeFrom((Cfg.Board.ChessNumGroup)(((Cfg.Board.CChessInfo)(other)).Num4));
				goto IL_0228;
			__obf_state_1409_9:
				if (num2_ == null)
				{
					goto __obf_state_1409_5;
				}
				goto IL_00a2;
			__obf_state_1409_12:
				((Cfg.Board.CChessInfo)(this)).Num3 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
				goto IL_00ed;
			__obf_state_1409_3:
				if (other.num4_ != null)
				{
					goto __obf_state_1409_11;
				}
				goto IL_0228;
			__obf_state_1409_7:
				((Cfg.Board.CChessInfo)(this)).Num4 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
				goto IL_025e;
			__obf_state_1409_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_025e:
				goto __obf_state_1409_0;
			IL_0228:
				goto __obf_state_1409_6;
			IL_00a2:
				goto __obf_state_1409_1;
			IL_0130:
				goto __obf_state_1409_8;
			IL_0188:
				goto __obf_state_1409_3;
			IL_0248:
				goto __obf_state_1409_2;
			IL_01ca:
				goto __obf_state_1409_4;
			IL_00ed:
				goto __obf_state_1409_15;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 17;
				while (true)
				{
					switch (num)
					{
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num1));
						break;
					case 8:
						if (num2 != (uint)18)
						{
							goto IL_0302;
						}
						num = 15;
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num4));
						break;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 16:
						if (num2 != (uint)(42))
						{
							goto IL_0302;
						}
						num = 12;
						continue;
					case 21:
						((RepeatedField<int>)(featureIds_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_featureIds_codec));
						break;
					case 9:
						((Cfg.Board.CChessInfo)(this)).Num4 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
						goto IL_02c1;
					case 19:
						if (num3_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_0182;
					case 15:
						if (num1_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_0104;
					case 11:
						if (num2 != (uint)8)
						{
							num = 6;
							continue;
						}
						goto IL_0091;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num2));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)(26)) ? 2 : 4);
						continue;
					case 18:
						((Cfg.Board.CChessInfo)(this)).Num3 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
						goto IL_0182;
					case 13:
						((Cfg.Board.CChessInfo)(this)).Num1 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
						goto IL_0104;
					case 14:
						((Cfg.Board.CChessInfo)(this)).Num2 = (Cfg.Board.ChessNumGroup)(new ChessNumGroup());
						goto IL_01d0;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((Cfg.Board.CChessInfo)(this)).Num3));
						break;
					default:
						num = ((num2 <= (uint)18) ? 11 : 5);
						continue;
					case 6:
						if (num2 != (uint)(10))
						{
							num = 8;
							continue;
						}
						goto IL_0091;
					case 2:
						if (num2_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_01d0;
					case 4:
						num = ((num2 == (uint)34) ? 19 : 16);
						continue;
					case 12:
						{
							if (num4_ == null)
							{
								num = 9;
								continue;
							}
							goto IL_02c1;
						}
						IL_0182:
						num = 3;
						continue;
						IL_02c1:
						num = 10;
						continue;
						IL_01d0:
						num = 0;
						continue;
						IL_0302:
						num = 7;
						continue;
						IL_0091:
						num = 21;
						continue;
						IL_0104:
						num = 20;
						continue;
					}
					break;
				}
			}
		}
	}
}
