namespace cfg.ip_character
{
	[Serializable]
	public sealed class RoomPerformance : BeanBase
	{
		[fsSerializeAs("AnimState")]
		[LubanName("AnimState")]
		private RoomAnimState __AnimState;

		[fsSerializeAs("Path")]
		[LubanName("Path")]
		private string __Path;

		public const int __ID__ = 213631576;

		public RoomAnimState AnimState
		{
			get
			{
				return __AnimState;
			}
			set
			{
				__AnimState = value;
			}
		}

		public string Path
		{
			get
			{
				return __Path;
			}
			set
			{
				__Path = value;
			}
		}

		public RoomPerformance(ByteBuf _buf)
		{
			((cfg.ip_character.RoomPerformance)(this)).AnimState = (cfg.ip_character.RoomAnimState)(((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.RoomPerformance)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.RoomPerformance)(this)).AnimState = (cfg.ip_character.RoomAnimState)(((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.RoomPerformance)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static RoomPerformance DeserializeRoomPerformance(ByteBuf _buf)
		{
			return new RoomPerformance(_buf);
		}

		public override int GetTypeId()
		{
			return 0x482648DB ^ 1151175299;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ AnimState:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.ip_character.RoomPerformance)(this)).AnimState.ToString();
			array[2] = ",Path:";
			array[3] = ((cfg.ip_character.RoomPerformance)(this)).Path;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
