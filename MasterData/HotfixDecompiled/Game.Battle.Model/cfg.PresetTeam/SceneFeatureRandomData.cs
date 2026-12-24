namespace cfg.PresetTeam
{
	[Serializable]
	public sealed class SceneFeatureRandomData : BeanBase
	{
		[fsSerializeAs("round")]
		[LubanName("round")]
		private int __round;

		[fsSerializeAs("weight")]
		[LubanName("weight")]
		private int __weight;

		[fsSerializeAs("passiveId")]
		[LubanName("passiveId")]
		private int __passiveId;

		public const int __ID__ = 460122057;

		public int Round
		{
			get
			{
				return __round;
			}
			set
			{
				__round = value;
			}
		}

		public int Weight
		{
			get
			{
				return __weight;
			}
			set
			{
				__weight = value;
			}
		}

		public int PassiveId
		{
			get
			{
				return __passiveId;
			}
			set
			{
				__passiveId = value;
			}
		}

		public SceneFeatureRandomData(ByteBuf _buf)
		{
			((cfg.PresetTeam.SceneFeatureRandomData)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.SceneFeatureRandomData)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.SceneFeatureRandomData)(this)).PassiveId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.PresetTeam.SceneFeatureRandomData)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.SceneFeatureRandomData)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.SceneFeatureRandomData)(this)).PassiveId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static SceneFeatureRandomData DeserializeSceneFeatureRandomData(ByteBuf _buf)
		{
			return new SceneFeatureRandomData(_buf);
		}

		public override int GetTypeId()
		{
			return 460122057;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Round:";
			array[1] = ((cfg.PresetTeam.SceneFeatureRandomData)(this)).Round.ToString();
			array[2] = ",Weight:";
			array[3] = ((cfg.PresetTeam.SceneFeatureRandomData)(this)).Weight.ToString();
			array[4] = ",PassiveId:";
			array[5] = ((cfg.PresetTeam.SceneFeatureRandomData)(this)).PassiveId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
