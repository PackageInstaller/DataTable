namespace Vcm.Protocol
{
	public sealed class ZoneGetFacePhotoResp : IMessage<ZoneGetFacePhotoResp>, IMessage, IEquatable<ZoneGetFacePhotoResp>, IDeepCloneable<ZoneGetFacePhotoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGetFacePhotoResp> _parser = new MessageParser<ZoneGetFacePhotoResp>(() => new ZoneGetFacePhotoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int FacePhotoListFieldNumber = 2;

		private static readonly FieldCodec<FacePhoto> _repeated_facePhotoList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<FacePhoto>)(FacePhoto.Parser));

		private readonly RepeatedField<FacePhoto> facePhotoList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGetFacePhotoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1449687789), (-2044524574))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGetFacePhotoResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FacePhoto> FacePhotoList => facePhotoList_;

		[DebuggerNonUserCode]
		public ZoneGetFacePhotoResp()
		{
			facePhotoList_ = new RepeatedField<FacePhoto>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGetFacePhotoResp(ZoneGetFacePhotoResp other)
		{
			int num = 1;
			ZoneGetFacePhotoResp zoneGetFacePhotoResp3 = default;
			ZoneGetFacePhotoResp zoneGetFacePhotoResp = default;
			object obj = default;
			while (true)
			{
				ZoneGetFacePhotoResp zoneGetFacePhotoResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneGetFacePhotoResp2 = zoneGetFacePhotoResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneGetFacePhotoResp2 = zoneGetFacePhotoResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneGetFacePhotoResp.retInfo_ = (RetInfo)obj;
						facePhotoList_ = ((RepeatedField<FacePhoto>)(other.facePhotoList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGetFacePhotoResp = zoneGetFacePhotoResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGetFacePhotoResp3 = this;
					num = 2;
				}
				else
				{
					zoneGetFacePhotoResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGetFacePhotoResp Clone()
		{
			return new ZoneGetFacePhotoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGetFacePhotoResp)(this)).Equals((ZoneGetFacePhotoResp)(other as ZoneGetFacePhotoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGetFacePhotoResp other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!object.Equals(((ZoneGetFacePhotoResp)(this)).RetInfo, ((ZoneGetFacePhotoResp)(other)).RetInfo)) ? 2 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!((RepeatedField<FacePhoto>)(facePhotoList_)).Equals((RepeatedField<FacePhoto>)(other.facePhotoList_))) ? 6 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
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
					num2 ^= ((ZoneGetFacePhotoResp)(this)).RetInfo.GetHashCode();
					goto IL_0071;
				case 0:
					num2 ^= facePhotoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0071;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0071:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((RepeatedField<FacePhoto>)(facePhotoList_)).WriteTo(ref output, (FieldCodec<FacePhoto>)(_repeated_facePhotoList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGetFacePhotoResp)(this)).RetInfo));
					break;
				default:
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<FacePhoto>)(facePhotoList_)).CalculateSize((FieldCodec<FacePhoto>)(_repeated_facePhotoList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGetFacePhotoResp)(this)).RetInfo))));
					goto IL_00d0;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (retInfo_ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00d0;
					}
					IL_00d0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGetFacePhotoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_579_default;
			__obf_state_579_4:
				((RetInfo)(((ZoneGetFacePhotoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGetFacePhotoResp)(other)).RetInfo));
				goto IL_0076;
			__obf_state_579_0:
				((ZoneGetFacePhotoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_005c;
			__obf_state_579_3:
				if (retInfo_ == null)
				{
					goto __obf_state_579_0;
				}
				goto IL_005c;
			__obf_state_579_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_579_3;
				}
				goto IL_0076;
			__obf_state_579_2:
				{
					((RepeatedField<FacePhoto>)(facePhotoList_)).Add((IEnumerable<FacePhoto>)(other.facePhotoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0076:
				goto __obf_state_579_2;
			IL_005c:
				goto __obf_state_579_4;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0055;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGetFacePhotoResp)(this)).RetInfo));
						break;
					case 4:
						((RepeatedField<FacePhoto>)(facePhotoList_)).AddEntriesFrom(ref input, (FieldCodec<FacePhoto>)(_repeated_facePhotoList_codec));
						break;
					case 0:
						((ZoneGetFacePhotoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0055;
					case 7:
						num = ((num2 != (uint)18) ? 1 : 4);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 7);
							continue;
						}
						IL_0055:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
