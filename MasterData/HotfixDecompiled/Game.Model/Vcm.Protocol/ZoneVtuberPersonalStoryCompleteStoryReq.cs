namespace Vcm.Protocol
{
	public sealed class ZoneVtuberPersonalStoryCompleteStoryReq : IMessage<ZoneVtuberPersonalStoryCompleteStoryReq>, IMessage, IEquatable<ZoneVtuberPersonalStoryCompleteStoryReq>, IDeepCloneable<ZoneVtuberPersonalStoryCompleteStoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberPersonalStoryCompleteStoryReq> _parser = new MessageParser<ZoneVtuberPersonalStoryCompleteStoryReq>(() => new ZoneVtuberPersonalStoryCompleteStoryReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int StoryIdFieldNumber = 2;

		private int storyId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberPersonalStoryCompleteStoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberPersonalStoryCompleteStoryReq.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryId
		{
			get
			{
				return storyId_;
			}
			set
			{
				storyId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneVtuberPersonalStoryCompleteStoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberPersonalStoryCompleteStoryReq(ZoneVtuberPersonalStoryCompleteStoryReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			storyId_ = other.storyId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberPersonalStoryCompleteStoryReq Clone()
		{
			return new ZoneVtuberPersonalStoryCompleteStoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).Equals((ZoneVtuberPersonalStoryCompleteStoryReq)(other as ZoneVtuberPersonalStoryCompleteStoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberPersonalStoryCompleteStoryReq other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId != ((ZoneVtuberPersonalStoryCompleteStoryReq)(other)).StoryId) ? 1 : 4);
					break;
				case 0:
					num = ((other != this) ? 6 : 7);
					break;
				case 6:
					num = ((((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId == ((ZoneVtuberPersonalStoryCompleteStoryReq)(other)).VtuberIpId) ? 5 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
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
				case 1:
					if (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0063;
				default:
					num2 = 1;
					if (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0038;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId.GetHashCode()));
					goto IL_0063;
				case 3:
					num2 ^= ((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId.GetHashCode();
					goto IL_0038;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0063:
					num = 4;
					continue;
					IL_0038:
					num = 1;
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
						goto __obf_state_1179_default;
			__obf_state_1179_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId));
				goto IL_00e3;
			__obf_state_1179_1:
				if (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId != 0)
				{
					goto __obf_state_1179_4;
				}
				goto IL_00e3;
			__obf_state_1179_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1179_default:
				if (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1179_3;
				}
				goto IL_0079;
			__obf_state_1179_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId));
				goto IL_0079;
			__obf_state_1179_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1179_2;
					}
					return;
				}
			IL_00e3:
				goto __obf_state_1179_5;
			IL_0079:
				goto __obf_state_1179_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ea;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId));
					goto IL_00df;
				default:
					num2 = 0;
					if (((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00df;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId));
						goto IL_00ea;
					}
					IL_00df:
					num = 4;
					continue;
					IL_00ea:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberPersonalStoryCompleteStoryReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1180_default;
			__obf_state_1180_2:
				((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId = (((ZoneVtuberPersonalStoryCompleteStoryReq)(other)).StoryId);
				goto IL_009b;
			__obf_state_1180_default:
				if (((ZoneVtuberPersonalStoryCompleteStoryReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1180_4;
				}
				goto IL_0079;
			__obf_state_1180_4:
				((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId = (((ZoneVtuberPersonalStoryCompleteStoryReq)(other)).VtuberIpId);
				goto IL_0079;
			__obf_state_1180_0:
				if (((ZoneVtuberPersonalStoryCompleteStoryReq)(other)).StoryId != 0)
				{
					goto __obf_state_1180_2;
				}
				goto IL_009b;
			__obf_state_1180_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_1180_1;
			IL_0079:
				goto __obf_state_1180_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 5:
						((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneVtuberPersonalStoryCompleteStoryReq)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)16) ? 0 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
