namespace cfg.Achievement
{
	[Serializable]
	public sealed class Reward : BeanBase
	{
		[fsSerializeAs("item_id")]
		[LubanName("item_id")]
		private int __item_id;

		[fsSerializeAs("count")]
		[LubanName("count")]
		private int __count;

		public const int __ID__ = 1339321102;

		public int ItemId
		{
			get
			{
				return __item_id;
			}
			set
			{
				__item_id = value;
			}
		}

		public cfg.item.CItemConf ItemId_Ref { get; private set; }

		public int Count
		{
			get
			{
				return __count;
			}
			set
			{
				__count = value;
			}
		}

		public Reward(ByteBuf _buf)
		{
			((cfg.Achievement.Reward)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.Reward)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Achievement.Reward)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Achievement.Reward)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Reward DeserializeReward(ByteBuf _buf)
		{
			return new Reward(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((577667297), (761653805));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Achievement.Reward)(this)).ItemId_Ref = (cfg.item.CItemConf)(((cfg.item.TbItemConf)(_tables["item.TbItemConf"] as cfg.item.TbItemConf)).GetOrDefault((((cfg.Achievement.Reward)(this)).ItemId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ItemId:";
			array[1] = ((cfg.Achievement.Reward)(this)).ItemId.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.Achievement.Reward)(this)).Count.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
