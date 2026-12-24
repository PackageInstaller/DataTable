namespace Cfg.Maininterface
{
	public sealed class CSceneTimePeriod : IMessage<CSceneTimePeriod>, IMessage, IEquatable<CSceneTimePeriod>, IDeepCloneable<CSceneTimePeriod>, IBufferMessage
	{
		private static readonly MessageParser<CSceneTimePeriod> _parser = new MessageParser<CSceneTimePeriod>(() => new CSceneTimePeriod());

		private UnknownFieldSet _unknownFields;

		public const int MomentFieldNumber = 1;

		private global::Cfg.Cultivation.EScheduleMomentType moment_;

		public const int SceneIdFieldNumber = 2;

		private int sceneId_;

		public const int StateIdFieldNumber = 3;

		private int stateId_;

		[DebuggerNonUserCode]
		public static MessageParser<CSceneTimePeriod> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMaininterfaceReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Maininterface.CSceneTimePeriod.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EScheduleMomentType Moment
		{
			get
			{
				return moment_;
			}
			set
			{
				moment_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SceneId
		{
			get
			{
				return sceneId_;
			}
			set
			{
				sceneId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StateId
		{
			get
			{
				return stateId_;
			}
			set
			{
				stateId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CSceneTimePeriod()
		{
		}

		[DebuggerNonUserCode]
		public CSceneTimePeriod(CSceneTimePeriod other)
			: this()
		{
			moment_ = other.moment_;
			sceneId_ = other.sceneId_;
			stateId_ = other.stateId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSceneTimePeriod Clone()
		{
			return new CSceneTimePeriod(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Maininterface.CSceneTimePeriod)(this)).Equals((Cfg.Maininterface.CSceneTimePeriod)(other as CSceneTimePeriod));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSceneTimePeriod other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId == ((Cfg.Maininterface.CSceneTimePeriod)(other)).StateId) ? 7 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment == ((Cfg.Maininterface.CSceneTimePeriod)(other)).Moment) ? 2 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 9 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId == ((Cfg.Maininterface.CSceneTimePeriod)(other)).SceneId) ? 8 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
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
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment != global::Cfg.Cultivation.EScheduleMomentType.None)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 7:
					num2 ^= ((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId.GetHashCode();
					goto IL_00f9;
				case 2:
					if (((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f9;
				case 1:
					num2 ^= ((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId.GetHashCode();
					goto IL_0113;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment.GetHashCode()));
					goto IL_0041;
				case 5:
					{
						if (((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0113;
					}
					IL_0113:
					num = 3;
					continue;
					IL_0041:
					num = 2;
					continue;
					IL_00f9:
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
						goto __obf_state_722_default;
			__obf_state_722_3:
				if (_unknownFields != null)
				{
					goto __obf_state_722_4;
				}
				return;
			__obf_state_722_2:
				if (((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId != 0)
				{
					goto __obf_state_722_7;
				}
				goto IL_0031;
			__obf_state_722_5:
				if (((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId != 0)
				{
					goto __obf_state_722_6;
				}
				goto IL_0098;
			__obf_state_722_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_722_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment));
				goto IL_0067;
			__obf_state_722_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId));
				goto IL_0098;
			__obf_state_722_default:
				if (((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment != global::Cfg.Cultivation.EScheduleMomentType.None)
				{
					goto __obf_state_722_1;
				}
				goto IL_0067;
			__obf_state_722_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId));
					goto IL_0031;
				}
			IL_0067:
				goto __obf_state_722_2;
			IL_0031:
				goto __obf_state_722_5;
			IL_0098:
				goto __obf_state_722_3;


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
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId))))));
					goto IL_0110;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment));
					goto IL_0178;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId))));
					goto IL_0162;
				case 2:
					if (((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0162;
				case 6:
					if (((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0110;
				default:
					{
						num2 = 0;
						if (((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment != global::Cfg.Cultivation.EScheduleMomentType.None)
						{
							num = 1;
							continue;
						}
						goto IL_0178;
					}
					IL_0178:
					num = 6;
					continue;
					IL_0162:
					num = 5;
					continue;
					IL_0110:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSceneTimePeriod other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_723_default;
			__obf_state_723_5:
				if (((Cfg.Maininterface.CSceneTimePeriod)(other)).StateId != 0)
				{
					goto __obf_state_723_4;
				}
				goto IL_004f;
			__obf_state_723_1:
				if (((Cfg.Maininterface.CSceneTimePeriod)(other)).SceneId != 0)
				{
					goto __obf_state_723_6;
				}
				goto IL_002f;
			__obf_state_723_0:
				((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment = (Cfg.Cultivation.EScheduleMomentType)((int)((Cfg.Maininterface.CSceneTimePeriod)(other)).Moment);
				goto IL_0069;
			__obf_state_723_4:
				((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId = (((Cfg.Maininterface.CSceneTimePeriod)(other)).StateId);
				goto IL_004f;
			__obf_state_723_default:
				if (((Cfg.Maininterface.CSceneTimePeriod)(other)).Moment != global::Cfg.Cultivation.EScheduleMomentType.None)
				{
					goto __obf_state_723_0;
				}
				goto IL_0069;
			__obf_state_723_6:
				((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId = (((Cfg.Maininterface.CSceneTimePeriod)(other)).SceneId);
				goto IL_002f;
			__obf_state_723_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_723_1;
			IL_004f:
				goto __obf_state_723_3;
			IL_002f:
				goto __obf_state_723_5;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Cfg.Maininterface.CSceneTimePeriod)(this)).StateId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((Cfg.Maininterface.CSceneTimePeriod)(this)).SceneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						((Cfg.Maininterface.CSceneTimePeriod)(this)).Moment = (Cfg.Cultivation.EScheduleMomentType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 7 : 4);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 6);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
