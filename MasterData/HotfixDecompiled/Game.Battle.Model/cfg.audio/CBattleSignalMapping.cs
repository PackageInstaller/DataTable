namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBattleSignalMapping : BeanBase
	{
		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("MappingID")]
		[LubanName("MappingID")]
		private int __MappingID;

		public const int __ID__ = 1854211331;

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

		public int MappingID
		{
			get
			{
				return __MappingID;
			}
			set
			{
				__MappingID = value;
			}
		}

		public CBattleSignalMapping(ByteBuf _buf)
		{
			((CBattleSignalMapping)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((CBattleSignalMapping)(this)).MappingID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBattleSignalMapping)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((CBattleSignalMapping)(this)).MappingID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CBattleSignalMapping DeserializeCBattleSignalMapping(ByteBuf _buf)
		{
			return new CBattleSignalMapping(_buf);
		}

		public override int GetTypeId()
		{
			return 1854211331;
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
			array[0] = "{ DungeonID:";
			array[1] = ((CBattleSignalMapping)(this)).DungeonID.ToString();
			array[2] = ",MappingID:";
			array[3] = ((CBattleSignalMapping)(this)).MappingID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
