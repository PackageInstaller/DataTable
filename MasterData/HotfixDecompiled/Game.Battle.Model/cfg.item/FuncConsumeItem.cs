namespace cfg.item
{
	[Serializable]
	public sealed class FuncConsumeItem : BeanBase
	{
		[fsSerializeAs("item_id")]
		[LubanName("item_id")]
		private int __item_id;

		[fsSerializeAs("count")]
		[LubanName("count")]
		private int __count;

		public const int __ID__ = 322304720;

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

		public FuncConsumeItem(ByteBuf _buf)
		{
			((cfg.item.FuncConsumeItem)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.item.FuncConsumeItem)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.item.FuncConsumeItem)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.item.FuncConsumeItem)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static FuncConsumeItem DeserializeFuncConsumeItem(ByteBuf _buf)
		{
			return new FuncConsumeItem(_buf);
		}

		public override int GetTypeId()
		{
			return 322304720;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ItemId:";
			array[1] = ((cfg.item.FuncConsumeItem)(this)).ItemId.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.item.FuncConsumeItem)(this)).Count.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
