namespace VGame.YIUI.NormalChallenge
{
	public sealed class Design_NormalChallenge_Martial : Design_NormalChallenge_MartialBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public NormalChallengeIllustrationLayout layout;

			public int version;

			public cfg.ip_character.IPCharacterEnum characterIP;

			internal void <SetCharIcon>b__0()
			{
				((NormalChallengeIllustrationLayout)(layout)).Apply((version), (cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.VtuberChallenge.EllustrationType)(1));
			}
		}

		private NormalChallengeIllustrationLayout _layout;

		private NormalChallengeIllustrationLayout Layout
		{
			get
			{
				int num = 1;
				NormalChallengeIllustrationLayout result = default;
				while (true)
				{
					NormalChallengeIllustrationLayout normalChallengeIllustrationLayout;
					switch (num)
					{
					default:
						normalChallengeIllustrationLayout = _layout;
						if (normalChallengeIllustrationLayout == null)
						{
							result = normalChallengeIllustrationLayout;
							num = 2;
							break;
						}
						goto IL_005d;
					case 2:
						normalChallengeIllustrationLayout = (_layout = new NormalChallengeIllustrationLayout(((Graphic)(((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage)).rectTransform));
						goto IL_005d;
					case 0:
						{
							return result;
						}
						IL_005d:
						result = normalChallengeIllustrationLayout;
						num = 0;
						break;
					}
				}
			}
		}

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_layout == null)
					{
						break;
					}
					return;
				case 0:
					_layout = new NormalChallengeIllustrationLayout(((Graphic)(((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage)).rectTransform);
					return;
				}
				num = 0;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetCharIcon(cfg.ip_character.IPCharacterEnum characterIP, bool isSetNativeSize = false, bool isFull = false)
		{
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			System.Action action = default;
			<>c__DisplayClass8_0 obj = default;
						goto __obf_state_471_default;
			__obf_state_471_4:
				((RawImage)(((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage)).SetCharacterIllustrationByID((((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList[ExprUtility.Multiply((-1691519837), (0))]), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (System.Action)(action), ((isFull ? ((byte)1) : ((byte)0))) != 0, (ECharacterIllustrationType)(0));
				return;
			__obf_state_471_3:
				obj.layout = ((Design_NormalChallenge_Martial)(this)).Layout;
				obj.version = ((NormalChallengeIllustrationLayout)(obj.layout)).BeginRequest();
				action = obj.<SetCharIcon>b__0;
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList != null)
				{
					goto __obf_state_471_1;
				}
				goto IL_0105;
			__obf_state_471_default:
				obj = new <>c__DisplayClass8_0();
				obj.characterIP = characterIP;
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj.characterIP));
				if (cIPCharacter == null)
				{
					return;
				}
				goto __obf_state_471_3;
			__obf_state_471_1:
				if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).VTypeIDList.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_471_4;
				}
				goto IL_0105;
			__obf_state_471_2:
				{
					((RawImage)(((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)obj.characterIP), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (System.Action)(action), ((isFull ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0105:
				goto __obf_state_471_2;


		}

		public void SetCharIcon(int ipId, bool isSetNativeSize = false, bool isFull = false)
		{
			((Design_NormalChallenge_Martial)(this)).SetCharIcon((cfg.ip_character.IPCharacterEnum)(ipId), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, ((isFull ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetCharIconByCharacterId(int characterId, bool isSetNativeSize = false, bool isFull = false)
		{
			NormalChallengeIllustrationLayout layout = ((Design_NormalChallenge_Martial)(this)).Layout;
			int version = ((NormalChallengeIllustrationLayout)(layout)).BeginRequest();
			((RawImage)(((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage)).SetCharacterIllustrationByID((characterId), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (System.Action)((System.Action)(() =>
			{
				((NormalChallengeIllustrationLayout)(layout)).ResetToDefault((version));
			})), ((isFull ? ((byte)1) : ((byte)0))) != 0, (ECharacterIllustrationType)(ExprUtility.Multiply((-1691519837), (0))));
		}

		public void SetCharIcon(string textureName, bool isSetNativeSize = false)
		{
			NormalChallengeIllustrationLayout layout = ((Design_NormalChallenge_Martial)(this)).Layout;
			int version = ((NormalChallengeIllustrationLayout)(layout)).BeginRequest();
			((RawImage)(((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage)).SetImageByTextureName((string)(textureName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (System.Action)((System.Action)(() =>
			{
				((NormalChallengeIllustrationLayout)(layout)).ResetToDefault((version));
			})));
		}
	}
}
