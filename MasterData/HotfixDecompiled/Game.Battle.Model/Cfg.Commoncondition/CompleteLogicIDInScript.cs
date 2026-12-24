namespace Cfg.Commoncondition
{
	public sealed class CompleteLogicIDInScript : IMessage<CompleteLogicIDInScript>, IMessage, IEquatable<CompleteLogicIDInScript>, IDeepCloneable<CompleteLogicIDInScript>, IBufferMessage
	{
		private static readonly MessageParser<CompleteLogicIDInScript> _parser = new MessageParser<CompleteLogicIDInScript>(() => new CompleteLogicIDInScript());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int MustCompleteFieldNumber = 2;

		private bool mustComplete_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteLogicIDInScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteLogicIDInScript.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool MustComplete
		{
			get
			{
				return mustComplete_;
			}
			set
			{
				mustComplete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CompleteLogicIDInScript()
		{
		}

		[DebuggerNonUserCode]
		public CompleteLogicIDInScript(CompleteLogicIDInScript other)
			: this()
		{
			id_ = other.id_;
			mustComplete_ = other.mustComplete_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteLogicIDInScript Clone()
		{
			return new CompleteLogicIDInScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Equals((Cfg.Commoncondition.CompleteLogicIDInScript)(other as CompleteLogicIDInScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteLogicIDInScript other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id == ((Cfg.Commoncondition.CompleteLogicIDInScript)(other)).Id) ? 0 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 6 : 7);
					break;
				case 7:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete == ((Cfg.Commoncondition.CompleteLogicIDInScript)(other)).MustComplete) ? 3 : 5);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id.GetHashCode();
					goto IL_00a4;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a4;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete)
					{
						num = 5;
						continue;
					}
					goto IL_0099;
				case 5:
					num2 ^= ((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete.GetHashCode();
					goto IL_0099;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00a4:
					num = 4;
					continue;
					IL_0099:
					num = 2;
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
						goto __obf_state_1267_default;
			__obf_state_1267_default:
				if (((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id != 0)
				{
					goto __obf_state_1267_0;
				}
				goto IL_008d;
			__obf_state_1267_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1267_1;
				}
				return;
			__obf_state_1267_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0035;
			__obf_state_1267_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1267_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id));
				goto IL_008d;
			__obf_state_1267_2:
				{
					if (((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete)
					{
						goto __obf_state_1267_5;
					}
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_1267_3;
			IL_008d:
				goto __obf_state_1267_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00bf;
				case 0:
					if (((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete)
					{
						num = 1;
						continue;
					}
					goto IL_00bf;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id))))));
					goto IL_009f;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id != 0)
						{
							num = 2;
							continue;
						}
						goto IL_009f;
					}
					IL_00bf:
					num = 4;
					continue;
					IL_009f:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteLogicIDInScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1268_default;
			__obf_state_1268_2:
				if (((Cfg.Commoncondition.CompleteLogicIDInScript)(other)).MustComplete)
				{
					goto __obf_state_1268_0;
				}
				goto IL_0068;
			__obf_state_1268_1:
				((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id = (((Cfg.Commoncondition.CompleteLogicIDInScript)(other)).Id);
				goto IL_0090;
			__obf_state_1268_default:
				if (((Cfg.Commoncondition.CompleteLogicIDInScript)(other)).Id != 0)
				{
					goto __obf_state_1268_1;
				}
				goto IL_0090;
			__obf_state_1268_0:
				((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete = ((((Cfg.Commoncondition.CompleteLogicIDInScript)(other)).MustComplete ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0068;
			__obf_state_1268_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_1268_4;
			IL_0090:
				goto __obf_state_1268_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 4);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((Cfg.Commoncondition.CompleteLogicIDInScript)(this)).MustComplete = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
