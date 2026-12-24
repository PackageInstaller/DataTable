namespace cfg.player
{
	[Serializable]
	public sealed class PlayerLevel : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("power")]
		[LubanName("power")]
		private int __power;

		[fsSerializeAs("recover_rate")]
		[LubanName("recover_rate")]
		private float __recover_rate;

		[fsSerializeAs("farm")]
		[LubanName("farm")]
		private int __farm;

		[fsSerializeAs("cooking")]
		[LubanName("cooking")]
		private int __cooking;

		[fsSerializeAs("furniture")]
		[LubanName("furniture")]
		private int __furniture;

		public const int __ID__ = 818439542;

		public int Id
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

		public int Power
		{
			get
			{
				return __power;
			}
			set
			{
				__power = value;
			}
		}

		public float RecoverRate
		{
			get
			{
				return __recover_rate;
			}
			set
			{
				__recover_rate = value;
			}
		}

		public int Farm
		{
			get
			{
				return __farm;
			}
			set
			{
				__farm = value;
			}
		}

		public int Cooking
		{
			get
			{
				return __cooking;
			}
			set
			{
				__cooking = value;
			}
		}

		public int Furniture
		{
			get
			{
				return __furniture;
			}
			set
			{
				__furniture = value;
			}
		}

		public PlayerLevel(ByteBuf _buf)
		{
			((PlayerLevel)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).Power = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).RecoverRate = (((ByteBuf)(_buf)).ReadFloat());
			((PlayerLevel)(this)).Farm = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).Cooking = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).Furniture = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PlayerLevel)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).Power = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).RecoverRate = (((ByteBuf)(_buf)).ReadFloat());
			((PlayerLevel)(this)).Farm = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).Cooking = (((ByteBuf)(_buf)).ReadInt());
			((PlayerLevel)(this)).Furniture = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PlayerLevel DeserializePlayerLevel(ByteBuf _buf)
		{
			return new PlayerLevel(_buf);
		}

		public override int GetTypeId()
		{
			return 818439542;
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
			array[0] = "{ Id:";
			array[1] = ((PlayerLevel)(this)).Id.ToString();
			array[2] = ",Power:";
			array[3] = ((PlayerLevel)(this)).Power.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",RecoverRate:";
			array[5] = ((PlayerLevel)(this)).RecoverRate.ToString();
			array[6] = ",Farm:";
			array[7] = ((PlayerLevel)(this)).Farm.ToString();
			array[8] = ",Cooking:";
			array[9] = ((PlayerLevel)(this)).Cooking.ToString();
			array[10] = ",Furniture:";
			array[11] = ((PlayerLevel)(this)).Furniture.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
