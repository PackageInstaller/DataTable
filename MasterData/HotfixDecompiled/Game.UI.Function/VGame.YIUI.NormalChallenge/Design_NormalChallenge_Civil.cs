namespace VGame.YIUI.NormalChallenge
{
	public sealed class Design_NormalChallenge_Civil : Design_NormalChallenge_CivilBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public NormalChallengeIllustrationLayout layout;

			public int version;

			public cfg.ip_character.IPCharacterEnum characterIP;

			internal void <SetCharIcon>b__0()
			{
				((NormalChallengeIllustrationLayout)(layout)).Apply((version), (cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.VtuberChallenge.EllustrationType)(0));
			}
		}

		private NormalChallengeIllustrationLayout _layout;

		private NormalChallengeIllustrationLayout Layout
		{
			get
			{
				int num = 0;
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
						normalChallengeIllustrationLayout = (_layout = new NormalChallengeIllustrationLayout(((Graphic)(((Design_NormalChallenge_CivilBase)(this)).u_ComImg_CharRawImage)).rectTransform));
						goto IL_005d;
					case 1:
						{
							return result;
						}
						IL_005d:
						result = normalChallengeIllustrationLayout;
						num = 1;
						break;
					}
				}
			}
		}

		protected override void Initialize()
		{
			int num = 0;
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
				case 1:
					_layout = new NormalChallengeIllustrationLayout(((Graphic)(((Design_NormalChallenge_CivilBase)(this)).u_ComImg_CharRawImage)).rectTransform);
					return;
				}
				num = 1;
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
			int num = 0;
			<>c__DisplayClass8_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass8_0();
					obj.characterIP = characterIP;
					if (((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)obj.characterIP)) == null)
					{
						return;
					}
					break;
				case 1:
					obj.layout = ((Design_NormalChallenge_Civil)(this)).Layout;
					obj.version = ((NormalChallengeIllustrationLayout)(obj.layout)).BeginRequest();
					((RawImage)(((Design_NormalChallenge_CivilBase)(this)).u_ComImg_CharRawImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)obj.characterIP), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (System.Action)(new System.Action(obj.<SetCharIcon>b__0)), ((isFull ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void SetCharIcon(int ipId, bool isSetNativeSize = false, bool isFull = false)
		{
			((Design_NormalChallenge_Civil)(this)).SetCharIcon((cfg.ip_character.IPCharacterEnum)(ipId), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, ((isFull ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetCharIcon(string textureName, bool isSetNativeSize = false)
		{
			NormalChallengeIllustrationLayout layout = ((Design_NormalChallenge_Civil)(this)).Layout;
			int version = ((NormalChallengeIllustrationLayout)(layout)).BeginRequest();
			((RawImage)(((Design_NormalChallenge_CivilBase)(this)).u_ComImg_CharRawImage)).SetImageByTextureName((string)(textureName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (System.Action)((System.Action)(() =>
			{
				((NormalChallengeIllustrationLayout)(layout)).ResetToDefault((version));
			})));
		}
	}
}
