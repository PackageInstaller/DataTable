namespace Cfg.Cultivation
{
	public sealed class CRegion : IMessage<CRegion>, IMessage, IEquatable<CRegion>, IDeepCloneable<CRegion>, IBufferMessage
	{
		private static readonly MessageParser<CRegion> _parser = new MessageParser<CRegion>(() => new CRegion());

		private UnknownFieldSet _unknownFields;

		public const int RegionIDFieldNumber = 1;

		private int regionID_;

		public const int TaskIDFieldNumber = 2;

		private int taskID_;

		[DebuggerNonUserCode]
		public static MessageParser<CRegion> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[79];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CRegion.Descriptor;

		[DebuggerNonUserCode]
		public int RegionID
		{
			get
			{
				return regionID_;
			}
			set
			{
				regionID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRegion()
		{
		}

		[DebuggerNonUserCode]
		public CRegion(CRegion other)
			: this()
		{
			regionID_ = other.regionID_;
			taskID_ = other.taskID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRegion Clone()
		{
			return new CRegion(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CRegion)(this)).Equals((CRegion)(other as CRegion));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRegion other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((CRegion)(this)).RegionID == ((CRegion)(other)).RegionID) ? 6 : 2);
					break;
				case 6:
					num = ((((CRegion)(this)).TaskID == ((CRegion)(other)).TaskID) ? 0 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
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
				case 1:
					if (((CRegion)(this)).TaskID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007a;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CRegion)(this)).TaskID.GetHashCode()));
					goto IL_007a;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CRegion)(this)).RegionID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d5;
				case 3:
					num2 ^= ((CRegion)(this)).RegionID.GetHashCode();
					goto IL_00d5;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_007a:
					num = 5;
					continue;
					IL_00d5:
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
						goto __obf_state_1048_default;
			__obf_state_1048_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1048_1;
				}
				return;
			__obf_state_1048_4:
				if (((CRegion)(this)).TaskID != 0)
				{
					goto __obf_state_1048_2;
				}
				goto IL_0029;
			__obf_state_1048_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRegion)(this)).RegionID));
				goto IL_0031;
			__obf_state_1048_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CRegion)(this)).TaskID));
				goto IL_0029;
			__obf_state_1048_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1048_default:
				{
					if (((CRegion)(this)).RegionID != 0)
					{
						goto __obf_state_1048_3;
					}
					goto IL_0031;
				}
			IL_0029:
				goto __obf_state_1048_5;
			IL_0031:
				goto __obf_state_1048_4;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CRegion)(this)).RegionID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CRegion)(this)).RegionID))));
					goto IL_002e;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CRegion)(this)).TaskID));
					goto IL_0026;
				case 0:
					if (((CRegion)(this)).TaskID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0026:
					num = 5;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRegion other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1049_default;
			__obf_state_1049_default:
				if (((CRegion)(other)).RegionID != 0)
				{
					goto __obf_state_1049_2;
				}
				goto IL_009e;
			__obf_state_1049_0:
				((CRegion)(this)).TaskID = (((CRegion)(other)).TaskID);
				goto IL_0088;
			__obf_state_1049_2:
				((CRegion)(this)).RegionID = (((CRegion)(other)).RegionID);
				goto IL_009e;
			__obf_state_1049_1:
				if (((CRegion)(other)).TaskID != 0)
				{
					goto __obf_state_1049_0;
				}
				goto IL_0088;
			__obf_state_1049_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009e:
				goto __obf_state_1049_1;
			IL_0088:
				goto __obf_state_1049_4;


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
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					case 2:
						((CRegion)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CRegion)(this)).RegionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
