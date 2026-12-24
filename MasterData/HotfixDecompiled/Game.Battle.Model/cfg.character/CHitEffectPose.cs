namespace cfg.character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CHitEffectPose : BeanBase
	{
		[fsSerializeAs("SkeletonPoint")]
		[LubanName("SkeletonPoint")]
		private int __SkeletonPoint;

		[fsSerializeAs("PosX")]
		[LubanName("PosX")]
		private FP __PosX;

		[fsSerializeAs("PosY")]
		[LubanName("PosY")]
		private FP __PosY;

		[fsSerializeAs("PosZ")]
		[LubanName("PosZ")]
		private FP __PosZ;

		[fsSerializeAs("RotX")]
		[LubanName("RotX")]
		private FP __RotX;

		[fsSerializeAs("RotY")]
		[LubanName("RotY")]
		private FP __RotY;

		[fsSerializeAs("RotZ")]
		[LubanName("RotZ")]
		private FP __RotZ;

		public const int __ID__ = -1497799785;

		public int SkeletonPoint
		{
			get
			{
				return __SkeletonPoint;
			}
			set
			{
				__SkeletonPoint = value;
			}
		}

		public FP PosX
		{
			get
			{
				return __PosX;
			}
			set
			{
				__PosX = value;
			}
		}

		public FP PosY
		{
			get
			{
				return __PosY;
			}
			set
			{
				__PosY = value;
			}
		}

		public FP PosZ
		{
			get
			{
				return __PosZ;
			}
			set
			{
				__PosZ = value;
			}
		}

		public FP RotX
		{
			get
			{
				return __RotX;
			}
			set
			{
				__RotX = value;
			}
		}

		public FP RotY
		{
			get
			{
				return __RotY;
			}
			set
			{
				__RotY = value;
			}
		}

		public FP RotZ
		{
			get
			{
				return __RotZ;
			}
			set
			{
				__RotZ = value;
			}
		}

		public CHitEffectPose(ByteBuf _buf)
		{
			((CHitEffectPose)(this)).SkeletonPoint = (((ByteBuf)(_buf)).ReadInt());
			((CHitEffectPose)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CHitEffectPose)(this)).SkeletonPoint = (((ByteBuf)(_buf)).ReadInt());
			((CHitEffectPose)(this)).PosX = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).PosY = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).PosZ = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).RotX = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).RotY = (((ByteBuf)(_buf)).ReadFP64());
			((CHitEffectPose)(this)).RotZ = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static CHitEffectPose DeserializeCHitEffectPose(ByteBuf _buf)
		{
			return new CHitEffectPose(_buf);
		}

		public override int GetTypeId()
		{
			return -1497799785;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[0] = "{ SkeletonPoint:";
			array[1] = ((CHitEffectPose)(this)).SkeletonPoint.ToString();
			array[2] = ",PosX:";
			array[3] = ((CHitEffectPose)(this)).PosX.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",PosY:";
			array[5] = ((CHitEffectPose)(this)).PosY.ToString();
			array[6] = ",PosZ:";
			array[7] = ((CHitEffectPose)(this)).PosZ.ToString();
			array[8] = ",RotX:";
			array[9] = ((CHitEffectPose)(this)).RotX.ToString();
			array[10] = ",RotY:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CHitEffectPose)(this)).RotY.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",RotZ:";
			array[13] = ((CHitEffectPose)(this)).RotZ.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
