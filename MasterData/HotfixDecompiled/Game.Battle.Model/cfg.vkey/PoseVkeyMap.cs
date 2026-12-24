namespace cfg.vkey
{
	[Serializable]
	[Name("", 0)]
	public sealed class PoseVkeyMap : BeanBase
	{
		[fsSerializeAs("characterId")]
		[LubanName("characterId")]
		private int __characterId;

		[fsSerializeAs("pose")]
		[LubanName("pose")]
		private cfg.attackCombo.EPoseDirection __pose;

		[fsSerializeAs("vkeyTemplate")]
		[LubanName("vkeyTemplate")]
		private int __vkeyTemplate;

		public const int __ID__ = 1306944573;

		public int CharacterId
		{
			get
			{
				return __characterId;
			}
			set
			{
				__characterId = value;
			}
		}

		public cfg.unit.CUnit CharacterId_Ref { get; private set; }

		public cfg.attackCombo.EPoseDirection Pose
		{
			get
			{
				return __pose;
			}
			set
			{
				__pose = value;
			}
		}

		public int VkeyTemplate
		{
			get
			{
				return __vkeyTemplate;
			}
			set
			{
				__vkeyTemplate = value;
			}
		}

		public CVKeyTemplate VkeyTemplate_Ref { get; private set; }

		public PoseVkeyMap(ByteBuf _buf)
		{
			((PoseVkeyMap)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((PoseVkeyMap)(this)).Pose = (cfg.attackCombo.EPoseDirection)(((ByteBuf)(_buf)).ReadInt());
			((PoseVkeyMap)(this)).VkeyTemplate = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PoseVkeyMap)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((PoseVkeyMap)(this)).Pose = (cfg.attackCombo.EPoseDirection)(((ByteBuf)(_buf)).ReadInt());
			((PoseVkeyMap)(this)).VkeyTemplate = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PoseVkeyMap DeserializePoseVkeyMap(ByteBuf _buf)
		{
			return new PoseVkeyMap(_buf);
		}

		public override int GetTypeId()
		{
			return 1306944573;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((PoseVkeyMap)(this)).CharacterId_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((PoseVkeyMap)(this)).CharacterId)));
			((PoseVkeyMap)(this)).VkeyTemplate_Ref = (CVKeyTemplate)(((TbVKeyTemplate)(_tables["vkey.TbVKeyTemplate"] as TbVKeyTemplate)).GetOrDefault((((PoseVkeyMap)(this)).VkeyTemplate)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ CharacterId:";
			array[1] = ((PoseVkeyMap)(this)).CharacterId.ToString();
			array[2] = ",Pose:";
			array[3] = ((PoseVkeyMap)(this)).Pose.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",VkeyTemplate:";
			array[5] = ((PoseVkeyMap)(this)).VkeyTemplate.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
