namespace cfg.Cultivation
{
	[Serializable]
	public sealed class TrainingPool : BeanBase
	{
		[fsSerializeAs("RegionID")]
		[LubanName("RegionID")]
		private int __RegionID;

		[fsSerializeAs("TrainingPoolID")]
		[LubanName("TrainingPoolID")]
		private int __TrainingPoolID;

		public const int __ID__ = -679282922;

		public int RegionID
		{
			get
			{
				return __RegionID;
			}
			set
			{
				__RegionID = value;
			}
		}

		public int TrainingPoolID
		{
			get
			{
				return __TrainingPoolID;
			}
			set
			{
				__TrainingPoolID = value;
			}
		}

		public TrainingPool(ByteBuf _buf)
		{
			((TrainingPool)(this)).RegionID = (((ByteBuf)(_buf)).ReadInt());
			((TrainingPool)(this)).TrainingPoolID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((TrainingPool)(this)).RegionID = (((ByteBuf)(_buf)).ReadInt());
			((TrainingPool)(this)).TrainingPoolID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TrainingPool DeserializeTrainingPool(ByteBuf _buf)
		{
			return new TrainingPool(_buf);
		}

		public override int GetTypeId()
		{
			return -679282922;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ RegionID:";
			array[1] = ((TrainingPool)(this)).RegionID.ToString();
			array[2] = ",TrainingPoolID:";
			array[3] = ((TrainingPool)(this)).TrainingPoolID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
