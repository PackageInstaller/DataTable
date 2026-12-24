namespace Cfg.Script
{
	public sealed class CT_CheckPuppetShowState : IMessage<CT_CheckPuppetShowState>, IMessage, IEquatable<CT_CheckPuppetShowState>, IDeepCloneable<CT_CheckPuppetShowState>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckPuppetShowState> _parser = new MessageParser<CT_CheckPuppetShowState>(() => new CT_CheckPuppetShowState());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int KeyFieldNumber = 2;

		private string key_ = "";

		public const int BShowFieldNumber = 3;

		private bool bShow_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckPuppetShowState> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckPuppetShowState.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Key
		{
			get
			{
				return key_;
			}
			set
			{
				key_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool BShow
		{
			get
			{
				return bShow_;
			}
			set
			{
				bShow_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckPuppetShowState()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckPuppetShowState(CT_CheckPuppetShowState other)
			: this()
		{
			invert_ = other.invert_;
			key_ = other.key_;
			bShow_ = other.bShow_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckPuppetShowState Clone()
		{
			return new CT_CheckPuppetShowState(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckPuppetShowState)(this)).Equals((Cfg.Script.CT_CheckPuppetShowState)(other as CT_CheckPuppetShowState));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckPuppetShowState other)
		{
			int num = ((other == null) ? 2 : 8);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Script.CT_CheckPuppetShowState)(this)).Key != ((Cfg.Script.CT_CheckPuppetShowState)(other)).Key) ? 6 : 0);
					break;
				case 8:
					num = ((other == this) ? 5 : 7);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert == ((Cfg.Script.CT_CheckPuppetShowState)(other)).Invert) ? 3 : 4);
					break;
				case 0:
					num = ((((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow == ((Cfg.Script.CT_CheckPuppetShowState)(other)).BShow) ? 9 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow)
					{
						num = 7;
						continue;
					}
					goto IL_00f6;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow.GetHashCode();
					goto IL_00f6;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckPuppetShowState)(this)).Key.GetHashCode()));
					goto IL_00a4;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Script.CT_CheckPuppetShowState)(this)).Key.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a4;
				case 3:
					num2 ^= ((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert.GetHashCode();
					goto IL_0053;
				default:
					{
						num2 = 1;
						if (((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert)
						{
							num = 3;
							continue;
						}
						goto IL_0053;
					}
					IL_0053:
					num = 6;
					continue;
					IL_00f6:
					num = 5;
					continue;
					IL_00a4:
					num = 0;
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
						goto __obf_state_543_default;
			__obf_state_543_3:
				if (_unknownFields != null)
				{
					goto __obf_state_543_2;
				}
				return;
			__obf_state_543_6:
				if (((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow)
				{
					goto __obf_state_543_7;
				}
				goto IL_0074;
			__obf_state_543_default:
				if (((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert)
				{
					goto __obf_state_543_4;
				}
				goto IL_0055;
			__obf_state_543_0:
				if (((Cfg.Script.CT_CheckPuppetShowState)(this)).Key.Length != 0)
				{
					goto __obf_state_543_1;
				}
				goto IL_00fe;
			__obf_state_543_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Script.CT_CheckPuppetShowState)(this)).Key));
				goto IL_00fe;
			__obf_state_543_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_543_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0055;
			__obf_state_543_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0074;
				}
			IL_00fe:
				goto __obf_state_543_6;
			IL_0074:
				goto __obf_state_543_3;
			IL_0055:
				goto __obf_state_543_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert)
					{
						num = 7;
						continue;
					}
					goto IL_0083;
				case 4:
					num2 += 2;
					goto IL_0069;
				case 7:
					num2 += 2;
					goto IL_0083;
				case 5:
					if (((Cfg.Script.CT_CheckPuppetShowState)(this)).Key.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 2:
					if (((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow)
					{
						num = 4;
						continue;
					}
					goto IL_0069;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Script.CT_CheckPuppetShowState)(this)).Key));
						goto IL_0071;
					}
					IL_0083:
					num = 5;
					continue;
					IL_0071:
					num = 2;
					continue;
					IL_0069:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckPuppetShowState other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_544_default;
			__obf_state_544_6:
				((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert = ((((Cfg.Script.CT_CheckPuppetShowState)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0061;
			__obf_state_544_2:
				if (((Cfg.Script.CT_CheckPuppetShowState)(other)).BShow)
				{
					goto __obf_state_544_0;
				}
				goto IL_0094;
			__obf_state_544_0:
				((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow = ((((Cfg.Script.CT_CheckPuppetShowState)(other)).BShow ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0094;
			__obf_state_544_3:
				((Cfg.Script.CT_CheckPuppetShowState)(this)).Key = (string)(((Cfg.Script.CT_CheckPuppetShowState)(other)).Key);
				goto IL_009f;
			__obf_state_544_default:
				if (((Cfg.Script.CT_CheckPuppetShowState)(other)).Invert)
				{
					goto __obf_state_544_6;
				}
				goto IL_0061;
			__obf_state_544_5:
				if (((Cfg.Script.CT_CheckPuppetShowState)(other)).Key.Length != 0)
				{
					goto __obf_state_544_3;
				}
				goto IL_009f;
			__obf_state_544_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0094:
				goto __obf_state_544_4;
			IL_009f:
				goto __obf_state_544_2;
			IL_0061:
				goto __obf_state_544_5;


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
					default:
						num = ((num2 != (uint)8) ? 3 : 4);
						continue;
					case 5:
						((Cfg.Script.CT_CheckPuppetShowState)(this)).BShow = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 7);
						continue;
					case 1:
						((Cfg.Script.CT_CheckPuppetShowState)(this)).Key = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((Cfg.Script.CT_CheckPuppetShowState)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)18) ? 6 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
