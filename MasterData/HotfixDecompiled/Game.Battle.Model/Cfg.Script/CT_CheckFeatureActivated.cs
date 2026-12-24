namespace Cfg.Script
{
	public sealed class CT_CheckFeatureActivated : IMessage<CT_CheckFeatureActivated>, IMessage, IEquatable<CT_CheckFeatureActivated>, IDeepCloneable<CT_CheckFeatureActivated>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckFeatureActivated> _parser = new MessageParser<CT_CheckFeatureActivated>(() => new CT_CheckFeatureActivated());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int FeatureIDFieldNumber = 2;

		private int featureID_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckFeatureActivated> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckFeatureActivated.Descriptor;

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
		public int FeatureID
		{
			get
			{
				return featureID_;
			}
			set
			{
				featureID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckFeatureActivated()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckFeatureActivated(CT_CheckFeatureActivated other)
			: this()
		{
			invert_ = other.invert_;
			featureID_ = other.featureID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckFeatureActivated Clone()
		{
			return new CT_CheckFeatureActivated(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckFeatureActivated)(this)).Equals((Cfg.Script.CT_CheckFeatureActivated)(other as CT_CheckFeatureActivated));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckFeatureActivated other)
		{
			int num = ((other == null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID != ((Cfg.Script.CT_CheckFeatureActivated)(other)).FeatureID) ? 5 : 3);
					break;
				case 4:
					num = ((other != this) ? 1 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert != ((Cfg.Script.CT_CheckFeatureActivated)(other)).Invert) ? 0 : 6);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert.GetHashCode();
					goto IL_006f;
				case 3:
					if (((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005f;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID.GetHashCode();
					goto IL_005f;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert)
					{
						num = 4;
						continue;
					}
					goto IL_006f;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_005f:
					num = 0;
					continue;
					IL_006f:
					num = 3;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				default:
					if (((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_006d;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					if (((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID != 0)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_006d;
				case 4:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID));
						break;
					}
					IL_006d:
					num = 3;
					continue;
				}
				num = 2;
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
				case 2:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00db;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_008b;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID));
					goto IL_00db;
				case 0:
					{
						num2 += 2;
						goto IL_008b;
					}
					IL_00db:
					num = 2;
					continue;
					IL_008b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckFeatureActivated other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_550_default;
			__obf_state_550_2:
				((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID = (((Cfg.Script.CT_CheckFeatureActivated)(other)).FeatureID);
				goto IL_0080;
			__obf_state_550_1:
				((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert = ((((Cfg.Script.CT_CheckFeatureActivated)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0093;
			__obf_state_550_default:
				if (((Cfg.Script.CT_CheckFeatureActivated)(other)).Invert)
				{
					goto __obf_state_550_1;
				}
				goto IL_0093;
			__obf_state_550_4:
				if (((Cfg.Script.CT_CheckFeatureActivated)(other)).FeatureID != 0)
				{
					goto __obf_state_550_2;
				}
				goto IL_0080;
			__obf_state_550_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_550_3;
			IL_0093:
				goto __obf_state_550_4;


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
						((Cfg.Script.CT_CheckFeatureActivated)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 4);
						continue;
					case 5:
						((Cfg.Script.CT_CheckFeatureActivated)(this)).FeatureID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
