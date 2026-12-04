using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using MagicaCloth;
using Model;
using UnityEngine;
using cfg;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class RoleAvatarDecorationPanelController : APanelController
{
	private enum EWindowVideoId
	{
		Decoration = 13,
		TailingEffect = 22
	}

	private enum ELanguageId
	{
		DefaultTitle = 3704
	}

	private class RoleAvatarDecorationCellData : IRecycle
	{
		public int id;

		public int roleId;

		public int index;

		public int partId;

		public int count;

		public bool owned;

		public void OnInit(int id, int roleId, int partId, int count, int index, bool owned)
		{
			this.id = id;
			this.roleId = roleId;
			this.partId = partId;
			this.index = index;
			this.count = count;
			this.owned = owned;
		}

		public void OnDestroy()
		{
		}

		public void OnGet()
		{
			id = 0;
			roleId = 0;
			index = 0;
			partId = 0;
			count = 0;
			owned = false;
		}

		public void OnRelease()
		{
			id = 0;
			roleId = 0;
			index = 0;
			partId = 0;
			count = 0;
			owned = false;
		}
	}

	private class TrailingEffectCellData : IRecycle
	{
		public int id;

		public bool owned;

		public bool equiped;

		public AvatarTrailingEffect tbData;

		public TrailingEffectData teServerData;

		public void OnDestroy()
		{
		}

		public void OnGet()
		{
			id = 0;
			owned = (equiped = false);
			tbData = null;
		}

		public void OnRelease()
		{
			id = 0;
			owned = (equiped = false);
			tbData = null;
		}
	}

	[SerializeField]
	private ItemLabelItemView _labelItem;

	private MonoRoleAvatarDecorationPanelController monoData;

	private ModelAvatarDecoration _modelAD;

	private ModelSkin _modelSkin;

	private ModelRole _modelRole;

	private int _roleId;

	private int _roleADIndex;

	private int _roleTEIndex;

	private RoleDecorationType _roleDecorationType;

	private int _partId = 1;

	private List<RoleAvatarDecorationCellData> _listRoleADData;

	private List<TrailingEffectCellData> _listRoleTEData;

	private List<CommonTabData> _listLeftTap;

	private bool _bUnWearCallBack;

	private uint _trialTimer;

	protected override void OnOpen()
	{
		monoData.SubpackageProgress.OnOpen();
		if (Data is UIAvatarDecorationData uIAvatarDecorationData)
		{
			_roleId = uIAvatarDecorationData.roleId;
			_partId = uIAvatarDecorationData.partId;
			_roleDecorationType = uIAvatarDecorationData.roleDecorationType;
		}
		if (_roleId == 0)
		{
			return;
		}
		_modelAD = ModelFacade4Lobby.GetModel<ModelAvatarDecoration>();
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		_listRoleADData = CollectionPool<List<RoleAvatarDecorationCellData>, RoleAvatarDecorationCellData>.Get();
		_listRoleTEData = CollectionPool<List<TrailingEffectCellData>, TrailingEffectCellData>.Get();
		_listLeftTap = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(OutTransitionBegin, new Action<IUIScreenController>(DoOutTransitionBegin));
		Signals.Get<RoleDetailADEquipChange>().AddListener(OnRoleADEquipChangeSignal);
		Signals.Get<RoleSelectRoleChanged>().AddListener(OnSelectRoleChanged);
		Signals.Get<RoleDetailADExpired>().AddListener(OnTrialCardExpried);
		Signals.Get<RoleDetailTrailingEffectExpired>().AddListener(OnTrialCardTEExpried);
		Signals.Get<RoleDetailTEEquipChangeSignal>().AddListener(OnRoleDetailTEEquipChangeSignal);
		Signals.Get<RoleDetailChangeCompleteSignal>().AddListener(OnRoleDetailChangeCompleteSignal);
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnSubpackageTagCompletedSignal);
		Signals.Get<ScreenLeftTabChangeSignal>().AddListener(OnScreenLeftTabChangeSignal);
		Signals.Get<RoleAvatarDecorationTypeChanged>().AddListener(OnAvatarDecorationTypeChanged);
		monoData.grpRoleInfo.GetComponent<GrpRoleInfoItemView>().RefreshSelectRoleInfo(_roleId);
		RefreshRoleAD(() =>
		{
			RefreshLeftTapV2();
			if (_roleDecorationType == RoleDecorationType.AvatarDecoration)
			{
				RoleDetailsGoController.Instance.PlayRoleAvatarIdleAnim();
			}
			monoData.toggleApplyAllRole.SetIsOn(isOn: false);
			_bUnWearCallBack = false;
		});
	}

	private void DoOutTransitionBegin(IUIScreenController screen)
	{
		RoleDetailsGoController.Instance.PlayRoleIdleAnim();
		Signals.Get<RoleDetailADEquipChange>().RemoveListener(OnRoleADEquipChangeSignal);
		Signals.Get<RoleSelectRoleChanged>().RemoveListener(OnSelectRoleChanged);
		Signals.Get<RoleDetailADExpired>().RemoveListener(OnTrialCardExpried);
		Signals.Get<RoleDetailTEEquipChangeSignal>().RemoveListener(OnRoleDetailTEEquipChangeSignal);
		Signals.Get<RoleDetailTrailingEffectExpired>().RemoveListener(OnTrialCardTEExpried);
		Signals.Get<RoleDetailChangeCompleteSignal>().RemoveListener(OnRoleDetailChangeCompleteSignal);
		Signals.Get<RoleAvatarDecorationTypeChanged>().RemoveListener(OnAvatarDecorationTypeChanged);
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(OnSubpackageTagCompletedSignal);
		Signals.Get<ScreenLeftTabChangeSignal>().RemoveListener(OnScreenLeftTabChangeSignal);
	}

	protected override void OnClose()
	{
		monoData.SubpackageProgress.OnClose();
		DestroyTrialTimer();
		if (_listRoleADData != null)
		{
			foreach (RoleAvatarDecorationCellData listRoleADDatum in _listRoleADData)
			{
				GenericPool<RoleAvatarDecorationCellData>.Release(listRoleADDatum);
			}
			CollectionPool<List<RoleAvatarDecorationCellData>, RoleAvatarDecorationCellData>.Release(_listRoleADData);
			_listRoleADData = null;
		}
		if (_listLeftTap != null)
		{
			foreach (CommonTabData item in _listLeftTap)
			{
				GenericPool<CommonTabData>.Release(item);
			}
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(_listLeftTap);
			_listLeftTap = null;
		}
		if (_listRoleTEData != null)
		{
			foreach (TrailingEffectCellData listRoleTEDatum in _listRoleTEData)
			{
				GenericPool<TrailingEffectCellData>.Release(listRoleTEDatum);
			}
			CollectionPool<List<TrailingEffectCellData>, TrailingEffectCellData>.Release(_listRoleTEData);
			_listRoleTEData = null;
		}
		_roleDecorationType = RoleDecorationType.AvatarDecoration;
		if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = true;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshLeftTab()
	{
		if (_listLeftTap.Count == 0)
		{
			CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
			commonTabData.SetBaseInfo(0, 951uL);
			commonTabData.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARDECORATION/MUL_AVADECOR", 1);
			_listLeftTap.Add(commonTabData);
			CommonTabData commonTabData2 = GenericPool<CommonTabData>.Get();
			commonTabData2.SetBaseInfo(1, 952uL);
			commonTabData2.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARDECORATION/MUL_AVADECOR", 2);
			_listLeftTap.Add(commonTabData2);
			CommonTabData commonTabData3 = GenericPool<CommonTabData>.Get();
			commonTabData3.SetBaseInfo(2, 953uL);
			commonTabData3.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARDECORATION/MUL_AVADECOR", 3);
			_listLeftTap.Add(commonTabData3);
		}
		monoData.scrollListLocation.ClearSelect();
		monoData.scrollListLocation.Clear();
		monoData.scrollListLocation.SetSelectChangeCallback(OnLeftTapSelectChange);
		monoData.scrollListLocation.UpdateScrollView(_listLeftTap, _partId - 1);
		RefreshLeftTabSelect(_partId - 1, bSelect: true);
	}

	private void OnLeftTapSelectChange(int oldIndex, int newIndex)
	{
		RefreshLeftTabSelect(oldIndex, bSelect: false);
		RefreshLeftTabSelect(newIndex, bSelect: true);
	}

	private void RefreshLeftTabSelect(int index, bool bSelect)
	{
		if (bSelect)
		{
			int num = (_partId = index + 1);
			ulong text = 0uL;
			switch ((DecorationSocket)num)
			{
			case DecorationSocket.DecorationSocket_Head:
				text = 951uL;
				break;
			case DecorationSocket.DecorationSocket_Shoulder:
				text = 952uL;
				break;
			case DecorationSocket.DecorationSocket_Back:
				text = 953uL;
				break;
			}
			monoData.txtPart.SetText(text);
			OnButtonPartClick(num);
		}
	}

	private void RefreshLeftTapV2()
	{
		if (_listLeftTap.Count == 0)
		{
			CommonTabData commonTabData = GenericPool<CommonTabData>.Get();
			commonTabData.SetBaseInfo(0, 0uL, 2129);
			commonTabData.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARDECORATION");
			_listLeftTap.Add(commonTabData);
			CommonTabData commonTabData2 = GenericPool<CommonTabData>.Get();
			commonTabData2.SetBaseInfo(1, 0uL, 2130);
			commonTabData2.SetTabRedDot("MAIN_ROLE/DECORATION/AVATARTRAILING");
			_listLeftTap.Add(commonTabData2);
		}
		monoData.scrollDecorationType.ClearSelect();
		monoData.scrollDecorationType.Clear();
		monoData.scrollDecorationType.SetSelectChangeCallback(OnDecorationTypeSelectChange);
		monoData.scrollDecorationType.UpdateScrollView(_listLeftTap, (int)_roleDecorationType);
		UIUtils.SetActive(monoData.scrollDecorationType.gameObject, flag: false);
	}

	private void OnDecorationTypeSelectChange(int oldIndex, int newIndex)
	{
		_roleDecorationType = (RoleDecorationType)newIndex;
		switch (newIndex)
		{
		case 0:
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoById(E_LobbyScene_Type.Lobby, 13);
			RefreshDecorationList();
			Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
			RoleDetailsGoController.Instance.OnRoleDetailADChangeRoleSignal(_roleId, _partId, () =>
			{
				RoleDetailsGoController.Instance.PlayRoleIdleAnim();
				monoData.scrollListDecoration.gameObject.SetActive(value: true);
				monoData.scrollListTrailing.gameObject.SetActive(value: false);
				monoData.toggleApplyAllRole.gameObject.SetActive(value: false);
				monoData.btnSpeedy.gameObject.SetActive(value: false);
				RoleDetailsGoController.Instance.PlayRoleAvatarIdleAnim();
				if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = true;
				}
			});
			break;
		case 1:
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoById(E_LobbyScene_Type.Lobby, 22);
			RefreshTrailingEffectList();
			Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleTail);
			RoleDetailsGoController.Instance.OnRoleDetailTEChangeRoleSignal(_roleId, () =>
			{
				if (_roleTEIndex >= 0 && _roleTEIndex < _listRoleTEData.Count)
				{
					TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(_roleTEIndex);
					RoleDetailsGoController.Instance.OnRoleDetailTEChangeSignal(trailingEffectCellData.id);
				}
				monoData.scrollListDecoration.gameObject.SetActive(value: false);
				monoData.scrollListTrailing.gameObject.SetActive(value: true);
				monoData.toggleApplyAllRole.gameObject.SetActive(value: true);
				RoleDetailsGoController.Instance.PlayRoleMoveAnim();
				if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = false;
				}
			});
			break;
		}
	}

	private void RefreshDecorationList()
	{
		_roleADIndex = 0;
		_modelRole.TryGetRole(_roleId, out var _);
		foreach (RoleAvatarDecorationCellData listRoleADDatum in _listRoleADData)
		{
			GenericPool<RoleAvatarDecorationCellData>.Release(listRoleADDatum);
		}
		_listRoleADData.Clear();
		RoleAvatarDecorationCellData roleAvatarDecorationCellData = GenericPool<RoleAvatarDecorationCellData>.Get();
		roleAvatarDecorationCellData.OnInit(0, 0, _partId, 1, 0, owned: true);
		_listRoleADData.Add(roleAvatarDecorationCellData);
		Tables tables = PbConfigManager.GetTables();
		foreach (KeyValuePair<int, List<RoleAvatarDecorationData>> item in _modelAD.DicRoleAD)
		{
			RoleAvatarDecorationCellData roleAvatarDecorationCellData2 = null;
			int i = 0;
			for (int count = item.Value.Count; i < count; i++)
			{
				AvatarDecoration avatarDecoration = tables.TbAvatarDecoration.Get(item.Key);
				if (avatarDecoration.BasicSequence != 0 && avatarDecoration.IsRoleADUniversal(_roleId))
				{
					int aDWearRole = _modelRole.GetADWearRole(item.Key, i);
					if (aDWearRole != 0)
					{
						RoleAvatarDecorationCellData roleAvatarDecorationCellData3 = GenericPool<RoleAvatarDecorationCellData>.Get();
						roleAvatarDecorationCellData3.OnInit(item.Key, aDWearRole, _modelRole.GetADWearPart(aDWearRole, item.Key), 1, i, owned: true);
						_listRoleADData.Add(roleAvatarDecorationCellData3);
					}
					else if (roleAvatarDecorationCellData2 == null)
					{
						roleAvatarDecorationCellData2 = GenericPool<RoleAvatarDecorationCellData>.Get();
						roleAvatarDecorationCellData2.OnInit(item.Key, 0, _partId, 1, i, owned: true);
						_listRoleADData.Add(roleAvatarDecorationCellData2);
					}
					else
					{
						roleAvatarDecorationCellData2.count++;
					}
				}
			}
		}
		_listRoleADData.Sort(SortADDataList);
		int j = 0;
		for (int count2 = _listRoleADData.Count; j < count2; j++)
		{
			if (_listRoleADData.get_Item(j).roleId == _roleId)
			{
				_roleADIndex = j;
			}
		}
		foreach (AvatarDecoration data in tables.TbAvatarDecoration.DataList)
		{
			if (!data.IsRoleADUniversal(_roleId))
			{
				continue;
			}
			bool flag = false;
			foreach (RoleAvatarDecorationCellData listRoleADDatum2 in _listRoleADData)
			{
				if (listRoleADDatum2.id == data.Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				RoleAvatarDecorationCellData roleAvatarDecorationCellData4 = GenericPool<RoleAvatarDecorationCellData>.Get();
				if (data.BasicSequence != 0)
				{
					roleAvatarDecorationCellData4.OnInit(data.Id, 0, _partId, 1, 0, owned: false);
					_listRoleADData.Add(roleAvatarDecorationCellData4);
				}
			}
		}
		if (_roleADIndex == 0)
		{
			roleAvatarDecorationCellData.roleId = _roleId;
		}
		monoData.scrollListDecoration.ClearSelect();
		monoData.scrollListDecoration.Clear();
		monoData.scrollListDecoration.SetUpdateFunc(UpdateDecorationLoopCell);
		monoData.scrollListDecoration.SetSelectChangeCallback(OnDecorationSelectChange);
		monoData.scrollListDecoration.UpdateScrollView(_listRoleADData, _roleADIndex);
	}

	private int SortADDataList(RoleAvatarDecorationCellData l, RoleAvatarDecorationCellData r)
	{
		if (l.roleId != r.roleId)
		{
			return l.roleId - r.roleId;
		}
		AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(l.id);
		AvatarDecoration avatarDecoration2 = PbConfigManager.GetTables().TbAvatarDecoration.Get(r.id);
		if (avatarDecoration == null || avatarDecoration2 == null)
		{
			if (avatarDecoration != null)
			{
				return 1;
			}
			return -1;
		}
		if (avatarDecoration.BasicSequence != avatarDecoration2.BasicSequence)
		{
			return avatarDecoration.BasicSequence - avatarDecoration2.BasicSequence;
		}
		if (l.id != r.id)
		{
			return l.id - r.id;
		}
		return 0;
	}

	private void UpdateDecorationLoopCell(int index, AUILoopCell cell)
	{
		RoleAvatarDecorationLoopCell loopCell = cell as RoleAvatarDecorationLoopCell;
		if (loopCell == null || index < 0 || index >= _listRoleADData.Count)
		{
			return;
		}
		RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(index);
		loopCell.button.interactable = _roleADIndex != index;
		loopCell.goSelect.SetActive(_roleADIndex == index);
		loopCell.goCount.SetActive(roleAvatarDecorationCellData.count > 1);
		loopCell.txtCount.SetText(IntToStringCache.ToStringCached(roleAvatarDecorationCellData.count));
		loopCell.SetLock(!roleAvatarDecorationCellData.owned);
		RoleAvatarDecorationData adData = _modelAD.GetFirstADDataById(roleAvatarDecorationCellData.id);
		ResourceItem resourceItem = new ResourceItem(roleAvatarDecorationCellData.id, EResourceItemType.AvatarDecoration);
		if (loopCell.labelItem != null)
		{
			loopCell.labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		bool isInTrial = adData != null && adData.IsInTrial();
		UIUtils.SetActive(loopCell.goTrialCard, isInTrial);
		UIUtils.SetActive(loopCell.goTrialCardInfo, isInTrial);
		if (isInTrial)
		{
			loopCell.m_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				UIUtils.SetActive(loopCell.goTrialCard, adData.IsInTrial());
				UIUtils.SetActive(loopCell.goTrialCardInfo, isInTrial);
				if (adData.IsInTrial())
				{
					loopCell.txtExpiredTime.SetText(adData.GetTrialTime());
				}
				else
				{
					loopCell.DestroyTrialTimer();
				}
			}, 0f, -1, 1f);
		}
		if (index == 0)
		{
			loopCell.goEmpty.SetActive(value: true);
			loopCell.goAvatarDecoration.SetActive(value: false);
			UIUtils.SetActive(loopCell.goEquip, roleAvatarDecorationCellData.roleId == _roleId);
		}
		else
		{
			loopCell.goEmpty.SetActive(value: false);
			loopCell.goAvatarDecoration.SetActive(value: true);
			Tables tables = PbConfigManager.GetTables();
			AvatarDecoration avatarDecoration = tables.TbAvatarDecoration.Get(roleAvatarDecorationCellData.id);
			if (loopCell.qualityItem != null)
			{
				loopCell.qualityItem.SetQuality(avatarDecoration.Quality);
			}
			if (roleAvatarDecorationCellData.roleId == _roleId)
			{
				loopCell.goEquip.SetActive(value: true);
				loopCell.goOtherEquiped.SetActive(value: false);
			}
			else if (roleAvatarDecorationCellData.roleId != 0)
			{
				loopCell.goEquip.SetActive(value: false);
				loopCell.goOtherEquiped.SetActive(value: true);
				RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleAvatarDecorationCellData.roleId);
				if (roleBaseConfig != null)
				{
					RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleBaseConfig.AvatarId);
					if (roleAvatarConfig != null)
					{
						UIUtils.SetImageAsync(roleAvatarConfig.SIcon, loopCell.imgOtherEquipedAvatar);
					}
				}
			}
			else
			{
				loopCell.goEquip.SetActive(value: false);
				loopCell.goOtherEquiped.SetActive(value: false);
			}
			if (avatarDecoration != null)
			{
				UIUtils.SetImageAsync(avatarDecoration.ListIcon, loopCell.imgAvatarDecorationIcon);
			}
			else
			{
				Debug.LogError($"AvatarDecoration.xlsx not have id : {roleAvatarDecorationCellData.id}");
			}
		}
		bool flag = roleAvatarDecorationCellData.roleId == 0 && _modelAD.CheckIsNew(roleAvatarDecorationCellData.id);
		UIUtils.SetActive(loopCell.transRedDot.gameObject, flag);
	}

	private void OnDecorationSelectChange(int oldIndex, int newIndex)
	{
		RefreshDecorationSelect(oldIndex, bSelect: false);
		RefreshDecorationSelect(newIndex, bSelect: true);
	}

	private void RefreshDecorationSelect(int index, bool bSelect)
	{
		if (index < 0 || index >= _listRoleADData.Count)
		{
			return;
		}
		RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(index);
		if (!bSelect)
		{
			return;
		}
		_roleADIndex = index;
		if (roleAvatarDecorationCellData.id != 0)
		{
			monoData.SubpackageProgress.SetActive(isActive: false);
			AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(roleAvatarDecorationCellData.id);
			monoData.txtDecorateName.SetText((ulong)avatarDecoration.Name);
		}
		else
		{
			monoData.txtDecorateName.SetText(3704uL);
		}
		OnButtonDecorationClick(roleAvatarDecorationCellData.id);
		AUILoopCell item = monoData.scrollListDecoration.GetItem(index);
		if (!(item != null))
		{
			return;
		}
		RoleAvatarDecorationLoopCell roleAvatarDecorationLoopCell = item as RoleAvatarDecorationLoopCell;
		if (!roleAvatarDecorationLoopCell.transRedDot.gameObject.activeSelf)
		{
			return;
		}
		if (roleAvatarDecorationCellData.roleId == 0)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			if (_modelAD.DicRoleAD.TryGetValue(roleAvatarDecorationCellData.id, out var value))
			{
				int i = 0;
				for (int count = value.Count; i < count; i++)
				{
					if (_modelRole.GetADWearRole(roleAvatarDecorationCellData.id, i) == 0)
					{
						list.Add(i);
					}
				}
			}
			_modelAD.CS_CancelAvatarDecorationRed(roleAvatarDecorationCellData.id, list.ToArray());
			CollectionPool<List<int>, int>.Release(list);
		}
		else
		{
			_modelAD.CS_CancelAvatarDecorationRed(roleAvatarDecorationCellData.id, new int[1] { roleAvatarDecorationCellData.index });
		}
		roleAvatarDecorationLoopCell.transRedDot.gameObject.SetActive(value: false);
	}

	private void RefreshTrialTime()
	{
		TrialCardItem trialCardItem = null;
		if (_roleDecorationType == RoleDecorationType.AvatarDecoration)
		{
			RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(_roleADIndex);
			trialCardItem = _modelAD.GetFirstADDataById(roleAvatarDecorationCellData.id);
		}
		else if (_roleDecorationType == RoleDecorationType.TrailingEffect)
		{
			trialCardItem = _listRoleTEData.get_Item(_roleTEIndex).teServerData;
		}
		if (trialCardItem == null || !trialCardItem.IsInTrial())
		{
			DestroyTrialTimer();
		}
	}

	private void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}

	private void OnRoleADEquipChangeSignal(int adId, int partId)
	{
		if (_bUnWearCallBack)
		{
			if (_roleADIndex < _listRoleADData.Count)
			{
				RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(_roleADIndex);
				int aDPartId = PbConfigManager.GetTables().TbAvatarDecoration.Get(roleAvatarDecorationCellData.id).GetADPartId();
				_modelAD.CS_WearAvatarDecoration(roleAvatarDecorationCellData.id, _roleId, aDPartId, roleAvatarDecorationCellData.index);
			}
			_bUnWearCallBack = false;
			return;
		}
		RefreshDecorationList();
		Tables tables = PbConfigManager.GetTables();
		if (adId != 0)
		{
			AvatarDecoration avatarDecoration = tables.TbAvatarDecoration.Get(adId);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(836uL, (ulong)avatarDecoration.Name);
		}
	}

	private void OnSelectRoleChanged(int roleId)
	{
		_roleId = roleId;
		RefreshRoleAD(() =>
		{
			if (_roleDecorationType == RoleDecorationType.AvatarDecoration)
			{
				RoleDetailsGoController.Instance.PlayRoleAvatarIdleAnim();
				RefreshDecorationList();
			}
			else if (_roleDecorationType == RoleDecorationType.TrailingEffect)
			{
				RefreshTrailingEffectList();
			}
		});
	}

	private void RefreshRoleAD(Action finished = null)
	{
		if (_roleDecorationType == RoleDecorationType.AvatarDecoration)
		{
			RoleDetailsGoController.Instance.OnRoleDetailADChangeRoleSignal(_roleId, _partId, finished);
		}
		else if (_roleDecorationType == RoleDecorationType.TrailingEffect)
		{
			RoleDetailsGoController.Instance.OnRoleDetailTEChangeRoleSignal(_roleId, finished);
		}
	}

	private void OnTrialCardExpried(int adId)
	{
		if (_roleDecorationType != RoleDecorationType.TrailingEffect)
		{
			RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.Find((RoleAvatarDecorationCellData adData) => adData.id == adId);
			if (roleAvatarDecorationCellData != null && roleAvatarDecorationCellData.id == adId)
			{
				RefreshDecorationList();
			}
		}
	}

	private void RefreshTrailingEffectList()
	{
		foreach (TrailingEffectCellData listRoleTEDatum in _listRoleTEData)
		{
			GenericPool<TrailingEffectCellData>.Release(listRoleTEDatum);
		}
		_listRoleTEData.Clear();
		Tables tables = PbConfigManager.GetTables();
		_modelRole.TryGetRole(_roleId, out var role);
		_roleTEIndex = 0;
		int i = 0;
		for (int count = tables.TbAvatarTrailingEffect.DataList.Count; i < count; i++)
		{
			AvatarTrailingEffect avatarTrailingEffect = tables.TbAvatarTrailingEffect.DataList.get_Item(i);
			if (avatarTrailingEffect.BasicSequence != 0)
			{
				TrailingEffectCellData trailingEffectCellData = GenericPool<TrailingEffectCellData>.Get();
				trailingEffectCellData.id = avatarTrailingEffect.Id;
				trailingEffectCellData.owned = _modelAD.IsTrailingEffectOwned(avatarTrailingEffect.Id, out var teData);
				trailingEffectCellData.teServerData = teData;
				trailingEffectCellData.tbData = avatarTrailingEffect;
				_listRoleTEData.Add(trailingEffectCellData);
			}
		}
		_listRoleTEData.Sort(SortTrailingEffect);
		TrailingEffectCellData trailingEffectCellData2 = GenericPool<TrailingEffectCellData>.Get();
		trailingEffectCellData2.owned = true;
		trailingEffectCellData2.equiped = role != null && role.trailingEffectId == 0;
		_listRoleTEData.Insert(0, trailingEffectCellData2);
		if (role != null)
		{
			int j = 0;
			for (int count2 = _listRoleTEData.Count; j < count2; j++)
			{
				TrailingEffectCellData trailingEffectCellData3 = _listRoleTEData.get_Item(j);
				if (trailingEffectCellData3.id == role.trailingEffectId)
				{
					_roleTEIndex = j;
					trailingEffectCellData3.equiped = true;
				}
			}
		}
		monoData.scrollListTrailing.ClearSelect();
		monoData.scrollListTrailing.Clear();
		monoData.scrollListTrailing.SetSelectChangeCallback(OnTrailingEffectSelectChange);
		monoData.scrollListTrailing.SetUpdateFunc(UpdateTrailingEffectCell);
		monoData.scrollListTrailing.UpdateScrollView(_listRoleTEData, _roleTEIndex);
	}

	private int SortTrailingEffect(TrailingEffectCellData l, TrailingEffectCellData r)
	{
		if (l.id == 0)
		{
			return -2147483647;
		}
		if (r.id == 0)
		{
			return int.MaxValue;
		}
		if (l.owned != r.owned)
		{
			if (!l.owned)
			{
				return 1;
			}
			return -1;
		}
		if (l.equiped != r.equiped)
		{
			if (!l.equiped)
			{
				return -1;
			}
			return 1;
		}
		return l.tbData.BasicSequence - r.tbData.BasicSequence;
	}

	private void UpdateTrailingEffectCell(int index, AUILoopCell cell)
	{
		if (index < 0 || index >= _listRoleTEData.Count)
		{
			return;
		}
		TrailingEffectCellData teCellData = _listRoleTEData.get_Item(index);
		TrailingItemLoopCell loopCell = cell as TrailingItemLoopCell;
		if (teCellData.id == 0)
		{
			loopCell.goEmpty.SetActive(value: true);
			loopCell.SetLock(isLock: false);
			loopCell.goDecoration.SetActive(value: false);
			UIUtils.SetActive(loopCell.goEquip, teCellData.equiped);
		}
		else
		{
			loopCell.goEmpty.SetActive(value: false);
			loopCell.goDecoration.SetActive(value: true);
			loopCell.SetLock(!teCellData.owned);
			loopCell.goEquip.SetActive(teCellData.equiped);
			UIUtils.SetImageAsync(teCellData.tbData.ListIcon, loopCell.imgIcon);
			bool isInTrial = teCellData != null && teCellData.teServerData != null && teCellData.teServerData.IsInTrial();
			UIUtils.SetActive(loopCell.goTrialCard, isInTrial);
			UIUtils.SetActive(loopCell.goTrialCardInfo, isInTrial);
			if (loopCell.qualityItem != null)
			{
				loopCell.qualityItem.SetQuality(teCellData.tbData.Quality);
			}
			bool flag = false;
			if (teCellData.teServerData != null)
			{
				flag = teCellData.teServerData.isNew;
			}
			ResourceItem resourceItem = new ResourceItem(teCellData.id, EResourceItemType.TrailingEffect);
			if (loopCell.labelItem != null)
			{
				loopCell.labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
			}
			UIUtils.SetActive(loopCell.transRedDot.gameObject, flag);
			if (isInTrial)
			{
				loopCell.m_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
				{
					UIUtils.SetActive(loopCell.goTrialCard, teCellData.teServerData.IsInTrial());
					UIUtils.SetActive(loopCell.goTrialCardInfo, isInTrial);
					if (teCellData.teServerData.IsInTrial())
					{
						loopCell.txtExpiredTime.SetText(teCellData.teServerData.GetTrialTime());
					}
					else
					{
						loopCell.DestroyTrialTimer();
					}
				}, 0f, -1, 1f);
			}
		}
		loopCell.button.interactable = index != _roleTEIndex;
		loopCell.goSelect.SetActive(index == _roleTEIndex);
	}

	private void OnTrailingEffectSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listRoleTEData.Count)
		{
			TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(newIndex);
			_roleTEIndex = newIndex;
			monoData.toggleApplyAllRole.SetIsOn(isOn: false);
			OnButtonTrailingClick(trailingEffectCellData.id);
			AUILoopCell item = monoData.scrollListTrailing.GetItem(newIndex);
			if (item != null)
			{
				UIUtils.SetActive((item as TrailingItemLoopCell).transRedDot.gameObject, flag: false);
			}
		}
	}

	private void OnRoleDetailTEEquipChangeSignal(int teId)
	{
		RefreshTrailingEffectList();
		if (teId != 0)
		{
			AvatarTrailingEffect avatarTrailingEffect = PbConfigManager.GetTables().TbAvatarTrailingEffect.Get(teId);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(836uL, (ulong)avatarTrailingEffect.Name);
		}
		monoData.toggleApplyAllRole.SetIsOn(isOn: false);
	}

	private void OnTrialCardTEExpried(int teId)
	{
		if (_roleDecorationType != RoleDecorationType.AvatarDecoration)
		{
			TrailingEffectCellData trailingEffectCellData = _listRoleTEData.Find((TrailingEffectCellData teData) => teData.id == teId);
			if (trailingEffectCellData != null && trailingEffectCellData.id == teId)
			{
				RefreshTrailingEffectList();
			}
		}
	}

	private void OnRoleDetailChangeCompleteSignal()
	{
		RoleDecorationType roleDecorationType = _roleDecorationType;
		if (roleDecorationType != RoleDecorationType.AvatarDecoration && roleDecorationType == RoleDecorationType.TrailingEffect)
		{
			RoleDetailsGoController.Instance.PlayRoleMoveAnim();
		}
	}

	private void OnSubpackageTagCompletedSignal(string tag)
	{
		if (_roleDecorationType == RoleDecorationType.TrailingEffect && _roleTEIndex > 0 && _roleTEIndex < _listRoleTEData.Count)
		{
			TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(_roleTEIndex);
			Tables tables = PbConfigManager.GetTables();
			AvatarTrailingEffect avatarTrailingEffect = tables.TbAvatarTrailingEffect.Get(trailingEffectCellData.id);
			if (avatarTrailingEffect != null)
			{
				int i = 0;
				for (int count = avatarTrailingEffect.EffectId.Count; i < count; i++)
				{
					int key = avatarTrailingEffect.EffectId.get_Item(i);
					TBVFXBean tBVFXBean = tables.TBVFXConfig.Get(key);
					if (tBVFXBean != null && tag == AssetBundleManager.GetSubpackageTag(tBVFXBean.AssetName))
					{
						RoleDetailsGoController.Instance.OnRoleDetailTEChangeSignal(trailingEffectCellData.id);
						return;
					}
				}
			}
		}
		if (_roleDecorationType == RoleDecorationType.AvatarDecoration && RoleDetailsGoController.Instance.GObjInfo != null)
		{
			if (RoleDetailsGoController.Instance.GObjInfo.headAD.subTag == tag)
			{
				RoleDetailsGoController.Instance.OnRoleDetailADChangeSignal(RoleDetailsGoController.Instance.GObjInfo.headAD.id, RoleDetailsGoController.Instance.GObjInfo.headAD.partId);
			}
			else if (RoleDetailsGoController.Instance.GObjInfo.shoulderAD.subTag == tag)
			{
				RoleDetailsGoController.Instance.OnRoleDetailADChangeSignal(RoleDetailsGoController.Instance.GObjInfo.shoulderAD.id, RoleDetailsGoController.Instance.GObjInfo.shoulderAD.partId);
			}
			else if (RoleDetailsGoController.Instance.GObjInfo.backAD.subTag == tag)
			{
				RoleDetailsGoController.Instance.OnRoleDetailADChangeSignal(RoleDetailsGoController.Instance.GObjInfo.backAD.id, RoleDetailsGoController.Instance.GObjInfo.backAD.partId);
			}
		}
	}

	private void OnScreenLeftTabChangeSignal(string screenId, int tabIndex)
	{
		if (screenId == ScreenId)
		{
			monoData.scrollListDecoration.SetSelect(tabIndex);
		}
	}

	private void OnAvatarDecorationTypeChanged(int type)
	{
		_roleDecorationType = (RoleDecorationType)type;
		RefreshLeftTapV2();
	}

	private void OnButtonDecorationClick(int decorateId)
	{
		DestroyTrialTimer();
		ResourceItem resourceItem = new ResourceItem(decorateId, EResourceItemType.AvatarDecoration);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
		RoleDetailsGoController.Instance.OnRoleDetailADChangeSignal(decorateId, _partId);
		bool flag = _modelRole.TryGetRole(_roleId, out var _);
		RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(_roleADIndex);
		bool flag2 = _modelAD.GetFirstADDataById(roleAvatarDecorationCellData.id)?.IsInTrial() ?? false;
		bool flag3 = ModelFacade4All.GetModel<ModelSkin>().HasSkinNavigateId(decorateId, 3);
		if (!flag)
		{
			monoData.goEquip.SetActive(value: false);
			monoData.goEquiped.SetActive(value: false);
			monoData.goGoToObtain.SetActive(value: false);
			monoData.goGoShopByRole.SetActive(value: true);
			UIUtils.SetActive(monoData.goCondition, flag: false);
		}
		else
		{
			monoData.goGoShopByRole.SetActive(value: false);
			if (_roleADIndex < _listRoleADData.Count)
			{
				if (roleAvatarDecorationCellData.owned)
				{
					if (roleAvatarDecorationCellData.roleId == 0)
					{
						monoData.goEquip.SetActive(value: true);
						monoData.goEquiped.SetActive(value: false);
						monoData.goGoToObtain.SetActive(value: false);
						UIUtils.SetActive(monoData.goCondition, flag: false);
					}
					else if (roleAvatarDecorationCellData.roleId == _roleId)
					{
						monoData.goEquip.SetActive(value: false);
						monoData.goEquiped.SetActive(!flag2);
						monoData.goGoToObtain.SetActive(flag3 & flag2);
						UIUtils.SetActive(monoData.goCondition, !flag3 & flag2);
					}
					else
					{
						monoData.goEquip.SetActive(value: true);
						monoData.goEquiped.SetActive(value: false);
						monoData.goGoToObtain.SetActive(value: false);
						UIUtils.SetActive(monoData.goCondition, flag: false);
					}
				}
				else
				{
					monoData.goEquip.SetActive(value: false);
					monoData.goEquiped.SetActive(value: false);
					monoData.goGoToObtain.SetActive(flag3);
					UIUtils.SetActive(monoData.goCondition, !flag3);
				}
			}
		}
		UIUtils.SetActive(monoData.goTrialCard, flag: false);
		if (flag2)
		{
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
	}

	private void OnButtonTrailingClick(int trailingId)
	{
		DestroyTrialTimer();
		ResourceItem resourceItem = new ResourceItem(trailingId, EResourceItemType.TrailingEffect);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
		RoleDetailsGoController.Instance.OnRoleDetailTEChangeSignal(trailingId);
		bool flag = _modelRole.TryGetRole(_roleId, out var _);
		TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(_roleTEIndex);
		bool flag2 = trailingEffectCellData != null && trailingEffectCellData.teServerData != null && trailingEffectCellData.teServerData.IsInTrial();
		bool flag3 = ModelFacade4All.GetModel<ModelSkin>().HasSkinNavigateId(trailingId, 4);
		if (trailingEffectCellData.id == 0)
		{
			monoData.SubpackageProgress.SetActive(isActive: false);
			monoData.txtDecorateName.SetTBText(3704);
		}
		else
		{
			monoData.txtDecorateName.SetTBText(trailingEffectCellData.tbData.Name);
			_modelAD.CS_LookTrailingEffect(trailingId);
		}
		UIUtils.SetActive(monoData.toggleApplyAllRole.gameObject, trailingEffectCellData.owned);
		if (!trailingEffectCellData.owned)
		{
			monoData.toggleApplyAllRole.SetIsOnWithoutNotify(isOn: false);
		}
		if (!flag)
		{
			monoData.goEquip.SetActive(value: false);
			monoData.goEquiped.SetActive(value: false);
			monoData.goGoToObtain.SetActive(value: false);
			monoData.goGoShopByRole.SetActive(value: true);
			UIUtils.SetActive(monoData.goCondition, flag: false);
		}
		else
		{
			monoData.goGoShopByRole.SetActive(value: false);
			if (_roleADIndex < _listRoleTEData.Count)
			{
				if (trailingEffectCellData.owned)
				{
					bool isOn = monoData.toggleApplyAllRole.GetIsOn();
					monoData.goEquip.SetActive(isOn || !trailingEffectCellData.equiped);
					monoData.goEquiped.SetActive(!isOn && trailingEffectCellData.equiped && !flag2);
					monoData.goGoToObtain.SetActive(((!isOn & flag3) && trailingEffectCellData.equiped) & flag2);
					UIUtils.SetActive(monoData.goCondition, (!isOn && !flag3 && trailingEffectCellData.equiped) & flag2);
				}
				else
				{
					monoData.goEquip.SetActive(value: false);
					monoData.goEquiped.SetActive(value: false);
					monoData.goGoToObtain.SetActive(flag3);
					UIUtils.SetActive(monoData.goCondition, !flag3);
				}
			}
		}
		monoData.btnSpeedy.gameObject.SetActive(trailingEffectCellData.tbData != null && trailingEffectCellData.tbData.SpeedyEffectId != 0);
		UIUtils.SetActive(monoData.goTrialCard, flag: false);
		if (flag2)
		{
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
	}

	private void OnButtonSpeedyClick()
	{
		if (_roleTEIndex >= 0 && _roleTEIndex < _listRoleTEData.Count)
		{
			RoleDetailsGoController.Instance.OnRoleDetailTEPlaySpeedySignal(_listRoleTEData.get_Item(_roleTEIndex).id);
		}
	}

	private void OnButtonPartClick(int socketId)
	{
		RoleDetailsGoController.Instance.OnRoleDetailADSocketChangeSignal(socketId);
		RefreshDecorationList();
	}

	private void OnButtonEquipClick()
	{
		if (_roleDecorationType == RoleDecorationType.AvatarDecoration)
		{
			if (_roleADIndex >= _listRoleADData.Count)
			{
				return;
			}
			RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(_roleADIndex);
			if (!roleAvatarDecorationCellData.owned)
			{
				return;
			}
			if (roleAvatarDecorationCellData.id == 0)
			{
				_modelAD.UnWearRoleAD(_roleId);
			}
			else if (roleAvatarDecorationCellData.roleId == 0)
			{
				if (_modelAD.UnWearRoleAD(_roleId))
				{
					_bUnWearCallBack = true;
					return;
				}
				int aDPartId = PbConfigManager.GetTables().TbAvatarDecoration.Get(roleAvatarDecorationCellData.id).GetADPartId();
				_modelAD.CS_WearAvatarDecoration(roleAvatarDecorationCellData.id, _roleId, aDPartId, roleAvatarDecorationCellData.index);
			}
			else if (roleAvatarDecorationCellData.roleId != _roleId)
			{
				RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleAvatarDecorationCellData.roleId);
				string localizationFormat = UIUtils.GetLocalizationFormat(959uL, (ulong)((roleBaseConfig != null) ? roleBaseConfig.Name.Value : 0));
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(localizationFormat, string.Empty, 1, OnMessageBoxConfirmClick);
			}
		}
		else
		{
			if (_roleDecorationType != RoleDecorationType.TrailingEffect || _roleTEIndex >= _listRoleTEData.Count)
			{
				return;
			}
			TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(_roleTEIndex);
			if (!trailingEffectCellData.owned)
			{
				return;
			}
			int roleId = ((!monoData.toggleApplyAllRole.GetIsOn()) ? _roleId : 0);
			if (trailingEffectCellData.id == 0)
			{
				if (_modelRole.TryGetRole(_roleId, out var role))
				{
					_modelAD.CS_UnEquipTrailingEffect(roleId, role.trailingEffectId);
				}
			}
			else
			{
				_modelAD.CS_EquipTrailingEffect(roleId, trailingEffectCellData.id);
			}
		}
	}

	private void OnMessageBoxConfirmClick()
	{
		RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(_roleADIndex);
		_modelAD.CS_ReplaceWearAvatarDecoration(roleAvatarDecorationCellData.roleId, roleAvatarDecorationCellData.partId, _roleId, roleAvatarDecorationCellData.partId);
	}

	private void OnButtonObtainClick()
	{
		Tables tables = PbConfigManager.GetTables();
		if (_roleDecorationType == RoleDecorationType.AvatarDecoration)
		{
			RoleAvatarDecorationCellData roleAvatarDecorationCellData = _listRoleADData.get_Item(_roleADIndex);
			AvatarDecoration avatarDecoration = tables.TbAvatarDecoration.Get(roleAvatarDecorationCellData.id);
			ModelFacade4All.GetModel<ModelItem>().GoToObtain(avatarDecoration.ObtainId, 1L, monoData.btnGoToObtain.transform);
		}
		else
		{
			TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(_roleTEIndex);
			AvatarTrailingEffect avatarTrailingEffect = tables.TbAvatarTrailingEffect.Get(trailingEffectCellData.id);
			ModelFacade4All.GetModel<ModelItem>().GoToObtain(avatarTrailingEffect.ObtainId, 1L, monoData.btnGoToObtain.transform);
		}
	}

	private void OnButtonGoShopByRoleClick()
	{
		_modelRole.GoToBuyRole(_roleId, monoData.btnGoShopByRole.transform);
	}

	private void OnToggleApplyAllRole(bool isOn)
	{
		TrailingEffectCellData trailingEffectCellData = _listRoleTEData.get_Item(_roleTEIndex);
		OnButtonTrailingClick(trailingEffectCellData.id);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleAvatarDecorationPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnEquip.onClick.AddListener(OnButtonEquipClick);
		monoData.btnReplace.onClick.AddListener(OnButtonEquipClick);
		monoData.btnGoToObtain.onClick.AddListener(OnButtonObtainClick);
		monoData.btnGoShopByRole.onClick.AddListener(OnButtonGoShopByRoleClick);
		monoData.btnSpeedy.onClick.AddListener(OnButtonSpeedyClick);
		monoData.toggleApplyAllRole.onValueChanged.AddListener(OnToggleApplyAllRole);
	}

	protected override void RemoveListeners()
	{
		monoData.btnEquip.onClick.RemoveListener(OnButtonEquipClick);
		monoData.btnReplace.onClick.RemoveListener(OnButtonEquipClick);
		monoData.btnGoToObtain.onClick.RemoveListener(OnButtonObtainClick);
		monoData.btnGoShopByRole.onClick.RemoveListener(OnButtonGoShopByRoleClick);
		monoData.btnSpeedy.onClick.RemoveListener(OnButtonSpeedyClick);
		monoData.toggleApplyAllRole.onValueChanged.RemoveListener(OnToggleApplyAllRole);
	}
}
