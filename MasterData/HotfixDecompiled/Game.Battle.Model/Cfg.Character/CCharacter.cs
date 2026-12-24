namespace Cfg.Character
{
	public sealed class CCharacter : IMessage<CCharacter>, IMessage, IEquatable<CCharacter>, IDeepCloneable<CCharacter>, IBufferMessage
	{
		private static readonly MessageParser<CCharacter> _parser = new MessageParser<CCharacter>(() => new CCharacter());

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

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int CharacterTagsFieldNumber = 10;

		private static readonly FieldCodec<ECharacterTag> _repeated_characterTags_codec = FieldCodec.ForEnum(((uint)80), (Func<Cfg.Character.ECharacterTag, int>)((Func<ECharacterTag, int>)((ECharacterTag x) => (int)x)), (Func<int, Cfg.Character.ECharacterTag>)((Func<int, ECharacterTag>)((int x) => (ECharacterTag)x)));

		private readonly RepeatedField<ECharacterTag> characterTags_ = new RepeatedField<ECharacterTag>();

		public const int NumericTemplateFieldNumber = 21;

		private int numericTemplate_;

		public const int AgainstPropertyListFieldNumber = 23;

		private static readonly FieldCodec<int> _repeated_againstPropertyList_codec = FieldCodec.ForInt32(((uint)186));

		private readonly RepeatedField<int> againstPropertyList_ = new RepeatedField<int>();

		public const int AvatarTypeFieldNumber = 25;

		private global::Cfg.Dialogue.AvatarType avatarType_;

		public const int BodyTypeFieldNumber = 26;

		private EBodyType bodyType_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCharacterReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Character.CCharacter.Descriptor;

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
		public CCharacter()
		{
		}

		[DebuggerNonUserCode]
		public CCharacter(CCharacter other)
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
		public CCharacter Clone()
		{
			return new CCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Character.CCharacter)(this)).Equals((Cfg.Character.CCharacter)(other as CCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacter other)
		{
			int num = ((other != null) ? 4 : 22);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Character.CCharacter)(this)).IpId != ((Cfg.Character.CCharacter)(other)).IpId) ? 15 : 8);
					break;
				case 12:
					num = (((RepeatedField<int>)(againstPropertyList_)).Equals((RepeatedField<int>)(other.againstPropertyList_)) ? 13 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).Equals((RepeatedField<Cfg.Character.ECharacterTag>)(other.characterTags_))) ? 23 : 5);
					break;
				case 9:
					num = ((((Cfg.Character.CCharacter)(this)).BodyType != ((Cfg.Character.CCharacter)(other)).BodyType) ? 19 : 14);
					break;
				case 18:
					return (byte)(0) != 0;
				case 21:
					num = ((((Cfg.Character.CCharacter)(this)).Id != ((Cfg.Character.CCharacter)(other)).Id) ? 2 : 0);
					break;
				case 5:
					num = ((((Cfg.Character.CCharacter)(this)).NumericTemplate == ((Cfg.Character.CCharacter)(other)).NumericTemplate) ? 12 : 10);
					break;
				case 15:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Equals((RepeatedField<Cfg.Tag.ETagId>)(other.tags_))) ? 16 : 1);
					break;
				case 20:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 11 : 21);
					break;
				case 16:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Character.CCharacter)(this)).EditorName != ((Cfg.Character.CCharacter)(other)).EditorName) ? 6 : 17);
					break;
				case 17:
					num = ((!(((Cfg.Character.CCharacter)(this)).Name != ((Cfg.Character.CCharacter)(other)).Name)) ? 7 : 20);
					break;
				case 11:
					return (byte)(1) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Character.CCharacter)(this)).AvatarType != ((Cfg.Character.CCharacter)(other)).AvatarType) ? 18 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((Cfg.Character.CCharacter)(this)).Name.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01d2;
				case 6:
					num2 ^= ((Cfg.Character.CCharacter)(this)).IpId.GetHashCode();
					goto IL_010e;
				case 1:
					num2 ^= tags_.GetHashCode();
					if (((Cfg.Character.CCharacter)(this)).EditorName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02b5;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CCharacter)(this)).Name.GetHashCode()));
					goto IL_01d2;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CCharacter)(this)).BodyType.GetHashCode()));
					goto IL_025c;
				case 0:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CCharacter)(this)).AvatarType.GetHashCode()));
					goto IL_017e;
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Character.CCharacter)(this)).Id.GetHashCode()));
					goto IL_0133;
				case 13:
					num2 ^= ((Cfg.Character.CCharacter)(this)).NumericTemplate.GetHashCode();
					goto IL_0196;
				case 4:
					num2 = ExprUtility.Xor((num2), (characterTags_.GetHashCode()));
					if (((Cfg.Character.CCharacter)(this)).NumericTemplate != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0196;
				case 5:
					if (((Cfg.Character.CCharacter)(this)).BodyType != EBodyType.None)
					{
						num = 11;
						continue;
					}
					goto IL_025c;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((Cfg.Character.CCharacter)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_010e;
				case 7:
					num2 ^= againstPropertyList_.GetHashCode();
					if (((Cfg.Character.CCharacter)(this)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
					{
						num = 2;
						continue;
					}
					goto IL_017e;
				case 3:
					num2 ^= ((Cfg.Character.CCharacter)(this)).EditorName.GetHashCode();
					goto IL_02b5;
				default:
					{
						num2 = 1;
						if (((Cfg.Character.CCharacter)(this)).Id != 0)
						{
							num = 14;
							continue;
						}
						goto IL_0133;
					}
					IL_01d2:
					num = 9;
					continue;
					IL_02b5:
					num = 10;
					continue;
					IL_010e:
					num = 4;
					continue;
					IL_0196:
					num = 7;
					continue;
					IL_0133:
					num = 1;
					continue;
					IL_017e:
					num = 5;
					continue;
					IL_025c:
					num = 0;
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
						goto __obf_state_1379_default;
			__obf_state_1379_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Character.CCharacter)(this)).AvatarType));
				goto IL_01f9;
			__obf_state_1379_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CCharacter)(this)).NumericTemplate));
				goto IL_033a;
			__obf_state_1379_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CCharacter)(this)).Name));
				goto IL_013f;
			__obf_state_1379_8:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).WriteTo(ref output, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
				if (((Cfg.Character.CCharacter)(this)).EditorName.Length != 0)
				{
					goto __obf_state_1379_3;
				}
				goto IL_029b;
			__obf_state_1379_default:
				if (((Cfg.Character.CCharacter)(this)).Id != 0)
				{
					goto __obf_state_1379_14;
				}
				goto IL_0196;
			__obf_state_1379_12:
				if (((Cfg.Character.CCharacter)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1379_13;
				}
				goto IL_0358;
			__obf_state_1379_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Character.CCharacter)(this)).Id));
				goto IL_0196;
			__obf_state_1379_9:
				if (((Cfg.Character.CCharacter)(this)).BodyType != EBodyType.None)
				{
					goto __obf_state_1379_4;
				}
				goto IL_0180;
			__obf_state_1379_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Character.CCharacter)(this)).IpId));
				goto IL_0358;
			__obf_state_1379_0:
				((RepeatedField<int>)(againstPropertyList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_againstPropertyList_codec));
				if (((Cfg.Character.CCharacter)(this)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
				{
					goto __obf_state_1379_5;
				}
				goto IL_01f9;
			__obf_state_1379_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Character.CCharacter)(this)).EditorName));
				goto IL_029b;
			__obf_state_1379_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Character.CCharacter)(this)).BodyType));
				goto IL_0180;
			__obf_state_1379_1:
				((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).WriteTo(ref output, (FieldCodec<Cfg.Character.ECharacterTag>)(_repeated_characterTags_codec));
				if (((Cfg.Character.CCharacter)(this)).NumericTemplate != 0)
				{
					goto __obf_state_1379_11;
				}
				goto IL_033a;
			__obf_state_1379_7:
				if (((Cfg.Character.CCharacter)(this)).Name.Length != 0)
				{
					goto __obf_state_1379_10;
				}
				goto IL_013f;
			__obf_state_1379_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1379_2;
				}
				return;
			__obf_state_1379_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01f9:
				goto __obf_state_1379_9;
			IL_029b:
				goto __obf_state_1379_7;
			IL_013f:
				goto __obf_state_1379_12;
			IL_0180:
				goto __obf_state_1379_6;
			IL_033a:
				goto __obf_state_1379_0;
			IL_0358:
				goto __obf_state_1379_1;
			IL_0196:
				goto __obf_state_1379_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (((Cfg.Character.CCharacter)(this)).BodyType != EBodyType.None)
					{
						num = 5;
						continue;
					}
					goto IL_009a;
				case 3:
					if (((Cfg.Character.CCharacter)(this)).Name.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_033e;
				case 14:
					num2 += ((RepeatedField<int>)(againstPropertyList_)).CalculateSize((FieldCodec<int>)(_repeated_againstPropertyList_codec));
					if (((Cfg.Character.CCharacter)(this)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
					{
						num = 4;
						continue;
					}
					goto IL_0328;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Character.CCharacter)(this)).IpId))));
					goto IL_0061;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Character.CCharacter)(this)).AvatarType));
					goto IL_0328;
				case 8:
					num2 += ((RepeatedField<Cfg.Tag.ETagId>)(tags_)).CalculateSize((FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
					if (((Cfg.Character.CCharacter)(this)).EditorName.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0333;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CCharacter)(this)).EditorName))));
					goto IL_0333;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Character.CCharacter)(this)).BodyType))));
					goto IL_009a;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Character.CCharacter)(this)).Name))));
					goto IL_033e;
				case 12:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Character.CCharacter)(this)).NumericTemplate))));
					goto IL_0349;
				case 10:
					if (((Cfg.Character.CCharacter)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 2:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Character.CCharacter)(this)).Id))));
					goto IL_0059;
				case 6:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).CalculateSize((FieldCodec<Cfg.Character.ECharacterTag>)(_repeated_characterTags_codec))));
					if (((Cfg.Character.CCharacter)(this)).NumericTemplate != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0349;
				default:
					{
						num2 = 0;
						if (((Cfg.Character.CCharacter)(this)).Id != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0059;
					}
					IL_0328:
					num = 15;
					continue;
					IL_0059:
					num = 8;
					continue;
					IL_009a:
					num = 2;
					continue;
					IL_0349:
					num = 14;
					continue;
					IL_033e:
					num = 10;
					continue;
					IL_0333:
					num = 3;
					continue;
					IL_0061:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1380_default;
			__obf_state_1380_4:
				((Cfg.Character.CCharacter)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Character.CCharacter)(other)).IpId);
				goto IL_0259;
			__obf_state_1380_5:
				if (((Cfg.Character.CCharacter)(other)).Name.Length != 0)
				{
					goto __obf_state_1380_6;
				}
				goto IL_0142;
			__obf_state_1380_3:
				((Cfg.Character.CCharacter)(this)).BodyType = (Cfg.Character.EBodyType)((int)((Cfg.Character.CCharacter)(other)).BodyType);
				goto IL_005a;
			__obf_state_1380_1:
				((Cfg.Character.CCharacter)(this)).EditorName = (string)(((Cfg.Character.CCharacter)(other)).EditorName);
				goto IL_014d;
			__obf_state_1380_9:
				((RepeatedField<int>)(againstPropertyList_)).Add((IEnumerable<int>)(other.againstPropertyList_));
				if (((Cfg.Character.CCharacter)(other)).AvatarType != global::Cfg.Dialogue.AvatarType.AvaStory)
				{
					goto __obf_state_1380_8;
				}
				goto IL_0190;
			__obf_state_1380_8:
				((Cfg.Character.CCharacter)(this)).AvatarType = (Cfg.Dialogue.AvatarType)((int)((Cfg.Character.CCharacter)(other)).AvatarType);
				goto IL_0190;
			__obf_state_1380_0:
				if (((Cfg.Character.CCharacter)(other)).BodyType != EBodyType.None)
				{
					goto __obf_state_1380_3;
				}
				goto IL_005a;
			__obf_state_1380_default:
				if (((Cfg.Character.CCharacter)(other)).Id != 0)
				{
					goto __obf_state_1380_10;
				}
				goto IL_024e;
			__obf_state_1380_11:
				((Cfg.Character.CCharacter)(this)).NumericTemplate = (((Cfg.Character.CCharacter)(other)).NumericTemplate);
				goto IL_011a;
			__obf_state_1380_7:
				((RepeatedField<Cfg.Tag.ETagId>)(tags_)).Add((IEnumerable<Cfg.Tag.ETagId>)(other.tags_));
				if (((Cfg.Character.CCharacter)(other)).EditorName.Length != 0)
				{
					goto __obf_state_1380_1;
				}
				goto IL_014d;
			__obf_state_1380_6:
				((Cfg.Character.CCharacter)(this)).Name = (string)(((Cfg.Character.CCharacter)(other)).Name);
				goto IL_0142;
			__obf_state_1380_2:
				if (((Cfg.Character.CCharacter)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1380_4;
				}
				goto IL_0259;
			__obf_state_1380_10:
				((Cfg.Character.CCharacter)(this)).Id = (((Cfg.Character.CCharacter)(other)).Id);
				goto IL_024e;
			__obf_state_1380_14:
				((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).Add((IEnumerable<Cfg.Character.ECharacterTag>)(other.characterTags_));
				if (((Cfg.Character.CCharacter)(other)).NumericTemplate != 0)
				{
					goto __obf_state_1380_11;
				}
				goto IL_011a;
			__obf_state_1380_13:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005a:
				goto __obf_state_1380_13;
			IL_011a:
				goto __obf_state_1380_9;
			IL_0259:
				goto __obf_state_1380_14;
			IL_024e:
				goto __obf_state_1380_7;
			IL_0142:
				goto __obf_state_1380_2;
			IL_0190:
				goto __obf_state_1380_0;
			IL_014d:
				goto __obf_state_1380_5;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 23:
						num = ((num2 != (uint)ExprUtility.Multiply((-1222258517), (-646131112))) ? 25 : 28);
						continue;
					case 0:
						((RepeatedField<Cfg.Character.ECharacterTag>)(characterTags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Character.ECharacterTag>)(_repeated_characterTags_codec));
						break;
					case 28:
						((Cfg.Character.CCharacter)(this)).AvatarType = (Cfg.Dialogue.AvatarType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 24:
						if (num2 != (uint)16)
						{
							num = 16;
							continue;
						}
						goto IL_011d;
					case 12:
						num = ((num2 != (uint)(26)) ? 4 : 17);
						continue;
					case 4:
						num = ((num2 == (uint)(50)) ? 26 : 18);
						continue;
					case 17:
						((Cfg.Character.CCharacter)(this)).EditorName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						num = ((num2 == (uint)8) ? 1 : 24);
						continue;
					case 3:
						num = ((num2 > (uint)186) ? 23 : 20);
						continue;
					case 21:
						if (num2 != (uint)82)
						{
							num = 9;
							continue;
						}
						goto IL_00ce;
					case 26:
						((Cfg.Character.CCharacter)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						((Cfg.Character.CCharacter)(this)).BodyType = (Cfg.Character.EBodyType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)72) ? 13 : 19);
						continue;
					case 22:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 15:
						if (num2 == (uint)186)
						{
							goto IL_03ec;
						}
						goto IL_043d;
					case 19:
						num = ((num2 > (uint)18) ? 12 : 2);
						continue;
					case 11:
						((Cfg.Character.CCharacter)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						num = ((num2 <= (uint)ExprUtility.Add((1479648651), (-1479648483))) ? 6 : 3);
						continue;
					case 27:
						((RepeatedField<int>)(againstPropertyList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_againstPropertyList_codec));
						break;
					case 8:
						((RepeatedField<Cfg.Tag.ETagId>)(tags_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Tag.ETagId>)(_repeated_tags_codec));
						break;
					case 18:
						if (num2 == (uint)72)
						{
							num = 11;
							continue;
						}
						goto IL_043d;
					case 9:
						if (num2 != (uint)(168))
						{
							goto IL_043d;
						}
						num = 14;
						continue;
					case 1:
						((Cfg.Character.CCharacter)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((Cfg.Character.CCharacter)(this)).NumericTemplate = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 != (uint)184)
						{
							num = 15;
							continue;
						}
						goto IL_03ec;
					case 25:
						if (num2 == (uint)ExprUtility.Xor((-110743789), (-110743613)))
						{
							num = 7;
							continue;
						}
						goto IL_043d;
					case 6:
						if (num2 != (uint)80)
						{
							num = 21;
							continue;
						}
						goto IL_00ce;
					case 16:
						{
							if (num2 == (uint)18)
							{
								goto IL_011d;
							}
							goto IL_043d;
						}
						IL_011d:
						num = 8;
						continue;
						IL_00ce:
						num = 0;
						continue;
						IL_043d:
						num = 22;
						continue;
						IL_03ec:
						num = 27;
						continue;
					}
					break;
				}
			}
		}
	}
}
