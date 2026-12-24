namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorStationTemplate : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("FileName")]
		[LubanName("FileName")]
		private string __FileName;

		[fsSerializeAs("DerTags")]
		[LubanName("DerTags")]
		private string __DerTags;

		[fsSerializeAs("SubCameraGroupName")]
		[LubanName("SubCameraGroupName")]
		private string __SubCameraGroupName;

		[fsSerializeAs("Detail")]
		[LubanName("Detail")]
		private string __Detail;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private string __Type;

		public const int __ID__ = -252108489;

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

		public string FileName
		{
			get
			{
				return __FileName;
			}
			set
			{
				__FileName = value;
			}
		}

		public string DerTags
		{
			get
			{
				return __DerTags;
			}
			set
			{
				__DerTags = value;
			}
		}

		public string SubCameraGroupName
		{
			get
			{
				return __SubCameraGroupName;
			}
			set
			{
				__SubCameraGroupName = value;
			}
		}

		public string Detail
		{
			get
			{
				return __Detail;
			}
			set
			{
				__Detail = value;
			}
		}

		public string Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public CEditorStationTemplate(ByteBuf _buf)
		{
			((CEditorStationTemplate)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorStationTemplate)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).DerTags = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).SubCameraGroupName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorStationTemplate)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorStationTemplate)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).DerTags = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).SubCameraGroupName = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).Detail = (string)(((ByteBuf)(_buf)).ReadString());
			((CEditorStationTemplate)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEditorStationTemplate DeserializeCEditorStationTemplate(ByteBuf _buf)
		{
			return new CEditorStationTemplate(_buf);
		}

		public override int GetTypeId()
		{
			return -252108489;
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
			array[1] = ((CEditorStationTemplate)(this)).ID.ToString();
			array[2] = ",FileName:";
			array[3] = ((CEditorStationTemplate)(this)).FileName;
			array[4] = ",DerTags:";
			array[5] = ((CEditorStationTemplate)(this)).DerTags;
			array[6] = ",SubCameraGroupName:";
			array[7] = ((CEditorStationTemplate)(this)).SubCameraGroupName;
			array[8] = ",Detail:";
			array[9] = ((CEditorStationTemplate)(this)).Detail;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Type:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CEditorStationTemplate)(this)).Type;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEditorStationTemplate)(this)).FileName.ToString();
		}
	}
}
