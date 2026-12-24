namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolMedalItem : MyIdolMedalItemBase
	{
		private FollowIdolData _fansData;

		private bool _isWear;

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

		protected override void OnEventClickSelectMedalAction()
		{
			_isWear = (_isWear ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MyIdolSelectWearMedal
			{
				CharacterIP = _fansData.CharacterIP,
				WearMedal = _isWear
			}));
		}

		public void SetFansData(FollowIdolData data)
		{
						goto __obf_state_516_default;
			__obf_state_516_1:
				{
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)_fansData.CharacterIP));
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)_fansData.CharacterIP));
					((ETTask)(((Image)(((MyIdolMedalItemBase)(this)).u_ComMyIdolMedalIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).MedalIcon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((MyIdolMedalItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((GameObject)(((UnityEngine.Component)(((MyIdolMedalItemBase)(this)).u_ComWearMedalLogoRectTransform)).gameObject)).SetActive(((_fansData.IsWearingMedal ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolMedalItemBase)(this)).u_ComMyIdolMedalSelectRectTransform)).gameObject)).SetActive(((_fansData.IsWearingMedal ? ((byte)1) : ((byte)0))) != 0);
					_isWear = _fansData.IsWearingMedal;
					((MyIdolMedalItem)(this)).SetSelectStatus((cfg.ip_character.IPCharacterEnum)((int)_fansData.CharacterIP), ((_fansData.IsWearingMedal ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			__obf_state_516_default:
				_fansData = data;
				if (_fansData != null)
				{
					goto __obf_state_516_1;
				}
				return;


		}

		public void SetSelectStatus(cfg.ip_character.IPCharacterEnum characterIp, bool status)
		{
			int num = 3;
			MyIdolMedalItem myIdolMedalItem3 = default;
			MyIdolMedalItem myIdolMedalItem = default;
			int isWear = default;
			while (true)
			{
				MyIdolMedalItem myIdolMedalItem2;
				int num2;
				switch (num)
				{
				case 0:
					myIdolMedalItem2 = myIdolMedalItem3;
					num2 = (status ? 1 : 0);
					goto IL_0064;
				case 1:
					myIdolMedalItem2 = myIdolMedalItem3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0064;
				case 2:
					{
						myIdolMedalItem._isWear = (byte)isWear != 0;
						((GameObject)(((UnityEngine.Component)(((MyIdolMedalItemBase)(this)).u_ComMyIdolMedalSelectRectTransform)).gameObject)).SetActive(((_isWear ? ((byte)1) : ((byte)0))) != 0);
						((GameObject)(((UnityEngine.Component)(((MyIdolMedalItemBase)(this)).u_ComWearMedalLogoRectTransform)).gameObject)).SetActive(((_isWear ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0064:
					isWear = num2;
					myIdolMedalItem = myIdolMedalItem2;
					num = 2;
					continue;
				}
				if (characterIp != _fansData.CharacterIP)
				{
					myIdolMedalItem3 = this;
					num = 1;
				}
				else
				{
					myIdolMedalItem3 = this;
					num = 0;
				}
			}
		}
	}
}
