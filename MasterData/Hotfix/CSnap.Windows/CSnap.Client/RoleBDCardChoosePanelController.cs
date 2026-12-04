#define LOG_PUBLISH
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleBDCardChoosePanelController : APanelController
{
	private enum eLanguageID : ulong
	{
		RoleBD_Equip = 12053uL,
		RoleBD_Drop
	}

	private const string RoleCardDetail_Select = "Ani_RoleBDCardDetailItem_Select";

	private const string RoleCardDetail_Drop = "Ani_RoleBDCardDetailItem_drop";

	private const string RoleCardDetail_Equip = "Ani_RoleBDCardDetailItem_equip";

	private MonoRoleBDCardChoosePanelController monoData;

	private Animation dropAnimation;

	private World m_world;

	private IMessageSystem m_messageService;

	private PlayerBDDataComponent m_bdDataComponent;

	private uint m_dropEntityId;

	private int m_targhetBdId;

	private int m_roleBaseId;

	private uint m_timerToken;

	protected override void OnOpen()
	{
		if (Data is RoleBDCardChoosePanelData { bdId: >0 } roleBDCardChoosePanelData)
		{
			m_dropEntityId = roleBDCardChoosePanelData.dropEntityId;
			m_targhetBdId = roleBDCardChoosePanelData.bdId;
			Debug.Log($"[POI][UI] RoleBDCardChoosePanelController TarghetBdId: {m_targhetBdId}");
		}
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (m_world != null)
		{
			m_messageService = m_world.GetService<IMessageSystem>("MessageService");
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerBDDataComponent>();
			}
		}
		RefreshView();
	}

	protected override void OnClose()
	{
		if (m_timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerToken);
		}
		monoData.listBdCard.IdleAll();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshView()
	{
		if (m_targhetBdId == 0)
		{
			return;
		}
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(m_targhetBdId);
		if (passiveSkillGroup == null)
		{
			Log.Error($"[BD][RoleBD] TbPassiveSkillGroup is null, key:{m_targhetBdId}.");
			return;
		}
		if (passiveSkillGroup.RoleBaseID == 0)
		{
			Log.Error($"[BD][RoleBD] TarghetBdId is not RoleBD, key:{m_targhetBdId}.");
			return;
		}
		m_roleBaseId = passiveSkillGroup.RoleBaseID;
		int num = -1;
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity == null)
		{
			return;
		}
		PlayerRoleConfigComponent playerRoleConfigComponent = entity?.GetComponent<PlayerRoleConfigComponent, Game>();
		for (int i = 0; i < playerRoleConfigComponent.RoleDatas.Count; i++)
		{
			if (playerRoleConfigComponent.RoleDatas.get_Item(i).RoleId == m_roleBaseId)
			{
				num = i;
			}
		}
		if (num < 0)
		{
			Log.Error($"[BD][RoleBD] 当前出战角色不包含目标BD角色, key:{m_targhetBdId} roleBaseID：{m_roleBaseId}.");
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_roleBaseId);
		if (roleBaseConfig == null)
		{
			Log.Error($"TbRoleBase Null {m_roleBaseId}");
			return;
		}
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		if (roleAvatarConfig == null)
		{
			Log.Error($"TbRoleAvatar Null {roleBaseConfig.AvatarId}");
			return;
		}
		UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.rawimgRole);
		int num2 = 0;
		if (m_bdDataComponent.RoleBDGrooveList.Count > num)
		{
			num2 = m_bdDataComponent.RoleBDGrooveList.get_Item(num);
		}
		if (num2 > 0)
		{
			GameObject go = monoData.listBdCard.AddListItem();
			RefreshBDCard(go, num2, isEquip: true);
			UIUtils.SetActive(monoData.goEquip, flag: false);
			UIUtils.SetActive(monoData.goSwitch, flag: true);
			monoData.imgLine1.transform.localPosition = new Vector3(monoData.imgLine1.transform.localPosition.x, 90f);
			monoData.imgLine2.transform.localPosition = new Vector3(monoData.imgLine2.transform.localPosition.x, -90f);
		}
		else
		{
			UIUtils.SetActive(monoData.goEquip, flag: true);
			UIUtils.SetActive(monoData.goSwitch, flag: false);
			monoData.imgLine1.transform.localPosition = new Vector3(monoData.imgLine1.transform.localPosition.x, 65f);
			monoData.imgLine2.transform.localPosition = new Vector3(monoData.imgLine2.transform.localPosition.x, -65f);
		}
		GameObject go2 = monoData.listBdCard.AddListItem();
		RefreshBDCard(go2, m_targhetBdId, isEquip: false);
	}

	private void RefreshBDCard(GameObject go, int bdId, bool isEquip)
	{
		MonoRoleBDCardDetailItem component = go.GetComponent<MonoRoleBDCardDetailItem>();
		if (!(component == null))
		{
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
			if (isEquip)
			{
				component.txtType.SetText(12053uL);
				component.GetComponent<Animation>()?.Play("Ani_RoleBDCardDetailItem_equip");
			}
			else
			{
				component.txtType.SetText(12054uL);
				dropAnimation = component.GetComponent<Animation>();
				dropAnimation?.Play("Ani_RoleBDCardDetailItem_drop");
			}
			NewBDCardIconItem component2 = component.goBDCardIconItem.GetComponent<NewBDCardIconItem>();
			component2.Init();
			component2.ShowItemView(passiveSkillGroup);
			ulong text = (ulong)((!passiveSkillGroup.SkillGroupName.Keys.Contains(m_roleBaseId)) ? passiveSkillGroup.SkillGroupName.get_Item(0) : passiveSkillGroup.SkillGroupName.get_Item(m_roleBaseId));
			component.txtSkilName.SetText(text);
			ulong text2 = (ulong)((!passiveSkillGroup.SkillGroupDetailedDescribe.Keys.Contains(m_roleBaseId) || !passiveSkillGroup.SkillGroupDetailedDescribe.ContainsKey(m_roleBaseId)) ? passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0) : passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(m_roleBaseId));
			component.txtDesc.SetText(text2);
		}
	}

	public bool EquipBD(uint entityId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return false;
		}
		uint? num = PawnUtil.LocalRoleEntity(world)?.ID;
		if (!num.HasValue)
		{
			return false;
		}
		InteractUtils.SelectDropItem(world, num.Value, entityId);
		return true;
	}

	private void OnBtnCloseClick()
	{
	}

	private void OnBtnConfirmClick()
	{
		if (m_dropEntityId != 0 && EquipBD(m_dropEntityId))
		{
			PlaySelectAni();
		}
	}

	private void PlaySelectAni()
	{
		if (m_timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_timerToken);
		}
		if (dropAnimation != null)
		{
			dropAnimation?.Play("Ani_RoleBDCardDetailItem_Select");
			m_timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				CloseRequest(this);
			}, dropAnimation, "Ani_RoleBDCardDetailItem_Select");
		}
		else
		{
			CloseRequest(this);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleBDCardChoosePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
