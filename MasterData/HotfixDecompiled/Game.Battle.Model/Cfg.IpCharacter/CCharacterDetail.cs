namespace Cfg.IpCharacter
{
	public sealed class CCharacterDetail : IMessage<CCharacterDetail>, IMessage, IEquatable<CCharacterDetail>, IDeepCloneable<CCharacterDetail>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterDetail> _parser = new MessageParser<CCharacterDetail>(() => new CCharacterDetail());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private IPCharacterEnum iD_;

		public const int ShortDescFieldNumber = 2;

		private string shortDesc_ = "";

		public const int TagDesc1FieldNumber = 3;

		private string tagDesc1_ = "";

		public const int TagDesc2FieldNumber = 4;

		private string tagDesc2_ = "";

		public const int TagDesc3FieldNumber = 5;

		private string tagDesc3_ = "";

		public const int LongDescFieldNumber = 6;

		private string longDesc_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterDetail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CCharacterDetail.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ShortDesc
		{
			get
			{
				return shortDesc_;
			}
			set
			{
				shortDesc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TagDesc1
		{
			get
			{
				return tagDesc1_;
			}
			set
			{
				tagDesc1_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TagDesc2
		{
			get
			{
				return tagDesc2_;
			}
			set
			{
				tagDesc2_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TagDesc3
		{
			get
			{
				return tagDesc3_;
			}
			set
			{
				tagDesc3_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string LongDesc
		{
			get
			{
				return longDesc_;
			}
			set
			{
				longDesc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CCharacterDetail()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterDetail(CCharacterDetail other)
			: this()
		{
			iD_ = other.iD_;
			shortDesc_ = other.shortDesc_;
			tagDesc1_ = other.tagDesc1_;
			tagDesc2_ = other.tagDesc2_;
			tagDesc3_ = other.tagDesc3_;
			longDesc_ = other.longDesc_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterDetail Clone()
		{
			return new CCharacterDetail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CCharacterDetail)(this)).Equals((Cfg.IpCharacter.CCharacterDetail)(other as CCharacterDetail));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterDetail other)
		{
			int num = ((other != null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((Cfg.IpCharacter.CCharacterDetail)(this)).ID != ((Cfg.IpCharacter.CCharacterDetail)(other)).ID) ? 3 : 0);
					break;
				case 8:
					num = ((((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3 != ((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc3) ? 12 : 5);
					break;
				case 7:
					num = ((!(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2 != ((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc2)) ? 8 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1 != ((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc1) ? 14 : 7);
					break;
				case 13:
					return (byte)(1) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc != ((Cfg.IpCharacter.CCharacterDetail)(other)).LongDesc) ? 10 : 15);
					break;
				case 10:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 13 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc != ((Cfg.IpCharacter.CCharacterDetail)(other)).ShortDesc) ? 1 : 2);
					break;
				case 12:
					return (byte)(0) != 0;
				case 15:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= ((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2.GetHashCode();
					goto IL_019e;
				case 4:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00d9;
				case 7:
					num2 ^= ((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc.GetHashCode();
					goto IL_00a0;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 10:
					num2 ^= ((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc.GetHashCode();
					goto IL_00ce;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1.GetHashCode()));
					goto IL_020c;
				case 1:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_020c;
				case 6:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_019e;
				case 13:
					num2 ^= ((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3.GetHashCode();
					goto IL_00d9;
				case 8:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00ce;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).ID != IPCharacterEnum.None)
					{
						num = 12;
						continue;
					}
					goto IL_0061;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 12:
					num2 ^= ((Cfg.IpCharacter.CCharacterDetail)(this)).ID.GetHashCode();
					goto IL_0061;
				case 2:
					{
						if (((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc.Length != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00a0;
					}
					IL_00a0:
					num = 1;
					continue;
					IL_0061:
					num = 2;
					continue;
					IL_019e:
					num = 4;
					continue;
					IL_00d9:
					num = 8;
					continue;
					IL_020c:
					num = 6;
					continue;
					IL_00ce:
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
						goto __obf_state_806_default;
			__obf_state_806_default:
				if (((Cfg.IpCharacter.CCharacterDetail)(this)).ID != IPCharacterEnum.None)
				{
					goto __obf_state_806_8;
				}
				goto IL_0101;
			__obf_state_806_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc));
				goto IL_0151;
			__obf_state_806_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2));
				goto IL_0120;
			__obf_state_806_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3));
				goto IL_019d;
			__obf_state_806_9:
				if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3.Length != 0)
				{
					goto __obf_state_806_4;
				}
				goto IL_019d;
			__obf_state_806_2:
				if (_unknownFields != null)
				{
					goto __obf_state_806_11;
				}
				return;
			__obf_state_806_6:
				if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2.Length != 0)
				{
					goto __obf_state_806_12;
				}
				goto IL_0120;
			__obf_state_806_0:
				if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1.Length != 0)
				{
					goto __obf_state_806_5;
				}
				goto IL_01bf;
			__obf_state_806_10:
				if (((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc.Length != 0)
				{
					goto __obf_state_806_13;
				}
				goto IL_0151;
			__obf_state_806_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CCharacterDetail)(this)).ID));
				goto IL_0101;
			__obf_state_806_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_806_1:
				if (((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc.Length != 0)
				{
					goto __obf_state_806_7;
				}
				goto IL_0167;
			__obf_state_806_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1));
				goto IL_01bf;
			__obf_state_806_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc));
					goto IL_0167;
				}
			IL_0167:
				goto __obf_state_806_0;
			IL_0120:
				goto __obf_state_806_9;
			IL_01bf:
				goto __obf_state_806_6;
			IL_0151:
				goto __obf_state_806_2;
			IL_0101:
				goto __obf_state_806_1;
			IL_019d:
				goto __obf_state_806_10;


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
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01aa;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc));
					goto IL_0071;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CCharacterDetail)(this)).ID))));
					goto IL_00ce;
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).ID != IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_00ce;
				case 8:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0259;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc));
					goto IL_01aa;
				case 2:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0071;
				case 9:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01b5;
				case 6:
					if (((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_019f;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2))));
					goto IL_019f;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1))));
					goto IL_01b5;
				case 10:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3))));
						goto IL_0259;
					}
					IL_0071:
					num = 9;
					continue;
					IL_019f:
					num = 8;
					continue;
					IL_01b5:
					num = 6;
					continue;
					IL_01aa:
					num = 7;
					continue;
					IL_0259:
					num = 0;
					continue;
					IL_00ce:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterDetail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_807_default;
			__obf_state_807_7:
				if (((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc2.Length != 0)
				{
					goto __obf_state_807_6;
				}
				goto IL_0137;
			__obf_state_807_11:
				((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1 = (string)(((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc1);
				goto IL_00be;
			__obf_state_807_5:
				if (((Cfg.IpCharacter.CCharacterDetail)(other)).LongDesc.Length != 0)
				{
					goto __obf_state_807_3;
				}
				goto IL_009b;
			__obf_state_807_3:
				((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc = (string)(((Cfg.IpCharacter.CCharacterDetail)(other)).LongDesc);
				goto IL_009b;
			__obf_state_807_4:
				((Cfg.IpCharacter.CCharacterDetail)(this)).ID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CCharacterDetail)(other)).ID);
				goto IL_00ec;
			__obf_state_807_8:
				if (((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc3.Length != 0)
				{
					goto __obf_state_807_9;
				}
				goto IL_004a;
			__obf_state_807_9:
				((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3 = (string)(((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc3);
				goto IL_004a;
			__obf_state_807_10:
				((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc = (string)(((Cfg.IpCharacter.CCharacterDetail)(other)).ShortDesc);
				goto IL_014d;
			__obf_state_807_1:
				if (((Cfg.IpCharacter.CCharacterDetail)(other)).ShortDesc.Length != 0)
				{
					goto __obf_state_807_10;
				}
				goto IL_014d;
			__obf_state_807_default:
				if (((Cfg.IpCharacter.CCharacterDetail)(other)).ID != IPCharacterEnum.None)
				{
					goto __obf_state_807_4;
				}
				goto IL_00ec;
			__obf_state_807_6:
				((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2 = (string)(((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc2);
				goto IL_0137;
			__obf_state_807_12:
				if (((Cfg.IpCharacter.CCharacterDetail)(other)).TagDesc1.Length != 0)
				{
					goto __obf_state_807_11;
				}
				goto IL_00be;
			__obf_state_807_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_807_0;
			IL_00be:
				goto __obf_state_807_7;
			IL_014d:
				goto __obf_state_807_12;
			IL_004a:
				goto __obf_state_807_5;
			IL_00ec:
				goto __obf_state_807_1;
			IL_0137:
				goto __obf_state_807_8;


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
					case 0:
						num = ((num2 != (uint)(42)) ? 3 : 7);
						continue;
					case 9:
						((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc1 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 8:
						num = ((num2 != (uint)8) ? 11 : 6);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.IpCharacter.CCharacterDetail)(this)).ID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc2 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						num = ((num2 == (uint)34) ? 10 : 0);
						continue;
					case 12:
						((Cfg.IpCharacter.CCharacterDetail)(this)).LongDesc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						if (num2 == (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 12;
							continue;
						}
						goto IL_005a;
					case 11:
						num = ((num2 != (uint)18) ? 5 : 14);
						continue;
					default:
						num = ((num2 <= (uint)(26)) ? 8 : 1);
						continue;
					case 7:
						((Cfg.IpCharacter.CCharacterDetail)(this)).TagDesc3 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						((Cfg.IpCharacter.CCharacterDetail)(this)).ShortDesc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						{
							if (num2 == (uint)(26))
							{
								num = 9;
								continue;
							}
							goto IL_005a;
						}
						IL_005a:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
