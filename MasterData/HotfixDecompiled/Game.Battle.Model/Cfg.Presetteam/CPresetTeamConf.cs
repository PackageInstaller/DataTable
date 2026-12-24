namespace Cfg.Presetteam
{
	public sealed class CPresetTeamConf : IMessage<CPresetTeamConf>, IMessage, IEquatable<CPresetTeamConf>, IDeepCloneable<CPresetTeamConf>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None,
			CPlayerTeamConf,
			CChallengeTeamConf
		}

		private static readonly MessageParser<CPresetTeamConf> _parser = new MessageParser<CPresetTeamConf>(() => new CPresetTeamConf());

		private UnknownFieldSet _unknownFields;

		public const int CPlayerTeamConfFieldNumber = 1;

		public const int CChallengeTeamConfFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CPresetTeamConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPresetteamReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Presetteam.CPresetTeamConf.Descriptor;

		[DebuggerNonUserCode]
		public CPlayerTeamConf CPlayerTeamConf
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 1:
						return (CPlayerTeamConf)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CPresetTeamConf cPresetTeamConf3 = default;
				CPresetTeamConf cPresetTeamConf = default;
				int num2 = default;
				while (true)
				{
					CPresetTeamConf cPresetTeamConf2;
					int num3;
					switch (num)
					{
					case 1:
						cPresetTeamConf2 = cPresetTeamConf3;
						num3 = 0;
						goto IL_0061;
					case 2:
						cPresetTeamConf2 = cPresetTeamConf3;
						num3 = 1;
						goto IL_0061;
					case 0:
						{
							cPresetTeamConf.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cPresetTeamConf = cPresetTeamConf2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cPresetTeamConf3 = this;
						num = 2;
					}
					else
					{
						cPresetTeamConf3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CChallengeTeamConf CChallengeTeamConf
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 1:
						return (CChallengeTeamConf)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CPresetTeamConf cPresetTeamConf3 = default;
				CPresetTeamConf cPresetTeamConf = default;
				int num2 = default;
				while (true)
				{
					CPresetTeamConf cPresetTeamConf2;
					int num3;
					switch (num)
					{
					case 1:
						cPresetTeamConf2 = cPresetTeamConf3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cPresetTeamConf2 = cPresetTeamConf3;
						num3 = 2;
						goto IL_0064;
					case 0:
						{
							cPresetTeamConf.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cPresetTeamConf = cPresetTeamConf2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cPresetTeamConf3 = this;
						num = 2;
					}
					else
					{
						cPresetTeamConf3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CPresetTeamConf()
		{
		}

		[DebuggerNonUserCode]
		public CPresetTeamConf(CPresetTeamConf other)
		{
			int num = 3;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (valueOneofCase != (ValueOneofCase)2)
					{
						goto IL_0085;
					}
					num = 4;
					break;
				case 4:
					((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf = (Cfg.Presetteam.CChallengeTeamConf)(((Cfg.Presetteam.CChallengeTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(other)).CChallengeTeamConf)).Clone());
					goto IL_0085;
				case 2:
					((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf = (Cfg.Presetteam.CPlayerTeamConf)(((Cfg.Presetteam.CPlayerTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(other)).CPlayerTeamConf)).Clone());
					goto IL_0085;
				default:
					this..ctor();
					valueOneofCase = ((Cfg.Presetteam.CPresetTeamConf)(other)).ValueCase;
					num = ((valueOneofCase == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					break;
				case 1:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0085:
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CPresetTeamConf Clone()
		{
			return new CPresetTeamConf(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Presetteam.CPresetTeamConf)(this)).Equals((Cfg.Presetteam.CPresetTeamConf)(other as CPresetTeamConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPresetTeamConf other)
		{
			int num = ((other == null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((other == this) ? 4 : 9);
					break;
				case 2:
					num = ((!object.Equals(((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf, ((Cfg.Presetteam.CPresetTeamConf)(other)).CChallengeTeamConf)) ? 3 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Presetteam.CPresetTeamConf)(this)).ValueCase != ((Cfg.Presetteam.CPresetTeamConf)(other)).ValueCase) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf, ((Cfg.Presetteam.CPresetTeamConf)(other)).CPlayerTeamConf)) ? 8 : 2);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf.GetHashCode()));
					goto IL_006a;
				case 4:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 3;
						continue;
					}
					goto IL_006a;
				case 1:
					num2 ^= ((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf.GetHashCode();
					goto IL_00ef;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 1;
						continue;
					}
					goto IL_00ef;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_006a:
					num = 4;
					continue;
					IL_00ef:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf));
					break;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 3;
						continue;
					}
					goto IL_00df;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf));
					goto IL_00df;
				default:
					{
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00df:
					num = 0;
					continue;
				}
				num = 2;
			}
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
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf))));
					goto IL_0110;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 1;
						continue;
					}
					goto IL_0110;
				case 5:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf))));
						goto IL_003e;
					}
					IL_003e:
					num = 0;
					continue;
					IL_0110:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPresetTeamConf other)
		{
			if (other == null)
			{
				return;
			}
			int num = 7;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf == null)
					{
						num = 2;
						break;
					}
					goto IL_004c;
				case 1:
					if (valueOneofCase != (ValueOneofCase)2)
					{
						goto IL_0110;
					}
					num = 4;
					break;
				case 8:
					((Cfg.Presetteam.CPlayerTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf)).MergeFrom((Cfg.Presetteam.CPlayerTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(other)).CPlayerTeamConf));
					goto IL_0110;
				case 0:
					((Cfg.Presetteam.CChallengeTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf)).MergeFrom((Cfg.Presetteam.CChallengeTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(other)).CChallengeTeamConf));
					goto IL_0110;
				case 5:
					((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf = (Cfg.Presetteam.CPlayerTeamConf)(new CPlayerTeamConf());
					goto IL_00b9;
				case 2:
					((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf = (Cfg.Presetteam.CChallengeTeamConf)(new CChallengeTeamConf());
					goto IL_004c;
				default:
					valueOneofCase = ((Cfg.Presetteam.CPresetTeamConf)(other)).ValueCase;
					num = ((valueOneofCase == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 1);
					break;
				case 6:
					if (((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf == null)
					{
						num = 5;
						break;
					}
					goto IL_00b9;
				case 3:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0110:
					num = 3;
					break;
					IL_004c:
					num = 0;
					break;
					IL_00b9:
					num = 8;
					break;
				}
			}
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
			CPlayerTeamConf cPlayerTeamConf = default;
			CChallengeTeamConf cChallengeTeamConf = default;
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 9:
						num = ((num2 == (uint)18) ? 7 : 5);
						continue;
					case 4:
						((Cfg.Presetteam.CPlayerTeamConf)(cPlayerTeamConf)).MergeFrom((Cfg.Presetteam.CPlayerTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf));
						goto IL_0146;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						cChallengeTeamConf = new CChallengeTeamConf();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 0;
							continue;
						}
						goto IL_013b;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cChallengeTeamConf));
						((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf = (Cfg.Presetteam.CChallengeTeamConf)(cChallengeTeamConf);
						break;
					case 2:
						cPlayerTeamConf = new CPlayerTeamConf();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 4;
							continue;
						}
						goto IL_0146;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cPlayerTeamConf));
						((Cfg.Presetteam.CPresetTeamConf)(this)).CPlayerTeamConf = (Cfg.Presetteam.CPlayerTeamConf)(cPlayerTeamConf);
						break;
					case 0:
						((Cfg.Presetteam.CChallengeTeamConf)(cChallengeTeamConf)).MergeFrom((Cfg.Presetteam.CChallengeTeamConf)(((Cfg.Presetteam.CPresetTeamConf)(this)).CChallengeTeamConf));
						goto IL_013b;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 9);
						continue;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 3;
								continue;
							}
							return;
						}
						IL_013b:
						num = 8;
						continue;
						IL_0146:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
