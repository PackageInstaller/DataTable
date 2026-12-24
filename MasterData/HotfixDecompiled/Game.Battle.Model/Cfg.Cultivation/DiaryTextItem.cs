namespace Cfg.Cultivation
{
	public sealed class DiaryTextItem : IMessage<DiaryTextItem>, IMessage, IEquatable<DiaryTextItem>, IDeepCloneable<DiaryTextItem>, IBufferMessage
	{
		private static readonly MessageParser<DiaryTextItem> _parser = new MessageParser<DiaryTextItem>(() => new DiaryTextItem());

		private UnknownFieldSet _unknownFields;

		public const int TextIDFieldNumber = 1;

		private int textID_;

		public const int WeightFieldNumber = 2;

		private int weight_;

		[DebuggerNonUserCode]
		public static MessageParser<DiaryTextItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Add((982239153), (-982239091))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DiaryTextItem.Descriptor;

		[DebuggerNonUserCode]
		public int TextID
		{
			get
			{
				return textID_;
			}
			set
			{
				textID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Weight
		{
			get
			{
				return weight_;
			}
			set
			{
				weight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DiaryTextItem()
		{
		}

		[DebuggerNonUserCode]
		public DiaryTextItem(DiaryTextItem other)
			: this()
		{
			textID_ = other.textID_;
			weight_ = other.weight_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DiaryTextItem Clone()
		{
			return new DiaryTextItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DiaryTextItem)(this)).Equals((DiaryTextItem)(other as DiaryTextItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(DiaryTextItem other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((DiaryTextItem)(this)).TextID != ((DiaryTextItem)(other)).TextID) ? 4 : 2);
					break;
				case 5:
					num = ((other != this) ? 0 : 6);
					break;
				case 2:
					num = ((((DiaryTextItem)(this)).Weight != ((DiaryTextItem)(other)).Weight) ? 7 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					num2 ^= ((DiaryTextItem)(this)).Weight.GetHashCode();
					goto IL_006f;
				case 5:
					if (((DiaryTextItem)(this)).Weight != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006f;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((DiaryTextItem)(this)).TextID.GetHashCode();
					goto IL_0077;
				default:
					{
						num2 = 1;
						if (((DiaryTextItem)(this)).TextID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0077;
					}
					IL_006f:
					num = 0;
					continue;
					IL_0077:
					num = 5;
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
						goto __obf_state_1019_default;
			__obf_state_1019_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DiaryTextItem)(this)).Weight));
				goto IL_007e;
			__obf_state_1019_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1019_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1019_2;
				}
				return;
			__obf_state_1019_default:
				if (((DiaryTextItem)(this)).TextID != 0)
				{
					goto __obf_state_1019_3;
				}
				goto IL_00d7;
			__obf_state_1019_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DiaryTextItem)(this)).TextID));
				goto IL_00d7;
			__obf_state_1019_5:
				{
					if (((DiaryTextItem)(this)).Weight != 0)
					{
						goto __obf_state_1019_1;
					}
					goto IL_007e;
				}
			IL_00d7:
				goto __obf_state_1019_5;
			IL_007e:
				goto __obf_state_1019_0;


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
				default:
					num2 = 0;
					if (((DiaryTextItem)(this)).TextID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DiaryTextItem)(this)).TextID));
					goto IL_008c;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DiaryTextItem)(this)).Weight));
					goto IL_005e;
				case 0:
					if (((DiaryTextItem)(this)).Weight != 0)
					{
						num = 4;
						continue;
					}
					goto IL_005e;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_005e:
					num = 1;
					continue;
					IL_008c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DiaryTextItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1020_default;
			__obf_state_1020_4:
				((DiaryTextItem)(this)).Weight = (((DiaryTextItem)(other)).Weight);
				goto IL_0027;
			__obf_state_1020_0:
				if (((DiaryTextItem)(other)).Weight != 0)
				{
					goto __obf_state_1020_4;
				}
				goto IL_0027;
			__obf_state_1020_1:
				((DiaryTextItem)(this)).TextID = (((DiaryTextItem)(other)).TextID);
				goto IL_0096;
			__obf_state_1020_default:
				if (((DiaryTextItem)(other)).TextID != 0)
				{
					goto __obf_state_1020_1;
				}
				goto IL_0096;
			__obf_state_1020_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0096:
				goto __obf_state_1020_0;
			IL_0027:
				goto __obf_state_1020_2;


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
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((DiaryTextItem)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						((DiaryTextItem)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
