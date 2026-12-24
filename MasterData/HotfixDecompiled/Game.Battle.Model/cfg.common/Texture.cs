namespace cfg.common
{
	[Serializable]
	public sealed class Texture : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("path")]
		[LubanName("path")]
		private string __path;

		[fsSerializeAs("comment")]
		[LubanName("comment")]
		private string __comment;

		public const int __ID__ = -905671688;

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

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Path
		{
			get
			{
				return __path;
			}
			set
			{
				__path = value;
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

		public Texture(ByteBuf _buf)
		{
			((cfg.common.Texture)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.common.Texture)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.common.Texture)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.common.Texture)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.Texture)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.common.Texture)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.common.Texture)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.common.Texture)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Texture DeserializeTexture(ByteBuf _buf)
		{
			return new Texture(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-257887621), (983857539));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((cfg.common.Texture)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.common.Texture)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Path:";
			array[5] = ((cfg.common.Texture)(this)).Path;
			array[6] = ",Comment:";
			array[7] = ((cfg.common.Texture)(this)).Comment;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.common.Texture)(this)).Name.ToString();
		}
	}
}
