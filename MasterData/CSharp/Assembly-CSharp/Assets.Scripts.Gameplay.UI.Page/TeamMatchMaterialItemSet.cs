using System;
using AK.Wwise;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page;

public class TeamMatchMaterialItemSet : TeamMatchItemBaseSet
{
	private class StrType
	{
		public static string InitWaitShow = "InitWaitShow";

		public static string Ready = "Ready";

		public static string Change = "Change";

		public static string Filled = "Filled";

		public static string InitWaitToFilledTrue = "InitWaitToFilledTrue";

		public static string show = "show";

		public static string WaitUpdateState = "waitUpdateState";
	}

	public Animator m_AnimatorSlot;

	private TeamMatchStore m_store;

	private TeamV2Member m_roleInfo;

	public uint ShowControlHero;

	public uint ShowPlayerId;

	private TimerComponent m_TimerComponent;

	private uint m_openFrindPageInPlayerId;

	private bool m_hasCreated;

	private Material mat;

	public override void SetData(TeamMatchDataBeh.SlotInfo info, Action<TeamMatchItemBaseSet> clickCall, int index, Texture texture = null)
	{
		base.SetData(info, clickCall, index, texture);
		m_store = StoreManager.GetStore<TeamMatchStore>();
		m_TimerComponent = Item.AddComponent<TimerComponent>();
		m_img_RT.texture = texture;
		Item.gameObject.SetActive(value: false);
		float interval = (float)(Info.Slot * 70) * 0.001f;
		m_TimerComponent.AddTimerOnce(StrType.InitWaitShow + Info.Slot, (float _) =>
		{
			ShowItem();
		}, interval);
	}

	private void ShowItem()
	{
		Item.gameObject.SetActive(value: true);
		Item.gameObject.GetOrAddComponent<ActiveBinder>().EnableCall = ShowItem;
		m_listHero.SetOnAddAction(OnSetHero);
		m_imgPos.sprite = slotSpList.spriteList.get_Item(Info.Slot);
		PlaySlotAnimation(StrType.show, 1);
		m_listHero.SetOnAddAction(OnSetHero);
		TryUpdateState(TeamMatchDataBeh.SlotUpdateState.Create);
		m_btnChangeHero.onClick.RemoveAllListeners();
		m_btnChangeHero.onClick.AddListener(OnOpenEditTroop);
		m_btnChange.onClick.RemoveAllListeners();
		m_btnChange.onClick.AddListener(OnOpenEditTroop);
		m_btnDetail.onClick.RemoveAllListeners();
		m_btnDetail.onClick.AddListener(OnOpenInfo);
		m_btnInvite.onClick.RemoveAllListeners();
		m_btnInvite.onClick.AddListener(_OnClickInvite);
		SetRTMaterial();
		m_btnGamepadSubmit?.onClick.RemoveAllListeners();
		m_btnGamepadSubmit?.onClick.AddListener(_OnClickGamepadSubmit);
	}

	private void DoDelayRefresh()
	{
		m_txtName.transform.parent.SetActive(_active: false);
		m_txtName.transform.parent.SetActive(_active: true);
	}

	private void OnDelete()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("residual_code_moduleplayerdetailinfo_02");
		pageCommonTipParams.confirmCallback = () =>
		{
			Store.Beh.CSProtoTeamV2KickoutMember(Info.PlayerId);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnOpenInfo()
	{
		m_openFrindPageInPlayerId = Info.PlayerId;
		Vector2 zero = Vector2.zero;
		zero = GetDetailInfoPosByMemberPos();
		AzurWorld.FriendManager.ViewPlayerInfoWithMatTeamMatchBgClose(Info.PlayerId, null, EFriendTeamType.MaterialMultiPlayer, zero, new ViewPlayerInputData
		{
			isLeader = m_store.Beh.MyIsLeader(),
			kickOutCall = OnDelete,
			pageCloseCall = OnFrindPageClosed
		});
	}

	private void OnFrindPageClosed()
	{
		m_openFrindPageInPlayerId = 0u;
	}

	private void OnOpenEditTroop()
	{
		UIManager.Open<PageDungeonEntrustSetTroopShow>();
	}

	private void _OnClickInvite()
	{
		PageMultipleTeamInviteFriendParams pageMultipleTeamInviteFriendParams = ClassManager.Get<PageMultipleTeamInviteFriendParams>();
		pageMultipleTeamInviteFriendParams.OnReset();
		pageMultipleTeamInviteFriendParams.campType = m_store.Beh.CampType;
		pageMultipleTeamInviteFriendParams.systemId = m_store.Beh.SystemId;
		UIManager.Open<PageMultipleTeamInviteFriend>(pageMultipleTeamInviteFriendParams);
	}

	private void OnSetHero(GameObject obj, int index, bool flag, TeamMatchMaterialHeroICardItem cell)
	{
		TeamV2Hero hero = GetHero(index);
		cell.SetData(hero, Info.PlayerId);
	}

	private TeamV2Hero GetHero(int index)
	{
		if (m_roleInfo != null && m_roleInfo.data.group.heroLists.Count > index)
		{
			return m_roleInfo.data.group.heroLists.get_Item(index);
		}
		return null;
	}

	protected override void UpdateState(TeamMatchDataBeh.SlotUpdateState stateType)
	{
		base.UpdateState(stateType);
		TeamV2Member roleInfo = m_store.Beh.GetRoleInfo(Info.PlayerId);
		m_roleInfo = roleInfo;
		if (stateType == TeamMatchDataBeh.SlotUpdateState.Change)
		{
			m_TimerComponent.AddTimerOnce(StrType.WaitUpdateState + Info.Slot, (float _) =>
			{
				DoItemState(stateType);
			}, 0.066f);
		}
		else
		{
			DoItemState(stateType);
		}
		UpdateAnim(stateType);
	}

	private void DoItemState(TeamMatchDataBeh.SlotUpdateState stateType)
	{
		TeamV2Member roleInfo = m_store.Beh.GetRoleInfo(Info.PlayerId);
		m_roleInfo = roleInfo;
		UpdateRole(stateType);
		m_listHero.Count = 3;
		if (m_roleInfo != null)
		{
			m_txtName.text = m_roleInfo.data.name;
			m_txtLevel.text = "Lv." + m_roleInfo.data.lv;
		}
		else
		{
			m_txtName.text = "";
			m_txtLevel.text = "";
		}
		UpdateBtnState();
		m_TimerComponent.AddTimerOnce("DelayRefresh" + Info.Slot, (float _) =>
		{
			DoDelayRefresh();
		}, 0.5f);
		if (m_openFrindPageInPlayerId != 0 && m_openFrindPageInPlayerId != Info.PlayerId)
		{
			UIManager.Close("pagePlayerDetailInfo");
		}
	}

	private void UpdateBtnState()
	{
		ModuleBehType curBehType = Store.Beh.CurBehType;
		bool active = curBehType == ModuleBehType.None || curBehType == ModuleBehType.CreateTeam;
		m_btnInvite.SetActive(active);
		m_gb_readyed.SetActive(_active: false);
		m_gb_notReady.SetActive(_active: false);
		m_img_gender.SetActive(_active: false);
		m_btnDetail.SetActive(_active: false);
		m_stateLeader.SetActive(_active: false);
		m_btnChangeHero.SetActive(_active: false);
		m_btnChangeHero.transform.parent.SetActive(_active: false);
		if (m_roleInfo != null)
		{
			m_btnChangeHero.transform.parent.SetActive(_active: true);
			if (m_store.Beh.IsMySelf(Info.PlayerId))
			{
				m_btnChangeHero.SetActive(_active: true);
				m_img_gender.SetActive(_active: true);
			}
			else
			{
				m_btnDetail.SetActive(_active: true);
			}
			if (Store.Beh.CurBehType == ModuleBehType.CreateTeam && m_store.Beh.IsLeader(Info.PlayerId))
			{
				m_stateLeader.SetActive(_active: true);
			}
			if (Store.Beh.CurBehType == ModuleBehType.CreateTeam || Store.Beh.CurBehType == ModuleBehType.None)
			{
				Store.Beh.IsMySelf(Info.PlayerId);
				if (Store.Beh.MyIsLeader())
				{
					_ = Info.PlayerId;
					_ = Store.Beh.MyPlayerId;
				}
			}
			if (Store.Beh.CurBehType == ModuleBehType.Ready || Store.Beh.CurBehType == ModuleBehType.Enter || Store.Beh.CurBehType == ModuleBehType.Load)
			{
				if (Store.Beh.IsReadying(Info.PlayerId))
				{
					m_gb_readyed.gameObject.SetActive(value: true);
				}
				else
				{
					m_gb_notReady.gameObject.SetActive(value: true);
				}
			}
		}
		m_stateLeader.localScale = (m_stateLeader.gameObject.activeSelf ? Vector3.one : Vector3.zero);
		m_gb_notReady.localScale = (m_gb_notReady.gameObject.activeSelf ? Vector3.one : Vector3.zero);
		m_gb_readyed.localScale = (m_gb_readyed.gameObject.activeSelf ? Vector3.one : Vector3.zero);
		m_btnChange.SetActive(m_btnChangeHero.gameObject.activeSelf);
	}

	private void UpdateRole(TeamMatchDataBeh.SlotUpdateState stateType)
	{
		ShowControlHero = Info.ControlHero;
		ShowPlayerId = Info.PlayerId;
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		m_ImgHeroMask.gameObject.SetActive(isMobilePlatformForUI);
		m_img_RT.enabled = !isMobilePlatformForUI;
		m_ImgHero.gameObject.SetActive(value: true);
		if (Info.ControlHero != 0)
		{
			RefreshMainHero((int)Info.ClothingId, stateType == TeamMatchDataBeh.SlotUpdateState.Change, isMobilePlatformForUI);
		}
	}

	private void UpdateAnim(TeamMatchDataBeh.SlotUpdateState stateType)
	{
		if (!m_hasCreated && stateType != TeamMatchDataBeh.SlotUpdateState.Create)
		{
			return;
		}
		string text = null;
		switch (stateType)
		{
		case TeamMatchDataBeh.SlotUpdateState.Create:
			SetSlotAnimatorParam(StrType.Ready, Info.PlayerId != 0 && m_store.Beh.IsReadying(Info.PlayerId));
			if (m_hasCreated)
			{
				SetSlotAnimatorParam(StrType.Filled, Info.PlayerId != 0);
			}
			else if (Info.PlayerId != 0)
			{
				SetSlotAnimatorParam(StrType.Filled, isTrue: false);
				m_TimerComponent.AddTimerOnce(StrType.InitWaitToFilledTrue + Info.Slot, (float _) =>
				{
					SetSlotAnimatorParam(StrType.Filled, isTrue: true);
					m_hasCreated = true;
					AudioManager.Play("Play_SFX_System_UI_Nest_Role");
				}, 0.3f);
			}
			else
			{
				SetSlotAnimatorParam(StrType.Filled, isTrue: false);
				m_hasCreated = true;
			}
			break;
		case TeamMatchDataBeh.SlotUpdateState.Add:
			SetSlotAnimatorParam(StrType.Ready, isTrue: false);
			SetSlotAnimatorParam(StrType.Filled, isTrue: true);
			text = "Play_SFX_System_UI_Nest_Role";
			break;
		case TeamMatchDataBeh.SlotUpdateState.Delete:
			SetSlotAnimatorParam(StrType.Filled, isTrue: false);
			break;
		case TeamMatchDataBeh.SlotUpdateState.Change:
			SetSlotAnimatorParam(StrType.Ready, isTrue: false);
			SetSlotAnimatorParam(StrType.Filled, isTrue: true);
			m_AnimatorSlot.SetTrigger(StrType.Change);
			text = "Play_SFX_System_UI_Nest_Role";
			break;
		case TeamMatchDataBeh.SlotUpdateState.Ready:
			SetSlotAnimatorParam(StrType.Ready, isTrue: true);
			SetSlotAnimatorParam(StrType.Filled, isTrue: true);
			text = "Play_SFX_System_UI_Nest_Ready";
			break;
		case TeamMatchDataBeh.SlotUpdateState.CancelReady:
			SetSlotAnimatorParam(StrType.Ready, isTrue: false);
			text = "Play_SFX_System_UI_Nest_NoReady";
			break;
		case TeamMatchDataBeh.SlotUpdateState.Equal:
			if (Info.PlayerId != 0)
			{
				bool flag = m_store.Beh.IsReadying(Info.PlayerId);
				if (m_AnimatorSlot.GetBool(StrType.Ready) != flag)
				{
					SetSlotAnimatorParam(StrType.Ready, flag);
					text = (flag ? "Play_SFX_System_UI_Nest_Ready" : "Play_SFX_System_UI_Nest_NoReady");
				}
			}
			break;
		}
		if (text != null)
		{
			AudioManager.Play(text);
		}
	}

	private void SetRTMaterial()
	{
		mat = UnityEngine.Object.Instantiate(m_img_RT.material);
		mat.EnableKeyword("FIX_TO_GAMMA");
		m_img_RT.material = mat;
	}

	public void SetSlotAnimatorParam(string param, bool isTrue)
	{
		m_AnimatorSlot.SetBool(param, isTrue);
	}

	public void PlaySlotAnimation(string stateName, int layer = 0)
	{
		m_AnimatorSlot.Play(stateName, layer, 0f);
	}

	public void RefreshMainHero(int clothingId, bool maskOnly = false, bool isMobile = false)
	{
		string teamRoleSkinPic = UIUtils.GetTeamRoleSkinPic(Info.PlayerId, (int)Info.ControlHero, clothingId);
		SetImgHero(teamRoleSkinPic);
		SetImgHeroMask(teamRoleSkinPic);
	}

	private void SetImgHero(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgHero?.LoadSprite(icon, isAtlas: false);
		}
	}

	private void SetImgHeroMask(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_ImgHeroMask?.LoadSprite(icon, isAtlas: false);
		}
	}

	public Vector2 GetDetailInfoPosByMemberPos()
	{
		RectTransform rectTransform = Item.gameObject.transform as RectTransform;
		Vector3 position = new Vector2(rectTransform.localPosition.x - rectTransform.rect.width * 0.5f + 30f, -69f);
		Vector2 result = rectTransform.parent.TransformPoint(position);
		_ = AppConfigManager.IsPcPlatformForUI;
		return result;
	}

	private void _OnClickGamepadSubmit()
	{
		if (m_roleInfo == null)
		{
			m_btnInvite?.PerformClick();
		}
		else if (m_store.Beh.IsMySelf(Info.PlayerId))
		{
			m_btnChangeHero?.PerformClick();
		}
		else
		{
			m_btnDetail?.PerformClick();
		}
	}
}
