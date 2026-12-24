namespace Vcm.Protocol
{
	public sealed class ZoneVtuberSetStoryInfoReq : IMessage<ZoneVtuberSetStoryInfoReq>, IMessage, IEquatable<ZoneVtuberSetStoryInfoReq>, IDeepCloneable<ZoneVtuberSetStoryInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneVtuberSetStoryInfoReq> _parser = new MessageParser<ZoneVtuberSetStoryInfoReq>(() => new ZoneVtuberSetStoryInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int StoryIdFieldNumber = 2;

		private int storyId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneVtuberSetStoryInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleVtuberReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneVtuberSetStoryInfoReq.Descriptor;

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
		public ZoneVtuberSetStoryInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetStoryInfoReq(ZoneVtuberSetStoryInfoReq other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			storyId_ = other.storyId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneVtuberSetStoryInfoReq Clone()
		{
			return new ZoneVtuberSetStoryInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneVtuberSetStoryInfoReq)(this)).Equals((ZoneVtuberSetStoryInfoReq)(other as ZoneVtuberSetStoryInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneVtuberSetStoryInfoReq other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId != ((ZoneVtuberSetStoryInfoReq)(other)).VtuberIpId) ? 1 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneVtuberSetStoryInfoReq)(this)).StoryId != ((ZoneVtuberSetStoryInfoReq)(other)).StoryId) ? 6 : 3);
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
				case 3:
					num2 ^= ((ZoneVtuberSetStoryInfoReq)(this)).StoryId.GetHashCode();
					goto IL_00c5;
				case 1:
					num2 ^= ((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId.GetHashCode();
					goto IL_0046;
				default:
					num2 = 1;
					if (((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((ZoneVtuberSetStoryInfoReq)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c5;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0046:
					num = 5;
					continue;
					IL_00c5:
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
						goto __obf_state_1165_default;
			__obf_state_1165_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1165_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberSetStoryInfoReq)(this)).StoryId));
				goto IL_00b0;
			__obf_state_1165_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1165_4;
				}
				return;
			__obf_state_1165_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId));
				goto IL_00eb;
			__obf_state_1165_default:
				if (((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_1165_2;
				}
				goto IL_00eb;
			__obf_state_1165_1:
				{
					if (((ZoneVtuberSetStoryInfoReq)(this)).StoryId != 0)
					{
						goto __obf_state_1165_3;
					}
					goto IL_00b0;
				}
			IL_00b0:
				goto __obf_state_1165_5;
			IL_00eb:
				goto __obf_state_1165_1;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId))));
					goto IL_0092;
				default:
					num2 = 0;
					if (((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0092;
				case 4:
					if (((ZoneVtuberSetStoryInfoReq)(this)).StoryId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneVtuberSetStoryInfoReq)(this)).StoryId));
						goto IL_0026;
					}
					IL_0026:
					num = 2;
					continue;
					IL_0092:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneVtuberSetStoryInfoReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1166_default;
			__obf_state_1166_0:
				((ZoneVtuberSetStoryInfoReq)(this)).StoryId = (((ZoneVtuberSetStoryInfoReq)(other)).StoryId);
				goto IL_0079;
			__obf_state_1166_1:
				((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId = (((ZoneVtuberSetStoryInfoReq)(other)).VtuberIpId);
				goto IL_0041;
			__obf_state_1166_default:
				if (((ZoneVtuberSetStoryInfoReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_1166_1;
				}
				goto IL_0041;
			__obf_state_1166_3:
				if (((ZoneVtuberSetStoryInfoReq)(other)).StoryId != 0)
				{
					goto __obf_state_1166_0;
				}
				goto IL_0079;
			__obf_state_1166_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_1166_2;
			IL_0041:
				goto __obf_state_1166_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 != (uint)16) ? 4 : 0);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 0:
						((ZoneVtuberSetStoryInfoReq)(this)).StoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneVtuberSetStoryInfoReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
