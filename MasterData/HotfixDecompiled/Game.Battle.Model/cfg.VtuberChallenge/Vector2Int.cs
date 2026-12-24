namespace cfg.VtuberChallenge
{
	[Serializable]
	public sealed class Vector2Int : BeanBase
	{
		[fsSerializeAs("CellId")]
		[LubanName("CellId")]
		private int __CellId;

		[fsSerializeAs("x")]
		[LubanName("x")]
		private int __x;

		[fsSerializeAs("y")]
		[LubanName("y")]
		private int __y;

		public const int __ID__ = 1512260771;

		public int CellId
		{
			get
			{
				return __CellId;
			}
			set
			{
				__CellId = value;
			}
		}

		public int X
		{
			get
			{
				return __x;
			}
			set
			{
				__x = value;
			}
		}

		public int Y
		{
			get
			{
				return __y;
			}
			set
			{
				__y = value;
			}
		}

		public Vector2Int(ByteBuf _buf)
		{
			((cfg.VtuberChallenge.Vector2Int)(this)).CellId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.Vector2Int)(this)).X = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.Vector2Int)(this)).Y = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.VtuberChallenge.Vector2Int)(this)).CellId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.Vector2Int)(this)).X = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.Vector2Int)(this)).Y = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Vector2Int DeserializeVector2Int(ByteBuf _buf)
		{
			return new Vector2Int(_buf);
		}

		public override int GetTypeId()
		{
			return 1512260771;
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
			array[0] = "{ CellId:";
			array[1] = ((cfg.VtuberChallenge.Vector2Int)(this)).CellId.ToString();
			array[2] = ",X:";
			array[3] = ((cfg.VtuberChallenge.Vector2Int)(this)).X.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Y:";
			array[5] = ((cfg.VtuberChallenge.Vector2Int)(this)).Y.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
