namespace Cfg.Popup
{
	public sealed class FacePhotoSheet : IMessage<FacePhotoSheet>, IMessage, IEquatable<FacePhotoSheet>, IDeepCloneable<FacePhotoSheet>, IBufferMessage
	{
		private static readonly MessageParser<FacePhotoSheet> _parser = new MessageParser<FacePhotoSheet>(() => new FacePhotoSheet());

		private UnknownFieldSet _unknownFields;

		public const int TaskTypeFieldNumber = 1;

		private int taskType_;

		public const int Parameter1FieldNumber = 2;

		private int parameter1_;

		public const int Parameter2FieldNumber = 3;

		private int parameter2_;

		public const int Parameter3FieldNumber = 4;

		private int parameter3_;

		[DebuggerNonUserCode]
		public static MessageParser<FacePhotoSheet> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPopupReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FacePhotoSheet.Descriptor;

		[DebuggerNonUserCode]
		public int TaskType
		{
			get
			{
				return taskType_;
			}
			set
			{
				taskType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Parameter1
		{
			get
			{
				return parameter1_;
			}
			set
			{
				parameter1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Parameter2
		{
			get
			{
				return parameter2_;
			}
			set
			{
				parameter2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Parameter3
		{
			get
			{
				return parameter3_;
			}
			set
			{
				parameter3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FacePhotoSheet()
		{
		}

		[DebuggerNonUserCode]
		public FacePhotoSheet(FacePhotoSheet other)
			: this()
		{
			taskType_ = other.taskType_;
			parameter1_ = other.parameter1_;
			parameter2_ = other.parameter2_;
			parameter3_ = other.parameter3_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FacePhotoSheet Clone()
		{
			return new FacePhotoSheet(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FacePhotoSheet)(this)).Equals((FacePhotoSheet)(other as FacePhotoSheet));
		}

		[DebuggerNonUserCode]
		public bool Equals(FacePhotoSheet other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 8:
					num = ((((FacePhotoSheet)(this)).Parameter1 == ((FacePhotoSheet)(other)).Parameter1) ? 5 : 0);
					break;
				case 10:
					num = ((((FacePhotoSheet)(this)).TaskType == ((FacePhotoSheet)(other)).TaskType) ? 8 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 10 : 9);
					break;
				case 5:
					num = ((((FacePhotoSheet)(this)).Parameter2 != ((FacePhotoSheet)(other)).Parameter2) ? 11 : 3);
					break;
				case 3:
					num = ((((FacePhotoSheet)(this)).Parameter3 == ((FacePhotoSheet)(other)).Parameter3) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					if (((FacePhotoSheet)(this)).Parameter1 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0137;
				case 0:
					if (((FacePhotoSheet)(this)).Parameter3 != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00bc;
				case 5:
					num2 ^= ((FacePhotoSheet)(this)).TaskType.GetHashCode();
					goto IL_012c;
				default:
					num2 = 1;
					if (((FacePhotoSheet)(this)).TaskType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_012c;
				case 6:
					num2 ^= ((FacePhotoSheet)(this)).Parameter2.GetHashCode();
					goto IL_0096;
				case 4:
					num2 = ExprUtility.Xor((num2), (((FacePhotoSheet)(this)).Parameter1.GetHashCode()));
					goto IL_0137;
				case 8:
					num2 ^= ((FacePhotoSheet)(this)).Parameter3.GetHashCode();
					goto IL_00bc;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 9:
					{
						if (((FacePhotoSheet)(this)).Parameter2 != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0096;
					}
					IL_00bc:
					num = 1;
					continue;
					IL_0096:
					num = 0;
					continue;
					IL_012c:
					num = 7;
					continue;
					IL_0137:
					num = 9;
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
						goto __obf_state_628_default;
			__obf_state_628_default:
				if (((FacePhotoSheet)(this)).TaskType != 0)
				{
					goto __obf_state_628_8;
				}
				goto IL_003e;
			__obf_state_628_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_628_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FacePhotoSheet)(this)).Parameter2));
				goto IL_011a;
			__obf_state_628_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FacePhotoSheet)(this)).Parameter3));
				goto IL_0036;
			__obf_state_628_7:
				if (((FacePhotoSheet)(this)).Parameter1 != 0)
				{
					goto __obf_state_628_3;
				}
				goto IL_0198;
			__obf_state_628_6:
				if (_unknownFields != null)
				{
					goto __obf_state_628_2;
				}
				return;
			__obf_state_628_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FacePhotoSheet)(this)).TaskType));
				goto IL_003e;
			__obf_state_628_0:
				if (((FacePhotoSheet)(this)).Parameter3 != 0)
				{
					goto __obf_state_628_4;
				}
				goto IL_0036;
			__obf_state_628_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FacePhotoSheet)(this)).Parameter1));
				goto IL_0198;
			__obf_state_628_9:
				{
					if (((FacePhotoSheet)(this)).Parameter2 != 0)
					{
						goto __obf_state_628_5;
					}
					goto IL_011a;
				}
			IL_011a:
				goto __obf_state_628_0;
			IL_003e:
				goto __obf_state_628_7;
			IL_0198:
				goto __obf_state_628_9;
			IL_0036:
				goto __obf_state_628_6;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((FacePhotoSheet)(this)).TaskType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0168;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((FacePhotoSheet)(this)).Parameter2))));
					goto IL_0173;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((FacePhotoSheet)(this)).Parameter3 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0137;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FacePhotoSheet)(this)).Parameter1));
					goto IL_00f4;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FacePhotoSheet)(this)).Parameter3));
					goto IL_0137;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FacePhotoSheet)(this)).TaskType))));
					goto IL_0168;
				case 8:
					if (((FacePhotoSheet)(this)).Parameter1 != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f4;
				case 0:
					{
						if (((FacePhotoSheet)(this)).Parameter2 != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0173;
					}
					IL_0168:
					num = 8;
					continue;
					IL_00f4:
					num = 0;
					continue;
					IL_0137:
					num = 4;
					continue;
					IL_0173:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FacePhotoSheet other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_629_default;
			__obf_state_629_0:
				if (((FacePhotoSheet)(other)).Parameter1 != 0)
				{
					goto __obf_state_629_3;
				}
				goto IL_00a7;
			__obf_state_629_6:
				if (((FacePhotoSheet)(other)).Parameter2 != 0)
				{
					goto __obf_state_629_1;
				}
				goto IL_0054;
			__obf_state_629_5:
				((FacePhotoSheet)(this)).Parameter3 = (((FacePhotoSheet)(other)).Parameter3);
				goto IL_009c;
			__obf_state_629_3:
				((FacePhotoSheet)(this)).Parameter1 = (((FacePhotoSheet)(other)).Parameter1);
				goto IL_00a7;
			__obf_state_629_4:
				((FacePhotoSheet)(this)).TaskType = (((FacePhotoSheet)(other)).TaskType);
				goto IL_005c;
			__obf_state_629_default:
				if (((FacePhotoSheet)(other)).TaskType != 0)
				{
					goto __obf_state_629_4;
				}
				goto IL_005c;
			__obf_state_629_8:
				if (((FacePhotoSheet)(other)).Parameter3 != 0)
				{
					goto __obf_state_629_5;
				}
				goto IL_009c;
			__obf_state_629_1:
				((FacePhotoSheet)(this)).Parameter2 = (((FacePhotoSheet)(other)).Parameter2);
				goto IL_0054;
			__obf_state_629_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_629_8;
			IL_005c:
				goto __obf_state_629_0;
			IL_009c:
				goto __obf_state_629_7;
			IL_00a7:
				goto __obf_state_629_6;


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
						((FacePhotoSheet)(this)).TaskType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)(24)) ? 6 : 0);
						continue;
					case 9:
						((FacePhotoSheet)(this)).Parameter1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((FacePhotoSheet)(this)).Parameter2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)32)
						{
							num = 1;
							continue;
						}
						goto IL_0042;
					case 7:
						num = ((num2 != (uint)8) ? 3 : 4);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 7 : 8);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0042;
						}
						num = 9;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((FacePhotoSheet)(this)).Parameter3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 10;
								continue;
							}
							return;
						}
						IL_0042:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
