namespace cfg.action
{
	[Serializable]
	public abstract class CChangeSkill : BeanBase
	{
		[fsSerializeAs("ownerID")]
		[LubanName("ownerID")]
		private int __ownerID;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("ExitType")]
		[LubanName("ExitType")]
		private cfg.attackCombo.EChangeExitType __ExitType;

		[fsSerializeAs("MemberIdx")]
		[LubanName("MemberIdx")]
		private int __MemberIdx;

		[fsSerializeAs("AppearType")]
		[LubanName("AppearType")]
		private cfg.attackCombo.EApperaType __AppearType;

		[fsSerializeAs("AppearRot")]
		[LubanName("AppearRot")]
		private FP __AppearRot;

		[fsSerializeAs("AppearDis")]
		[LubanName("AppearDis")]
		private FP __AppearDis;

		[fsSerializeAs("bNewImmediately")]
		[LubanName("bNewImmediately")]
		private bool __bNewImmediately;

		[fsSerializeAs("bOldAction")]
		[LubanName("bOldAction")]
		private bool __bOldAction;

		[HideInInspector]
		[ExcelInLine(";")]
		[fsSerializeAs("curCharacterTags")]
		[LubanName("curCharacterTags")]
		private cfg.character.ECharacterTag[] __curCharacterTags;

		[HideInInspector]
		[fsSerializeAs("bRefCamera")]
		[LubanName("bRefCamera")]
		private bool __bRefCamera;

		public int OwnerID
		{
			get
			{
				return __ownerID;
			}
			set
			{
				__ownerID = value;
			}
		}

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public cfg.attackCombo.EChangeExitType ExitType
		{
			get
			{
				return __ExitType;
			}
			set
			{
				__ExitType = value;
			}
		}

		public int MemberIdx
		{
			get
			{
				return __MemberIdx;
			}
			set
			{
				__MemberIdx = value;
			}
		}

		public cfg.attackCombo.EApperaType AppearType
		{
			get
			{
				return __AppearType;
			}
			set
			{
				__AppearType = value;
			}
		}

		public FP AppearRot
		{
			get
			{
				return __AppearRot;
			}
			set
			{
				__AppearRot = value;
			}
		}

		public FP AppearDis
		{
			get
			{
				return __AppearDis;
			}
			set
			{
				__AppearDis = value;
			}
		}

		public bool BNewImmediately
		{
			get
			{
				return __bNewImmediately;
			}
			set
			{
				__bNewImmediately = value;
			}
		}

		public bool BOldAction
		{
			get
			{
				return __bOldAction;
			}
			set
			{
				__bOldAction = value;
			}
		}

		public cfg.character.ECharacterTag[] CurCharacterTags
		{
			get
			{
				return __curCharacterTags;
			}
			set
			{
				__curCharacterTags = value;
			}
		}

		public bool BRefCamera
		{
			get
			{
				return __bRefCamera;
			}
			set
			{
				__bRefCamera = value;
			}
		}

		public CChangeSkill(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					cfg.character.ECharacterTag eCharacterTag = (cfg.character.ECharacterTag)((ByteBuf)(_buf)).ReadInt();
					((CChangeSkill)(this)).CurCharacterTags[num3] = eCharacterTag;
					num3 += 1;
					goto IL_0048;
				}
				case 0:
					num = ((num3 >= num2) ? 2 : 3);
					break;
				default:
					base..ctor();
					((CChangeSkill)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((CChangeSkill)(this)).ExitType = (cfg.attackCombo.EChangeExitType)(((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).MemberIdx = (((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).AppearType = (cfg.attackCombo.EApperaType)(((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).AppearRot = (((ByteBuf)(_buf)).ReadFP64());
					((CChangeSkill)(this)).AppearDis = (((ByteBuf)(_buf)).ReadFP64());
					((CChangeSkill)(this)).BNewImmediately = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CChangeSkill)(this)).BOldAction = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CChangeSkill)(this)).CurCharacterTags = (new cfg.character.ECharacterTag[num2]);
					num3 = 0;
					goto IL_0048;
				case 2:
					{
						((CChangeSkill)(this)).BRefCamera = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0048:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					cfg.character.ECharacterTag eCharacterTag = (cfg.character.ECharacterTag)((ByteBuf)(_buf)).ReadInt();
					((CChangeSkill)(this)).CurCharacterTags[num2] = eCharacterTag;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0187;
				}
				default:
					((CChangeSkill)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((CChangeSkill)(this)).ExitType = (cfg.attackCombo.EChangeExitType)(((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).MemberIdx = (((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).AppearType = (cfg.attackCombo.EApperaType)(((ByteBuf)(_buf)).ReadInt());
					((CChangeSkill)(this)).AppearRot = (((ByteBuf)(_buf)).ReadFP64());
					((CChangeSkill)(this)).AppearDis = (((ByteBuf)(_buf)).ReadFP64());
					((CChangeSkill)(this)).BNewImmediately = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CChangeSkill)(this)).BOldAction = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CChangeSkill)(this)).CurCharacterTags = (new cfg.character.ECharacterTag[num3]);
					num2 = 0;
					goto IL_0187;
				case 1:
					num = ((num2 < num3) ? 3 : 0);
					break;
				case 0:
					{
						((CChangeSkill)(this)).BRefCamera = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0187:
					num = 1;
					break;
				}
			}
		}

		public static CChangeSkill DeserializeCChangeSkill(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return new CChangeDef(_buf);
				case 3:
					return new CChangeAtk(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 != 1590595197) ? 1 : 3);
					break;
				case 1:
					if (num2 == (1590597610))
					{
						num = 0;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				}
			}
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[25];
			array[0] = "{ OwnerID:";
			array[1] = ((CChangeSkill)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CChangeSkill)(this)).Id.ToString();
			array[4] = ",Desc:";
			array[5] = ((CChangeSkill)(this)).Desc;
			array[6] = ",ExitType:";
			array[7] = ((CChangeSkill)(this)).ExitType.ToString();
			array[8] = ",MemberIdx:";
			array[9] = ((CChangeSkill)(this)).MemberIdx.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",AppearType:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CChangeSkill)(this)).AppearType.ToString();
			array[12] = ",AppearRot:";
			array[13] = ((CChangeSkill)(this)).AppearRot.ToString();
			array[14] = ",AppearDis:";
			array[0x7FE0CA88 ^ 2145438343] = ((CChangeSkill)(this)).AppearDis.ToString();
			array[16] = ",BNewImmediately:";
			array[17] = ((CChangeSkill)(this)).BNewImmediately.ToString();
			array[18] = ",BOldAction:";
			array[19] = ((CChangeSkill)(this)).BOldAction.ToString();
			array[20] = ",CurCharacterTags:";
			array[21] = StringUtil.CollectionToString((IEnumerable<cfg.character.ECharacterTag>)(((CChangeSkill)(this)).CurCharacterTags));
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",BRefCamera:";
			array[23] = ((CChangeSkill)(this)).BRefCamera.ToString();
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CChangeSkill)(this)).Desc.ToString();
		}
	}
}
