namespace Cfg.Memorycard
{
	public sealed class StateEffectGroupItem : IMessage<StateEffectGroupItem>, IMessage, IEquatable<StateEffectGroupItem>, IDeepCloneable<StateEffectGroupItem>, IBufferMessage
	{
		private static readonly MessageParser<StateEffectGroupItem> _parser = new MessageParser<StateEffectGroupItem>(() => new StateEffectGroupItem());

		private UnknownFieldSet _unknownFields;

		public const int StateEffectIDFieldNumber = 1;

		private int stateEffectID_;

		public const int WeightFieldNumber = 2;

		private int weight_;

		[DebuggerNonUserCode]
		public static MessageParser<StateEffectGroupItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StateEffectGroupItem.Descriptor;

		[DebuggerNonUserCode]
		public int StateEffectID
		{
			get
			{
				return stateEffectID_;
			}
			set
			{
				stateEffectID_ = value;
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
		public StateEffectGroupItem()
		{
		}

		[DebuggerNonUserCode]
		public StateEffectGroupItem(StateEffectGroupItem other)
			: this()
		{
			stateEffectID_ = other.stateEffectID_;
			weight_ = other.weight_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StateEffectGroupItem Clone()
		{
			return new StateEffectGroupItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StateEffectGroupItem)(this)).Equals((StateEffectGroupItem)(other as StateEffectGroupItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(StateEffectGroupItem other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 7 : 5);
					break;
				case 4:
					num = ((((StateEffectGroupItem)(this)).Weight == ((StateEffectGroupItem)(other)).Weight) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((((StateEffectGroupItem)(this)).StateEffectID != ((StateEffectGroupItem)(other)).StateEffectID) ? 1 : 4);
					break;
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
					num2 ^= ((StateEffectGroupItem)(this)).StateEffectID.GetHashCode();
					goto IL_00ca;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((StateEffectGroupItem)(this)).Weight.GetHashCode()));
					goto IL_00e0;
				default:
					num2 = 1;
					if (((StateEffectGroupItem)(this)).StateEffectID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ca;
				case 2:
					if (((StateEffectGroupItem)(this)).Weight != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e0;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00ca:
					num = 2;
					continue;
					IL_00e0:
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
						goto __obf_state_716_default;
			__obf_state_716_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StateEffectGroupItem)(this)).StateEffectID));
				goto IL_00dd;
			__obf_state_716_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StateEffectGroupItem)(this)).Weight));
				goto IL_00d2;
			__obf_state_716_default:
				if (((StateEffectGroupItem)(this)).StateEffectID != 0)
				{
					goto __obf_state_716_1;
				}
				goto IL_00dd;
			__obf_state_716_2:
				if (_unknownFields != null)
				{
					goto __obf_state_716_0;
				}
				return;
			__obf_state_716_5:
				if (((StateEffectGroupItem)(this)).Weight != 0)
				{
					goto __obf_state_716_3;
				}
				goto IL_00d2;
			__obf_state_716_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00d2:
				goto __obf_state_716_2;
			IL_00dd:
				goto __obf_state_716_5;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StateEffectGroupItem)(this)).StateEffectID))));
					goto IL_004a;
				case 0:
					if (((StateEffectGroupItem)(this)).Weight != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00de;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StateEffectGroupItem)(this)).Weight))));
					goto IL_00de;
				default:
					num2 = 0;
					if (((StateEffectGroupItem)(this)).StateEffectID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_004a;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_004a:
					num = 0;
					continue;
					IL_00de:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StateEffectGroupItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_717_default;
			__obf_state_717_0:
				if (((StateEffectGroupItem)(other)).Weight != 0)
				{
					goto __obf_state_717_2;
				}
				goto IL_0047;
			__obf_state_717_default:
				if (((StateEffectGroupItem)(other)).StateEffectID != 0)
				{
					goto __obf_state_717_4;
				}
				goto IL_0093;
			__obf_state_717_4:
				((StateEffectGroupItem)(this)).StateEffectID = (((StateEffectGroupItem)(other)).StateEffectID);
				goto IL_0093;
			__obf_state_717_2:
				((StateEffectGroupItem)(this)).Weight = (((StateEffectGroupItem)(other)).Weight);
				goto IL_0047;
			__obf_state_717_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_717_1;
			IL_0093:
				goto __obf_state_717_0;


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
					case 5:
						((StateEffectGroupItem)(this)).StateEffectID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((StateEffectGroupItem)(this)).Weight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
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
