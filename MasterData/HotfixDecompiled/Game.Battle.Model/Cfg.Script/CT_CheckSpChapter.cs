namespace Cfg.Script
{
	public sealed class CT_CheckSpChapter : IMessage<CT_CheckSpChapter>, IMessage, IEquatable<CT_CheckSpChapter>, IDeepCloneable<CT_CheckSpChapter>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckSpChapter> _parser = new MessageParser<CT_CheckSpChapter>(() => new CT_CheckSpChapter());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int SpChapterIDFieldNumber = 2;

		private int spChapterID_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckSpChapter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckSpChapter.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SpChapterID
		{
			get
			{
				return spChapterID_;
			}
			set
			{
				spChapterID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapter()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapter(CT_CheckSpChapter other)
			: this()
		{
			invert_ = other.invert_;
			spChapterID_ = other.spChapterID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapter Clone()
		{
			return new CT_CheckSpChapter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckSpChapter)(this)).Equals((Cfg.Script.CT_CheckSpChapter)(other as CT_CheckSpChapter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckSpChapter other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID != ((Cfg.Script.CT_CheckSpChapter)(other)).SpChapterID) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Script.CT_CheckSpChapter)(this)).Invert != ((Cfg.Script.CT_CheckSpChapter)(other)).Invert) ? 7 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 1 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 2:
					if (((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0055;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckSpChapter)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_0040;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID.GetHashCode();
					goto IL_0055;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						num2 ^= ((Cfg.Script.CT_CheckSpChapter)(this)).Invert.GetHashCode();
						goto IL_0040;
					}
					IL_0040:
					num = 2;
					continue;
					IL_0055:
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
						goto __obf_state_498_default;
			__obf_state_498_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_498_0:
				if (((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID != 0)
				{
					goto __obf_state_498_1;
				}
				goto IL_0077;
			__obf_state_498_5:
				if (_unknownFields != null)
				{
					goto __obf_state_498_4;
				}
				return;
			__obf_state_498_default:
				if (((Cfg.Script.CT_CheckSpChapter)(this)).Invert)
				{
					goto __obf_state_498_3;
				}
				goto IL_004b;
			__obf_state_498_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID));
				goto IL_0077;
			__obf_state_498_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckSpChapter)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_498_0;
			IL_0077:
				goto __obf_state_498_5;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a1;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID))));
					goto IL_00a1;
				case 4:
					num2 += 2;
					goto IL_004d;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.CT_CheckSpChapter)(this)).Invert)
						{
							num = 4;
							continue;
						}
						goto IL_004d;
					}
					IL_00a1:
					num = 3;
					continue;
					IL_004d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckSpChapter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_499_default;
			__obf_state_499_4:
				if (((Cfg.Script.CT_CheckSpChapter)(other)).SpChapterID != 0)
				{
					goto __obf_state_499_0;
				}
				goto IL_003b;
			__obf_state_499_1:
				((Cfg.Script.CT_CheckSpChapter)(this)).Invert = ((((Cfg.Script.CT_CheckSpChapter)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_005b;
			__obf_state_499_0:
				((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID = (((Cfg.Script.CT_CheckSpChapter)(other)).SpChapterID);
				goto IL_003b;
			__obf_state_499_default:
				if (((Cfg.Script.CT_CheckSpChapter)(other)).Invert)
				{
					goto __obf_state_499_1;
				}
				goto IL_005b;
			__obf_state_499_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003b:
				goto __obf_state_499_3;
			IL_005b:
				goto __obf_state_499_4;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Script.CT_CheckSpChapter)(this)).SpChapterID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 3:
						((Cfg.Script.CT_CheckSpChapter)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
