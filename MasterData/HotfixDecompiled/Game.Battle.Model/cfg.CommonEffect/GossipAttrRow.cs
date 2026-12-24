namespace cfg.CommonEffect
{
	[Serializable]
	[Name("额外属性", 0)]
	public sealed class GossipAttrRow : BeanBase
	{
		[fsSerializeAs("Weight")]
		[LubanName("Weight")]
		private int __Weight;

		[fsSerializeAs("Willpower")]
		[LubanName("Willpower")]
		private int __Willpower;

		[fsSerializeAs("Logic")]
		[LubanName("Logic")]
		private int __Logic;

		[fsSerializeAs("Perception")]
		[LubanName("Perception")]
		private int __Perception;

		public const int __ID__ = 374402984;

		public int Weight
		{
			get
			{
				return __Weight;
			}
			set
			{
				__Weight = value;
			}
		}

		public int Willpower
		{
			get
			{
				return __Willpower;
			}
			set
			{
				__Willpower = value;
			}
		}

		public int Logic
		{
			get
			{
				return __Logic;
			}
			set
			{
				__Logic = value;
			}
		}

		public int Perception
		{
			get
			{
				return __Perception;
			}
			set
			{
				__Perception = value;
			}
		}

		public GossipAttrRow(ByteBuf _buf)
		{
			((cfg.CommonEffect.GossipAttrRow)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GossipAttrRow)(this)).Willpower = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GossipAttrRow)(this)).Logic = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GossipAttrRow)(this)).Perception = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.GossipAttrRow)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GossipAttrRow)(this)).Willpower = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GossipAttrRow)(this)).Logic = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GossipAttrRow)(this)).Perception = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GossipAttrRow DeserializeGossipAttrRow(ByteBuf _buf)
		{
			return new GossipAttrRow(_buf);
		}

		public override int GetTypeId()
		{
			return 374402984;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Weight:";
			array[1] = ((cfg.CommonEffect.GossipAttrRow)(this)).Weight.ToString();
			array[2] = ",Willpower:";
			array[3] = ((cfg.CommonEffect.GossipAttrRow)(this)).Willpower.ToString();
			array[4] = ",Logic:";
			array[5] = ((cfg.CommonEffect.GossipAttrRow)(this)).Logic.ToString();
			array[6] = ",Perception:";
			array[7] = ((cfg.CommonEffect.GossipAttrRow)(this)).Perception.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
