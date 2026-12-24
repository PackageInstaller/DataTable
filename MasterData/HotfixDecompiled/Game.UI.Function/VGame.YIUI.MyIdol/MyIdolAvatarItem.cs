namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolAvatarItem : MyIdolAvatarItemBase
	{
		private FollowIdolData _data;

		private bool _isFollowIdol;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((MyIdolAvatarItemBase)(this)).u_ComMyIdolIconUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickAddMyIdolAction)));
			((UnityEngine.Events.UnityEvent)(((Button)(((MyIdolAvatarItemBase)(this)).u_ComMyIdolNoneIconUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickAddMyIdolAction)));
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

		protected void OnEventClickAddMyIdolAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_isFollowIdol) ? 1 : 2);
					break;
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MyIdolReplaceShow
					{
						FollowIdolData = _data
					}));
					return;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<MyIdolFollowPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			}
		}

		public void SetMyIdolAvatarItem(FollowIdolData data)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = ((cfg.ip_character.CIPCharacter)(((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)data.CharacterIP)))).Name;
					goto IL_01d6;
				case 4:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = "";
					goto IL_01d6;
				default:
					_data = data;
					_isFollowIdol = data != null;
					((GameObject)(((UnityEngine.Component)(((MyIdolAvatarItemBase)(this)).u_ComMyIdolNoneIconRectTransform)).gameObject)).SetActive(((((_isFollowIdol ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolAvatarItemBase)(this)).u_ComMyIdolIconRectTransform)).gameObject)).SetActive(((_isFollowIdol ? ((byte)1) : ((byte)0))) != 0);
					((ETTask)(((UIAnimationAdapter)(((MyIdolAvatarItemBase)(this)).u_ComUIAnimationAdapter_1)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					if (_isFollowIdol)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 5:
				{
					TextMeshProUGUI textMeshProUGUI2 = ((MyIdolAvatarItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI;
					if (!_isFollowIdol)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 4;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 0;
					}
					break;
				}
				case 1:
				{
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)data.CharacterIP));
					((ETTask)(((Image)(((MyIdolAvatarItemBase)(this)).u_ComMyIdolAvatarIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).StreamerIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_0026;
				}
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_01d6:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 3;
					break;
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		public void SetSelectStatus(bool isSelect)
		{
			((GameObject)(((UnityEngine.Component)(((MyIdolAvatarItemBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive(((isSelect ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
