namespace Cfg.Script
{
	public sealed class CT_CheckVkeyInput : IMessage<CT_CheckVkeyInput>, IMessage, IEquatable<CT_CheckVkeyInput>, IDeepCloneable<CT_CheckVkeyInput>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckVkeyInput> _parser = new MessageParser<CT_CheckVkeyInput>(() => new CT_CheckVkeyInput());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int BEnemyFieldNumber = 2;

		private bool bEnemy_;

		public const int VKeyFieldNumber = 3;

		private string vKey_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckVkeyInput> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1358065151), (-1358065105))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckVkeyInput.Descriptor;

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
		public bool BEnemy
		{
			get
			{
				return bEnemy_;
			}
			set
			{
				bEnemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string VKey
		{
			get
			{
				return vKey_;
			}
			set
			{
				vKey_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckVkeyInput()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckVkeyInput(CT_CheckVkeyInput other)
			: this()
		{
			invert_ = other.invert_;
			bEnemy_ = other.bEnemy_;
			vKey_ = other.vKey_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckVkeyInput Clone()
		{
			return new CT_CheckVkeyInput(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckVkeyInput)(this)).Equals((Cfg.Script.CT_CheckVkeyInput)(other as CT_CheckVkeyInput));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckVkeyInput other)
		{
			int num = ((other != null) ? 8 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 9:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((other == this) ? 6 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Script.CT_CheckVkeyInput)(this)).Invert == ((Cfg.Script.CT_CheckVkeyInput)(other)).Invert) ? 5 : 9);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CheckVkeyInput)(this)).VKey != ((Cfg.Script.CT_CheckVkeyInput)(other)).VKey) ? 0 : 2);
					break;
				case 5:
					num = ((((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy == ((Cfg.Script.CT_CheckVkeyInput)(other)).BEnemy) ? 1 : 7);
					break;
				case 2:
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
				case 6:
					num2 ^= ((Cfg.Script.CT_CheckVkeyInput)(this)).VKey.GetHashCode();
					goto IL_0111;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy.GetHashCode();
					goto IL_002e;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckVkeyInput)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_00d6;
				case 7:
					if (((Cfg.Script.CT_CheckVkeyInput)(this)).VKey.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0111;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckVkeyInput)(this)).Invert.GetHashCode();
					goto IL_00d6;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy)
					{
						num = 5;
						continue;
					}
					goto IL_002e;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_002e:
					num = 7;
					continue;
					IL_0111:
					num = 2;
					continue;
					IL_00d6:
					num = 4;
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
						goto __obf_state_541_default;
			__obf_state_541_default:
				if (((Cfg.Script.CT_CheckVkeyInput)(this)).Invert)
				{
					goto __obf_state_541_0;
				}
				goto IL_0120;
			__obf_state_541_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Script.CT_CheckVkeyInput)(this)).VKey));
				goto IL_00a4;
			__obf_state_541_4:
				if (((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy)
				{
					goto __obf_state_541_1;
				}
				goto IL_00ff;
			__obf_state_541_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckVkeyInput)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0120;
			__obf_state_541_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00ff;
			__obf_state_541_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_541_7:
				if (((Cfg.Script.CT_CheckVkeyInput)(this)).VKey.Length != 0)
				{
					goto __obf_state_541_5;
				}
				goto IL_00a4;
			__obf_state_541_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_541_6;
					}
					return;
				}
			IL_00a4:
				goto __obf_state_541_2;
			IL_0120:
				goto __obf_state_541_4;
			IL_00ff:
				goto __obf_state_541_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy)
					{
						num = 1;
						continue;
					}
					goto IL_00ce;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Script.CT_CheckVkeyInput)(this)).VKey));
					goto IL_0031;
				case 5:
					num2 += 2;
					goto IL_00c3;
				case 3:
					if (((Cfg.Script.CT_CheckVkeyInput)(this)).VKey.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0031;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += 2;
					goto IL_00ce;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.CT_CheckVkeyInput)(this)).Invert)
						{
							num = 5;
							continue;
						}
						goto IL_00c3;
					}
					IL_0031:
					num = 2;
					continue;
					IL_00ce:
					num = 3;
					continue;
					IL_00c3:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckVkeyInput other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_542_default;
			__obf_state_542_1:
				((Cfg.Script.CT_CheckVkeyInput)(this)).Invert = ((((Cfg.Script.CT_CheckVkeyInput)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_006f;
			__obf_state_542_4:
				((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy = ((((Cfg.Script.CT_CheckVkeyInput)(other)).BEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00b2;
			__obf_state_542_default:
				if (((Cfg.Script.CT_CheckVkeyInput)(other)).Invert)
				{
					goto __obf_state_542_1;
				}
				goto IL_006f;
			__obf_state_542_6:
				((Cfg.Script.CT_CheckVkeyInput)(this)).VKey = (string)(((Cfg.Script.CT_CheckVkeyInput)(other)).VKey);
				goto IL_00c9;
			__obf_state_542_0:
				if (((Cfg.Script.CT_CheckVkeyInput)(other)).BEnemy)
				{
					goto __obf_state_542_4;
				}
				goto IL_00b2;
			__obf_state_542_2:
				if (((Cfg.Script.CT_CheckVkeyInput)(other)).VKey.Length != 0)
				{
					goto __obf_state_542_6;
				}
				goto IL_00c9;
			__obf_state_542_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b2:
				goto __obf_state_542_2;
			IL_00c9:
				goto __obf_state_542_5;
			IL_006f:
				goto __obf_state_542_0;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 != (uint)16) ? 3 : 1);
						continue;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)8) ? 7 : 5);
						continue;
					case 1:
						((Cfg.Script.CT_CheckVkeyInput)(this)).BEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						((Cfg.Script.CT_CheckVkeyInput)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						num = ((num2 != (uint)(26)) ? 0 : 4);
						continue;
					case 4:
						((Cfg.Script.CT_CheckVkeyInput)(this)).VKey = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
