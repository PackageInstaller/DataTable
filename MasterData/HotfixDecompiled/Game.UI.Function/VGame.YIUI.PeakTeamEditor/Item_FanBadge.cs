namespace VGame.YIUI.PeakTeamEditor
{
	public sealed class Item_FanBadge : Item_FanBadgeBase
	{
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

		public void SetData(RoomSvrRoleInfo roleInfo, bool isOwner)
		{
			int num;
			if (roleInfo != null)
			{
				num = 8;
			}
			else
			{
				num = (isOwner ? 5 : 1);
			}
						goto __obf_state_442_1;
			__obf_state_442_default:
				((Item_FanBadge)(this)).SetOwnerMedal();
				return;
			__obf_state_442_8:
				((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
				if (((RoomSvrRoleInfo)(roleInfo)).HasStreamerIpId)
				{
					goto __obf_state_442_6;
				}
				goto IL_013e;
			__obf_state_442_0:
				((GameObject)(((UnityEngine.Component)(((Item_FanBadgeBase)(this)).u_ComLeft_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
				((Item_FanBadgeBase)(this)).ApplyStateState((Item_FanBadgeBase.EState)(2));
				return;
			__obf_state_442_1:
				((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
				((Item_FanBadge)(this)).ClearBadge();
				return;
			__obf_state_442_4:
				if (((RoomSvrRoleInfo)(roleInfo)).HasMedalIpId)
				{
					goto __obf_state_442_3;
				}
				goto IL_0128;
			__obf_state_442_3:
				if (((RoomSvrRoleInfo)(roleInfo)).MedalIpId > 0)
				{
					goto __obf_state_442_2;
				}
				goto IL_0128;
			__obf_state_442_6:
				if (((RoomSvrRoleInfo)(roleInfo)).StreamerIpId > 0)
				{
					goto __obf_state_442_0;
				}
				goto IL_013e;
			__obf_state_442_2:
				((Item_FanBadgeBase)(this)).ApplyStateState((Item_FanBadgeBase.EState)(0));
				((Item_FanBadge)(this)).ApplyMedalVisual((((RoomSvrRoleInfo)(roleInfo)).MedalIpId));
				return;
			__obf_state_442_7:
				{
					((Item_FanBadge)(this)).ClearBadge();
					return;
				}
			IL_013e:
				goto __obf_state_442_4;
			IL_0128:
				goto __obf_state_442_7;


		}

		private void SetOwnerMedal()
		{
			int num = 0;
			List<FollowIdolData> list = default;
			int num2 = default;
			FollowIdolData followIdolData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (list[num2].IsWearingMedal ? 6 : 7);
					break;
				case 5:
					if (num2 < list.Count)
					{
						num = 3;
						break;
					}
					goto IL_003d;
				case 6:
					followIdolData = list[num2];
					goto IL_003d;
				case 8:
					list = ((MyIdolComponent)(((Entity)(YIUIComponent.ClientScene)).MyIdolComp())).GetFollowIdols();
					followIdolData = null;
					num2 = 0;
					goto IL_0175;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0175;
				case 4:
					((Item_FanBadgeBase)(this)).ApplyStateState((Item_FanBadgeBase.EState)(0));
					((Item_FanBadge)(this)).ApplyMedalVisual(((int)followIdolData.CharacterIP));
					return;
				default:
					num = (((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).PlayerComp())).IsStreamerAccount() ? 2 : 8);
					break;
				case 2:
					((Item_FanBadgeBase)(this)).ApplyStateState((Item_FanBadgeBase.EState)(2));
					((GameObject)(((UnityEngine.Component)(((Item_FanBadgeBase)(this)).u_ComLeft_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					{
						((Item_FanBadge)(this)).ClearBadge();
						return;
					}
					IL_003d:
					num = ((followIdolData != null) ? 4 : 1);
					break;
					IL_0175:
					num = 5;
					break;
				}
			}
		}

		private void ClearBadge()
		{
			((Item_FanBadgeBase)(this)).ApplyStateState((Item_FanBadgeBase.EState)(1));
			((GameObject)(((UnityEngine.Component)(((Item_FanBadgeBase)(this)).u_ComLeft_IconImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((TMP_Text)(((Item_FanBadgeBase)(this)).u_ComLeft_NameTextMeshProUGUI)).text = (string)(string.Empty);
		}

		private void ApplyMedalVisual(int medalIpId)
		{
			int num = 2;
			CStreamerInfo cStreamerInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_FanBadgeBase)(this)).u_ComLeft_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((TMP_Text)(((Item_FanBadgeBase)(this)).u_ComLeft_NameTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				default:
					((GameObject)(((UnityEngine.Component)(((Item_FanBadgeBase)(this)).u_ComLeft_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)(medalIpId));
					num = ((cStreamerInfo == null) ? 0 : 1);
					break;
				case 1:
					((ETTask)(((Image)(((Item_FanBadgeBase)(this)).u_ComLeft_IconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).BattleMedalIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Item_FanBadgeBase)(this)).u_ComLeft_NameTextMeshProUGUI)).text = (string)(Lang.GetText((((CStreamerInfo)(cStreamerInfo)).MedalTextID), (((byte)(0))) != 0));
					return;
				}
			}
		}
	}
}
