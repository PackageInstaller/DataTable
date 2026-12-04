#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class UIListPVPPlayerTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public Image img_avatar;

	[SerializeField]
	public Image img_number_bg;

	[SerializeField]
	public UITextMeshPro txt_number;

	[SerializeField]
	public Image img_death;

	[SerializeField]
	public UITextMeshPro txt_countdown;

	[SerializeField]
	public Image img_computer;

	[SerializeField]
	public GameObject go_spcStat;

	[SerializeField]
	public HUDHeadHpItemView hud_hp;

	[SerializeField]
	public Image img_fill;

	[SerializeField]
	public HUDTeamateNumberItemView hud_temateNumber;

	[SerializeField]
	public GameObject go_selfFrame;

	[SerializeField]
	public GameObject go_otherFrame;

	[SerializeField]
	public CanvasGroup canvasGroup_Voice;

	public uint roleEntityId;

	public void OnCreate(uint playerEntityId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			Log.Error($"Entity Null {playerEntityId}");
			return;
		}
		PlayerCurrentRoleComponent component = entity.GetComponent<PlayerCurrentRoleComponent, Game>();
		if (component == null)
		{
			Log.Error($"PlayerCurrentRoleComponent Null {playerEntityId}");
			return;
		}
		roleEntityId = component.CurrentRoleEntityId;
		PlayerPropertyAvartarComponent component2 = entity.GetComponent<PlayerPropertyAvartarComponent>();
		if (component2 == null)
		{
			Log.Error($"PlayerPropertyAvartarComponent Null {playerEntityId}");
			return;
		}
		PlayerIdComponent component3 = entity.GetComponent<PlayerIdComponent, Game>();
		if (component3 == null)
		{
			Log.Error($"playerIdComponent Null {playerEntityId}");
			return;
		}
		Entity entity2 = world.GetEntity(component.CurrentRoleEntityId);
		if (entity2 == null)
		{
			Log.Error($"roleEntity Null {component.CurrentRoleEntityId}");
			return;
		}
		RoleAvatarInfoComponent component4 = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component4 == null)
		{
			Log.Error($"roleAvatarComp Null {component.CurrentRoleEntityId}");
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get((int)component4.m_PlayerRoleId);
		if (roleBaseConfig == null)
		{
			Log.Error($"TbRoleBase Null {component4.m_PlayerRoleId}");
			return;
		}
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		if (roleAvatarConfig == null)
		{
			Log.Error($"TbRoleAvatar Null {roleBaseConfig.AvatarId}");
			return;
		}
		UIUtils.SetImageAsync(roleAvatarConfig.MatchIcon, img_avatar);
		int num = (int)(component2.PlayerIndex % 5);
		ColorUtility.TryParseHtmlString(UIUtils.s_ARY_UI_PLAYER_COLOR[num], out var color);
		img_number_bg.color = color;
		txt_number.SetText(IntToStringCache.ToStringCached(num + 1));
		hud_hp.Recycle();
		hud_hp.OnCreate(component.CurrentRoleEntityId);
		bool flag = TeamUtils.IsLocalTeamMate(world, entity2);
		if (entity.HasTag(1))
		{
			UIUtils.SetImageColor(img_fill, "00ffd9");
			go_selfFrame.SetActive(value: true);
			go_otherFrame.SetActive(value: false);
		}
		else if (flag)
		{
			UIUtils.SetImageColor(img_fill, "00ffd9");
			go_selfFrame.SetActive(value: false);
			go_otherFrame.SetActive(value: true);
		}
		else
		{
			UIUtils.SetImageColor(img_fill, "ff6f6f");
			go_selfFrame.SetActive(value: false);
			go_otherFrame.SetActive(value: true);
		}
		bool roomMemberSpeaking = ModelFacade4All.GetModel<ModelGME>().GetRoomMemberSpeaking(component3.PlayerId);
		SetVoiceIconVisibility(roomMemberSpeaking);
		SetRespawn(world, entity2);
	}

	public void SetHpColor(string color, float a = 1f)
	{
		if (hud_hp != null)
		{
			hud_hp.SetHpColor(color, a);
		}
	}

	public void SetNumberColor(int index, string color, float a = 1f)
	{
		if (hud_temateNumber != null)
		{
			hud_temateNumber.SetNumberIndexWithColor(index, color, 0.5f);
		}
	}

	public void DoRefresh(float deltaTime)
	{
		if (hud_hp != null)
		{
			hud_hp.DoRefresh(deltaTime);
		}
	}

	public void SetVoiceIconVisibility(bool visible)
	{
		canvasGroup_Voice.alpha = (visible ? 1 : 0);
	}

	public void SetRespawn(World world, Entity roleEntity)
	{
		if (roleEntity != null)
		{
			PendingRespawnComponent component = roleEntity.GetComponent<PendingRespawnComponent, Game>();
			if (component != null)
			{
				if (world.CommandFrame >= component.RespawnAtFrame)
				{
					UIUtils.SetActive(img_death.gameObject, flag: false);
					return;
				}
				UIUtils.SetActive(img_death.gameObject, flag: true);
				float num = (float)(component.RespawnAtFrame - world.CommandFrame) * world.ConstantCommandFrameInterval;
				if (num > 1f)
				{
					txt_countdown.SetText(IntToStringCache.ToStringCached(Mathf.CeilToInt(num)));
				}
				else
				{
					txt_countdown.SetText(num.ToString("F1"));
				}
			}
			else
			{
				UIUtils.SetActive(img_death.gameObject, flag: false);
			}
		}
		else
		{
			UIUtils.SetActive(img_death.gameObject, flag: false);
		}
	}
}
