namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CRoundScoreEffect : BeanBase
	{
		[fsSerializeAs("ScoreLeft")]
		[LubanName("ScoreLeft")]
		private int __ScoreLeft;

		[fsSerializeAs("ScoreRight")]
		[LubanName("ScoreRight")]
		private int __ScoreRight;

		[fsSerializeAs("LastLeft")]
		[LubanName("LastLeft")]
		private int __LastLeft;

		[fsSerializeAs("LastRight")]
		[LubanName("LastRight")]
		private int __LastRight;

		[fsSerializeAs("pos_x")]
		[LubanName("pos_x")]
		private FP __pos_x;

		[fsSerializeAs("pos_y")]
		[LubanName("pos_y")]
		private FP __pos_y;

		[fsSerializeAs("pos_z")]
		[LubanName("pos_z")]
		private FP __pos_z;

		[fsSerializeAs("rot_x")]
		[LubanName("rot_x")]
		private FP __rot_x;

		[fsSerializeAs("rot_y")]
		[LubanName("rot_y")]
		private FP __rot_y;

		[fsSerializeAs("rot_z")]
		[LubanName("rot_z")]
		private FP __rot_z;

		[fsSerializeAs("ResPath")]
		[LubanName("ResPath")]
		private string __ResPath;

		public const int __ID__ = 502455552;

		public int ScoreLeft
		{
			get
			{
				return __ScoreLeft;
			}
			set
			{
				__ScoreLeft = value;
			}
		}

		public int ScoreRight
		{
			get
			{
				return __ScoreRight;
			}
			set
			{
				__ScoreRight = value;
			}
		}

		public int LastLeft
		{
			get
			{
				return __LastLeft;
			}
			set
			{
				__LastLeft = value;
			}
		}

		public int LastRight
		{
			get
			{
				return __LastRight;
			}
			set
			{
				__LastRight = value;
			}
		}

		public FP PosX
		{
			get
			{
				return __pos_x;
			}
			set
			{
				__pos_x = value;
			}
		}

		public FP PosY
		{
			get
			{
				return __pos_y;
			}
			set
			{
				__pos_y = value;
			}
		}

		public FP PosZ
		{
			get
			{
				return __pos_z;
			}
			set
			{
				__pos_z = value;
			}
		}

		public FP RotX
		{
			get
			{
				return __rot_x;
			}
			set
			{
				__rot_x = value;
			}
		}

		public FP RotY
		{
			get
			{
				return __rot_y;
			}
			set
			{
				__rot_y = value;
			}
		}

		public FP RotZ
		{
			get
			{
				return __rot_z;
			}
			set
			{
				__rot_z = value;
			}
		}

		public string ResPath
		{
			get
			{
				return __ResPath;
			}
			set
			{
				__ResPath = value;
			}
		}

		public CRoundScoreEffect(ByteBuf _buf)
		{
			((CRoundScoreEffect)(this)).ScoreLeft = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).ScoreRight = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).LastLeft = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).LastRight = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).ResPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CRoundScoreEffect)(this)).ScoreLeft = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).ScoreRight = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).LastLeft = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).LastRight = (((ByteBuf)(_buf)).ReadInt());
			((CRoundScoreEffect)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
			((CRoundScoreEffect)(this)).ResPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CRoundScoreEffect DeserializeCRoundScoreEffect(ByteBuf _buf)
		{
			return new CRoundScoreEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 502455552;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScoreLeft:";
			array[1] = ((CRoundScoreEffect)(this)).ScoreLeft.ToString();
			array[2] = ",ScoreRight:";
			array[3] = ((CRoundScoreEffect)(this)).ScoreRight.ToString();
			array[4] = ",LastLeft:";
			array[5] = ((CRoundScoreEffect)(this)).LastLeft.ToString();
			array[6] = ",LastRight:";
			array[7] = ((CRoundScoreEffect)(this)).LastRight.ToString();
			array[8] = ",PosX:";
			array[9] = ((CRoundScoreEffect)(this)).PosX.ToString();
			array[10] = ",PosY:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CRoundScoreEffect)(this)).PosY.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",PosZ:";
			array[13] = ((CRoundScoreEffect)(this)).PosZ.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",RotX:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CRoundScoreEffect)(this)).RotX.ToString();
			array[16] = ",RotY:";
			array[17] = ((CRoundScoreEffect)(this)).RotY.ToString();
			array[18] = ",RotZ:";
			array[19] = ((CRoundScoreEffect)(this)).RotZ.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",ResPath:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CRoundScoreEffect)(this)).ResPath;
			array[22] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
