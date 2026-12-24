namespace cfg.Video
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVideoAudio : BeanBase
	{
		[fsSerializeAs("url")]
		[LubanName("url")]
		private string __url;

		[fsSerializeAs("SoundID")]
		[LubanName("SoundID")]
		private int __SoundID;

		public const int __ID__ = -1385301077;

		public string Url
		{
			get
			{
				return __url;
			}
			set
			{
				__url = value;
			}
		}

		public int SoundID
		{
			get
			{
				return __SoundID;
			}
			set
			{
				__SoundID = value;
			}
		}

		public CVideoAudio(ByteBuf _buf)
		{
			((CVideoAudio)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
			((CVideoAudio)(this)).SoundID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVideoAudio)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
			((CVideoAudio)(this)).SoundID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CVideoAudio DeserializeCVideoAudio(ByteBuf _buf)
		{
			return new CVideoAudio(_buf);
		}

		public override int GetTypeId()
		{
			return -1385301077;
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
			array[0] = "{ Url:";
			array[1] = ((CVideoAudio)(this)).Url;
			array[2] = ",SoundID:";
			array[3] = ((CVideoAudio)(this)).SoundID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
