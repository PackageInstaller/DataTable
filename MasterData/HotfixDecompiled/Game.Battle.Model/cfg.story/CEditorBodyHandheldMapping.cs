namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEditorBodyHandheldMapping : BeanBase
	{
		[fsSerializeAs("BodyID")]
		[LubanName("BodyID")]
		private int __BodyID;

		[fsSerializeAs("HandheldID1")]
		[LubanName("HandheldID1")]
		private int __HandheldID1;

		[fsSerializeAs("HandheldID2")]
		[LubanName("HandheldID2")]
		private int __HandheldID2;

		[fsSerializeAs("HandheldID3")]
		[LubanName("HandheldID3")]
		private int __HandheldID3;

		[fsSerializeAs("HandheldID4")]
		[LubanName("HandheldID4")]
		private int __HandheldID4;

		[fsSerializeAs("HandheldID5")]
		[LubanName("HandheldID5")]
		private int __HandheldID5;

		public const int __ID__ = 1368624369;

		public int BodyID
		{
			get
			{
				return __BodyID;
			}
			set
			{
				__BodyID = value;
			}
		}

		public int HandheldID1
		{
			get
			{
				return __HandheldID1;
			}
			set
			{
				__HandheldID1 = value;
			}
		}

		public int HandheldID2
		{
			get
			{
				return __HandheldID2;
			}
			set
			{
				__HandheldID2 = value;
			}
		}

		public int HandheldID3
		{
			get
			{
				return __HandheldID3;
			}
			set
			{
				__HandheldID3 = value;
			}
		}

		public int HandheldID4
		{
			get
			{
				return __HandheldID4;
			}
			set
			{
				__HandheldID4 = value;
			}
		}

		public int HandheldID5
		{
			get
			{
				return __HandheldID5;
			}
			set
			{
				__HandheldID5 = value;
			}
		}

		public CEditorBodyHandheldMapping(ByteBuf _buf)
		{
			((CEditorBodyHandheldMapping)(this)).BodyID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID1 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID2 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID3 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID4 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID5 = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEditorBodyHandheldMapping)(this)).BodyID = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID1 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID2 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID3 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID4 = (((ByteBuf)(_buf)).ReadInt());
			((CEditorBodyHandheldMapping)(this)).HandheldID5 = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CEditorBodyHandheldMapping DeserializeCEditorBodyHandheldMapping(ByteBuf _buf)
		{
			return new CEditorBodyHandheldMapping(_buf);
		}

		public override int GetTypeId()
		{
			return 1368624369;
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
			array[0] = "{ BodyID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorBodyHandheldMapping)(this)).BodyID.ToString();
			array[2] = ",HandheldID1:";
			array[3] = ((CEditorBodyHandheldMapping)(this)).HandheldID1.ToString();
			array[4] = ",HandheldID2:";
			array[5] = ((CEditorBodyHandheldMapping)(this)).HandheldID2.ToString();
			array[6] = ",HandheldID3:";
			array[7] = ((CEditorBodyHandheldMapping)(this)).HandheldID3.ToString();
			array[8] = ",HandheldID4:";
			array[9] = ((CEditorBodyHandheldMapping)(this)).HandheldID4.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",HandheldID5:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CEditorBodyHandheldMapping)(this)).HandheldID5.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
