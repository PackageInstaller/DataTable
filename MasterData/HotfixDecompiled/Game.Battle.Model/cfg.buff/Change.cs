namespace cfg.buff
{
	[Serializable]
	public sealed class Change : BeanBase
	{
		[fsSerializeAs("num")]
		[LubanName("num")]
		private int __num;

		[fsSerializeAs("buff_ids")]
		[LubanName("buff_ids")]
		private int[] __buff_ids;

		public const int __ID__ = 364110283;

		public int Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public int[] BuffIds
		{
			get
			{
				return __buff_ids;
			}
			set
			{
				__buff_ids = value;
			}
		}

		public Change(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 < num4)
					{
						num = 0;
						continue;
					}
					return;
				default:
					base..ctor();
					((Change)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((Change)(this)).BuffIds = (new int[num4]);
					num3 = 0;
					break;
				case 0:
				{
					int num2 = ((ByteBuf)(_buf)).ReadInt();
					((Change)(this)).BuffIds[num3] = num2;
					num3 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1700_default;
			__obf_state_1700_2:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((Change)(this)).BuffIds[num3] = num4;
					num3 += 1;
					goto IL_004c;
				}
			__obf_state_1700_0:
				if (num3 < num2)
				{
					goto __obf_state_1700_2;
				}
				return;
			__obf_state_1700_default:
				{
					((Change)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((Change)(this)).BuffIds = (new int[num2]);
					num3 = 0;
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_1700_0;


		}

		public static Change DeserializeChange(ByteBuf _buf)
		{
			return new Change(_buf);
		}

		public override int GetTypeId()
		{
			return 1038119332 ^ 0x2853906F;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Num:";
			array[1] = ((Change)(this)).Num.ToString();
			array[2] = ",BuffIds:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((Change)(this)).BuffIds));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
