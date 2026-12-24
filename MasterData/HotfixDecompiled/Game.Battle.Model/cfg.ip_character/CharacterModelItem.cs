namespace cfg.ip_character
{
	[Serializable]
	[Name("角色模型表现", 0)]
	public sealed class CharacterModelItem : RewardBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private IPCharacterEnum __IpId;

		[fsSerializeAs("ModelItemID")]
		[LubanName("ModelItemID")]
		private int __ModelItemID;

		[fsSerializeAs("ModelItemCount")]
		[LubanName("ModelItemCount")]
		private int __ModelItemCount;

		public const int __ID__ = -342680624;

		public IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public int ModelItemID
		{
			get
			{
				return __ModelItemID;
			}
			set
			{
				__ModelItemID = value;
			}
		}

		public int ModelItemCount
		{
			get
			{
				return __ModelItemCount;
			}
			set
			{
				__ModelItemCount = value;
			}
		}

		public CharacterModelItem(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.ip_character.CharacterModelItem)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CharacterModelItem)(this)).ModelItemID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CharacterModelItem)(this)).ModelItemCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CharacterModelItem)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CharacterModelItem)(this)).ModelItemID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CharacterModelItem)(this)).ModelItemCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterModelItem DeserializeCharacterModelItem(ByteBuf _buf)
		{
			return new CharacterModelItem(_buf);
		}

		public override int GetTypeId()
		{
			return -342680624;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.ip_character.RewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.ip_character.RewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ IpId:";
			array[1] = ((cfg.ip_character.CharacterModelItem)(this)).IpId.ToString();
			array[2] = ",ModelItemID:";
			array[3] = ((cfg.ip_character.CharacterModelItem)(this)).ModelItemID.ToString();
			array[4] = ",ModelItemCount:";
			array[5] = ((cfg.ip_character.CharacterModelItem)(this)).ModelItemCount.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
