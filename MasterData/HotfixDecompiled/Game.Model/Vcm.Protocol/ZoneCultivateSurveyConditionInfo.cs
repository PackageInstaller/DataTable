namespace Vcm.Protocol
{
	public sealed class ZoneCultivateSurveyConditionInfo : IMessage<ZoneCultivateSurveyConditionInfo>, IMessage, IEquatable<ZoneCultivateSurveyConditionInfo>, IDeepCloneable<ZoneCultivateSurveyConditionInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateSurveyConditionInfo> _parser = new MessageParser<ZoneCultivateSurveyConditionInfo>(() => new ZoneCultivateSurveyConditionInfo());

		private UnknownFieldSet _unknownFields;

		public const int ConditionIdFieldNumber = 1;

		private int conditionId_;

		public const int IsFinishFieldNumber = 2;

		private bool isFinish_;

		public const int DescriptionFieldNumber = 3;

		private string description_ = "";

		public const int ProgressFieldNumber = 4;

		private int progress_;

		public const int ProgressLimitFieldNumber = 5;

		private int progressLimit_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateSurveyConditionInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateSurveyConditionInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ConditionId
		{
			get
			{
				return conditionId_;
			}
			set
			{
				conditionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsFinish
		{
			get
			{
				return isFinish_;
			}
			set
			{
				isFinish_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Description
		{
			get
			{
				return description_;
			}
			set
			{
				description_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public int ProgressLimit
		{
			get
			{
				return progressLimit_;
			}
			set
			{
				progressLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyConditionInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyConditionInfo(ZoneCultivateSurveyConditionInfo other)
			: this()
		{
			conditionId_ = other.conditionId_;
			isFinish_ = other.isFinish_;
			description_ = other.description_;
			progress_ = other.progress_;
			progressLimit_ = other.progressLimit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateSurveyConditionInfo Clone()
		{
			return new ZoneCultivateSurveyConditionInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateSurveyConditionInfo)(this)).Equals((ZoneCultivateSurveyConditionInfo)(other as ZoneCultivateSurveyConditionInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateSurveyConditionInfo other)
		{
			int num = ((other != null) ? 7 : 2);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((ZoneCultivateSurveyConditionInfo)(this)).Progress != ((ZoneCultivateSurveyConditionInfo)(other)).Progress) ? 3 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 13 : 4);
					break;
				case 6:
					num = ((((ZoneCultivateSurveyConditionInfo)(this)).Description != ((ZoneCultivateSurveyConditionInfo)(other)).Description) ? 10 : 12);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((((ZoneCultivateSurveyConditionInfo)(this)).IsFinish == ((ZoneCultivateSurveyConditionInfo)(other)).IsFinish) ? 6 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit == ((ZoneCultivateSurveyConditionInfo)(other)).ProgressLimit) ? 5 : 0);
					break;
				case 9:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneCultivateSurveyConditionInfo)(this)).ConditionId != ((ZoneCultivateSurveyConditionInfo)(other)).ConditionId) ? 8 : 11);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 ^= ((ZoneCultivateSurveyConditionInfo)(this)).Progress.GetHashCode();
					goto IL_0152;
				case 6:
					num2 ^= ((ZoneCultivateSurveyConditionInfo)(this)).IsFinish.GetHashCode();
					goto IL_00d6;
				case 7:
					if (((ZoneCultivateSurveyConditionInfo)(this)).IsFinish)
					{
						num = 6;
						continue;
					}
					goto IL_00d6;
				case 5:
					if (((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_003e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateSurveyConditionInfo)(this)).ConditionId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0126;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit.GetHashCode()));
					goto IL_003e;
				case 2:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 4:
					if (((ZoneCultivateSurveyConditionInfo)(this)).Description.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00e1;
				case 11:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((ZoneCultivateSurveyConditionInfo)(this)).Description.GetHashCode();
					goto IL_00e1;
				case 0:
					if (((ZoneCultivateSurveyConditionInfo)(this)).Progress != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0152;
				case 3:
					{
						num2 ^= ((ZoneCultivateSurveyConditionInfo)(this)).ConditionId.GetHashCode();
						goto IL_0126;
					}
					IL_0152:
					num = 5;
					continue;
					IL_00e1:
					num = 0;
					continue;
					IL_00d6:
					num = 4;
					continue;
					IL_0126:
					num = 7;
					continue;
					IL_003e:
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
						goto __obf_state_657_default;
			__obf_state_657_8:
				if (_unknownFields != null)
				{
					goto __obf_state_657_11;
				}
				return;
			__obf_state_657_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateSurveyConditionInfo)(this)).IsFinish ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0081;
			__obf_state_657_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyConditionInfo)(this)).Progress));
				goto IL_0041;
			__obf_state_657_7:
				if (((ZoneCultivateSurveyConditionInfo)(this)).IsFinish)
				{
					goto __obf_state_657_10;
				}
				goto IL_0081;
			__obf_state_657_5:
				if (((ZoneCultivateSurveyConditionInfo)(this)).Description.Length != 0)
				{
					goto __obf_state_657_6;
				}
				goto IL_016b;
			__obf_state_657_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_657_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit));
				goto IL_01c6;
			__obf_state_657_0:
				if (((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit != 0)
				{
					goto __obf_state_657_1;
				}
				goto IL_01c6;
			__obf_state_657_4:
				if (((ZoneCultivateSurveyConditionInfo)(this)).Progress != 0)
				{
					goto __obf_state_657_9;
				}
				goto IL_0041;
			__obf_state_657_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateSurveyConditionInfo)(this)).ConditionId));
				goto IL_0143;
			__obf_state_657_default:
				if (((ZoneCultivateSurveyConditionInfo)(this)).ConditionId != 0)
				{
					goto __obf_state_657_3;
				}
				goto IL_0143;
			__obf_state_657_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivateSurveyConditionInfo)(this)).Description));
					goto IL_016b;
				}
			IL_0143:
				goto __obf_state_657_7;
			IL_0041:
				goto __obf_state_657_0;
			IL_01c6:
				goto __obf_state_657_8;
			IL_0081:
				goto __obf_state_657_5;
			IL_016b:
				goto __obf_state_657_4;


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
				case 2:
					if (((ZoneCultivateSurveyConditionInfo)(this)).IsFinish)
					{
						num = 6;
						continue;
					}
					goto IL_017d;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyConditionInfo)(this)).ConditionId));
					goto IL_011a;
				default:
					num2 = 0;
					if (((ZoneCultivateSurveyConditionInfo)(this)).ConditionId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_011a;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit))));
					goto IL_00f2;
				case 8:
					if (((ZoneCultivateSurveyConditionInfo)(this)).Progress != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0125;
				case 7:
					if (((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00f2;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateSurveyConditionInfo)(this)).Progress));
					goto IL_0125;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((ZoneCultivateSurveyConditionInfo)(this)).Description))));
					goto IL_00af;
				case 6:
					num2 += 2;
					goto IL_017d;
				case 5:
					if (((ZoneCultivateSurveyConditionInfo)(this)).Description.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00af;
				case 9:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_017d:
					num = 5;
					continue;
					IL_00af:
					num = 8;
					continue;
					IL_011a:
					num = 2;
					continue;
					IL_0125:
					num = 7;
					continue;
					IL_00f2:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateSurveyConditionInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_658_default;
			__obf_state_658_6:
				if (((ZoneCultivateSurveyConditionInfo)(other)).Progress != 0)
				{
					goto __obf_state_658_10;
				}
				goto IL_0047;
			__obf_state_658_3:
				if (((ZoneCultivateSurveyConditionInfo)(other)).ProgressLimit != 0)
				{
					goto __obf_state_658_9;
				}
				goto IL_0067;
			__obf_state_658_4:
				((ZoneCultivateSurveyConditionInfo)(this)).Description = (string)(((ZoneCultivateSurveyConditionInfo)(other)).Description);
				goto IL_0081;
			__obf_state_658_8:
				if (((ZoneCultivateSurveyConditionInfo)(other)).Description.Length != 0)
				{
					goto __obf_state_658_4;
				}
				goto IL_0081;
			__obf_state_658_10:
				((ZoneCultivateSurveyConditionInfo)(this)).Progress = (((ZoneCultivateSurveyConditionInfo)(other)).Progress);
				goto IL_0047;
			__obf_state_658_0:
				((ZoneCultivateSurveyConditionInfo)(this)).IsFinish = ((((ZoneCultivateSurveyConditionInfo)(other)).IsFinish ? ((byte)1) : ((byte)0))) != 0;
				goto IL_015a;
			__obf_state_658_5:
				if (((ZoneCultivateSurveyConditionInfo)(other)).IsFinish)
				{
					goto __obf_state_658_0;
				}
				goto IL_015a;
			__obf_state_658_9:
				((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit = (((ZoneCultivateSurveyConditionInfo)(other)).ProgressLimit);
				goto IL_0067;
			__obf_state_658_1:
				((ZoneCultivateSurveyConditionInfo)(this)).ConditionId = (((ZoneCultivateSurveyConditionInfo)(other)).ConditionId);
				goto IL_00af;
			__obf_state_658_default:
				if (((ZoneCultivateSurveyConditionInfo)(other)).ConditionId != 0)
				{
					goto __obf_state_658_1;
				}
				goto IL_00af;
			__obf_state_658_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_658_3;
			IL_00af:
				goto __obf_state_658_5;
			IL_0067:
				goto __obf_state_658_7;
			IL_015a:
				goto __obf_state_658_8;
			IL_0081:
				goto __obf_state_658_6;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneCultivateSurveyConditionInfo)(this)).ProgressLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 4 : 3);
						continue;
					case 11:
						((ZoneCultivateSurveyConditionInfo)(this)).IsFinish = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						((ZoneCultivateSurveyConditionInfo)(this)).Progress = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)8) ? 10 : 8);
						continue;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_0138;
						}
						num = 11;
						continue;
					case 6:
						if (num2 != (uint)(40))
						{
							goto IL_0138;
						}
						num = 1;
						continue;
					case 4:
						num = ((num2 == (uint)32) ? 5 : 6);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 2 : 7);
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						((ZoneCultivateSurveyConditionInfo)(this)).Description = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						{
							((ZoneCultivateSurveyConditionInfo)(this)).ConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0138:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
