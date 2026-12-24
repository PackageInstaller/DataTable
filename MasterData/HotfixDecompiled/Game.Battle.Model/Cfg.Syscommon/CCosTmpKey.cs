namespace Cfg.Syscommon
{
	public sealed class CCosTmpKey : IMessage<CCosTmpKey>, IMessage, IEquatable<CCosTmpKey>, IDeepCloneable<CCosTmpKey>, IBufferMessage
	{
		private static readonly MessageParser<CCosTmpKey> _parser = new MessageParser<CCosTmpKey>(() => new CCosTmpKey());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int SECRETIDFieldNumber = 3;

		private string sECRETID_ = "";

		public const int SECRETKEYFieldNumber = 4;

		private string sECRETKEY_ = "";

		public const int RegionFieldNumber = 5;

		private string region_ = "";

		public const int ActionFieldNumber = 6;

		private static readonly FieldCodec<string> _repeated_action_codec = FieldCodec.ForString(((uint)ExprUtility.Multiply((204414885), (71198922))));

		private readonly RepeatedField<string> action_ = new RepeatedField<string>();

		public const int UidFieldNumber = 7;

		private string uid_ = "";

		public const int PathFieldNumber = 8;

		private string path_ = "";

		public const int DurationSecondsFieldNumber = 9;

		private int durationSeconds_;

		[DebuggerNonUserCode]
		public static MessageParser<CCosTmpKey> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCosTmpKey.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string SECRETID
		{
			get
			{
				return sECRETID_;
			}
			set
			{
				sECRETID_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string SECRETKEY
		{
			get
			{
				return sECRETKEY_;
			}
			set
			{
				sECRETKEY_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Region
		{
			get
			{
				return region_;
			}
			set
			{
				region_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<string> Action => action_;

		[DebuggerNonUserCode]
		public string Uid
		{
			get
			{
				return uid_;
			}
			set
			{
				uid_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Path
		{
			get
			{
				return path_;
			}
			set
			{
				path_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int DurationSeconds
		{
			get
			{
				return durationSeconds_;
			}
			set
			{
				durationSeconds_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCosTmpKey()
		{
		}

		[DebuggerNonUserCode]
		public CCosTmpKey(CCosTmpKey other)
			: this()
		{
			type_ = other.type_;
			name_ = other.name_;
			sECRETID_ = other.sECRETID_;
			sECRETKEY_ = other.sECRETKEY_;
			region_ = other.region_;
			action_ = ((RepeatedField<string>)(other.action_)).Clone();
			uid_ = other.uid_;
			path_ = other.path_;
			durationSeconds_ = other.durationSeconds_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCosTmpKey Clone()
		{
			return new CCosTmpKey(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCosTmpKey)(this)).Equals((CCosTmpKey)(other as CCosTmpKey));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCosTmpKey other)
		{
			int num = ((other != null) ? 20 : 13);
			while (true)
			{
				switch (num)
				{
				case 21:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 12:
					num = ((!(((CCosTmpKey)(this)).Path != ((CCosTmpKey)(other)).Path)) ? 8 : 6);
					break;
				case 20:
					num = ((other == this) ? 16 : 11);
					break;
				case 17:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<string>)(action_)).Equals((RepeatedField<string>)(other.action_)) ? 3 : 17);
					break;
				case 7:
					return (byte)(0) != 0;
				case 8:
					num = ((((CCosTmpKey)(this)).DurationSeconds != ((CCosTmpKey)(other)).DurationSeconds) ? 21 : 19);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((!(((CCosTmpKey)(this)).SECRETKEY != ((CCosTmpKey)(other)).SECRETKEY)) ? 15 : 5);
					break;
				case 3:
					num = ((((CCosTmpKey)(this)).Uid != ((CCosTmpKey)(other)).Uid) ? 7 : 12);
					break;
				case 14:
					num = ((!(((CCosTmpKey)(this)).SECRETID != ((CCosTmpKey)(other)).SECRETID)) ? 10 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!(((CCosTmpKey)(this)).Name != ((CCosTmpKey)(other)).Name)) ? 14 : 9);
					break;
				case 16:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					num = ((((CCosTmpKey)(this)).Region != ((CCosTmpKey)(other)).Region) ? 18 : 2);
					break;
				case 11:
					num = ((((CCosTmpKey)(this)).Type == ((CCosTmpKey)(other)).Type) ? 1 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 19:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (((CCosTmpKey)(this)).Path.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0287;
				case 6:
					num2 = ExprUtility.Xor((num2), (((CCosTmpKey)(this)).Region.GetHashCode()));
					goto IL_00f8;
				case 3:
					num2 ^= ((CCosTmpKey)(this)).Type.GetHashCode();
					goto IL_0163;
				case 16:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 15:
					num2 ^= ((CCosTmpKey)(this)).SECRETID.GetHashCode();
					goto IL_0203;
				case 1:
					if (((CCosTmpKey)(this)).SECRETID.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0203;
				case 13:
					num2 ^= ((CCosTmpKey)(this)).Name.GetHashCode();
					goto IL_00a4;
				case 17:
					if (((CCosTmpKey)(this)).SECRETKEY.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0158;
				case 7:
					num2 = ExprUtility.Xor((num2), (((CCosTmpKey)(this)).Path.GetHashCode()));
					goto IL_0287;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CCosTmpKey)(this)).SECRETKEY.GetHashCode()));
					goto IL_0158;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (action_.GetHashCode()));
					if (((CCosTmpKey)(this)).Uid.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01ae;
				case 12:
					num2 ^= ((CCosTmpKey)(this)).Uid.GetHashCode();
					goto IL_01ae;
				case 10:
					if (((CCosTmpKey)(this)).Region.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00f8;
				case 5:
					if (((CCosTmpKey)(this)).DurationSeconds != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c5;
				default:
					num2 = 1;
					if (((CCosTmpKey)(this)).Type != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0163;
				case 4:
					num2 ^= ((CCosTmpKey)(this)).DurationSeconds.GetHashCode();
					goto IL_00c5;
				case 11:
					{
						if (((CCosTmpKey)(this)).Name.Length != 0)
						{
							num = 13;
							continue;
						}
						goto IL_00a4;
					}
					IL_0287:
					num = 5;
					continue;
					IL_00c5:
					num = 16;
					continue;
					IL_0163:
					num = 11;
					continue;
					IL_01ae:
					num = 9;
					continue;
					IL_00f8:
					num = 2;
					continue;
					IL_0158:
					num = 10;
					continue;
					IL_00a4:
					num = 1;
					continue;
					IL_0203:
					num = 17;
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
						goto __obf_state_367_default;
			__obf_state_367_1:
				if (((CCosTmpKey)(this)).SECRETID.Length != 0)
				{
					goto __obf_state_367_15;
				}
				goto IL_02fd;
			__obf_state_367_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCosTmpKey)(this)).Uid));
				goto IL_024d;
			__obf_state_367_11:
				((RepeatedField<string>)(action_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_action_codec));
				if (((CCosTmpKey)(this)).Uid.Length != 0)
				{
					goto __obf_state_367_2;
				}
				goto IL_024d;
			__obf_state_367_4:
				if (_unknownFields != null)
				{
					goto __obf_state_367_5;
				}
				return;
			__obf_state_367_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCosTmpKey)(this)).Path));
				goto IL_02d4;
			__obf_state_367_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCosTmpKey)(this)).Region));
				goto IL_0168;
			__obf_state_367_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCosTmpKey)(this)).Name));
				goto IL_026e;
			__obf_state_367_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCosTmpKey)(this)).Type));
				goto IL_0279;
			__obf_state_367_7:
				if (((CCosTmpKey)(this)).DurationSeconds != 0)
				{
					goto __obf_state_367_16;
				}
				goto IL_02f2;
			__obf_state_367_17:
				if (((CCosTmpKey)(this)).SECRETKEY.Length != 0)
				{
					goto __obf_state_367_8;
				}
				goto IL_015d;
			__obf_state_367_default:
				if (((CCosTmpKey)(this)).Type != 0)
				{
					goto __obf_state_367_12;
				}
				goto IL_0279;
			__obf_state_367_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCosTmpKey)(this)).DurationSeconds));
				goto IL_02f2;
			__obf_state_367_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCosTmpKey)(this)).SECRETID));
				goto IL_02fd;
			__obf_state_367_3:
				if (((CCosTmpKey)(this)).Path.Length != 0)
				{
					goto __obf_state_367_0;
				}
				goto IL_02d4;
			__obf_state_367_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_367_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCosTmpKey)(this)).SECRETKEY));
				goto IL_015d;
			__obf_state_367_9:
				if (((CCosTmpKey)(this)).Name.Length != 0)
				{
					goto __obf_state_367_14;
				}
				goto IL_026e;
			__obf_state_367_10:
				{
					if (((CCosTmpKey)(this)).Region.Length != 0)
					{
						goto __obf_state_367_13;
					}
					goto IL_0168;
				}
			IL_02fd:
				goto __obf_state_367_17;
			IL_015d:
				goto __obf_state_367_10;
			IL_024d:
				goto __obf_state_367_3;
			IL_02f2:
				goto __obf_state_367_4;
			IL_0279:
				goto __obf_state_367_9;
			IL_026e:
				goto __obf_state_367_1;
			IL_0168:
				goto __obf_state_367_11;
			IL_02d4:
				goto __obf_state_367_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 += ((RepeatedField<string>)(action_)).CalculateSize((FieldCodec<string>)(_repeated_action_codec));
					if (((CCosTmpKey)(this)).Uid.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_02c8;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CCosTmpKey)(this)).Path))))));
					goto IL_0224;
				case 3:
					if (((CCosTmpKey)(this)).Path.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0224;
				case 8:
					if (((CCosTmpKey)(this)).SECRETKEY.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0347;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCosTmpKey)(this)).Type))));
					goto IL_02d3;
				case 14:
					if (((CCosTmpKey)(this)).DurationSeconds != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0173;
				case 12:
					if (((CCosTmpKey)(this)).Region.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ef;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CCosTmpKey)(this)).SECRETKEY));
					goto IL_0347;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CCosTmpKey)(this)).Region))));
					goto IL_00ef;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CCosTmpKey)(this)).Name))))));
					goto IL_032c;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCosTmpKey)(this)).DurationSeconds));
					goto IL_0173;
				case 16:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CCosTmpKey)(this)).Uid))));
					goto IL_02c8;
				case 9:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CCosTmpKey)(this)).SECRETID))));
					goto IL_009e;
				default:
					num2 = 0;
					if (((CCosTmpKey)(this)).Type != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02d3;
				case 17:
					if (((CCosTmpKey)(this)).SECRETID.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_009e;
				case 1:
					{
						if (((CCosTmpKey)(this)).Name.Length != 0)
						{
							num = 0;
							continue;
						}
						goto IL_032c;
					}
					IL_0347:
					num = 12;
					continue;
					IL_009e:
					num = 8;
					continue;
					IL_02c8:
					num = 3;
					continue;
					IL_032c:
					num = 17;
					continue;
					IL_00ef:
					num = 11;
					continue;
					IL_0224:
					num = 14;
					continue;
					IL_0173:
					num = 9;
					continue;
					IL_02d3:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCosTmpKey other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_368_default;
			__obf_state_368_2:
				((CCosTmpKey)(this)).Uid = (string)(((CCosTmpKey)(other)).Uid);
				goto IL_00d6;
			__obf_state_368_0:
				if (((CCosTmpKey)(other)).Path.Length != 0)
				{
					goto __obf_state_368_7;
				}
				goto IL_009e;
			__obf_state_368_9:
				((CCosTmpKey)(this)).Name = (string)(((CCosTmpKey)(other)).Name);
				goto IL_020d;
			__obf_state_368_default:
				if (((CCosTmpKey)(other)).Type != 0)
				{
					goto __obf_state_368_16;
				}
				goto IL_0155;
			__obf_state_368_7:
				((CCosTmpKey)(this)).Path = (string)(((CCosTmpKey)(other)).Path);
				goto IL_009e;
			__obf_state_368_13:
				if (((CCosTmpKey)(other)).Region.Length != 0)
				{
					goto __obf_state_368_6;
				}
				goto IL_008b;
			__obf_state_368_16:
				((CCosTmpKey)(this)).Type = (((CCosTmpKey)(other)).Type);
				goto IL_0155;
			__obf_state_368_1:
				if (((CCosTmpKey)(other)).Name.Length != 0)
				{
					goto __obf_state_368_9;
				}
				goto IL_020d;
			__obf_state_368_4:
				if (((CCosTmpKey)(other)).DurationSeconds != 0)
				{
					goto __obf_state_368_14;
				}
				goto IL_0160;
			__obf_state_368_12:
				((CCosTmpKey)(this)).SECRETID = (string)(((CCosTmpKey)(other)).SECRETID);
				goto IL_011b;
			__obf_state_368_5:
				if (((CCosTmpKey)(other)).SECRETID.Length != 0)
				{
					goto __obf_state_368_12;
				}
				goto IL_011b;
			__obf_state_368_6:
				((CCosTmpKey)(this)).Region = (string)(((CCosTmpKey)(other)).Region);
				goto IL_008b;
			__obf_state_368_3:
				((RepeatedField<string>)(action_)).Add((IEnumerable<string>)(other.action_));
				if (((CCosTmpKey)(other)).Uid.Length != 0)
				{
					goto __obf_state_368_2;
				}
				goto IL_00d6;
			__obf_state_368_10:
				if (((CCosTmpKey)(other)).SECRETKEY.Length != 0)
				{
					goto __obf_state_368_8;
				}
				goto IL_029a;
			__obf_state_368_14:
				((CCosTmpKey)(this)).DurationSeconds = (((CCosTmpKey)(other)).DurationSeconds);
				goto IL_0160;
			__obf_state_368_8:
				((CCosTmpKey)(this)).SECRETKEY = (string)(((CCosTmpKey)(other)).SECRETKEY);
				goto IL_029a;
			__obf_state_368_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0155:
				goto __obf_state_368_1;
			IL_029a:
				goto __obf_state_368_13;
			IL_020d:
				goto __obf_state_368_5;
			IL_011b:
				goto __obf_state_368_10;
			IL_0160:
				goto __obf_state_368_15;
			IL_00d6:
				goto __obf_state_368_0;
			IL_009e:
				goto __obf_state_368_4;
			IL_008b:
				goto __obf_state_368_3;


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
					case 5:
						((CCosTmpKey)(this)).SECRETID = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						((CCosTmpKey)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						num = ((num2 != (uint)(26)) ? 3 : 5);
						continue;
					case 19:
						num = ((num2 == (uint)8) ? 16 : 4);
						continue;
					case 0:
						((CCosTmpKey)(this)).DurationSeconds = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((CCosTmpKey)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if (num2 != (uint)(50))
						{
							goto IL_034f;
						}
						num = 22;
						continue;
					case 8:
						((CCosTmpKey)(this)).Uid = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 15:
						num = ((num2 <= (uint)(50)) ? 9 : 11);
						continue;
					case 7:
						if (num2 != (uint)72)
						{
							goto IL_034f;
						}
						num = 0;
						continue;
					case 9:
						num = ((num2 == (uint)(42)) ? 2 : 1);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						num = ((num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 8 : 17);
						continue;
					case 3:
						if (num2 == (uint)34)
						{
							num = 13;
							continue;
						}
						goto IL_034f;
					case 4:
						if (num2 != (uint)18)
						{
							goto IL_034f;
						}
						num = 18;
						continue;
					case 13:
						((CCosTmpKey)(this)).SECRETKEY = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						num = ((num2 <= (uint)18) ? 19 : 21);
						continue;
					case 17:
						num = ((num2 == (uint)66) ? 20 : 7);
						continue;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 20:
						((CCosTmpKey)(this)).Path = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 > (uint)34) ? 15 : 10);
						continue;
					case 2:
						((CCosTmpKey)(this)).Region = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						{
							((RepeatedField<string>)(action_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_action_codec));
							break;
						}
						IL_034f:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
