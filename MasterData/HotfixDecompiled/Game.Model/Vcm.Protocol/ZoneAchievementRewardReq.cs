namespace Vcm.Protocol
{
	public sealed class ZoneAchievementRewardReq : IMessage<ZoneAchievementRewardReq>, IMessage, IEquatable<ZoneAchievementRewardReq>, IDeepCloneable<ZoneAchievementRewardReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAchievementRewardReq> _parser = new MessageParser<ZoneAchievementRewardReq>(() => new ZoneAchievementRewardReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int IdFieldNumber = 2;

		private int id_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAchievementRewardReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAchievementReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAchievementRewardReq.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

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
		public ZoneAchievementRewardReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAchievementRewardReq(ZoneAchievementRewardReq other)
			: this()
		{
			type_ = other.type_;
			id_ = other.id_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAchievementRewardReq Clone()
		{
			return new ZoneAchievementRewardReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAchievementRewardReq)(this)).Equals((ZoneAchievementRewardReq)(other as ZoneAchievementRewardReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAchievementRewardReq other)
		{
			int num = ((other != null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((ZoneAchievementRewardReq)(this)).Id != ((ZoneAchievementRewardReq)(other)).Id) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 2 : 5);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneAchievementRewardReq)(this)).Type != ((ZoneAchievementRewardReq)(other)).Type) ? 7 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					if (((ZoneAchievementRewardReq)(this)).Id != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneAchievementRewardReq)(this)).Type != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0079;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneAchievementRewardReq)(this)).Id.GetHashCode()));
					goto IL_0081;
				case 2:
					num2 ^= ((ZoneAchievementRewardReq)(this)).Type.GetHashCode();
					goto IL_0079;
				case 5:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0081:
					num = 3;
					continue;
					IL_0079:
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
						goto __obf_state_332_default;
			__obf_state_332_4:
				if (((ZoneAchievementRewardReq)(this)).Id != 0)
				{
					goto __obf_state_332_0;
				}
				goto IL_0026;
			__obf_state_332_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_332_default:
				if (((ZoneAchievementRewardReq)(this)).Type != 0)
				{
					goto __obf_state_332_2;
				}
				goto IL_0072;
			__obf_state_332_3:
				if (_unknownFields != null)
				{
					goto __obf_state_332_5;
				}
				return;
			__obf_state_332_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementRewardReq)(this)).Type));
				goto IL_0072;
			__obf_state_332_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAchievementRewardReq)(this)).Id));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_332_3;
			IL_0072:
				goto __obf_state_332_4;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneAchievementRewardReq)(this)).Type != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ac;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAchievementRewardReq)(this)).Type))));
					goto IL_00ac;
				case 3:
					if (((ZoneAchievementRewardReq)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_002e;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAchievementRewardReq)(this)).Id))));
						goto IL_002e;
					}
					IL_00ac:
					num = 3;
					continue;
					IL_002e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAchievementRewardReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_333_default;
			__obf_state_333_1:
				((ZoneAchievementRewardReq)(this)).Type = (((ZoneAchievementRewardReq)(other)).Type);
				goto IL_008c;
			__obf_state_333_3:
				if (((ZoneAchievementRewardReq)(other)).Id != 0)
				{
					goto __obf_state_333_0;
				}
				goto IL_0081;
			__obf_state_333_0:
				((ZoneAchievementRewardReq)(this)).Id = (((ZoneAchievementRewardReq)(other)).Id);
				goto IL_0081;
			__obf_state_333_default:
				if (((ZoneAchievementRewardReq)(other)).Type != 0)
				{
					goto __obf_state_333_1;
				}
				goto IL_008c;
			__obf_state_333_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008c:
				goto __obf_state_333_3;
			IL_0081:
				goto __obf_state_333_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneAchievementRewardReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneAchievementRewardReq)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
