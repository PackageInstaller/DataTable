namespace cfg.DirUrl
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDirUrlInfo : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Url")]
		[LubanName("Url")]
		private string __Url;

		[fsSerializeAs("PreUrl")]
		[LubanName("PreUrl")]
		private string __PreUrl;

		[fsSerializeAs("AuditUrl")]
		[LubanName("AuditUrl")]
		private string __AuditUrl;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Description")]
		[LubanName("Description")]
		private string __Description;

		public const int __ID__ = 1911861223;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public string Url
		{
			get
			{
				return __Url;
			}
			set
			{
				__Url = value;
			}
		}

		public string PreUrl
		{
			get
			{
				return __PreUrl;
			}
			set
			{
				__PreUrl = value;
			}
		}

		public string AuditUrl
		{
			get
			{
				return __AuditUrl;
			}
			set
			{
				__AuditUrl = value;
			}
		}

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public string Description
		{
			get
			{
				return __Description;
			}
			set
			{
				__Description = value;
			}
		}

		public CDirUrlInfo(ByteBuf _buf)
		{
			((CDirUrlInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CDirUrlInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).PreUrl = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).AuditUrl = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CDirUrlInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CDirUrlInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).PreUrl = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).AuditUrl = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CDirUrlInfo)(this)).Description = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CDirUrlInfo DeserializeCDirUrlInfo(ByteBuf _buf)
		{
			return new CDirUrlInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 1911861223;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((CDirUrlInfo)(this)).ID.ToString();
			array[2] = ",Url:";
			array[3] = ((CDirUrlInfo)(this)).Url;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",PreUrl:";
			array[5] = ((CDirUrlInfo)(this)).PreUrl;
			array[6] = ",AuditUrl:";
			array[7] = ((CDirUrlInfo)(this)).AuditUrl;
			array[8] = ",Name:";
			array[9] = ((CDirUrlInfo)(this)).Name;
			array[10] = ",Description:";
			array[11] = ((CDirUrlInfo)(this)).Description;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CDirUrlInfo)(this)).Name.ToString();
		}
	}
}
