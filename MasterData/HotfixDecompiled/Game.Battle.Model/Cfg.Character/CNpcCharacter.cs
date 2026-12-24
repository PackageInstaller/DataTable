namespace Cfg.Character
{
	public sealed class CNpcCharacter : IMessage<CNpcCharacter>, IMessage, IEquatable<CNpcCharacter>, IDeepCloneable<CNpcCharacter>, IBufferMessage
	{
		private static readonly MessageParser<CNpcCharacter> _parser = new MessageParser<CNpcCharacter>(() => new CNpcCharacter());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TagsFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.Tag.ETagId> _repeated_tags_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.Tag.ETagId, int>)((Func<global::Cfg.Tag.ETagId, int>)((global::Cfg.Tag.ETagId x) => (int)x)), (Func<int, Cfg.Tag.ETagId>)((Func<int, global::Cfg.Tag.ETagId>)((int x) => (global::Cfg.Tag.ETagId)x)));

		private readonly RepeatedField<global::Cfg.Tag.ETagId> tags_ = new RepeatedField<global::Cfg.Tag.ETagId>();

		public const int EditorNameFieldNumber = 3;

		private string editorName_ = "";

		public const int NameFieldNumber = 6;

		private string name_ = "";

		public const int IpIdFieldNumber = 9;

		private global::Cfg.IpCharacter.NpcCharacterEnum ipId_;

		public const int CharacterTagsFieldNumber = 10;

		private static readonly FieldCodec<ECharacterTag> _repeated_characterTags_codec = FieldCodec.ForEnum(((uint)80), (Func<Cfg.Character.ECharacterTag, int>)((Func<ECharacterTag, int>)((ECharacterTag x) => (int)x)), (Func<int, Cfg.Character.ECharacterTag>)((Func<int, ECharacterTag>)((int x) => (ECharacterTag)x)));

		private readonly RepeatedField<ECharacterTag> characterTags_ = new RepeatedField<ECharacterTag>();

		public const int NumericTemplateFieldNumber = 20;

		private int numericTemplate_;

		public const int AgainstPropertyListFieldNumber = 22;

		private static readonly FieldCodec<int> _repeated_againstPropertyList_codec = FieldCodec.ForInt32(((uint)(178)));

		private readonly RepeatedField<int> againstPropertyList_ = new RepeatedField<int>();

		public const int AvatarTypeFieldNumber = 24;

		private global::Cfg.Dialogue.AvatarType avatarType_;

		public const int BodyTypeFieldNumber = 25;

		private EBodyType bodyType_;

		[DebuggerNonUserCode]
		public static MessageParser<CNpcCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Character.CNpcCharacter.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Tag.ETagId> Tags => tags_;

		[DebuggerNonUserCode]
		public string EditorName
		{
			get
			{
				return editorName_;
			}
			set
			{
				editorName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public global::Cfg.IpCharacter.NpcCharacterEnum IpId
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
		public RepeatedField<ECharacterTag> CharacterTags => characterTags_;

		[DebuggerNonUserCode]
		public int NumericTemplate
		{
			get
			{
				return numericTemplate_;
			}
			set
			{
				numericTemplate_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> AgainstPropertyList => againstPropertyList_;

		[DebuggerNonUserCode]
		public global::Cfg.Dialogue.AvatarType AvatarType
		{
			get
			{
				return avatarType_;
			}
			set
			{
				avatarType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EBodyType BodyType
		{
			get
			{
				return bodyType_;
			}
			set
			{
				bodyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CNpcCharacter()
		{
		}

		[DebuggerNonUserCode]
		public CNpcCharacter(CNpcCharacter other)
			: this()
		{
			id_ = other.id_;
			tags_ = ((RepeatedField<Cfg.Tag.ETagId>)(other.tags_)).Clone();
			editorName_ = other.editorName_;
			name_ = other.name_;
			ipId_ = other.ipId_;
			characterTags_ = ((RepeatedField<Cfg.Character.ECharacterTag>)(other.characterTags_)).Clone();
			numericTemplate_ = other.numericTemplate_;
			againstPropertyList_ = ((RepeatedField<int>)(other.againstPropertyList_)).Clone();
			avatarType_ = other.avatarType_;
			bodyType_ = other.bodyType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CNpcCharacter Clone()
		{
			return new CNpcCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Character.CNpcCharacter)(this)).Equals((Cfg.Character.CNpcCharacter)(other as CNpcCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CNpcCharacter other)
		{
			int num = ((other == null) ? 15 : 10);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((other == this) ? 23 : 0);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 12:
					num = ((!(((Cfg.Character.CNpcCharacter)(this)).Name != ((Cfg.Character.CNpcCharacter)(other)).Name)) ? 17 : 22);
					break;
				case 1:
					num = ((!((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).Equals((RepeatedField<Cfg.Character.ECharacterTag>)(other.characterTags_))) ? 8 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(againstPropertyList_)).Equals((RepeatedField<int>)(other.againstPropertyList_))) ? 14 : 13);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Character.CNpcCharacter)(this)).AvatarType == ((Cfg.Character.CNpcCharacter)(other)).AvatarType) ? 21 : 11);
					break;
				case 17:
					num = ((((Cfg.Character.CNpcCharacter)(this)).IpId == ((Cfg.Character.CNpcCharacter)(other)).IpId) ? 1 : 5);
					break;
				case 3:
					num = ((!(((Cfg.Character.CNpcCharacter)(this)).EditorName != ((Cfg.Character.CNpcCharacter)(other)).EditorName)) ? 12 : 18);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Character.CNpcCharacter)(this)).Id == ((Cfg.Character.CNpcCharacter)(other)).Id) ? 9 : 2);
					break;
				case 23:
					return (byte)(1) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_))) ? 7 : 3);
					break;
				case 6:
					num = ((((Cfg.Character.CNpcCharacter)(this)).NumericTemplate != ((Cfg.Character.CNpcCharacter)(other)).NumericTemplate) ? 19 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 21:
					num = ((((Cfg.Character.CNpcCharacter)(this)).BodyType != ((Cfg.Character.CNpcCharacter)(other)).BodyType) ? 20 : 16);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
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
				case 6:
					num2 ^= ((Cfg.Character.CNpcCharacter)(this)).NumericTemplate.GetHashCode();
					goto IL_0097;
				case 1:
					num2 ^= characterTags_.GetHashCode();
					if (((Cfg.Character.CNpcCharacter)(this)).NumericTemplate != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0097;
				case 7:
					num2 ^= ((Cfg.Character.CNpcCharacter)(this)).BodyType.GetHashCode();
					goto IL_0245;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CNpcCharacter)(this)).EditorName.GetHashCode()));
					goto IL_008b;
				case 13:
					num2 ^= againstPropertyList_.GetHashCode();
					if (((Cfg.Character.CNpcCharacter)(this)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
					{
						num = 2;
						continue;
					}
					goto IL_016c;
				case 11:
					num2 ^= tags_.GetHashCode();
					if (((Cfg.Character.CNpcCharacter)(this)).EditorName.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_008b;
				case 4:
					if (((Cfg.Character.CNpcCharacter)(this)).Name.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0203;
				case 10:
					num2 ^= ((Cfg.Character.CNpcCharacter)(this)).IpId.GetHashCode();
					goto IL_0251;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Character.CNpcCharacter)(this)).Id != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0269;
				case 14:
					if (((Cfg.Character.CNpcCharacter)(this)).IpId != global::Cfg.IpCharacter.NpcCharacterEnum.None)
					{
						num = 10;
						continue;
					}
					goto IL_0251;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CNpcCharacter)(this)).AvatarType.GetHashCode()));
					goto IL_016c;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= ((Cfg.Character.CNpcCharacter)(this)).Name.GetHashCode();
					goto IL_0203;
				case 12:
					num2 ^= ((Cfg.Character.CNpcCharacter)(this)).Id.GetHashCode();
					goto IL_0269;
				case 8:
					{
						if (((Cfg.Character.CNpcCharacter)(this)).BodyType != EBodyType.None)
						{
							num = 7;
							continue;
						}
						goto IL_0245;
					}
					IL_008b:
					num = 4;
					continue;
					IL_0269:
					num = 11;
					continue;
					IL_0245:
					num = 3;
					continue;
					IL_0251:
					num = 1;
					continue;
					IL_0203:
					num = 14;
					continue;
					IL_0097:
					num = 13;
					continue;
					IL_016c:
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
						goto __obf_state_1381_default;
			__obf_state_1381_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CNpcCharacter)(this)).NumericTemplate));
				goto IL_02bd;
			__obf_state_1381_4:
				if (((Cfg.Character.CNpcCharacter)(this)).IpId != global::Cfg.IpCharacter.NpcCharacterEnum.None)
				{
					goto __obf_state_1381_10;
				}
				goto IL_00a0;
			__obf_state_1381_0:
				((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).WriteTo(ref output, (FieldCodec<Cfg.Character.ECharacterTag>)(_repeated_characterTags_codec));
				if (((Cfg.Character.CNpcCharacter)(this)).NumericTemplate != 0)
				{
					goto __obf_state_1381_14;
				}
				goto IL_02bd;
			__obf_state_1381_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1381_6:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
				if (((Cfg.Character.CNpcCharacter)(this)).EditorName.Length != 0)
				{
					goto __obf_state_1381_15;
				}
				goto IL_0332;
			__obf_state_1381_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CNpcCharacter)(this)).Name));
				goto IL_01d8;
			__obf_state_1381_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Character.CNpcCharacter)(this)).IpId));
				goto IL_00a0;
			__obf_state_1381_12:
				if (((Cfg.Character.CNpcCharacter)(this)).BodyType != EBodyType.None)
				{
					goto __obf_state_1381_11;
				}
				goto IL_00ab;
			__obf_state_1381_13:
				((RepeatedField<int>)(againstPropertyList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_againstPropertyList_codec));
				if (((Cfg.Character.CNpcCharacter)(this)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
				{
					goto __obf_state_1381_7;
				}
				goto IL_0136;
			__obf_state_1381_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CNpcCharacter)(this)).Id));
				goto IL_0059;
			__obf_state_1381_default:
				if (((Cfg.Character.CNpcCharacter)(this)).Id != 0)
				{
					goto __obf_state_1381_2;
				}
				goto IL_0059;
			__obf_state_1381_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Character.CNpcCharacter)(this)).AvatarType));
				goto IL_0136;
			__obf_state_1381_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1381_8;
				}
				return;
			__obf_state_1381_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CNpcCharacter)(this)).EditorName));
				goto IL_0332;
			__obf_state_1381_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Character.CNpcCharacter)(this)).BodyType));
				goto IL_00ab;
			__obf_state_1381_5:
				{
					if (((Cfg.Character.CNpcCharacter)(this)).Name.Length != 0)
					{
						goto __obf_state_1381_9;
					}
					goto IL_01d8;
				}
			IL_0059:
				goto __obf_state_1381_6;
			IL_0136:
				goto __obf_state_1381_12;
			IL_02bd:
				goto __obf_state_1381_13;
			IL_00ab:
				goto __obf_state_1381_1;
			IL_01d8:
				goto __obf_state_1381_4;
			IL_00a0:
				goto __obf_state_1381_0;
			IL_0332:
				goto __obf_state_1381_5;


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
					if (_unknownFields != null)
					{
						num = 15;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Character.CNpcCharacter)(this)).BodyType))))));
					goto IL_02c8;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Character.CNpcCharacter)(this)).Id))));
					goto IL_0331;
				case 14:
					if (((Cfg.Character.CNpcCharacter)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0069;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Character.CNpcCharacter)(this)).IpId));
					goto IL_0280;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CNpcCharacter)(this)).EditorName));
					goto IL_0231;
				case 11:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec))));
					if (((Cfg.Character.CNpcCharacter)(this)).EditorName.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0231;
				case 15:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					if (((Cfg.Character.CNpcCharacter)(this)).BodyType != EBodyType.None)
					{
						num = 0;
						continue;
					}
					goto IL_02c8;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Character.CNpcCharacter)(this)).NumericTemplate));
					goto IL_0051;
				case 1:
					num2 += ((RepeatedField<int>)(againstPropertyList_)).CalculateSize((FieldCodec<int>)(_repeated_againstPropertyList_codec));
					if (((Cfg.Character.CNpcCharacter)(this)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
					{
						num = 6;
						continue;
					}
					goto IL_00a6;
				case 6:
					num2 += 2 + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Character.CNpcCharacter)(this)).AvatarType));
					goto IL_00a6;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CNpcCharacter)(this)).Name))));
					goto IL_0069;
				default:
					num2 = 0;
					if (((Cfg.Character.CNpcCharacter)(this)).Id != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0331;
				case 13:
					num2 += ((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).CalculateSize((FieldCodec<Cfg.Character.ECharacterTag>)(_repeated_characterTags_codec));
					if (((Cfg.Character.CNpcCharacter)(this)).NumericTemplate != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0051;
				case 2:
					{
						if (((Cfg.Character.CNpcCharacter)(this)).IpId != global::Cfg.IpCharacter.NpcCharacterEnum.None)
						{
							num = 8;
							continue;
						}
						goto IL_0280;
					}
					IL_0069:
					num = 2;
					continue;
					IL_0331:
					num = 11;
					continue;
					IL_00a6:
					num = 12;
					continue;
					IL_0051:
					num = 1;
					continue;
					IL_02c8:
					num = 5;
					continue;
					IL_0231:
					num = 14;
					continue;
					IL_0280:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CNpcCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1382_default;
			__obf_state_1382_13:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Character.CNpcCharacter)(other)).EditorName.Length != 0)
				{
					goto __obf_state_1382_1;
				}
				goto IL_0062;
			__obf_state_1382_5:
				((RepeatedField<int>)(againstPropertyList_)).Add((IEnumerable<int>)(other.againstPropertyList_));
				if (((Cfg.Character.CNpcCharacter)(other)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
				{
					goto __obf_state_1382_3;
				}
				goto IL_0164;
			__obf_state_1382_11:
				((Cfg.Character.CNpcCharacter)(this)).Id = (((Cfg.Character.CNpcCharacter)(other)).Id);
				goto IL_007a;
			__obf_state_1382_0:
				((Cfg.Character.CNpcCharacter)(this)).BodyType = (Cfg.Character.EBodyType)((int)((Cfg.Character.CNpcCharacter)(other)).BodyType);
				goto IL_0259;
			__obf_state_1382_default:
				if (((Cfg.Character.CNpcCharacter)(other)).Id != 0)
				{
					goto __obf_state_1382_11;
				}
				goto IL_007a;
			__obf_state_1382_4:
				((Cfg.Character.CNpcCharacter)(this)).NumericTemplate = (((Cfg.Character.CNpcCharacter)(other)).NumericTemplate);
				goto IL_0184;
			__obf_state_1382_8:
				if (((Cfg.Character.CNpcCharacter)(other)).IpId != global::Cfg.IpCharacter.NpcCharacterEnum.None)
				{
					goto __obf_state_1382_9;
				}
				goto IL_0226;
			__obf_state_1382_12:
				if (((Cfg.Character.CNpcCharacter)(other)).BodyType != EBodyType.None)
				{
					goto __obf_state_1382_0;
				}
				goto IL_0259;
			__obf_state_1382_3:
				((Cfg.Character.CNpcCharacter)(this)).AvatarType = (Cfg.Dialogue.AvatarType)((int)((Cfg.Character.CNpcCharacter)(other)).AvatarType);
				goto IL_0164;
			__obf_state_1382_14:
				if (((Cfg.Character.CNpcCharacter)(other)).Name.Length != 0)
				{
					goto __obf_state_1382_6;
				}
				goto IL_006a;
			__obf_state_1382_1:
				((Cfg.Character.CNpcCharacter)(this)).EditorName = (string)(((Cfg.Character.CNpcCharacter)(other)).EditorName);
				goto IL_0062;
			__obf_state_1382_9:
				((Cfg.Character.CNpcCharacter)(this)).IpId = (Cfg.IpCharacter.NpcCharacterEnum)((int)((Cfg.Character.CNpcCharacter)(other)).IpId);
				goto IL_0226;
			__obf_state_1382_6:
				((Cfg.Character.CNpcCharacter)(this)).Name = (string)(((Cfg.Character.CNpcCharacter)(other)).Name);
				goto IL_006a;
			__obf_state_1382_7:
				((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).Add((IEnumerable<Cfg.Character.ECharacterTag>)(other.characterTags_));
				if (((Cfg.Character.CNpcCharacter)(other)).NumericTemplate != 0)
				{
					goto __obf_state_1382_4;
				}
				goto IL_0184;
			__obf_state_1382_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007a:
				goto __obf_state_1382_13;
			IL_006a:
				goto __obf_state_1382_8;
			IL_0062:
				goto __obf_state_1382_14;
			IL_0164:
				goto __obf_state_1382_12;
			IL_0226:
				goto __obf_state_1382_7;
			IL_0184:
				goto __obf_state_1382_5;
			IL_0259:
				goto __obf_state_1382_10;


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
					case 24:
						((Cfg.Character.CNpcCharacter)(this)).NumericTemplate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((Cfg.Character.CNpcCharacter)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 18:
						((Cfg.Character.CNpcCharacter)(this)).AvatarType = (Cfg.Dialogue.AvatarType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 > (uint)160) ? 7 : 14);
						continue;
					case 7:
						num = ((num2 <= (uint)ExprUtility.Add((-1325544667), (1325544845))) ? 25 : 28);
						continue;
					case 22:
						num = ((num2 <= (uint)18) ? 1 : 3);
						continue;
					case 6:
						if (num2 == (uint)18)
						{
							goto IL_02ba;
						}
						goto IL_0409;
					case 28:
						num = ((num2 == (uint)192) ? 18 : 17);
						continue;
					case 27:
						num = ((num2 == (uint)ExprUtility.Multiply((204414885), (71198922))) ? 13 : 11);
						continue;
					case 0:
						if (num2 == (uint)(178))
						{
							goto IL_00f6;
						}
						goto IL_0409;
					case 20:
						((Cfg.Character.CNpcCharacter)(this)).IpId = (Cfg.IpCharacter.NpcCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((Cfg.Character.CNpcCharacter)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
						break;
					case 9:
						if (num2 != (uint)82)
						{
							num = 21;
							continue;
						}
						goto IL_00eb;
					case 3:
						num = ((num2 == (uint)(26)) ? 26 : 27);
						continue;
					case 1:
						num = ((num2 != (uint)8) ? 12 : 19);
						continue;
					case 17:
						if (num2 != (uint)ExprUtility.Multiply((-1222258517), (-646131112)))
						{
							goto IL_0409;
						}
						num = 8;
						continue;
					case 15:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 23;
							continue;
						}
						return;
					case 21:
						if (num2 != (uint)160)
						{
							goto IL_0409;
						}
						num = 24;
						continue;
					case 19:
						((Cfg.Character.CNpcCharacter)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)72) ? 22 : 4);
						continue;
					case 5:
						((RepeatedField<int>)(againstPropertyList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_againstPropertyList_codec));
						break;
					case 8:
						((Cfg.Character.CNpcCharacter)(this)).BodyType = (Cfg.Character.EBodyType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Character.ECharacterTag>)(_repeated_characterTags_codec));
						break;
					case 25:
						if (num2 != (uint)176)
						{
							num = 0;
							continue;
						}
						goto IL_00f6;
					case 12:
						if (num2 != (uint)16)
						{
							num = 6;
							continue;
						}
						goto IL_02ba;
					case 14:
						if (num2 != (uint)80)
						{
							num = 9;
							continue;
						}
						goto IL_00eb;
					case 11:
						{
							if (num2 == (uint)72)
							{
								num = 20;
								continue;
							}
							goto IL_0409;
						}
						IL_00f6:
						num = 5;
						continue;
						IL_0409:
						num = 15;
						continue;
						IL_02ba:
						num = 16;
						continue;
						IL_00eb:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
