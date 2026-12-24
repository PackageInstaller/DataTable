namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class Item_SwitchItem : Item_SwitchItemBase
	{
		private CTeamsNameConf _config;

		private Action<CTeamsNameConf> _onClick;

		private ETeamStatus _status;

		public CTeamsNameConf Config => _config;

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_SwitchItemBase)(this)).u_ComBtn_TeamUIButton.btnAudioId = 30040;
					if ((UnityEngine.Object)(((Item_SwitchItemBase)(this)).u_ComBtn_TeamUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(((Item_SwitchItemBase)(this)).u_ComBtn_TeamUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTeam)));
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
						goto __obf_state_867_default;
			__obf_state_867_2:
				((UnityEngine.Events.UnityEvent)(((Button)(((Item_SwitchItemBase)(this)).u_ComBtn_TeamUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickTeam)));
				goto IL_004f;
			__obf_state_867_default:
				if ((UnityEngine.Object)(((Item_SwitchItemBase)(this)).u_ComBtn_TeamUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_867_2;
				}
				goto IL_004f;
			__obf_state_867_0:
				{
					_onClick = null;
					return;
				}
			IL_004f:
				goto __obf_state_867_0;


		}

		public void Update(CTeamsNameConf config, ETeamStatus status, Action<CTeamsNameConf> onClick)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(((Item_SwitchItemBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_00a8;
				case 4:
					if (!string.IsNullOrEmpty(((CTeamsNameConf)(_config)).IconSmall))
					{
						num = 0;
						continue;
					}
					goto IL_006d;
				case 6:
					if ((UnityEngine.Object)(((Item_SwitchItemBase)(this)).u_ComImg_TeamImage) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_006d;
				case 1:
					((TMP_Text)(((Item_SwitchItemBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI)).text = (string)(((CTeamsNameConf)(_config)).Name);
					goto IL_00a8;
				case 0:
					((ETTask)(((Image)(((Item_SwitchItemBase)(this)).u_ComImg_TeamImage)).SetImageSpriteByIconStr((string)(((CTeamsNameConf)(_config)).IconSmall), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_006d;
				case 5:
					{
						((Item_SwitchItem)(this)).SetStatus((Item_SwitchItemBase.ETeamStatus)((int)status));
						return;
					}
					IL_00a8:
					num = 6;
					continue;
					IL_006d:
					num = 5;
					continue;
				}
				_config = config;
				_onClick = onClick;
				if (_config == null)
				{
					return;
				}
				num = 3;
			}
		}

		public void SetStatus(ETeamStatus status)
		{
			_status = status;
			((Item_SwitchItemBase)(this)).ApplyStateTeamStatus((Item_SwitchItemBase.ETeamStatus)((int)status));
		}

		private void OnClickTeam()
		{
			int num = 3;
			Action<CTeamsNameConf> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((_status == (ETeamStatus)(1)) ? 4 : 2);
					break;
				default:
					if (_config == null)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					return;
				case 2:
				{
					Action<CTeamsNameConf> onClick = _onClick;
					if (onClick == null)
					{
						action = onClick;
						num = 0;
					}
					else
					{
						action = onClick;
						num = 5;
					}
					break;
				}
				case 4:
				{
					string text = Lang.GetText((300756), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((291989687));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					action(_config);
					return;
				}
			}
		}
	}
}
