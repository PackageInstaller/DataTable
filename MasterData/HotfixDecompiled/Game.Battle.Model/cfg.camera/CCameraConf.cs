namespace cfg.camera
{
	[Serializable]
	public sealed class CCameraConf : BeanBase
	{
		[fsSerializeAs("idx")]
		[LubanName("idx")]
		private int __idx;

		[fsSerializeAs("cameraPos")]
		[LubanName("cameraPos")]
		private ECameraTemplateType __cameraPos;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private ECameraTargetType __type;

		public const int __ID__ = 1618959171;

		public int Idx
		{
			get
			{
				return __idx;
			}
			set
			{
				__idx = value;
			}
		}

		public ECameraTemplateType CameraPos
		{
			get
			{
				return __cameraPos;
			}
			set
			{
				__cameraPos = value;
			}
		}

		public ECameraTargetType Type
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

		public CCameraConf(ByteBuf _buf)
		{
			((CCameraConf)(this)).Idx = (((ByteBuf)(_buf)).ReadInt());
			((CCameraConf)(this)).CameraPos = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
			((CCameraConf)(this)).Type = (ECameraTargetType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCameraConf)(this)).Idx = (((ByteBuf)(_buf)).ReadInt());
			((CCameraConf)(this)).CameraPos = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
			((CCameraConf)(this)).Type = (ECameraTargetType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CCameraConf DeserializeCCameraConf(ByteBuf _buf)
		{
			return new CCameraConf(_buf);
		}

		public override int GetTypeId()
		{
			return 1618959171;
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
			array[0] = "{ Idx:";
			array[1] = ((CCameraConf)(this)).Idx.ToString();
			array[2] = ",CameraPos:";
			array[3] = ((CCameraConf)(this)).CameraPos.ToString();
			array[4] = ",Type:";
			array[5] = ((CCameraConf)(this)).Type.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
