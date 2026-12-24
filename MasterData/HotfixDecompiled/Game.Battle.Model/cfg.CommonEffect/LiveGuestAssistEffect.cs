namespace cfg.CommonEffect
{
	[Serializable]
	[Name("直播外援", 0)]
	public sealed class LiveGuestAssistEffect : CultivationEffectBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("ThanksStoryLogicId")]
		[LubanName("ThanksStoryLogicId")]
		private int __ThanksStoryLogicId;

		[fsSerializeAs("PigeonStoryLogicId")]
		[LubanName("PigeonStoryLogicId")]
		private int __PigeonStoryLogicId;

		[fsSerializeAs("DebutStoryLogicId")]
		[LubanName("DebutStoryLogicId")]
		private int __DebutStoryLogicId;

		[fsSerializeAs("MedalGame")]
		[LubanName("MedalGame")]
		private int __MedalGame;

		[fsSerializeAs("MedalTalk")]
		[LubanName("MedalTalk")]
		private int __MedalTalk;

		[fsSerializeAs("MedalSing")]
		[LubanName("MedalSing")]
		private int __MedalSing;

		[fsSerializeAs("MedalDance")]
		[LubanName("MedalDance")]
		private int __MedalDance;

		public const int __ID__ = 1866470068;

		public cfg.ip_character.IPCharacterEnum IpId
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

		public int ThanksStoryLogicId
		{
			get
			{
				return __ThanksStoryLogicId;
			}
			set
			{
				__ThanksStoryLogicId = value;
			}
		}

		public cfg.story.CTbStoryLogic ThanksStoryLogicId_Ref { get; private set; }

		public int PigeonStoryLogicId
		{
			get
			{
				return __PigeonStoryLogicId;
			}
			set
			{
				__PigeonStoryLogicId = value;
			}
		}

		public cfg.story.CTbStoryLogic PigeonStoryLogicId_Ref { get; private set; }

		public int DebutStoryLogicId
		{
			get
			{
				return __DebutStoryLogicId;
			}
			set
			{
				__DebutStoryLogicId = value;
			}
		}

		public cfg.story.CTbStoryLogic DebutStoryLogicId_Ref { get; private set; }

		public int MedalGame
		{
			get
			{
				return __MedalGame;
			}
			set
			{
				__MedalGame = value;
			}
		}

		public int MedalTalk
		{
			get
			{
				return __MedalTalk;
			}
			set
			{
				__MedalTalk = value;
			}
		}

		public int MedalSing
		{
			get
			{
				return __MedalSing;
			}
			set
			{
				__MedalSing = value;
			}
		}

		public int MedalDance
		{
			get
			{
				return __MedalDance;
			}
			set
			{
				__MedalDance = value;
			}
		}

		public LiveGuestAssistEffect(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalGame = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalTalk = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalSing = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalDance = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalGame = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalTalk = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalSing = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalDance = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LiveGuestAssistEffect DeserializeLiveGuestAssistEffect(ByteBuf _buf)
		{
			return new LiveGuestAssistEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 1866470068;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId)));
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId)));
			((cfg.CommonEffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ IpId:";
			array[1] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).IpId.ToString();
			array[2] = ",ThanksStoryLogicId:";
			array[3] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",PigeonStoryLogicId:";
			array[5] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId.ToString();
			array[6] = ",DebutStoryLogicId:";
			array[7] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId.ToString();
			array[8] = ",MedalGame:";
			array[9] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalGame.ToString();
			array[10] = ",MedalTalk:";
			array[11] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalTalk.ToString();
			array[12] = ",MedalSing:";
			array[13] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalSing.ToString();
			array[14] = ",MedalDance:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.CommonEffect.LiveGuestAssistEffect)(this)).MedalDance.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
