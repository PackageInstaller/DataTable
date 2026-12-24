namespace Cfg.Script
{
	public sealed class CT_OnAir : IMessage<CT_OnAir>, IMessage, IEquatable<CT_OnAir>, IDeepCloneable<CT_OnAir>, IBufferMessage
	{
		private static readonly MessageParser<CT_OnAir> _parser = new MessageParser<CT_OnAir>(() => new CT_OnAir());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int BEnemyFieldNumber = 2;

		private bool bEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_OnAir> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_OnAir.Descriptor;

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
		public CT_OnAir()
		{
		}

		[DebuggerNonUserCode]
		public CT_OnAir(CT_OnAir other)
			: this()
		{
			invert_ = other.invert_;
			bEnemy_ = other.bEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_OnAir Clone()
		{
			return new CT_OnAir(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_OnAir)(this)).Equals((Cfg.Script.CT_OnAir)(other as CT_OnAir));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_OnAir other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Script.CT_OnAir)(this)).Invert == ((Cfg.Script.CT_OnAir)(other)).Invert) ? 6 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Script.CT_OnAir)(this)).BEnemy != ((Cfg.Script.CT_OnAir)(other)).BEnemy) ? 4 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 1 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				case 3:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((Cfg.Script.CT_OnAir)(this)).BEnemy)
					{
						num = 5;
						continue;
					}
					goto IL_008c;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_OnAir)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_005e;
				case 5:
					num2 ^= ((Cfg.Script.CT_OnAir)(this)).BEnemy.GetHashCode();
					goto IL_008c;
				case 0:
					{
						num2 ^= ((Cfg.Script.CT_OnAir)(this)).Invert.GetHashCode();
						goto IL_005e;
					}
					IL_005e:
					num = 3;
					continue;
					IL_008c:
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
						goto __obf_state_502_default;
			__obf_state_502_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_OnAir)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_004e;
			__obf_state_502_default:
				if (((Cfg.Script.CT_OnAir)(this)).Invert)
				{
					goto __obf_state_502_5;
				}
				goto IL_004e;
			__obf_state_502_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_OnAir)(this)).BEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0056;
			__obf_state_502_3:
				if (((Cfg.Script.CT_OnAir)(this)).BEnemy)
				{
					goto __obf_state_502_1;
				}
				goto IL_0056;
			__obf_state_502_0:
				if (_unknownFields != null)
				{
					goto __obf_state_502_4;
				}
				return;
			__obf_state_502_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_004e:
				goto __obf_state_502_3;
			IL_0056:
				goto __obf_state_502_0;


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
				case 3:
					if (((Cfg.Script.CT_OnAir)(this)).BEnemy)
					{
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 5:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0073;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_OnAir)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_0073;
				case 2:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00ab;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00ab:
					num = 0;
					continue;
					IL_0073:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_OnAir other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_503_default;
			__obf_state_503_2:
				((Cfg.Script.CT_OnAir)(this)).BEnemy = ((((Cfg.Script.CT_OnAir)(other)).BEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0080;
			__obf_state_503_3:
				if (((Cfg.Script.CT_OnAir)(other)).BEnemy)
				{
					goto __obf_state_503_2;
				}
				goto IL_0080;
			__obf_state_503_1:
				((Cfg.Script.CT_OnAir)(this)).Invert = ((((Cfg.Script.CT_OnAir)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0068;
			__obf_state_503_default:
				if (((Cfg.Script.CT_OnAir)(other)).Invert)
				{
					goto __obf_state_503_1;
				}
				goto IL_0068;
			__obf_state_503_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_503_3;
			IL_0080:
				goto __obf_state_503_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Script.CT_OnAir)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Script.CT_OnAir)(this)).BEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
