namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFace : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EFaceType __id;

		[fsSerializeAs("boy_clip_name")]
		[LubanName("boy_clip_name")]
		private string __boy_clip_name;

		[fsSerializeAs("girl_clip_name")]
		[LubanName("girl_clip_name")]
		private string __girl_clip_name;

		public const int __ID__ = 402250632;

		public EFaceType Id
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

		public string BoyClipName
		{
			get
			{
				return __boy_clip_name;
			}
			set
			{
				__boy_clip_name = value;
			}
		}

		public string GirlClipName
		{
			get
			{
				return __girl_clip_name;
			}
			set
			{
				__girl_clip_name = value;
			}
		}

		public CFace(ByteBuf _buf)
		{
			((CFace)(this)).Id = (cfg.action.EFaceType)(((ByteBuf)(_buf)).ReadInt());
			((CFace)(this)).BoyClipName = (string)(((ByteBuf)(_buf)).ReadString());
			((CFace)(this)).GirlClipName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CFace)(this)).Id = (cfg.action.EFaceType)(((ByteBuf)(_buf)).ReadInt());
			((CFace)(this)).BoyClipName = (string)(((ByteBuf)(_buf)).ReadString());
			((CFace)(this)).GirlClipName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CFace DeserializeCFace(ByteBuf _buf)
		{
			return new CFace(_buf);
		}

		public override int GetTypeId()
		{
			return 402250632;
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CFace)(this)).Id.ToString();
			array[2] = ",BoyClipName:";
			array[3] = ((CFace)(this)).BoyClipName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",GirlClipName:";
			array[5] = ((CFace)(this)).GirlClipName;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CFace)(this)).BoyClipName.ToString();
		}
	}
}
