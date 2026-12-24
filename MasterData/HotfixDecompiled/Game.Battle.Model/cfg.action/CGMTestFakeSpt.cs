namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CGMTestFakeSpt : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("fileName")]
		[LubanName("fileName")]
		private string __fileName;

		public const int __ID__ = -713049153;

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

		public string FileName
		{
			get
			{
				return __fileName;
			}
			set
			{
				__fileName = value;
			}
		}

		public CGMTestFakeSpt(ByteBuf _buf)
		{
			((CGMTestFakeSpt)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CGMTestFakeSpt)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CGMTestFakeSpt)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CGMTestFakeSpt)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CGMTestFakeSpt DeserializeCGMTestFakeSpt(ByteBuf _buf)
		{
			return new CGMTestFakeSpt(_buf);
		}

		public override int GetTypeId()
		{
			return -713049153;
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
			array[0] = "{ Id:";
			array[1] = ((CGMTestFakeSpt)(this)).Id.ToString();
			array[2] = ",FileName:";
			array[3] = ((CGMTestFakeSpt)(this)).FileName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CGMTestFakeSpt)(this)).FileName.ToString();
		}
	}
}
