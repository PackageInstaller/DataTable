namespace cfg.common
{
	[Serializable]
	public sealed class Text : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("zh")]
		[LubanName("zh")]
		private string __zh;

		[fsSerializeAs("en")]
		[LubanName("en")]
		private string __en;

		[fsSerializeAs("audio")]
		[LubanName("audio")]
		private string __audio;

		[fsSerializeAs("comment")]
		[LubanName("comment")]
		private string __comment;

		public const int __ID__ = -1970977936;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Zh
		{
			get
			{
				return __zh;
			}
			set
			{
				__zh = value;
			}
		}

		public string En
		{
			get
			{
				return __en;
			}
			set
			{
				__en = value;
			}
		}

		public string Audio
		{
			get
			{
				return __audio;
			}
			set
			{
				__audio = value;
			}
		}

		public string Comment
		{
			get
			{
				return __comment;
			}
			set
			{
				__comment = value;
			}
		}

		public Text(ByteBuf _buf)
		{
			((Text)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((Text)(this)).Zh = (string)(((ByteBuf)(_buf)).ReadString());
			((Text)(this)).En = (string)(((ByteBuf)(_buf)).ReadString());
			((Text)(this)).Audio = (string)(((ByteBuf)(_buf)).ReadString());
			((Text)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Text)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((Text)(this)).Zh = (string)(((ByteBuf)(_buf)).ReadString());
			((Text)(this)).En = (string)(((ByteBuf)(_buf)).ReadString());
			((Text)(this)).Audio = (string)(((ByteBuf)(_buf)).ReadString());
			((Text)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Text DeserializeText(ByteBuf _buf)
		{
			return new Text(_buf);
		}

		public override int GetTypeId()
		{
			return -1970977936;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Text)(this)).Id.ToString();
			array[2] = ",Zh:";
			array[3] = ((Text)(this)).Zh;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",En:";
			array[5] = ((Text)(this)).En;
			array[6] = ",Audio:";
			array[7] = ((Text)(this)).Audio;
			array[8] = ",Comment:";
			array[9] = ((Text)(this)).Comment;
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
