namespace cfg.VoiceBattle
{
	[Serializable]
	[Name("战斗音效公共参数", 0)]
	public sealed class VoiceBattleCommon : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("MaxQueueSize")]
		[LubanName("MaxQueueSize")]
		private int __MaxQueueSize;

		[fsSerializeAs("GlobalCooldown")]
		[LubanName("GlobalCooldown")]
		private int __GlobalCooldown;

		public const int __ID__ = 1067248241;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int MaxQueueSize
		{
			get
			{
				return __MaxQueueSize;
			}
			set
			{
				__MaxQueueSize = value;
			}
		}

		public int GlobalCooldown
		{
			get
			{
				return __GlobalCooldown;
			}
			set
			{
				__GlobalCooldown = value;
			}
		}

		public VoiceBattleCommon(ByteBuf _buf)
		{
			((VoiceBattleCommon)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((VoiceBattleCommon)(this)).MaxQueueSize = (((ByteBuf)(_buf)).ReadInt());
			((VoiceBattleCommon)(this)).GlobalCooldown = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((VoiceBattleCommon)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((VoiceBattleCommon)(this)).MaxQueueSize = (((ByteBuf)(_buf)).ReadInt());
			((VoiceBattleCommon)(this)).GlobalCooldown = (((ByteBuf)(_buf)).ReadInt());
		}

		public static VoiceBattleCommon DeserializeVoiceBattleCommon(ByteBuf _buf)
		{
			return new VoiceBattleCommon(_buf);
		}

		public override int GetTypeId()
		{
			return 1067248241;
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
			array[0] = "{ ID:";
			array[1] = ((VoiceBattleCommon)(this)).ID.ToString();
			array[2] = ",MaxQueueSize:";
			array[3] = ((VoiceBattleCommon)(this)).MaxQueueSize.ToString();
			array[4] = ",GlobalCooldown:";
			array[5] = ((VoiceBattleCommon)(this)).GlobalCooldown.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
