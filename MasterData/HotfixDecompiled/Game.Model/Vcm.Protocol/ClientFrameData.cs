namespace Vcm.Protocol
{
	public sealed class ClientFrameData : IMessage<ClientFrameData>, IMessage, IEquatable<ClientFrameData>, IDeepCloneable<ClientFrameData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientFrameData> _parser = new MessageParser<ClientFrameData>(() => new ClientFrameData());

		private UnknownFieldSet _unknownFields;

		public const int StartFrameFieldNumber = 1;

		private int startFrame_;

		public const int EndFrameFieldNumber = 2;

		private int endFrame_;

		public const int FramedataFieldNumber = 3;

		private ByteString framedata_ = ByteString.Empty;

		public const int FramecountFieldNumber = 4;

		private int framecount_;

		public const int IsZipFieldNumber = 5;

		private int isZip_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientFrameData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[65];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientFrameData.Descriptor;

		[DebuggerNonUserCode]
		public int StartFrame
		{
			get
			{
				return startFrame_;
			}
			set
			{
				startFrame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndFrame
		{
			get
			{
				return endFrame_;
			}
			set
			{
				endFrame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString Framedata
		{
			get
			{
				return framedata_;
			}
			set
			{
				framedata_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Framecount
		{
			get
			{
				return framecount_;
			}
			set
			{
				framecount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsZip
		{
			get
			{
				return isZip_;
			}
			set
			{
				isZip_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientFrameData()
		{
		}

		[DebuggerNonUserCode]
		public ClientFrameData(ClientFrameData other)
			: this()
		{
			startFrame_ = other.startFrame_;
			endFrame_ = other.endFrame_;
			framedata_ = other.framedata_;
			framecount_ = other.framecount_;
			isZip_ = other.isZip_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientFrameData Clone()
		{
			return new ClientFrameData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientFrameData)(this)).Equals((ClientFrameData)(other as ClientFrameData));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientFrameData other)
		{
			int num = ((other == null) ? 1 : 11);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!(ByteString)(((ClientFrameData)(this)).Framedata) != (ByteString)(((ClientFrameData)(other)).Framedata)) ? 8 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ClientFrameData)(this)).StartFrame != ((ClientFrameData)(other)).StartFrame) ? 9 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 8:
					num = ((((ClientFrameData)(this)).Framecount != ((ClientFrameData)(other)).Framecount) ? 12 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((ClientFrameData)(this)).IsZip == ((ClientFrameData)(other)).IsZip) ? 13 : 4);
					break;
				case 11:
					num = ((other != this) ? 6 : 3);
					break;
				case 0:
					num = ((((ClientFrameData)(this)).EndFrame == ((ClientFrameData)(other)).EndFrame) ? 5 : 2);
					break;
				case 13:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((ClientFrameData)(this)).EndFrame.GetHashCode()));
					goto IL_0101;
				case 2:
					num2 ^= ((ClientFrameData)(this)).IsZip.GetHashCode();
					goto IL_0117;
				case 4:
					if (((ByteString)(((ClientFrameData)(this)).Framedata)).Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_017a;
				case 6:
					if (((ClientFrameData)(this)).EndFrame != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0101;
				case 1:
					num2 ^= ((ClientFrameData)(this)).Framecount.GetHashCode();
					goto IL_0185;
				case 5:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (((ClientFrameData)(this)).IsZip != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0117;
				default:
					num2 = 1;
					if (((ClientFrameData)(this)).StartFrame != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01b3;
				case 11:
					num2 ^= ((ClientFrameData)(this)).Framedata.GetHashCode();
					goto IL_017a;
				case 9:
					num2 ^= ((ClientFrameData)(this)).StartFrame.GetHashCode();
					goto IL_01b3;
				case 10:
					{
						if (((ClientFrameData)(this)).Framecount != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0185;
					}
					IL_0101:
					num = 4;
					continue;
					IL_017a:
					num = 10;
					continue;
					IL_01b3:
					num = 6;
					continue;
					IL_0117:
					num = 5;
					continue;
					IL_0185:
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
						goto __obf_state_144_default;
			__obf_state_144_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientFrameData)(this)).Framecount));
				goto IL_01a4;
			__obf_state_144_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_144_4:
				if (_unknownFields != null)
				{
					goto __obf_state_144_2;
				}
				return;
			__obf_state_144_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientFrameData)(this)).IsZip));
				goto IL_0199;
			__obf_state_144_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientFrameData)(this)).EndFrame));
				goto IL_0155;
			__obf_state_144_8:
				if (((ByteString)(((ClientFrameData)(this)).Framedata)).Length != 0)
				{
					goto __obf_state_144_0;
				}
				goto IL_0160;
			__obf_state_144_6:
				if (((ClientFrameData)(this)).Framecount != 0)
				{
					goto __obf_state_144_9;
				}
				goto IL_01a4;
			__obf_state_144_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((ClientFrameData)(this)).Framedata));
				goto IL_0160;
			__obf_state_144_default:
				if (((ClientFrameData)(this)).StartFrame != 0)
				{
					goto __obf_state_144_11;
				}
				goto IL_01be;
			__obf_state_144_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ClientFrameData)(this)).StartFrame));
				goto IL_01be;
			__obf_state_144_5:
				if (((ClientFrameData)(this)).IsZip != 0)
				{
					goto __obf_state_144_1;
				}
				goto IL_0199;
			__obf_state_144_10:
				{
					if (((ClientFrameData)(this)).EndFrame != 0)
					{
						goto __obf_state_144_3;
					}
					goto IL_0155;
				}
			IL_0199:
				goto __obf_state_144_4;
			IL_01a4:
				goto __obf_state_144_5;
			IL_01be:
				goto __obf_state_144_10;
			IL_0160:
				goto __obf_state_144_6;
			IL_0155:
				goto __obf_state_144_8;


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
				case 6:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ClientFrameData)(this)).StartFrame != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01c4;
				case 4:
					if (((ClientFrameData)(this)).Framecount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00f2;
				case 8:
					if (((ClientFrameData)(this)).EndFrame != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010c;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeBytesSize((ByteString)(((ClientFrameData)(this)).Framedata))));
					goto IL_00cd;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ClientFrameData)(this)).EndFrame))));
					goto IL_010c;
				case 5:
					if (((ClientFrameData)(this)).IsZip != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00a1;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ClientFrameData)(this)).Framecount))));
					goto IL_00f2;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientFrameData)(this)).StartFrame));
					goto IL_01c4;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ClientFrameData)(this)).IsZip));
					goto IL_00a1;
				case 7:
					{
						if (((ByteString)(((ClientFrameData)(this)).Framedata)).Length != 0)
						{
							num = 10;
							continue;
						}
						goto IL_00cd;
					}
					IL_00a1:
					num = 6;
					continue;
					IL_00cd:
					num = 4;
					continue;
					IL_01c4:
					num = 8;
					continue;
					IL_010c:
					num = 7;
					continue;
					IL_00f2:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientFrameData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_145_default;
			__obf_state_145_8:
				if (((ClientFrameData)(other)).Framecount != 0)
				{
					goto __obf_state_145_9;
				}
				goto IL_00bb;
			__obf_state_145_0:
				if (((ClientFrameData)(other)).IsZip != 0)
				{
					goto __obf_state_145_10;
				}
				goto IL_00e1;
			__obf_state_145_default:
				if (((ClientFrameData)(other)).StartFrame != 0)
				{
					goto __obf_state_145_1;
				}
				goto IL_006b;
			__obf_state_145_6:
				((ClientFrameData)(this)).EndFrame = (((ClientFrameData)(other)).EndFrame);
				goto IL_010f;
			__obf_state_145_3:
				((ClientFrameData)(this)).Framedata = (ByteString)(((ClientFrameData)(other)).Framedata);
				goto IL_0186;
			__obf_state_145_9:
				((ClientFrameData)(this)).Framecount = (((ClientFrameData)(other)).Framecount);
				goto IL_00bb;
			__obf_state_145_5:
				if (((ByteString)(((ClientFrameData)(other)).Framedata)).Length != 0)
				{
					goto __obf_state_145_3;
				}
				goto IL_0186;
			__obf_state_145_1:
				((ClientFrameData)(this)).StartFrame = (((ClientFrameData)(other)).StartFrame);
				goto IL_006b;
			__obf_state_145_10:
				((ClientFrameData)(this)).IsZip = (((ClientFrameData)(other)).IsZip);
				goto IL_00e1;
			__obf_state_145_4:
				if (((ClientFrameData)(other)).EndFrame != 0)
				{
					goto __obf_state_145_6;
				}
				goto IL_010f;
			__obf_state_145_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bb:
				goto __obf_state_145_0;
			IL_00e1:
				goto __obf_state_145_7;
			IL_0186:
				goto __obf_state_145_8;
			IL_010f:
				goto __obf_state_145_5;
			IL_006b:
				goto __obf_state_145_4;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 != (uint)32) ? 1 : 12);
						continue;
					case 0:
						((ClientFrameData)(this)).IsZip = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 != (uint)16)
						{
							goto IL_00f6;
						}
						num = 9;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 7 : 5);
						continue;
					case 12:
						((ClientFrameData)(this)).Framecount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(26)) ? 3 : 2);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 4:
						((ClientFrameData)(this)).StartFrame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)8) ? 4 : 11);
						continue;
					case 1:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_00f6;
						}
						num = 0;
						continue;
					case 9:
						((ClientFrameData)(this)).EndFrame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ClientFrameData)(this)).Framedata = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 10:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00f6:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
