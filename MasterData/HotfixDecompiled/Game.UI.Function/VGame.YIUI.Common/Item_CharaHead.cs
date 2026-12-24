namespace VGame.YIUI.Common
{
	public sealed class Item_CharaHead : Item_CharaHeadBase
	{
		private Action<Item_CharaHead> _onClick;

		protected override void Initialize()
		{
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

		public void SetCharacterConfigId(int configId)
		{
			((ETTask)(((Image)(((Item_CharaHeadBase)(this)).u_ComPic_CharaHeadImage)).SetCharacterIconByID((configId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(0)))).Coroutine();
		}

		public void SetIPCharacterIcon(cfg.ip_character.IPCharacterEnum ip, bool afterEnable = true)
		{
			int num = 2;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("[Item_CharaHead] IP数据缺失 ：： {0}"), (cfg.ip_character.IPCharacterEnum)((int)ip));
					return;
				default:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					num = ((cIPCharacter == null) ? 0 : 1);
					break;
				case 1:
					((ETTask)(((Image)(((Item_CharaHeadBase)(this)).u_ComPic_CharaHeadImage)).SetImageSpriteByIconStr((string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
			}
		}

		public void SetClickAction(Action<Item_CharaHead> onClick)
		{
			_onClick = onClick;
		}

		protected override void OnEventClickAction()
		{
			int num = 2;
			Action<Item_CharaHead> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(this);
					return;
				}
				Action<Item_CharaHead> onClick = _onClick;
				if (onClick == null)
				{
					action = onClick;
					num = 1;
				}
				else
				{
					action = onClick;
					num = 0;
				}
			}
		}
	}
}
