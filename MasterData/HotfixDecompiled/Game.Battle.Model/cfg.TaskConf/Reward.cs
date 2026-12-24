namespace cfg.TaskConf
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

		public const int __ID__ = 2097780340;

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
			((cfg.TaskConf.Reward)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.TaskConf.Reward)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.TaskConf.Reward)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.TaskConf.Reward)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Reward DeserializeReward(ByteBuf _buf)
		{
			return new Reward(_buf);
		}

		public override int GetTypeId()
		{
			return 0x466B7657 ^ 996335651;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.TaskConf.Reward)(this)).ItemId_Ref = (cfg.item.CItemConf)(((cfg.item.TbItemConf)(_tables["item.TbItemConf"] as cfg.item.TbItemConf)).GetOrDefault((((cfg.TaskConf.Reward)(this)).ItemId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ItemId:";
			array[1] = ((cfg.TaskConf.Reward)(this)).ItemId.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.TaskConf.Reward)(this)).Count.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
