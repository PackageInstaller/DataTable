namespace Cfg.Cultivation
{
	public sealed class StoryScriptSettleWinCfg : IMessage<StoryScriptSettleWinCfg>, IMessage, IEquatable<StoryScriptSettleWinCfg>, IDeepCloneable<StoryScriptSettleWinCfg>, IBufferMessage
	{
		private static readonly MessageParser<StoryScriptSettleWinCfg> _parser = new MessageParser<StoryScriptSettleWinCfg>(() => new StoryScriptSettleWinCfg());

		private UnknownFieldSet _unknownFields;

		public const int IPIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum iPID_;

		public const int WinImageFieldNumber = 2;

		private string winImage_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<StoryScriptSettleWinCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.StoryScriptSettleWinCfg.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IPID
		{
			get
			{
				return iPID_;
			}
			set
			{
				iPID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string WinImage
		{
			get
			{
				return winImage_;
			}
			set
			{
				winImage_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public StoryScriptSettleWinCfg()
		{
		}

		[DebuggerNonUserCode]
		public StoryScriptSettleWinCfg(StoryScriptSettleWinCfg other)
			: this()
		{
			iPID_ = other.iPID_;
			winImage_ = other.winImage_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryScriptSettleWinCfg Clone()
		{
			return new StoryScriptSettleWinCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).Equals((Cfg.Cultivation.StoryScriptSettleWinCfg)(other as StoryScriptSettleWinCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryScriptSettleWinCfg other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage != ((Cfg.Cultivation.StoryScriptSettleWinCfg)(other)).WinImage) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = ((other == this) ? 2 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID != ((Cfg.Cultivation.StoryScriptSettleWinCfg)(other)).IPID) ? 6 : 3);
					break;
				case 4:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID.GetHashCode();
					goto IL_00d3;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_00d3;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005f;
				case 3:
					{
						num2 ^= ((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage.GetHashCode();
						goto IL_005f;
					}
					IL_005f:
					num = 2;
					continue;
					IL_00d3:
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
						goto __obf_state_981_default;
			__obf_state_981_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_981_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage));
				goto IL_00cf;
			__obf_state_981_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID));
				goto IL_00f0;
			__obf_state_981_3:
				if (_unknownFields != null)
				{
					goto __obf_state_981_0;
				}
				return;
			__obf_state_981_default:
				if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_981_1;
				}
				goto IL_00f0;
			__obf_state_981_2:
				{
					if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage.Length != 0)
					{
						goto __obf_state_981_4;
					}
					goto IL_00cf;
				}
			IL_00cf:
				goto __obf_state_981_3;
			IL_00f0:
				goto __obf_state_981_2;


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
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage))));
					goto IL_00f6;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID));
					goto IL_0063;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0063;
				case 2:
					{
						if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00f6;
					}
					IL_0063:
					num = 2;
					continue;
					IL_00f6:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryScriptSettleWinCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_982_default;
			__obf_state_982_1:
				if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(other)).WinImage.Length != 0)
				{
					goto __obf_state_982_3;
				}
				goto IL_0085;
			__obf_state_982_0:
				((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Cultivation.StoryScriptSettleWinCfg)(other)).IPID);
				goto IL_002c;
			__obf_state_982_3:
				((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage = (string)(((Cfg.Cultivation.StoryScriptSettleWinCfg)(other)).WinImage);
				goto IL_0085;
			__obf_state_982_default:
				if (((Cfg.Cultivation.StoryScriptSettleWinCfg)(other)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_982_0;
				}
				goto IL_002c;
			__obf_state_982_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0085:
				goto __obf_state_982_2;
			IL_002c:
				goto __obf_state_982_1;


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
						((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 == (uint)18) ? 2 : 0);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						((Cfg.Cultivation.StoryScriptSettleWinCfg)(this)).WinImage = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
