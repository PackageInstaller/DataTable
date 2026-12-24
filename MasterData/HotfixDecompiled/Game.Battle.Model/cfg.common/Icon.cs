namespace cfg.common
{
	[Serializable]
	public sealed class Icon : BeanBase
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

		[fsSerializeAs("type")]
		[LubanName("type")]
		private IconType __type;

		[fsSerializeAs("buffSource")]
		[LubanName("buffSource")]
		private BuffSourceType? __buffSource;

		public const int __ID__ = -1971307844;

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

		public IconType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public BuffSourceType? BuffSource
		{
			get
			{
				return __buffSource;
			}
			set
			{
				__buffSource = value;
			}
		}

		public Icon(ByteBuf _buf)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Icon)(this)).BuffSource = ((BuffSourceType)((ByteBuf)(_buf)).ReadInt());
					return;
				case 2:
					((Icon)(this)).BuffSource = (null);
					return;
				}
				base..ctor();
				((Icon)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((Icon)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				((Icon)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
				((Icon)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
				((Icon)(this)).Type = (cfg.common.IconType)(((ByteBuf)(_buf)).ReadInt());
				num = ((!((ByteBuf)(_buf)).ReadBool()) ? 2 : 1);
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Icon)(this)).BuffSource = ((BuffSourceType)((ByteBuf)(_buf)).ReadInt());
					return;
				case 1:
					((Icon)(this)).BuffSource = (null);
					return;
				}
				((Icon)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((Icon)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				((Icon)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
				((Icon)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
				((Icon)(this)).Type = (cfg.common.IconType)(((ByteBuf)(_buf)).ReadInt());
				num = (((ByteBuf)(_buf)).ReadBool() ? 2 : 1);
			}
		}

		public static Icon DeserializeIcon(ByteBuf _buf)
		{
			return new Icon(_buf);
		}

		public override int GetTypeId()
		{
			return -1971307844;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Id:";
			array[1] = ((Icon)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((Icon)(this)).Name;
			array[4] = ",Path:";
			array[5] = ((Icon)(this)).Path;
			array[6] = ",Comment:";
			array[7] = ((Icon)(this)).Comment;
			array[8] = ",Type:";
			array[9] = ((Icon)(this)).Type.ToString();
			array[10] = ",BuffSource:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((Icon)(this)).BuffSource.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((Icon)(this)).Name.ToString();
		}
	}
}
