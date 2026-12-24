namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptCellBoxPreviewMsg : IMessage<ZoneCultivateScriptCellBoxPreviewMsg>, IMessage, IEquatable<ZoneCultivateScriptCellBoxPreviewMsg>, IDeepCloneable<ZoneCultivateScriptCellBoxPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptCellBoxPreviewMsg> _parser = new MessageParser<ZoneCultivateScriptCellBoxPreviewMsg>(() => new ZoneCultivateScriptCellBoxPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int CellBoxIdFieldNumber = 1;

		private int cellBoxId_;

		public const int IsUnlockFieldNumber = 2;

		private bool isUnlock_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptCellBoxPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[121];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptCellBoxPreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public int CellBoxId
		{
			get
			{
				return cellBoxId_;
			}
			set
			{
				cellBoxId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsUnlock
		{
			get
			{
				return isUnlock_;
			}
			set
			{
				isUnlock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptCellBoxPreviewMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptCellBoxPreviewMsg(ZoneCultivateScriptCellBoxPreviewMsg other)
			: this()
		{
			cellBoxId_ = other.cellBoxId_;
			isUnlock_ = other.isUnlock_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptCellBoxPreviewMsg Clone()
		{
			return new ZoneCultivateScriptCellBoxPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptCellBoxPreviewMsg)(this)).Equals((ZoneCultivateScriptCellBoxPreviewMsg)(other as ZoneCultivateScriptCellBoxPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptCellBoxPreviewMsg other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId == ((ZoneCultivateScriptCellBoxPreviewMsg)(other)).CellBoxId) ? 0 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 1 : 2);
					break;
				case 0:
					num = ((((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock != ((ZoneCultivateScriptCellBoxPreviewMsg)(other)).IsUnlock) ? 3 : 6);
					break;
				case 6:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= ((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock.GetHashCode();
					goto IL_005a;
				case 5:
					num2 ^= ((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId.GetHashCode();
					goto IL_008a;
				default:
					num2 = 1;
					if (((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_008a;
				case 4:
					{
						if (((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock)
						{
							num = 2;
							continue;
						}
						goto IL_005a;
					}
					IL_008a:
					num = 4;
					continue;
					IL_005a:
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
						goto __obf_state_785_default;
			__obf_state_785_default:
				if (((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId != 0)
				{
					goto __obf_state_785_2;
				}
				goto IL_00b6;
			__obf_state_785_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId));
				goto IL_00b6;
			__obf_state_785_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_785_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00c1;
			__obf_state_785_3:
				if (_unknownFields != null)
				{
					goto __obf_state_785_5;
				}
				return;
			__obf_state_785_0:
				{
					if (((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock)
					{
						goto __obf_state_785_1;
					}
					goto IL_00c1;
				}
			IL_00b6:
				goto __obf_state_785_0;
			IL_00c1:
				goto __obf_state_785_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId))))));
					goto IL_00ad;
				case 4:
					if (((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock)
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 2:
					num2 += 2;
					goto IL_0097;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00ad;
					}
					IL_00ad:
					num = 4;
					continue;
					IL_0097:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptCellBoxPreviewMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_786_default;
			__obf_state_786_3:
				if (((ZoneCultivateScriptCellBoxPreviewMsg)(other)).IsUnlock)
				{
					goto __obf_state_786_0;
				}
				goto IL_0086;
			__obf_state_786_0:
				((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock = ((((ZoneCultivateScriptCellBoxPreviewMsg)(other)).IsUnlock ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0086;
			__obf_state_786_4:
				((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId = (((ZoneCultivateScriptCellBoxPreviewMsg)(other)).CellBoxId);
				goto IL_006f;
			__obf_state_786_default:
				if (((ZoneCultivateScriptCellBoxPreviewMsg)(other)).CellBoxId != 0)
				{
					goto __obf_state_786_4;
				}
				goto IL_006f;
			__obf_state_786_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0086:
				goto __obf_state_786_1;
			IL_006f:
				goto __obf_state_786_3;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 4);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateScriptCellBoxPreviewMsg)(this)).IsUnlock = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						num = ((num2 == (uint)16) ? 5 : 1);
						continue;
					case 2:
						((ZoneCultivateScriptCellBoxPreviewMsg)(this)).CellBoxId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
