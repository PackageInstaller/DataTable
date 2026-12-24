namespace cfg.battle_point_event
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBattlePoint : BeanBase
	{
		[fsSerializeAs("evt_id")]
		[LubanName("evt_id")]
		private int __evt_id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private EBPType __type;

		[fsSerializeAs("tags")]
		[LubanName("tags")]
		private List<EBPTag> __tags;

		public const int __ID__ = 516317951;

		public int EvtId
		{
			get
			{
				return __evt_id;
			}
			set
			{
				__evt_id = value;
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

		public EBPType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public List<EBPTag> Tags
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

		public CBattlePoint(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CBattlePoint)(this)).EvtId = (((ByteBuf)(_buf)).ReadInt());
					((CBattlePoint)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CBattlePoint)(this)).Type = (cfg.battle_point_event.EBPType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattlePoint)(this)).Tags = (List<cfg.battle_point_event.EBPTag>)(new List<EBPTag>(num3));
					num2 = 0;
					break;
				case 1:
					if (num2 < num3)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					EBPTag item = (EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CBattlePoint)(this)).Tags.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 < num2)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					EBPTag item = (EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CBattlePoint)(this)).Tags.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					((CBattlePoint)(this)).EvtId = (((ByteBuf)(_buf)).ReadInt());
					((CBattlePoint)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CBattlePoint)(this)).Type = (cfg.battle_point_event.EBPType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattlePoint)(this)).Tags = (List<cfg.battle_point_event.EBPTag>)(new List<EBPTag>(num2));
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public static CBattlePoint DeserializeCBattlePoint(ByteBuf _buf)
		{
			return new CBattlePoint(_buf);
		}

		public override int GetTypeId()
		{
			return 516317951;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ EvtId:";
			array[1] = ((CBattlePoint)(this)).EvtId.ToString();
			array[2] = ",Name:";
			array[3] = ((CBattlePoint)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Type:";
			array[5] = ((CBattlePoint)(this)).Type.ToString();
			array[6] = ",Tags:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EBPTag>)(((CBattlePoint)(this)).Tags));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBattlePoint)(this)).Name.ToString();
		}
	}
}
