namespace Cfg.Actquestioncollect
{
	public sealed class CQuestionnaire : IMessage<CQuestionnaire>, IMessage, IEquatable<CQuestionnaire>, IDeepCloneable<CQuestionnaire>, IBufferMessage
	{
		private static readonly MessageParser<CQuestionnaire> _parser = new MessageParser<CQuestionnaire>(() => new CQuestionnaire());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		public const int QuestionnaireIDFieldNumber = 2;

		private int questionnaireID_;

		public const int TaskIDFieldNumber = 3;

		private int taskID_;

		public const int NameFieldNumber = 4;

		private string name_ = "";

		public const int UrlFieldNumber = 5;

		private string url_ = "";

		public const int PriorityFieldNumber = 6;

		private int priority_;

		[DebuggerNonUserCode]
		public static MessageParser<CQuestionnaire> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActquestioncollectReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CQuestionnaire.Descriptor;

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int QuestionnaireID
		{
			get
			{
				return questionnaireID_;
			}
			set
			{
				questionnaireID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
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
		public string Url
		{
			get
			{
				return url_;
			}
			set
			{
				url_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CQuestionnaire()
		{
		}

		[DebuggerNonUserCode]
		public CQuestionnaire(CQuestionnaire other)
			: this()
		{
			actID_ = other.actID_;
			questionnaireID_ = other.questionnaireID_;
			taskID_ = other.taskID_;
			name_ = other.name_;
			url_ = other.url_;
			priority_ = other.priority_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CQuestionnaire Clone()
		{
			return new CQuestionnaire(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CQuestionnaire)(this)).Equals((CQuestionnaire)(other as CQuestionnaire));
		}

		[DebuggerNonUserCode]
		public bool Equals(CQuestionnaire other)
		{
			int num = ((other != null) ? 12 : 14);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!(((CQuestionnaire)(this)).Url != ((CQuestionnaire)(other)).Url)) ? 5 : 9);
					break;
				case 1:
					num = ((!(((CQuestionnaire)(this)).Name != ((CQuestionnaire)(other)).Name)) ? 7 : 11);
					break;
				case 15:
					num = ((((CQuestionnaire)(this)).TaskID == ((CQuestionnaire)(other)).TaskID) ? 1 : 10);
					break;
				case 12:
					num = ((other == this) ? 0 : 8);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				case 11:
					return (byte)(0) != 0;
				case 3:
					num = ((((CQuestionnaire)(this)).QuestionnaireID != ((CQuestionnaire)(other)).QuestionnaireID) ? 4 : 15);
					break;
				case 5:
					num = ((((CQuestionnaire)(this)).Priority != ((CQuestionnaire)(other)).Priority) ? 6 : 2);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((CQuestionnaire)(this)).ActID == ((CQuestionnaire)(other)).ActID) ? 3 : 13);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 2:
					num2 ^= ((CQuestionnaire)(this)).Url.GetHashCode();
					goto IL_0144;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CQuestionnaire)(this)).ActID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0112;
				case 12:
					if (((CQuestionnaire)(this)).QuestionnaireID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00bd;
				case 9:
					num2 ^= ((CQuestionnaire)(this)).QuestionnaireID.GetHashCode();
					goto IL_00bd;
				case 4:
					num2 ^= ((CQuestionnaire)(this)).Name.GetHashCode();
					goto IL_01c7;
				case 5:
					if (((CQuestionnaire)(this)).Url.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0144;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((CQuestionnaire)(this)).TaskID.GetHashCode();
					goto IL_014f;
				case 3:
					num2 ^= ((CQuestionnaire)(this)).ActID.GetHashCode();
					goto IL_0112;
				case 10:
					num2 = ExprUtility.Xor((num2), (((CQuestionnaire)(this)).Priority.GetHashCode()));
					goto IL_006e;
				case 13:
					if (((CQuestionnaire)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01c7;
				case 8:
					if (((CQuestionnaire)(this)).TaskID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_014f;
				case 11:
					{
						if (((CQuestionnaire)(this)).Priority != 0)
						{
							num = 10;
							continue;
						}
						goto IL_006e;
					}
					IL_0112:
					num = 12;
					continue;
					IL_006e:
					num = 7;
					continue;
					IL_014f:
					num = 13;
					continue;
					IL_01c7:
					num = 5;
					continue;
					IL_0144:
					num = 11;
					continue;
					IL_00bd:
					num = 8;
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
						goto __obf_state_1445_default;
			__obf_state_1445_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1445_default:
				if (((CQuestionnaire)(this)).ActID != 0)
				{
					goto __obf_state_1445_3;
				}
				goto IL_0172;
			__obf_state_1445_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1445_6;
				}
				return;
			__obf_state_1445_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CQuestionnaire)(this)).TaskID));
				goto IL_0146;
			__obf_state_1445_10:
				if (((CQuestionnaire)(this)).TaskID != 0)
				{
					goto __obf_state_1445_2;
				}
				goto IL_0146;
			__obf_state_1445_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CQuestionnaire)(this)).Url));
				goto IL_022e;
			__obf_state_1445_11:
				if (((CQuestionnaire)(this)).Priority != 0)
				{
					goto __obf_state_1445_8;
				}
				goto IL_0151;
			__obf_state_1445_5:
				if (((CQuestionnaire)(this)).Url.Length != 0)
				{
					goto __obf_state_1445_1;
				}
				goto IL_022e;
			__obf_state_1445_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CQuestionnaire)(this)).ActID));
				goto IL_0172;
			__obf_state_1445_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CQuestionnaire)(this)).Name));
				goto IL_01e7;
			__obf_state_1445_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CQuestionnaire)(this)).Priority));
				goto IL_0151;
			__obf_state_1445_7:
				if (((CQuestionnaire)(this)).QuestionnaireID != 0)
				{
					goto __obf_state_1445_9;
				}
				goto IL_0223;
			__obf_state_1445_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CQuestionnaire)(this)).QuestionnaireID));
				goto IL_0223;
			__obf_state_1445_12:
				{
					if (((CQuestionnaire)(this)).Name.Length != 0)
					{
						goto __obf_state_1445_0;
					}
					goto IL_01e7;
				}
			IL_0146:
				goto __obf_state_1445_12;
			IL_0223:
				goto __obf_state_1445_10;
			IL_01e7:
				goto __obf_state_1445_5;
			IL_0172:
				goto __obf_state_1445_7;
			IL_0151:
				goto __obf_state_1445_4;
			IL_022e:
				goto __obf_state_1445_11;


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
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CQuestionnaire)(this)).TaskID))));
					goto IL_008b;
				case 6:
					if (((CQuestionnaire)(this)).QuestionnaireID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00bb;
				case 2:
					if (((CQuestionnaire)(this)).Url.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_021d;
				case 5:
					if (((CQuestionnaire)(this)).TaskID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008b;
				case 1:
					if (((CQuestionnaire)(this)).Priority != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0096;
				case 13:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CQuestionnaire)(this)).Priority));
					goto IL_0096;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CQuestionnaire)(this)).QuestionnaireID))))));
					goto IL_00bb;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CQuestionnaire)(this)).ActID))));
					goto IL_0142;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CQuestionnaire)(this)).Url));
					goto IL_021d;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CQuestionnaire)(this)).Name))))));
					goto IL_012c;
				default:
					num2 = 0;
					if (((CQuestionnaire)(this)).ActID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0142;
				case 11:
					{
						if (((CQuestionnaire)(this)).Name.Length != 0)
						{
							num = 9;
							continue;
						}
						goto IL_012c;
					}
					IL_021d:
					num = 1;
					continue;
					IL_012c:
					num = 2;
					continue;
					IL_0142:
					num = 6;
					continue;
					IL_008b:
					num = 11;
					continue;
					IL_0096:
					num = 13;
					continue;
					IL_00bb:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CQuestionnaire other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1446_default;
			__obf_state_1446_default:
				if (((CQuestionnaire)(other)).ActID != 0)
				{
					goto __obf_state_1446_12;
				}
				goto IL_004c;
			__obf_state_1446_0:
				((CQuestionnaire)(this)).Priority = (((CQuestionnaire)(other)).Priority);
				goto IL_01dd;
			__obf_state_1446_4:
				if (((CQuestionnaire)(other)).Priority != 0)
				{
					goto __obf_state_1446_0;
				}
				goto IL_01dd;
			__obf_state_1446_12:
				((CQuestionnaire)(this)).ActID = (((CQuestionnaire)(other)).ActID);
				goto IL_004c;
			__obf_state_1446_7:
				if (((CQuestionnaire)(other)).Name.Length != 0)
				{
					goto __obf_state_1446_9;
				}
				goto IL_00a7;
			__obf_state_1446_5:
				((CQuestionnaire)(this)).QuestionnaireID = (((CQuestionnaire)(other)).QuestionnaireID);
				goto IL_0067;
			__obf_state_1446_9:
				((CQuestionnaire)(this)).Name = (string)(((CQuestionnaire)(other)).Name);
				goto IL_00a7;
			__obf_state_1446_1:
				if (((CQuestionnaire)(other)).QuestionnaireID != 0)
				{
					goto __obf_state_1446_5;
				}
				goto IL_0067;
			__obf_state_1446_8:
				((CQuestionnaire)(this)).Url = (string)(((CQuestionnaire)(other)).Url);
				goto IL_0044;
			__obf_state_1446_10:
				if (((CQuestionnaire)(other)).Url.Length != 0)
				{
					goto __obf_state_1446_8;
				}
				goto IL_0044;
			__obf_state_1446_6:
				((CQuestionnaire)(this)).TaskID = (((CQuestionnaire)(other)).TaskID);
				goto IL_01d2;
			__obf_state_1446_3:
				if (((CQuestionnaire)(other)).TaskID != 0)
				{
					goto __obf_state_1446_6;
				}
				goto IL_01d2;
			__obf_state_1446_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004c:
				goto __obf_state_1446_1;
			IL_01d2:
				goto __obf_state_1446_7;
			IL_0044:
				goto __obf_state_1446_4;
			IL_01dd:
				goto __obf_state_1446_11;
			IL_0067:
				goto __obf_state_1446_3;
			IL_00a7:
				goto __obf_state_1446_10;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 12:
						num = ((num2 != (uint)34) ? 0 : 4);
						continue;
					case 3:
						((CQuestionnaire)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((CQuestionnaire)(this)).QuestionnaireID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)16) ? 11 : 13);
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((CQuestionnaire)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						((CQuestionnaire)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 12 : 1);
						continue;
					case 0:
						num = ((num2 == (uint)ExprUtility.Add((-890109571), (890109613))) ? 6 : 14);
						continue;
					case 13:
						if (num2 != (uint)(24))
						{
							goto IL_0077;
						}
						num = 5;
						continue;
					case 1:
						num = ((num2 != (uint)8) ? 8 : 3);
						continue;
					case 5:
						((CQuestionnaire)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((CQuestionnaire)(this)).Url = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						{
							if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
							{
								num = 7;
								continue;
							}
							goto IL_0077;
						}
						IL_0077:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
