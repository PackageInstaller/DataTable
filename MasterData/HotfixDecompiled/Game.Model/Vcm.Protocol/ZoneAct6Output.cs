namespace Vcm.Protocol
{
	public sealed class ZoneAct6Output : IMessage<ZoneAct6Output>, IMessage, IEquatable<ZoneAct6Output>, IDeepCloneable<ZoneAct6Output>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct6Output> _parser = new MessageParser<ZoneAct6Output>(() => new ZoneAct6Output());

		private UnknownFieldSet _unknownFields;

		public const int VideoKeyInfoFieldNumber = 1;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct6Output> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct6Output.Descriptor;

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Output()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct6Output(ZoneAct6Output other)
		{
			int num = 3;
			ZoneAct6Output zoneAct6Output3 = default;
			ZoneAct6Output zoneAct6Output = default;
			object obj = default;
			while (true)
			{
				ZoneAct6Output zoneAct6Output2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneAct6Output2 = zoneAct6Output3;
					obj2 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneAct6Output2 = zoneAct6Output3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						zoneAct6Output.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneAct6Output = zoneAct6Output2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.videoKeyInfo_ == null)
				{
					zoneAct6Output3 = this;
					num = 1;
				}
				else
				{
					zoneAct6Output3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct6Output Clone()
		{
			return new ZoneAct6Output(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct6Output)(this)).Equals((ZoneAct6Output)(other as ZoneAct6Output));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct6Output other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (object.Equals(((ZoneAct6Output)(this)).VideoKeyInfo, ((ZoneAct6Output)(other)).VideoKeyInfo) ? 1 : 0);
					break;
				case 4:
					num = ((other == this) ? 2 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((ZoneAct6Output)(this)).VideoKeyInfo.GetHashCode();
					goto IL_0090;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (videoKeyInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0090;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0090:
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
						goto __obf_state_400_default;
			__obf_state_400_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_400_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct6Output)(this)).VideoKeyInfo));
				goto IL_008b;
			__obf_state_400_default:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_400_3;
				}
				goto IL_008b;
			__obf_state_400_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_400_1;
					}
					return;
				}
			IL_008b:
				goto __obf_state_400_0;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (videoKeyInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_005b;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct6Output)(this)).VideoKeyInfo));
						goto IL_005b;
					}
					IL_005b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct6Output other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_401_default;
			__obf_state_401_1:
				((VideoSecretKeyInfoMsg)(((ZoneAct6Output)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneAct6Output)(other)).VideoKeyInfo));
				goto IL_008a;
			__obf_state_401_2:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_401_3;
				}
				goto IL_0055;
			__obf_state_401_default:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_401_2;
				}
				goto IL_008a;
			__obf_state_401_3:
				((ZoneAct6Output)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0055;
			__obf_state_401_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008a:
				goto __obf_state_401_0;
			IL_0055:
				goto __obf_state_401_1;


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
					case 0:
						if (videoKeyInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0083;
					case 1:
						((ZoneAct6Output)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0083;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct6Output)(this)).VideoKeyInfo));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 != (uint)(10)) ? 5 : 0);
							continue;
						}
						IL_0083:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
