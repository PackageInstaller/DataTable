namespace cfg.ai
{
	[Serializable]
	[Name("", 0)]
	public sealed class AIWeight : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EBehaviourType __id;

		[fsSerializeAs("rest_rate")]
		[LubanName("rest_rate")]
		private float __rest_rate;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		public const int __ID__ = 1360825286;

		public EBehaviourType Id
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

		public float RestRate
		{
			get
			{
				return __rest_rate;
			}
			set
			{
				__rest_rate = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public AIWeight(ByteBuf _buf)
		{
			((AIWeight)(this)).Id = (EBehaviourType)(((ByteBuf)(_buf)).ReadInt());
			((AIWeight)(this)).RestRate = (((ByteBuf)(_buf)).ReadFloat());
			((AIWeight)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((AIWeight)(this)).Id = (EBehaviourType)(((ByteBuf)(_buf)).ReadInt());
			((AIWeight)(this)).RestRate = (((ByteBuf)(_buf)).ReadFloat());
			((AIWeight)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static AIWeight DeserializeAIWeight(ByteBuf _buf)
		{
			return new AIWeight(_buf);
		}

		public override int GetTypeId()
		{
			return 1360825286;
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
			array[1] = ((AIWeight)(this)).Id.ToString();
			array[2] = ",RestRate:";
			array[3] = ((AIWeight)(this)).RestRate.ToString();
			array[4] = ",Name:";
			array[5] = ((AIWeight)(this)).Name;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((AIWeight)(this)).Name.ToString();
		}
	}
}
