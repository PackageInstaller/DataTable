namespace Cfg.Storyarchive
{
	public sealed class ModuleDorm : IMessage<ModuleDorm>, IMessage, IEquatable<ModuleDorm>, IDeepCloneable<ModuleDorm>, IBufferMessage
	{
		private static readonly MessageParser<ModuleDorm> _parser = new MessageParser<ModuleDorm>(() => new ModuleDorm());

		private UnknownFieldSet _unknownFields;

		public const int DormNavigationFieldNumber = 1;

		private DormNavigation dormNavigation_;

		public const int IpIdFieldNumber = 2;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ModuleDorm> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.ModuleDorm.Descriptor;

		[DebuggerNonUserCode]
		public DormNavigation DormNavigation
		{
			get
			{
				return dormNavigation_;
			}
			set
			{
				dormNavigation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ModuleDorm()
		{
		}

		[DebuggerNonUserCode]
		public ModuleDorm(ModuleDorm other)
			: this()
		{
			dormNavigation_ = other.dormNavigation_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ModuleDorm Clone()
		{
			return new ModuleDorm(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.ModuleDorm)(this)).Equals((Cfg.Storyarchive.ModuleDorm)(other as ModuleDorm));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModuleDorm other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 6);
					break;
				case 6:
					num = ((((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation == ((Cfg.Storyarchive.ModuleDorm)(other)).DormNavigation) ? 4 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Storyarchive.ModuleDorm)(this)).IpId == ((Cfg.Storyarchive.ModuleDorm)(other)).IpId) ? 7 : 3);
					break;
				case 7:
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
				case 2:
					if (((Cfg.Storyarchive.ModuleDorm)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Storyarchive.ModuleDorm)(this)).IpId.GetHashCode();
					goto IL_0026;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation != DormNavigation.None)
					{
						num = 1;
						continue;
					}
					goto IL_00c6;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation.GetHashCode()));
						goto IL_00c6;
					}
					IL_00c6:
					num = 2;
					continue;
					IL_0026:
					num = 3;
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
						goto __obf_state_427_default;
			__obf_state_427_5:
				if (((Cfg.Storyarchive.ModuleDorm)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_427_3;
				}
				goto IL_0029;
			__obf_state_427_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation));
				goto IL_00ee;
			__obf_state_427_0:
				if (_unknownFields != null)
				{
					goto __obf_state_427_2;
				}
				return;
			__obf_state_427_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyarchive.ModuleDorm)(this)).IpId));
				goto IL_0029;
			__obf_state_427_default:
				if (((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation != DormNavigation.None)
				{
					goto __obf_state_427_1;
				}
				goto IL_00ee;
			__obf_state_427_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0029:
				goto __obf_state_427_0;
			IL_00ee:
				goto __obf_state_427_5;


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
				default:
					num2 = 0;
					if (((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation != DormNavigation.None)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation))));
					goto IL_0026;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyarchive.ModuleDorm)(this)).IpId))));
					goto IL_010d;
				case 1:
					if (((Cfg.Storyarchive.ModuleDorm)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 4;
						continue;
					}
					goto IL_010d;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0026:
					num = 1;
					continue;
					IL_010d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModuleDorm other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_428_default;
			__obf_state_428_default:
				if (((Cfg.Storyarchive.ModuleDorm)(other)).DormNavigation != DormNavigation.None)
				{
					goto __obf_state_428_2;
				}
				goto IL_0051;
			__obf_state_428_3:
				((Cfg.Storyarchive.ModuleDorm)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Storyarchive.ModuleDorm)(other)).IpId);
				goto IL_002c;
			__obf_state_428_0:
				if (((Cfg.Storyarchive.ModuleDorm)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_428_3;
				}
				goto IL_002c;
			__obf_state_428_2:
				((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation = (Cfg.Storyarchive.DormNavigation)((int)((Cfg.Storyarchive.ModuleDorm)(other)).DormNavigation);
				goto IL_0051;
			__obf_state_428_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_428_0;
			IL_002c:
				goto __obf_state_428_1;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 4 : 5);
						continue;
					case 2:
						((Cfg.Storyarchive.ModuleDorm)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					case 4:
						((Cfg.Storyarchive.ModuleDorm)(this)).DormNavigation = (Cfg.Storyarchive.DormNavigation)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
