namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptAchievementPreviewMsg : IMessage<ZoneCultivateScriptAchievementPreviewMsg>, IMessage, IEquatable<ZoneCultivateScriptAchievementPreviewMsg>, IDeepCloneable<ZoneCultivateScriptAchievementPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptAchievementPreviewMsg> _parser = new MessageParser<ZoneCultivateScriptAchievementPreviewMsg>(() => new ZoneCultivateScriptAchievementPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int AchievementIdFieldNumber = 1;

		private int achievementId_;

		public const int CompleteTsFieldNumber = 2;

		private int completeTs_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptAchievementPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Add((-2075063251), (2075063373))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptAchievementPreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public int AchievementId
		{
			get
			{
				return achievementId_;
			}
			set
			{
				achievementId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompleteTs
		{
			get
			{
				return completeTs_;
			}
			set
			{
				completeTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptAchievementPreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptAchievementPreviewMsg(ZoneCultivateScriptAchievementPreviewMsg other)
			: this()
		{
			achievementId_ = other.achievementId_;
			completeTs_ = other.completeTs_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptAchievementPreviewMsg Clone()
		{
			return new ZoneCultivateScriptAchievementPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptAchievementPreviewMsg)(this)).Equals((ZoneCultivateScriptAchievementPreviewMsg)(other as ZoneCultivateScriptAchievementPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptAchievementPreviewMsg other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId == ((ZoneCultivateScriptAchievementPreviewMsg)(other)).AchievementId) ? 5 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs != ((ZoneCultivateScriptAchievementPreviewMsg)(other)).CompleteTs) ? 7 : 2);
					break;
				case 2:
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
					if (((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0085;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs.GetHashCode();
					goto IL_0085;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId.GetHashCode()));
						goto IL_0026;
					}
					IL_0026:
					num = 3;
					continue;
					IL_0085:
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
						goto __obf_state_787_default;
			__obf_state_787_3:
				if (_unknownFields != null)
				{
					goto __obf_state_787_0;
				}
				return;
			__obf_state_787_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_787_default:
				if (((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId != 0)
				{
					goto __obf_state_787_5;
				}
				goto IL_0054;
			__obf_state_787_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs));
				goto IL_006b;
			__obf_state_787_4:
				if (((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs != 0)
				{
					goto __obf_state_787_2;
				}
				goto IL_006b;
			__obf_state_787_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId));
					goto IL_0054;
				}
			IL_006b:
				goto __obf_state_787_3;
			IL_0054:
				goto __obf_state_787_4;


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
					if (((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId));
					goto IL_0029;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0029;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs));
						goto IL_0061;
					}
					IL_0061:
					num = 0;
					continue;
					IL_0029:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptAchievementPreviewMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_788_default;
			__obf_state_788_default:
				if (((ZoneCultivateScriptAchievementPreviewMsg)(other)).AchievementId != 0)
				{
					goto __obf_state_788_4;
				}
				goto IL_002f;
			__obf_state_788_4:
				((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId = (((ZoneCultivateScriptAchievementPreviewMsg)(other)).AchievementId);
				goto IL_002f;
			__obf_state_788_0:
				((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs = (((ZoneCultivateScriptAchievementPreviewMsg)(other)).CompleteTs);
				goto IL_0087;
			__obf_state_788_2:
				if (((ZoneCultivateScriptAchievementPreviewMsg)(other)).CompleteTs != 0)
				{
					goto __obf_state_788_0;
				}
				goto IL_0087;
			__obf_state_788_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002f:
				goto __obf_state_788_2;
			IL_0087:
				goto __obf_state_788_1;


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
						num = 1;
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 5 : 4);
						continue;
					case 0:
						((ZoneCultivateScriptAchievementPreviewMsg)(this)).AchievementId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateScriptAchievementPreviewMsg)(this)).CompleteTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
