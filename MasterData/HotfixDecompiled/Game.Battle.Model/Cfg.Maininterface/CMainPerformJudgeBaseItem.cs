namespace Cfg.Maininterface
{
	public sealed class CMainPerformJudgeBaseItem : IMessage<CMainPerformJudgeBaseItem>, IMessage, IEquatable<CMainPerformJudgeBaseItem>, IDeepCloneable<CMainPerformJudgeBaseItem>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CIpUnlockJudge = 2,
			CFunsCardJudge = 1,
			CCurActNoneComplete = 3
		}

		private static readonly MessageParser<CMainPerformJudgeBaseItem> _parser = new MessageParser<CMainPerformJudgeBaseItem>(() => new CMainPerformJudgeBaseItem());

		private UnknownFieldSet _unknownFields;

		public const int CIpUnlockJudgeFieldNumber = 2;

		public const int CFunsCardJudgeFieldNumber = 1;

		public const int CCurActNoneCompleteFieldNumber = 3;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CMainPerformJudgeBaseItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMaininterfaceReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Maininterface.CMainPerformJudgeBaseItem.Descriptor;

		[DebuggerNonUserCode]
		public CIpUnlockJudge CIpUnlockJudge
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (CIpUnlockJudge)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem3 = default;
				CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem = default;
				int num2 = default;
				while (true)
				{
					CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem2;
					int num3;
					switch (num)
					{
					case 1:
						cMainPerformJudgeBaseItem2 = cMainPerformJudgeBaseItem3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cMainPerformJudgeBaseItem2 = cMainPerformJudgeBaseItem3;
						num3 = 2;
						goto IL_005b;
					case 0:
						{
							cMainPerformJudgeBaseItem.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cMainPerformJudgeBaseItem = cMainPerformJudgeBaseItem2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cMainPerformJudgeBaseItem3 = this;
						num = 2;
					}
					else
					{
						cMainPerformJudgeBaseItem3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CFunsCardJudge CFunsCardJudge
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 0:
						return (CFunsCardJudge)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem3 = default;
				CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem = default;
				int num2 = default;
				while (true)
				{
					CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem2;
					int num3;
					switch (num)
					{
					case 2:
						cMainPerformJudgeBaseItem2 = cMainPerformJudgeBaseItem3;
						num3 = 1;
						goto IL_006a;
					case 0:
						cMainPerformJudgeBaseItem2 = cMainPerformJudgeBaseItem3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cMainPerformJudgeBaseItem.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cMainPerformJudgeBaseItem = cMainPerformJudgeBaseItem2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cMainPerformJudgeBaseItem3 = this;
						num = 2;
					}
					else
					{
						cMainPerformJudgeBaseItem3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CCurActNoneComplete CCurActNoneComplete
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 0:
						return (CCurActNoneComplete)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem3 = default;
				CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem = default;
				int num2 = default;
				while (true)
				{
					CMainPerformJudgeBaseItem cMainPerformJudgeBaseItem2;
					int num3;
					switch (num)
					{
					case 3:
						cMainPerformJudgeBaseItem2 = cMainPerformJudgeBaseItem3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cMainPerformJudgeBaseItem2 = cMainPerformJudgeBaseItem3;
						num3 = 3;
						goto IL_0064;
					case 1:
						{
							cMainPerformJudgeBaseItem.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cMainPerformJudgeBaseItem = cMainPerformJudgeBaseItem2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cMainPerformJudgeBaseItem3 = this;
						num = 2;
					}
					else
					{
						cMainPerformJudgeBaseItem3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CMainPerformJudgeBaseItem()
		{
		}

		[DebuggerNonUserCode]
		public CMainPerformJudgeBaseItem(CMainPerformJudgeBaseItem other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge = (Cfg.Maininterface.CIpUnlockJudge)(((Cfg.Maininterface.CIpUnlockJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CIpUnlockJudge)).Clone());
					goto IL_00a5;
				case 4:
					((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge = (Cfg.Maininterface.CFunsCardJudge)(((Cfg.Maininterface.CFunsCardJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CFunsCardJudge)).Clone());
					goto IL_00a5;
				case 2:
					((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete = (Cfg.Maininterface.CCurActNoneComplete)(((Cfg.Maininterface.CCurActNoneComplete)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CCurActNoneComplete)).Clone());
					goto IL_00a5;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.None:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.CFunsCardJudge:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.CIpUnlockJudge:
						num = 2;
						goto end_IL_0007;
					}
					goto IL_00a5;
				}
				case 1:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a5:
					num = 1;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CMainPerformJudgeBaseItem Clone()
		{
			return new CMainPerformJudgeBaseItem(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)ExprUtility.Multiply((-1691519837), (0));
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).Equals((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other as CMainPerformJudgeBaseItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMainPerformJudgeBaseItem other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete, ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CCurActNoneComplete)) ? 4 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge, ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CFunsCardJudge)) ? 11 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 5 : 9);
					break;
				case 1:
					num = ((((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).ValueCase == ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).ValueCase) ? 0 : 8);
					break;
				case 5:
					num = ((!object.Equals(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge, ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CIpUnlockJudge)) ? 6 : 10);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 0;
						continue;
					}
					goto IL_0077;
				case 2:
					num2 ^= ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete.GetHashCode();
					goto IL_0067;
				case 3:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 5;
						continue;
					}
					goto IL_00b4;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge.GetHashCode();
					goto IL_00b4;
				case 6:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 0:
					{
						num2 ^= ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge.GetHashCode();
						goto IL_0077;
					}
					IL_0077:
					num = 3;
					continue;
					IL_00b4:
					num = 6;
					continue;
					IL_0067:
					num = 7;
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
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete));
					goto IL_0090;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge));
					break;
				case 3:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 5;
						continue;
					}
					goto IL_0090;
				default:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						continue;
					}
					goto IL_0085;
				case 0:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge));
						goto IL_0085;
					}
					IL_0085:
					num = 3;
					continue;
					IL_0090:
					num = 7;
					continue;
				}
				num = 4;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						continue;
					}
					goto IL_0084;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 5;
						continue;
					}
					goto IL_008f;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete))));
					goto IL_0074;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge))))));
					goto IL_008f;
				case 3:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 2;
						continue;
					}
					goto IL_0074;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge));
						goto IL_0084;
					}
					IL_0084:
					num = 3;
					continue;
					IL_0074:
					num = 0;
					continue;
					IL_008f:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMainPerformJudgeBaseItem other)
		{
			if (other == null)
			{
				return;
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete == null)
					{
						num = 4;
						break;
					}
					goto IL_01ac;
				case 9:
					((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge = (Cfg.Maininterface.CFunsCardJudge)(new CFunsCardJudge());
					goto IL_0042;
				case 6:
					((Cfg.Maininterface.CFunsCardJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge)).MergeFrom((Cfg.Maininterface.CFunsCardJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CFunsCardJudge));
					goto IL_014d;
				case 1:
					if (((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge == null)
					{
						num = 9;
						break;
					}
					goto IL_0042;
				case 8:
					((Cfg.Maininterface.CCurActNoneComplete)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete)).MergeFrom((Cfg.Maininterface.CCurActNoneComplete)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CCurActNoneComplete));
					goto IL_014d;
				case 2:
					if (((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge == null)
					{
						num = 5;
						break;
					}
					goto IL_00a8;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ValueOneofCase.CFunsCardJudge:
						num = 2;
						goto end_IL_000c;
					case ValueOneofCase.CIpUnlockJudge:
						num = 7;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 1;
						goto end_IL_000c;
					}
					goto IL_014d;
				}
				case 10:
					((Cfg.Maininterface.CIpUnlockJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge)).MergeFrom((Cfg.Maininterface.CIpUnlockJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(other)).CIpUnlockJudge));
					goto IL_014d;
				case 4:
					((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete = (Cfg.Maininterface.CCurActNoneComplete)(new CCurActNoneComplete());
					goto IL_01ac;
				case 5:
					((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge = (Cfg.Maininterface.CIpUnlockJudge)(new CIpUnlockJudge());
					goto IL_00a8;
				case 0:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a8:
					num = 10;
					break;
					IL_01ac:
					num = 8;
					break;
					IL_014d:
					num = 0;
					break;
					IL_0042:
					num = 6;
					break;
					end_IL_000c:
					break;
				}
			}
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
			CCurActNoneComplete cCurActNoneComplete = default;
			CFunsCardJudge cFunsCardJudge = default;
			CIpUnlockJudge cIpUnlockJudge = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 7 : 9);
						continue;
					case 1:
						((Cfg.Maininterface.CCurActNoneComplete)(cCurActNoneComplete)).MergeFrom((Cfg.Maininterface.CCurActNoneComplete)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete));
						goto IL_010a;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cFunsCardJudge));
						((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge = (Cfg.Maininterface.CFunsCardJudge)(cFunsCardJudge);
						break;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cIpUnlockJudge));
						((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge = (Cfg.Maininterface.CIpUnlockJudge)(cIpUnlockJudge);
						break;
					case 3:
						num = ((num2 != (uint)18) ? 4 : 8);
						continue;
					case 6:
						cFunsCardJudge = new CFunsCardJudge();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 5;
							continue;
						}
						goto IL_01ad;
					case 8:
						cIpUnlockJudge = new CIpUnlockJudge();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 13;
							continue;
						}
						goto IL_0234;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 5:
						((Cfg.Maininterface.CFunsCardJudge)(cFunsCardJudge)).MergeFrom((Cfg.Maininterface.CFunsCardJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CFunsCardJudge));
						goto IL_01ad;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cCurActNoneComplete));
						((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CCurActNoneComplete = (Cfg.Maininterface.CCurActNoneComplete)(cCurActNoneComplete);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 6);
						continue;
					case 13:
						((Cfg.Maininterface.CIpUnlockJudge)(cIpUnlockJudge)).MergeFrom((Cfg.Maininterface.CIpUnlockJudge)(((Cfg.Maininterface.CMainPerformJudgeBaseItem)(this)).CIpUnlockJudge));
						goto IL_0234;
					case 7:
						cCurActNoneComplete = new CCurActNoneComplete();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 1;
							continue;
						}
						goto IL_010a;
					case 9:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_010a:
						num = 2;
						continue;
						IL_0234:
						num = 10;
						continue;
						IL_01ad:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
