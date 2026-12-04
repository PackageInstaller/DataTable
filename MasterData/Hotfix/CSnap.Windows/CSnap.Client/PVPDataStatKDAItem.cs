using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Entitas;
using Main.Client;
using ProtoObject;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg.common;

namespace CSnap.Client;

public class PVPDataStatKDAItem : AUIItemView
{
	private const int BDCountMax = 8;

	private int HashCache;

	private MonoBattlePvpbrawlPlayerDataItem monoData;

	private bool isInit;

	private PlayerBattleData _playerBattleData;

	private List<ComResultBDItemView> roleBDs;

	private UserSettleShowInfo _setShowInfo;

	public int Kill
	{
		get
		{
			if (_playerBattleData == null)
			{
				return 0;
			}
			return _playerBattleData.killNum;
		}
	}

	public int Dead
	{
		get
		{
			if (_playerBattleData == null)
			{
				return 0;
			}
			return _playerBattleData.deadNum;
		}
	}

	public int Assist
	{
		get
		{
			if (_playerBattleData == null)
			{
				return 0;
			}
			return _playerBattleData.deadNum;
		}
	}

	public int Gold
	{
		get
		{
			if (_playerBattleData == null)
			{
				return 0;
			}
			return _playerBattleData.goldNum;
		}
	}

	public uint playerEntityID { get; private set; }

	public uint groupId { get; set; }

	protected override void OnInit()
	{
		InitImpl();
		_playerBattleData = new PlayerBattleData();
		roleBDs = new List<ComResultBDItemView>(8);
		GameObject[] allPreloadedItems = monoData.listBD.GetAllPreloadedItems();
		for (int i = 0; i < allPreloadedItems.Length; i++)
		{
			ComResultBDItemView component = allPreloadedItems[i].GetComponent<ComResultBDItemView>();
			if (component != null)
			{
				roleBDs.Add(component);
			}
		}
	}

	private void InitImpl()
	{
		if (!isInit)
		{
			monoData = GetComponent<MonoBattlePvpbrawlPlayerDataItem>();
			HashCache = ((!(monoData == null)) ? monoData.GetHashCode() : 0);
			isInit = monoData != null;
		}
	}

	protected override void OnOpen()
	{
		InitImpl();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = world.GetEntity(playerEntityID);
			_playerBattleData.InGameRefresh(world, entity);
			InGameRefreshPlayerInfo();
		}
		else
		{
			_playerBattleData.LobbyRefresh(_setShowInfo);
			LobbyRefresh();
		}
	}

	protected override void OnClear()
	{
		isInit = false;
		monoData = null;
		base.OnClear();
	}

	protected override void OnClose()
	{
		HashCache = 0;
		playerEntityID = 0u;
		groupId = 0u;
		_playerBattleData.OnRelease();
	}

	private void RefreshCommon()
	{
		PlayerBattleData playerBattleData = _playerBattleData;
		uint num = ((playerBattleData.listRoleCfgId != null && playerBattleData.listRoleCfgId.Count > 0) ? playerBattleData.listRoleCfgId.get_Item(0) : 0u);
		for (int i = 0; i < 8; i++)
		{
			ComResultBDItemView comResultBDItemView = roleBDs.get_Item(i);
			if (comResultBDItemView != null)
			{
				int num2 = ((i < playerBattleData.listBD.Count) ? playerBattleData.listBD.get_Item(i) : 0);
				comResultBDItemView.Refresh((int)num, num2, num2 != 0);
			}
		}
		if (playerBattleData.bdBulletId == 0)
		{
			monoData.imgBulletIcon.gameObject.SetActive(value: false);
			monoData.imgBulletFrm.gameObject.SetActive(value: false);
			monoData.btnBullet.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.imgBulletFrm.gameObject.SetActive(value: true);
			monoData.imgBulletIcon.gameObject.SetActive(value: true);
			PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(playerBattleData.bdBulletId);
			if (passiveSkillGroup != null)
			{
				UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgBulletIcon);
				UIUtils.SetImageQuality(monoData.imgBulletFrm, passiveSkillGroup.GradeLevel);
				int key = (int)num;
				ulong skillNameId;
				if (passiveSkillGroup.SkillGroupName.ContainsKey(key))
				{
					skillNameId = (ulong)passiveSkillGroup.SkillGroupName.get_Item(key);
				}
				else
				{
					skillNameId = (ulong)passiveSkillGroup.SkillGroupName.get_Item(0);
				}
				ulong skillDescId;
				if (passiveSkillGroup.SkillGroupDescribe.ContainsKey(key))
				{
					skillDescId = (ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(key);
				}
				else
				{
					skillDescId = (ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(0);
				}
				monoData.btnBullet.gameObject.SetActive(value: true);
				monoData.btnBullet.onPointerDown = (PointerEventData p) =>
				{
					if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
					{
						CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(monoData.btnBullet.transform));
					}
					Signals.Get<ShowSimpleTipsSignal>().Dispatch(skillNameId, skillDescId);
				};
				monoData.btnBullet.onPointerUp = (PointerEventData p) =>
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("ItemDetailsTipsPanelController");
				};
			}
		}
		monoData.txtKNum.SetText(LongToStringCache.ToStringCached(playerBattleData.killNum));
		monoData.txtDNum.SetText(LongToStringCache.ToStringCached(playerBattleData.deadNum));
		monoData.txtANum.SetText(LongToStringCache.ToStringCached(playerBattleData.assistNum));
		monoData.txtGoldNum.SetText(UIUtils.Num2Wan(playerBattleData.goldNum));
		if (playerBattleData.isPayloadMode)
		{
			int value = playerBattleData.pushDuration / 1000;
			monoData.txtPushDuration.SetText(IntToStringCache.ToStringCached(value));
		}
		else
		{
			monoData.txtPushDuration.text = string.Empty;
		}
		monoData.goBounty.SetActive(playerBattleData.bounty > 0);
		if (playerBattleData.bounty > 0)
		{
			monoData.txtBounty.SetText(LongToStringCache.ToStringCached(playerBattleData.bounty));
		}
		monoData.goDeathTime.SetActive(playerBattleData.RespawnTime > 0f);
		if (playerBattleData.RespawnTime > 0f)
		{
			monoData.txtDeathTime.SetText(UIUtils.GetUITimeFormat(playerBattleData.RespawnTime));
			UIUtils.SetImageColor(monoData.imgAvatar, "666666");
		}
		else
		{
			UIUtils.SetImageColor(monoData.imgAvatar, "ffffff");
		}
	}

	public void InGameCreate(uint playerEntityId, uint groupId)
	{
		playerEntityID = playerEntityId;
		this.groupId = groupId;
		if (_playerBattleData != null)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = world.GetEntity(playerEntityID);
			_playerBattleData.InGameRefresh(world, entity);
			InGameRefreshPlayerInfo();
		}
	}

	public void InGameRemove()
	{
		playerEntityID = 0u;
		InGameRefreshPlayerInfo();
	}

	public void InGameRefresh()
	{
		if (_playerBattleData != null && playerEntityID != 0)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = world.GetEntity(playerEntityID);
			_playerBattleData.InGameRefresh(world, entity);
			RefreshCommon();
		}
	}

	private void InGameRefreshPlayerInfo()
	{
		if (playerEntityID != 0 && _playerBattleData != null)
		{
			monoData.gameObject.SetActive(value: true);
			monoData.txtName.SetText(_playerBattleData.playerName);
			UIUtils.SetImageAsync(_playerBattleData.headIcon, monoData.imgAvatar);
			if (_playerBattleData.bSelf)
			{
				monoData.txtName.color = UIUtils.Color_b5ff47;
			}
			else
			{
				monoData.txtName.color = Color.white;
			}
		}
		else
		{
			monoData.gameObject.SetActive(value: false);
			if (groupId == 1)
			{
				UIUtils.SetImageColor(monoData.imgBgLine, "00ffd9");
			}
			else if (groupId == 2)
			{
				UIUtils.SetImageColor(monoData.imgBgLine, "ff6854");
			}
		}
	}

	public void LobbyCreate(UserSettleShowInfo setShowInfo)
	{
		_setShowInfo = setShowInfo;
	}

	private void LobbyRefreshPlayerInfo()
	{
		monoData.goBattleRecordAvatarHeadItem.SetActive(value: true);
		monoData.goName.SetActive(value: true);
		monoData.goKDA.SetActive(value: true);
		monoData.listBD.gameObject.SetActive(value: true);
		monoData.goBullet.SetActive(value: true);
		monoData.txtName.SetText(_playerBattleData.playerName);
		UIUtils.SetImageAsync(_playerBattleData.headIcon, monoData.imgAvatar);
		if (_playerBattleData.bSelf)
		{
			UIUtils.SetImageColor(monoData.imgBgLine, "fff97f");
		}
		else if (_playerBattleData.groupId == 1)
		{
			UIUtils.SetImageColor(monoData.imgBgLine, "00ffd9");
		}
		else if (_playerBattleData.groupId == 2)
		{
			UIUtils.SetImageColor(monoData.imgBgLine, "ff6854");
		}
	}

	private void LobbyRefresh()
	{
		LobbyRefreshPlayerInfo();
		RefreshCommon();
	}
}
