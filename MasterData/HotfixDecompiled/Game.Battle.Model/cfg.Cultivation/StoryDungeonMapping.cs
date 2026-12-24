namespace cfg.Cultivation
{
	[Serializable]
	public sealed class StoryDungeonMapping : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("NightDungeonID")]
		[LubanName("NightDungeonID")]
		private int __NightDungeonID;

		public const int __ID__ = -2111035895;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public int DungeonID
		{
			get
			{
				return __DungeonID;
			}
			set
			{
				__DungeonID = value;
			}
		}

		public int NightDungeonID
		{
			get
			{
				return __NightDungeonID;
			}
			set
			{
				__NightDungeonID = value;
			}
		}

		public StoryDungeonMapping(ByteBuf _buf)
		{
			((cfg.Cultivation.StoryDungeonMapping)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.StoryDungeonMapping)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StoryDungeonMapping DeserializeStoryDungeonMapping(ByteBuf _buf)
		{
			return new StoryDungeonMapping(_buf);
		}

		public override int GetTypeId()
		{
			return -2111035895;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ StoryID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.StoryDungeonMapping)(this)).StoryID.ToString();
			array[2] = ",DungeonID:";
			array[3] = ((cfg.Cultivation.StoryDungeonMapping)(this)).DungeonID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",NightDungeonID:";
			array[5] = ((cfg.Cultivation.StoryDungeonMapping)(this)).NightDungeonID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
