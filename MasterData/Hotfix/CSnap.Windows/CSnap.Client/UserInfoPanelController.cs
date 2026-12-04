using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine.Events;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class UserInfoPanelController : APanelController
{
	private MonoUserInfoPanelController monoData;

	private ComUserInfoItemView _userInfoItemView;

	private UserBaseSimpleShow _userBaseSimpleShow;

	private UserBase _userBase;

	private FriendBaseInfo _friendBaseInfo;

	private ModelRedDot _modelReddot;

	private ModelRole _modelRole;

	private ModelSkin _modelSkin;

	private ModelPlayer _modelPlayer;

	private ModelFriend _modelFriend;

	private LobbyUserCardInfo _lobbyUserCardInfo;

	private uint UserId
	{
		get
		{
			if (_userBaseSimpleShow == null)
			{
				return _modelPlayer.UserData.userId;
			}
			return _userBaseSimpleShow.UserId;
		}
	}

	protected override void OnOpen()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: false);
		UIUtils.SetActive(monoData.btnView.gameObject, flag: false);
		if (Data is UIUserInfoParamData uIUserInfoParamData)
		{
			_userBaseSimpleShow = uIUserInfoParamData.userBaseSimple;
		}
		Signals.Get<OnUserInfoBtnBgClickSignal>().AddListener(OnButtonBgClick);
		Signals.Get<RequestUserBaseSignal>().AddListener(OnRequestUserBaseSignal);
		Signals.Get<RefreshUserLikeSignal>().AddListener(OnRefreshUserLikeSignal);
		_userInfoItemView = monoData.goComUserInfoItemView.GetComponent<ComUserInfoItemView>();
		_userInfoItemView.RefreshByUser(_userBaseSimpleShow);
		_userInfoItemView.SetChangeHeadEnable(bValue: true);
		monoData.listOption.gameObject.SetActive(value: false);
		UIUtils.SetActive(monoData.reddot.gameObject, flag: false);
		_modelReddot = ModelFacade4All.GetModel<ModelRedDot>();
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Default);
		RoleDetailsGoController.Instance.ClearAll();
	}

	protected override void OnClose()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
		_userBase = null;
		Signals.Get<OnUserInfoBtnBgClickSignal>().RemoveListener(OnButtonBgClick);
		Signals.Get<RequestUserBaseSignal>().RemoveListener(OnRequestUserBaseSignal);
		Signals.Get<RefreshUserLikeSignal>().RemoveListener(OnRefreshUserLikeSignal);
		MonoSingleton<LobbyFactory>.Instance.RecycleUserCard(_lobbyUserCardInfo);
		_lobbyUserCardInfo = default;
	}

	protected override void OnReset()
	{
		monoData.goOptionRedDot.SetActive(_userBaseSimpleShow == null && _modelReddot.IsUserDecorationNew());
		RefreshOption();
		_modelPlayer.RequestUserBase(UserId);
		MonoSingleton<LobbyFactory>.Instance.RecycleUserCard(_lobbyUserCardInfo);
		if (_userBaseSimpleShow == null)
		{
			_lobbyUserCardInfo = MonoSingleton<LobbyFactory>.Instance.PopUserCardBG(_modelPlayer.UserData.head.cardId);
			monoData.goTitleEmpty.SetActive(_modelPlayer.UserData.head.honorificId == 50001);
		}
		else
		{
			_lobbyUserCardInfo = MonoSingleton<LobbyFactory>.Instance.PopUserCardBG(_userBaseSimpleShow.Head.ProfileCardId);
			monoData.goTitleEmpty.SetActive(value: false);
		}
	}

	private void RefreshOption()
	{
		UIUtils.SetActive(monoData.reddot.gameObject, flag: false);
		monoData.listOption.IdleAll();
		if (_userBaseSimpleShow == null)
		{
			for (int i = 0; i < 12; i++)
			{
				AccountTemplateBtnItemView component = monoData.listOption.AddListItem().GetComponent<AccountTemplateBtnItemView>();
				if (component != null)
				{
					switch (i)
					{
					case 0:
						RegistTemplateBtn(component, 124uL, OnButtonChangeNameClick);
						break;
					case 1:
						RegistTemplateBtn(component, 125uL, OnButtonChangeSignatureClick);
						break;
					case 2:
						RegistTemplateBtn(component, 2262uL, OnButtonCopyUIDClick);
						break;
					case 3:
						RegistTemplateBtn(component, 2249uL, OnButtonChangeHeadClick, "MAIN_ACCOUNT/HEAD/DECORATION", 1);
						break;
					case 4:
						RegistTemplateBtn(component, 2250uL, OnButtonChangeHeadFrameClick, "MAIN_ACCOUNT/HEAD/DECORATION", 2);
						break;
					case 5:
						RegistTemplateBtn(component, 2251uL, OnButtonChangeCardClick, "MAIN_ACCOUNT/HEAD/DECORATION", 3);
						break;
					case 6:
						RegistTemplateBtn(component, 2253uL, OnButtonChangeBubbleClick, "MAIN_ACCOUNT/HEAD/DECORATION", 4);
						break;
					case 7:
						RegistTemplateBtn(component, 2254uL, OnButtonChangeTitleClick, "MAIN_ACCOUNT/HEAD/DECORATION", 5);
						break;
					case 8:
						RegistTemplateBtn(component, 2257uL, OnButtonChangeLoadingFrameClick, "MAIN_ACCOUNT/HEAD/DECORATION", 6);
						break;
					case 9:
						RegistTemplateBtn(component, 2256uL, OnButtonChangeNameplateClick, "MAIN_ACCOUNT/HEAD/DECORATION", 7);
						break;
					case 10:
						RegistTemplateBtn(component, 2258uL, OnButtonGestureClick, "MAIN_ACCOUNT/HEAD/DECORATION", 8);
						break;
					case 11:
						RegistTemplateBtn(component, 2259uL, OnButtonSkinShowClick);
						break;
					}
				}
			}
		}
		else
		{
			AccountTemplateBtnItemView component2 = monoData.listOption.AddListItem().GetComponent<AccountTemplateBtnItemView>();
			if (component2 != null)
			{
				RegistTemplateBtn(component2, 2262uL, OnButtonCopyUIDClick);
			}
		}
	}

	private void RefreshUserCollect()
	{
		PbConfigManager.GetTables();
		int roleCount = _userBase.StatisticData.RoleCount;
		int roleSkinCount = _userBase.StatisticData.RoleSkinCount;
		int roleWeaponSkinCount = _userBase.StatisticData.RoleWeaponSkinCount;
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		ModelRole model2 = ModelFacade4All.GetModel<ModelRole>();
		monoData.txtNum011.SetText(IntToStringCache.ToStringCached(roleCount));
		int num = roleCount * 100 / model2.GetRoleCfgList().Count;
		monoData.imgRingFill011.fillAmount = (float)num * 0.01f;
		monoData.txtProgress1.SetText(IntToStringCache.ToStringCached(num));
		monoData.txtNum012.SetText(IntToStringCache.ToStringCached(roleSkinCount));
		int num2 = roleSkinCount * 100 / model.GetRoleSkinCfgList().Count;
		monoData.imgRingFill012.fillAmount = (float)num2 * 0.01f;
		monoData.txtProgress2.SetText(IntToStringCache.ToStringCached(num2));
		monoData.txtNum013.SetText(IntToStringCache.ToStringCached(roleWeaponSkinCount));
		int num3 = roleWeaponSkinCount * 100 / model.GetWeaponSkinCfgList().Count;
		monoData.imgRingFill013.fillAmount = (float)num3 * 0.01f;
		monoData.txtProgress3.SetText(IntToStringCache.ToStringCached(num3));
	}

	private void RefreshUserBattleData()
	{
		if (_userBaseSimpleShow != null || MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(2700))
		{
			monoData.imgGameDan.gameObject.SetActive(value: true);
			monoData.imgTopDan.gameObject.SetActive(value: true);
			Tables tables = PbConfigManager.GetTables();
			TierRes tbTierRes = tables.TbLadderTier.Get(_userBase.StatisticData.PvpCurDan).GetTbTierRes();
			if (tbTierRes != null)
			{
				UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.imgGameDan);
				monoData.txtGameDan.SetTBText(tbTierRes.TierName);
			}
			else
			{
				UIUtils.SetActive(monoData.imgGameDan.gameObject, flag: false);
				monoData.txtGameDan.SetTBText(230);
			}
			TierRes tbTierRes2 = tables.TbLadderTier.Get(_userBase.StatisticData.PvpMaxDan).GetTbTierRes();
			if (tbTierRes2 != null)
			{
				UIUtils.SetImageAsync(tbTierRes2.TierIcon, monoData.imgTopDan);
				monoData.txtHistoryDan.SetTBText(tbTierRes2.TierName);
			}
			else
			{
				UIUtils.SetActive(monoData.imgTopDan.gameObject, flag: false);
				monoData.txtHistoryDan.SetTBText(230);
			}
		}
		else
		{
			monoData.imgGameDan.gameObject.SetActive(value: false);
			monoData.imgTopDan.gameObject.SetActive(value: false);
			monoData.txtGameDan.SetTBText(230);
			monoData.txtHistoryDan.SetTBText(230);
		}
		monoData.txtExplore.SetText(IntToStringCache.ToStringCached(_modelPlayer.UserData.ExploreLevel));
		monoData.txtSession.SetText(IntToStringCache.ToStringCached(_userBase.StatisticData.BattleCount));
		monoData.txtMvp.SetText(IntToStringCache.ToStringCached(_userBase.StatisticData.MvpCount));
		int battleCount = _userBase.StatisticData.BattleCount;
		float num = ((battleCount == 0) ? 0f : ((float)_userBase.StatisticData.WinnerCount / (float)battleCount * 100f));
		monoData.txtWinRate.SetText($"{num:F1}%");
		float num2 = ((battleCount == 0) ? 0f : ((float)(_userBase.StatisticData.TotalGradeScore * 100 / battleCount)));
		monoData.txtScore.SetText((num2 * 0.001f).ToString("F1"));
	}

	private void RefreshUserSkinShow()
	{
		if (_userBase.SkinShowData == null || _userBase.SkinShowData.Count <= 0)
		{
			return;
		}
		UserSkinShowData userSkinShow = _userBase.SkinShowData.get_Item(0);
		Tables tables = PbConfigManager.GetTables();
		int roleId = 0;
		foreach (cfg.common.RoleSkin data in tables.TbRoleSkin.DataList)
		{
			if (data.Id == userSkinShow.RoleSkinId)
			{
				roleId = data.RoleId;
				break;
			}
		}
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleId, userSkinShow.RoleSkinId, userSkinShow.WeaponSkinId, TbFormationCamera.Instance.GetUserInfoRolePos(), () =>
		{
			if (RoleDetailsGoController.Instance.HasRoleGObj() && userSkinShow.WeaponVariantSkinId != 0)
			{
				cfg.common.WeaponSkinVariant tbVariant = _modelSkin.GetSkinVariantData(userSkinShow.WeaponSkinId, userSkinShow.WeaponVariantSkinId).tbVariant;
				LobbyWeaponGObjInfo weapon_ = RoleDetailsGoController.Instance.GObjInfo.weapon_1;
				MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(tbVariant.Subarea.ToArray(), tbVariant.VariantPlan.ToArray(), weapon_, userSkinShow.WeaponSkinId);
			}
			RoleDetailsGoController.Instance.GObjInfo.SetADShow(isShow: false);
		}, loadRoleSubpackage: false);
		UIUtils.DoCamera(TbFormationCamera.Instance.GetUserInfoCameraData());
	}

	private void RefreshUserLikeBtn()
	{
		uint userId = UserId;
		if (userId == _modelPlayer.UserData.userId)
		{
			monoData.imgIconSel.gameObject.SetActive(value: false);
			monoData.imgIconNml.gameObject.SetActive(value: true);
		}
		else if (_modelPlayer.IsUserLiked(userId))
		{
			monoData.imgIconSel.gameObject.SetActive(value: true);
			monoData.imgIconNml.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.imgIconSel.gameObject.SetActive(value: false);
			monoData.imgIconNml.gameObject.SetActive(value: true);
		}
		monoData.txtNum04.SetText(LongToStringCache.ToStringCached(_userBase.StatisticData.PersonalityShowingLikedCount));
	}

	private void RegistTemplateBtn(AccountTemplateBtnItemView itemView, ulong text, UnityAction onClick, string redDotKey = "", int param = 0)
	{
		itemView.text.SetText(text);
		itemView.button.onClick.RemoveAllListeners();
		itemView.button.onClick.AddListener(onClick);
		if (string.IsNullOrEmpty(redDotKey))
		{
			itemView.redDot.BindRedDot(redDotKey, param);
			itemView.redDot.SetShowRedDot(flag: false);
		}
		else
		{
			itemView.redDot.BindRedDot(redDotKey, param);
		}
	}

	private void OnRequestUserBaseSignal(UserBase userBase)
	{
		_userBase = userBase;
		RefreshUserCollect();
		RefreshUserBattleData();
		RefreshUserLikeBtn();
		RefreshUserSkinShow();
	}

	private void OnRefreshUserLikeSignal(uint userId)
	{
		if (UserId == userId)
		{
			RefreshUserLikeBtn();
			monoData.txtNum04.SetText(LongToStringCache.ToStringCached(_userBase.StatisticData.PersonalityShowingLikedCount + 1));
		}
	}

	private void OnButtonGearClick()
	{
		monoData.listOption.gameObject.SetActive(!monoData.listOption.gameObject.activeSelf);
	}

	private void OnButtonChangeNameClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ChangeNamePanelController");
	}

	private void OnButtonChangeSignatureClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ChangeSignaturePanelController");
	}

	private void OnButtonCopyUIDClick()
	{
		UIUtils.DoCopyUID(UserId.ToString());
	}

	private void OnButtonChangeHeadClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(0);
	}

	private void OnButtonChangeHeadFrameClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(1);
	}

	private void OnButtonChangeCardClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(2);
	}

	private void OnButtonChangeBubbleClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(3);
	}

	private void OnButtonChangeTitleClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(4);
	}

	private void OnButtonChangeLoadingFrameClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(5);
	}

	private void OnButtonChangeNameplateClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(6);
	}

	private void OnButtonGestureClick()
	{
		Signals.Get<ShowDecorationSignal>().Dispatch(7);
	}

	private void OnButtonSkinShowClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("UserSkinShowWindowController");
	}

	private void OnButtonCDKClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("CDKWindowController");
	}

	private void OnButtonBgClick()
	{
		monoData.listOption.gameObject.SetActive(value: false);
	}

	private void OnButtonViewClick()
	{
		Signals.Get<UserInfoBtnViewClickSignal>().Dispatch(UserId);
	}

	private void OnButtonLikedClick()
	{
		uint userId = UserId;
		if (userId != _modelPlayer.UserData.userId)
		{
			_modelPlayer.CS_PersonalityShowingLike(userId);
		}
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		monoData = GetComponent<MonoUserInfoPanelController>();
	}

	protected override void AddListeners()
	{
		monoData.btnOption.onClick.AddListener(OnButtonGearClick);
		monoData.btnView.onClick.AddListener(OnButtonViewClick);
		monoData.btnLiked.onClick.AddListener(OnButtonLikedClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnOption.onClick.RemoveListener(OnButtonGearClick);
		monoData.btnView.onClick.RemoveListener(OnButtonViewClick);
		monoData.btnLiked.onClick.RemoveListener(OnButtonLikedClick);
	}
}
