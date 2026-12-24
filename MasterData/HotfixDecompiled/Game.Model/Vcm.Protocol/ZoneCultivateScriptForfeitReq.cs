namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptForfeitReq : IMessage<ZoneCultivateScriptForfeitReq>, IMessage, IEquatable<ZoneCultivateScriptForfeitReq>, IDeepCloneable<ZoneCultivateScriptForfeitReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptForfeitReq> _parser = new MessageParser<ZoneCultivateScriptForfeitReq>(() => new ZoneCultivateScriptForfeitReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int GiveUpSourceFieldNumber = 2;

		private int giveUpSource_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptForfeitReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[141];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptForfeitReq.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GiveUpSource
		{
			get
			{
				return giveUpSource_;
			}
			set
			{
				giveUpSource_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptForfeitReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptForfeitReq(ZoneCultivateScriptForfeitReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			giveUpSource_ = other.giveUpSource_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptForfeitReq Clone()
		{
			return new ZoneCultivateScriptForfeitReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptForfeitReq)(this)).Equals((ZoneCultivateScriptForfeitReq)(other as ZoneCultivateScriptForfeitReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptForfeitReq other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneCultivateScriptForfeitReq)(this)).ScriptId != ((ZoneCultivateScriptForfeitReq)(other)).ScriptId) ? 0 : 2);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 7);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 2:
					num = ((((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource != ((ZoneCultivateScriptForfeitReq)(other)).GiveUpSource) ? 6 : 3);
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
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateScriptForfeitReq)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 5:
					if (((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource.GetHashCode();
					goto IL_00a2;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateScriptForfeitReq)(this)).ScriptId.GetHashCode()));
						goto IL_00e4;
					}
					IL_00e4:
					num = 5;
					continue;
					IL_00a2:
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
						goto __obf_state_817_default;
			__obf_state_817_0:
				if (((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource != 0)
				{
					goto __obf_state_817_1;
				}
				goto IL_0085;
			__obf_state_817_2:
				if (_unknownFields != null)
				{
					goto __obf_state_817_4;
				}
				return;
			__obf_state_817_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource));
				goto IL_0085;
			__obf_state_817_default:
				if (((ZoneCultivateScriptForfeitReq)(this)).ScriptId != 0)
				{
					goto __obf_state_817_3;
				}
				goto IL_0038;
			__obf_state_817_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_817_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptForfeitReq)(this)).ScriptId));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_817_0;
			IL_0085:
				goto __obf_state_817_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptForfeitReq)(this)).ScriptId));
					goto IL_00f0;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource))));
					goto IL_0029;
				case 2:
					if (((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0029;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateScriptForfeitReq)(this)).ScriptId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00f0;
					}
					IL_0029:
					num = 1;
					continue;
					IL_00f0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptForfeitReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_818_default;
			__obf_state_818_4:
				((ZoneCultivateScriptForfeitReq)(this)).ScriptId = (((ZoneCultivateScriptForfeitReq)(other)).ScriptId);
				goto IL_0079;
			__obf_state_818_1:
				if (((ZoneCultivateScriptForfeitReq)(other)).GiveUpSource != 0)
				{
					goto __obf_state_818_0;
				}
				goto IL_0031;
			__obf_state_818_0:
				((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource = (((ZoneCultivateScriptForfeitReq)(other)).GiveUpSource);
				goto IL_0031;
			__obf_state_818_default:
				if (((ZoneCultivateScriptForfeitReq)(other)).ScriptId != 0)
				{
					goto __obf_state_818_4;
				}
				goto IL_0079;
			__obf_state_818_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_818_1;
			IL_0031:
				goto __obf_state_818_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneCultivateScriptForfeitReq)(this)).GiveUpSource = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneCultivateScriptForfeitReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
