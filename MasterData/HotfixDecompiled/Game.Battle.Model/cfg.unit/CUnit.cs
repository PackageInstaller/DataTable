namespace cfg.unit
{
	[Serializable]
	public abstract class CUnit : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("tags")]
		[LubanName("tags")]
		private cfg.tag.ETagId[] __tags;

		[fsSerializeAs("editor_name")]
		[LubanName("editor_name")]
		private string __editor_name;

		[fsSerializeAs("prefab")]
		[LubanName("prefab")]
		private string __prefab;

		[fsSerializeAs("fsm")]
		[LubanName("fsm")]
		private int __fsm;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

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

		public cfg.tag.ETagId[] Tags
		{
			get
			{
				return __tags;
			}
			set
			{
				__tags = value;
			}
		}

		public string EditorName
		{
			get
			{
				return __editor_name;
			}
			set
			{
				__editor_name = value;
			}
		}

		public string Prefab
		{
			get
			{
				return __prefab;
			}
			set
			{
				__prefab = value;
			}
		}

		public int Fsm
		{
			get
			{
				return __fsm;
			}
			set
			{
				__fsm = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public CUnit(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.unit.CUnit)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.unit.CUnit)(this)).Tags = (new cfg.tag.ETagId[num3]);
					num2 = 0;
					goto IL_001e;
				case 1:
				{
					cfg.tag.ETagId eTagId = (cfg.tag.ETagId)((ByteBuf)(_buf)).ReadInt();
					((cfg.unit.CUnit)(this)).Tags[num2] = eTagId;
					num2 += 1;
					goto IL_001e;
				}
				case 0:
					num = ((num2 >= num3) ? 2 : 1);
					break;
				case 2:
					{
						((cfg.unit.CUnit)(this)).EditorName = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.unit.CUnit)(this)).Prefab = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.unit.CUnit)(this)).Fsm = (((ByteBuf)(_buf)).ReadInt());
						((cfg.unit.CUnit)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= num3) ? 2 : 1);
					break;
				default:
					((cfg.unit.CUnit)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.unit.CUnit)(this)).Tags = (new cfg.tag.ETagId[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				case 1:
				{
					cfg.tag.ETagId eTagId = (cfg.tag.ETagId)((ByteBuf)(_buf)).ReadInt();
					((cfg.unit.CUnit)(this)).Tags[num2] = eTagId;
					num2 += 1;
					goto IL_001e;
				}
				case 2:
					{
						((cfg.unit.CUnit)(this)).EditorName = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.unit.CUnit)(this)).Prefab = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.unit.CUnit)(this)).Fsm = (((ByteBuf)(_buf)).ReadInt());
						((cfg.unit.CUnit)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public static CUnit DeserializeCUnit(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					return new cfg.character.CPuppet(_buf);
				case 4:
					num = ((num2 == (-1871461047)) ? 7 : 12);
					continue;
				case 6:
					num = ((num2 != 864371447) ? 5 : 0);
					continue;
				case 2:
					return new cfg.item.Item(_buf);
				case 15:
					return new cfg.character.CNpcCharacter(_buf);
				case 5:
					if (num2 != 2107285806)
					{
						break;
					}
					num = 2;
					continue;
				case 10:
					if (num2 == 752230538)
					{
						num = 8;
						continue;
					}
					break;
				case 1:
					num = ((num2 != -1876648154) ? 4 : 15);
					continue;
				case 9:
					num = ((num2 > 752230538) ? 6 : 14);
					continue;
				case 7:
					return new cfg.character.CBattleItem(_buf);
				case 11:
					return new cfg.character.CCharacter(_buf);
				case 12:
					if (num2 == (-1071178094))
					{
						num = 13;
						continue;
					}
					break;
				case 0:
					return new cfg.player.CPlayer(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= (-1071178094)) ? 1 : 9);
					continue;
				case 14:
					num = ((num2 == 606303755) ? 11 : 10);
					continue;
				case 8:
					return new cfg.character.CStoryItem(_buf);
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Id:";
			array[1] = ((cfg.unit.CUnit)(this)).Id.ToString();
			array[2] = ",Tags:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.tag.ETagId>)(((cfg.unit.CUnit)(this)).Tags));
			array[4] = ",EditorName:";
			array[5] = ((cfg.unit.CUnit)(this)).EditorName;
			array[6] = ",Prefab:";
			array[7] = ((cfg.unit.CUnit)(this)).Prefab;
			array[8] = ",Fsm:";
			array[9] = ((cfg.unit.CUnit)(this)).Fsm.ToString();
			array[10] = ",Name:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.unit.CUnit)(this)).Name;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.unit.CUnit)(this)).EditorName.ToString();
		}
	}
}
