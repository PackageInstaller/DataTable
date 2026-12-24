namespace Vcm.Protocol
{
	public sealed class ZoneCultivatesScriptCompleteReq : IMessage<ZoneCultivatesScriptCompleteReq>, IMessage, IEquatable<ZoneCultivatesScriptCompleteReq>, IDeepCloneable<ZoneCultivatesScriptCompleteReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatesScriptCompleteReq> _parser = new MessageParser<ZoneCultivatesScriptCompleteReq>(() => new ZoneCultivatesScriptCompleteReq());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int PictureUrlFieldNumber = 2;

		private string pictureUrl_ = "";

		public const int PictureMd5FieldNumber = 3;

		private string pictureMd5_ = "";

		public const int PictureFileSizeFieldNumber = 4;

		private int pictureFileSize_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatesScriptCompleteReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[132];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatesScriptCompleteReq.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string PictureUrl
		{
			get
			{
				return pictureUrl_;
			}
			set
			{
				pictureUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string PictureMd5
		{
			get
			{
				return pictureMd5_;
			}
			set
			{
				pictureMd5_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int PictureFileSize
		{
			get
			{
				return pictureFileSize_;
			}
			set
			{
				pictureFileSize_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteReq(ZoneCultivatesScriptCompleteReq other)
			: this()
		{
			scriptId_ = other.scriptId_;
			pictureUrl_ = other.pictureUrl_;
			pictureMd5_ = other.pictureMd5_;
			pictureFileSize_ = other.pictureFileSize_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatesScriptCompleteReq Clone()
		{
			return new ZoneCultivatesScriptCompleteReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatesScriptCompleteReq)(this)).Equals((ZoneCultivatesScriptCompleteReq)(other as ZoneCultivatesScriptCompleteReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatesScriptCompleteReq other)
		{
			int num = ((other != null) ? 8 : 7);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 8:
					num = ((other == this) ? 0 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize != ((ZoneCultivatesScriptCompleteReq)(other)).PictureFileSize) ? 9 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((!(((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5 != ((ZoneCultivatesScriptCompleteReq)(other)).PictureMd5)) ? 11 : 2);
					break;
				case 4:
					num = ((((ZoneCultivatesScriptCompleteReq)(this)).ScriptId == ((ZoneCultivatesScriptCompleteReq)(other)).ScriptId) ? 10 : 3);
					break;
				case 10:
					num = ((((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl != ((ZoneCultivatesScriptCompleteReq)(other)).PictureUrl) ? 6 : 5);
					break;
				case 1:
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
					if (((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00b4;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize != 0)
					{
						num = 0;
						continue;
					}
					goto IL_015c;
				case 9:
					if (((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00fb;
				case 6:
					num2 ^= ((ZoneCultivatesScriptCompleteReq)(this)).ScriptId.GetHashCode();
					goto IL_00a9;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5.GetHashCode()));
					goto IL_00b4;
				case 3:
					num2 ^= ((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl.GetHashCode();
					goto IL_00fb;
				case 0:
					num2 ^= ((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize.GetHashCode();
					goto IL_015c;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneCultivatesScriptCompleteReq)(this)).ScriptId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00a9;
					}
					IL_015c:
					num = 2;
					continue;
					IL_00a9:
					num = 9;
					continue;
					IL_00fb:
					num = 1;
					continue;
					IL_00b4:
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
						goto __obf_state_800_default;
			__obf_state_800_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteReq)(this)).ScriptId));
				goto IL_00bd;
			__obf_state_800_3:
				if (((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize != 0)
				{
					goto __obf_state_800_4;
				}
				goto IL_008a;
			__obf_state_800_9:
				if (((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl.Length != 0)
				{
					goto __obf_state_800_6;
				}
				goto IL_0147;
			__obf_state_800_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize));
				goto IL_008a;
			__obf_state_800_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_800_default:
				if (((ZoneCultivatesScriptCompleteReq)(this)).ScriptId != 0)
				{
					goto __obf_state_800_5;
				}
				goto IL_00bd;
			__obf_state_800_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5));
				goto IL_0152;
			__obf_state_800_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl));
				goto IL_0147;
			__obf_state_800_1:
				if (_unknownFields != null)
				{
					goto __obf_state_800_7;
				}
				return;
			__obf_state_800_0:
				{
					if (((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5.Length != 0)
					{
						goto __obf_state_800_2;
					}
					goto IL_0152;
				}
			IL_00bd:
				goto __obf_state_800_9;
			IL_0152:
				goto __obf_state_800_3;
			IL_008a:
				goto __obf_state_800_1;
			IL_0147:
				goto __obf_state_800_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00d4;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteReq)(this)).ScriptId))));
					goto IL_0152;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivatesScriptCompleteReq)(this)).ScriptId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0152;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ec;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize));
					goto IL_00d4;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5));
					goto IL_00c9;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl))));
					goto IL_00ec;
				case 9:
					{
						if (((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5.Length != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00c9;
					}
					IL_00c9:
					num = 7;
					continue;
					IL_0152:
					num = 1;
					continue;
					IL_00ec:
					num = 9;
					continue;
					IL_00d4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatesScriptCompleteReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_801_default;
			__obf_state_801_5:
				((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl = (string)(((ZoneCultivatesScriptCompleteReq)(other)).PictureUrl);
				goto IL_012e;
			__obf_state_801_8:
				((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize = (((ZoneCultivatesScriptCompleteReq)(other)).PictureFileSize);
				goto IL_0144;
			__obf_state_801_1:
				if (((ZoneCultivatesScriptCompleteReq)(other)).PictureMd5.Length != 0)
				{
					goto __obf_state_801_7;
				}
				goto IL_00aa;
			__obf_state_801_2:
				((ZoneCultivatesScriptCompleteReq)(this)).ScriptId = (((ZoneCultivatesScriptCompleteReq)(other)).ScriptId);
				goto IL_0055;
			__obf_state_801_7:
				((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5 = (string)(((ZoneCultivatesScriptCompleteReq)(other)).PictureMd5);
				goto IL_00aa;
			__obf_state_801_default:
				if (((ZoneCultivatesScriptCompleteReq)(other)).ScriptId != 0)
				{
					goto __obf_state_801_2;
				}
				goto IL_0055;
			__obf_state_801_0:
				if (((ZoneCultivatesScriptCompleteReq)(other)).PictureUrl.Length != 0)
				{
					goto __obf_state_801_5;
				}
				goto IL_012e;
			__obf_state_801_6:
				if (((ZoneCultivatesScriptCompleteReq)(other)).PictureFileSize != 0)
				{
					goto __obf_state_801_8;
				}
				goto IL_0144;
			__obf_state_801_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0144:
				goto __obf_state_801_4;
			IL_0055:
				goto __obf_state_801_0;
			IL_012e:
				goto __obf_state_801_1;
			IL_00aa:
				goto __obf_state_801_6;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 10:
						((ZoneCultivatesScriptCompleteReq)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((ZoneCultivatesScriptCompleteReq)(this)).PictureMd5 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						if (num2 == (uint)32)
						{
							num = 3;
							continue;
						}
						goto IL_013b;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 != (uint)8) ? 6 : 10);
						continue;
					case 1:
						num = ((num2 != (uint)(26)) ? 8 : 5);
						continue;
					case 3:
						((ZoneCultivatesScriptCompleteReq)(this)).PictureFileSize = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 == (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_013b;
					case 2:
						((ZoneCultivatesScriptCompleteReq)(this)).PictureUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						{
							num = ((num2 > (uint)18) ? 1 : 7);
							continue;
						}
						IL_013b:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
