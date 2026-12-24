namespace cfg.ip_character
{
	[Serializable]
	public sealed class CharacterStoryUnlock : BeanBase
	{
		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		[fsSerializeAs("TaskCondition")]
		[LubanName("TaskCondition")]
		private cfg.CommonCondition.CultivationConditionBase __TaskCondition;

		public const int __ID__ = -12535411;

		public int TaskID
		{
			get
			{
				return __TaskID;
			}
			set
			{
				__TaskID = value;
			}
		}

		public cfg.CommonCondition.CultivationConditionBase TaskCondition
		{
			get
			{
				return __TaskCondition;
			}
			set
			{
				__TaskCondition = value;
			}
		}

		public CharacterStoryUnlock(ByteBuf _buf)
		{
			((cfg.ip_character.CharacterStoryUnlock)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CharacterStoryUnlock)(this)).TaskCondition = (cfg.CommonCondition.CultivationConditionBase)(cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CharacterStoryUnlock)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CharacterStoryUnlock)(this)).TaskCondition = (cfg.CommonCondition.CultivationConditionBase)(cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf)));
		}

		public static CharacterStoryUnlock DeserializeCharacterStoryUnlock(ByteBuf _buf)
		{
			return new CharacterStoryUnlock(_buf);
		}

		public override int GetTypeId()
		{
			return -12535411;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.ip_character.CharacterStoryUnlock)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 0;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 1;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 1;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.ip_character.CharacterStoryUnlock)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 0;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 2;
				}
			}
		}

		public override string ToString()
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cultivationConditionBase.ToString();
					goto IL_00bd;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00bd;
				case 2:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
						return string.Concat(array);
					}
					IL_00bd:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 2;
					continue;
				}
				string[] array8 = new string[5];
				array8[0] = "{ TaskID:";
				array8[1] = ((cfg.ip_character.CharacterStoryUnlock)(this)).TaskID.ToString();
				array8[2] = ",TaskCondition:";
				int num5 = 3;
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.ip_character.CharacterStoryUnlock)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
