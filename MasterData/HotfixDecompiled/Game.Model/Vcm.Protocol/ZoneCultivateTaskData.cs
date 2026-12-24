namespace Vcm.Protocol
{
	public sealed class ZoneCultivateTaskData : IMessage<ZoneCultivateTaskData>, IMessage, IEquatable<ZoneCultivateTaskData>, IDeepCloneable<ZoneCultivateTaskData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateTaskData> _parser = new MessageParser<ZoneCultivateTaskData>(() => new ZoneCultivateTaskData());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int ProgressFieldNumber = 2;

		private int progress_;

		public const int CompleteFieldNumber = 3;

		private int complete_;

		public const int OverallProgressFieldNumber = 4;

		private int overallProgress_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateTaskData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateTaskData.Descriptor;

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
		public int Progress
		{
			get
			{
				return progress_;
			}
			set
			{
				progress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Complete
		{
			get
			{
				return complete_;
			}
			set
			{
				complete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OverallProgress
		{
			get
			{
				return overallProgress_;
			}
			set
			{
				overallProgress_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTaskData()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTaskData(ZoneCultivateTaskData other)
			: this()
		{
			id_ = other.id_;
			progress_ = other.progress_;
			complete_ = other.complete_;
			overallProgress_ = other.overallProgress_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateTaskData Clone()
		{
			return new ZoneCultivateTaskData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateTaskData)(this)).Equals((ZoneCultivateTaskData)(other as ZoneCultivateTaskData));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateTaskData other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneCultivateTaskData)(this)).Progress == ((ZoneCultivateTaskData)(other)).Progress) ? 10 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 11 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCultivateTaskData)(this)).Id != ((ZoneCultivateTaskData)(other)).Id) ? 8 : 0);
					break;
				case 10:
					num = ((((ZoneCultivateTaskData)(this)).Complete == ((ZoneCultivateTaskData)(other)).Complete) ? 6 : 9);
					break;
				case 11:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneCultivateTaskData)(this)).OverallProgress != ((ZoneCultivateTaskData)(other)).OverallProgress) ? 7 : 1);
					break;
				case 7:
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
				case 2:
					if (((ZoneCultivateTaskData)(this)).Progress != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0085;
				case 3:
					if (((ZoneCultivateTaskData)(this)).OverallProgress != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0065;
				case 4:
					num2 ^= ((ZoneCultivateTaskData)(this)).Complete.GetHashCode();
					goto IL_0090;
				case 9:
					if (((ZoneCultivateTaskData)(this)).Complete != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0090;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					num2 ^= ((ZoneCultivateTaskData)(this)).Progress.GetHashCode();
					goto IL_0085;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateTaskData)(this)).Id.GetHashCode()));
					goto IL_00f6;
				default:
					num2 = 1;
					if (((ZoneCultivateTaskData)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f6;
				case 6:
					{
						num2 ^= ((ZoneCultivateTaskData)(this)).OverallProgress.GetHashCode();
						goto IL_0065;
					}
					IL_0085:
					num = 9;
					continue;
					IL_00f6:
					num = 2;
					continue;
					IL_0065:
					num = 0;
					continue;
					IL_0090:
					num = 3;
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
						goto __obf_state_633_default;
			__obf_state_633_7:
				if (((ZoneCultivateTaskData)(this)).Complete != 0)
				{
					goto __obf_state_633_8;
				}
				goto IL_0122;
			__obf_state_633_0:
				if (((ZoneCultivateTaskData)(this)).OverallProgress != 0)
				{
					goto __obf_state_633_1;
				}
				goto IL_00a5;
			__obf_state_633_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTaskData)(this)).Id));
				goto IL_00fd;
			__obf_state_633_6:
				if (((ZoneCultivateTaskData)(this)).Progress != 0)
				{
					goto __obf_state_633_2;
				}
				goto IL_0138;
			__obf_state_633_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTaskData)(this)).Complete));
				goto IL_0122;
			__obf_state_633_default:
				if (((ZoneCultivateTaskData)(this)).Id != 0)
				{
					goto __obf_state_633_3;
				}
				goto IL_00fd;
			__obf_state_633_5:
				if (_unknownFields != null)
				{
					goto __obf_state_633_4;
				}
				return;
			__obf_state_633_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTaskData)(this)).Progress));
				goto IL_0138;
			__obf_state_633_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_633_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateTaskData)(this)).OverallProgress));
					goto IL_00a5;
				}
			IL_0122:
				goto __obf_state_633_0;
			IL_00a5:
				goto __obf_state_633_5;
			IL_0138:
				goto __obf_state_633_7;
			IL_00fd:
				goto __obf_state_633_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					if (((ZoneCultivateTaskData)(this)).OverallProgress != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0116;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateTaskData)(this)).Progress))))));
					goto IL_0066;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((ZoneCultivateTaskData)(this)).Progress != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0066;
				case 2:
					if (((ZoneCultivateTaskData)(this)).Complete != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0150;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateTaskData)(this)).Id != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00cd;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateTaskData)(this)).Id))));
					goto IL_00cd;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateTaskData)(this)).Complete));
					goto IL_0150;
				case 6:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateTaskData)(this)).OverallProgress))));
						goto IL_0116;
					}
					IL_00cd:
					num = 0;
					continue;
					IL_0150:
					num = 1;
					continue;
					IL_0116:
					num = 3;
					continue;
					IL_0066:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateTaskData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_634_default;
			__obf_state_634_2:
				if (((ZoneCultivateTaskData)(other)).Progress != 0)
				{
					goto __obf_state_634_1;
				}
				goto IL_0056;
			__obf_state_634_default:
				if (((ZoneCultivateTaskData)(other)).Id != 0)
				{
					goto __obf_state_634_6;
				}
				goto IL_0046;
			__obf_state_634_8:
				((ZoneCultivateTaskData)(this)).OverallProgress = (((ZoneCultivateTaskData)(other)).OverallProgress);
				goto IL_004e;
			__obf_state_634_6:
				((ZoneCultivateTaskData)(this)).Id = (((ZoneCultivateTaskData)(other)).Id);
				goto IL_0046;
			__obf_state_634_7:
				if (((ZoneCultivateTaskData)(other)).Complete != 0)
				{
					goto __obf_state_634_3;
				}
				goto IL_0081;
			__obf_state_634_1:
				((ZoneCultivateTaskData)(this)).Progress = (((ZoneCultivateTaskData)(other)).Progress);
				goto IL_0056;
			__obf_state_634_4:
				if (((ZoneCultivateTaskData)(other)).OverallProgress != 0)
				{
					goto __obf_state_634_8;
				}
				goto IL_004e;
			__obf_state_634_3:
				((ZoneCultivateTaskData)(this)).Complete = (((ZoneCultivateTaskData)(other)).Complete);
				goto IL_0081;
			__obf_state_634_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_634_2;
			IL_0081:
				goto __obf_state_634_4;
			IL_004e:
				goto __obf_state_634_5;
			IL_0056:
				goto __obf_state_634_7;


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
					default:
						num = ((num2 <= (uint)16) ? 2 : 10);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((ZoneCultivateTaskData)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneCultivateTaskData)(this)).Complete = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 == (uint)16)
						{
							num = 9;
							continue;
						}
						goto IL_00b5;
					case 3:
						((ZoneCultivateTaskData)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 10:
						num = ((num2 == (uint)(24)) ? 7 : 6);
						continue;
					case 6:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_00b5;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 8:
						{
							((ZoneCultivateTaskData)(this)).OverallProgress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00b5:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
