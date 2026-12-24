namespace cfg.PreWarStoryLogic
{
	[Serializable]
	public sealed class Item : BeanBase
	{
		[fsSerializeAs("LogicID")]
		[LubanName("LogicID")]
		private int __LogicID;

		public const int __ID__ = -1228978573;

		public int LogicID
		{
			get
			{
				return __LogicID;
			}
			set
			{
				__LogicID = value;
			}
		}

		public Item(ByteBuf _buf)
		{
			((cfg.PreWarStoryLogic.Item)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.PreWarStoryLogic.Item)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Item DeserializeItem(ByteBuf _buf)
		{
			return new Item(_buf);
		}

		public override int GetTypeId()
		{
			return -1228978573;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ LogicID:" + ((cfg.PreWarStoryLogic.Item)(this)).LogicID + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
