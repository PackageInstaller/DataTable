using System.Collections.Generic;
using System.Linq;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class MatchSwitchModePanelController : APanelController
{
	private MonoMatchSwitchModePanelController monoData;

	private ModelRoom _modelRoom;

	private List<MatchSwitcModeData> _lstModeData;

	private int _curModeId;

	private int _curTowerId;

	private int _curMapId;

	private int _curTowerFloorId;

	private bool _isTower;

	private ModelTower _modelTower;

	protected override void OnOpen()
	{
		_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		_lstModeData = new List<MatchSwitcModeData>();
		ResetModeList();
	}

	protected override void OnClose()
	{
		monoData.scrollList.Clear();
		_lstModeData.Clear();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ResetModeList()
	{
		_lstModeData.Clear();
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_curModeId = _modelRoom.GetBattleTeam().modeId;
		_isTower = _curModeId == 1001 || _curModeId == 1101;
		ModeSceneConfig curModeConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(_curModeId);
		foreach (ModeSceneConfig item in PbConfigManager.GetTables().TbModeSceneConfig.DataList.FindAll((ModeSceneConfig r) => r.CombatType == curModeConfig.CombatType && r.ListShow && r.Id != 1001).ToList())
		{
			_lstModeData.Add(new MatchSwitcModeData(item));
		}
		if (_isTower)
		{
			foreach (TowerMain item2 in PbConfigManager.GetTables().TbTowerMain.DataList.FindAll((TowerMain r) => r.FunSwitch == 1).ToList())
			{
				_lstModeData.Add(new MatchSwitcModeData(item2));
			}
		}
		UIDropDown dropdownFilterType = monoData.dropdownFilterType;
		dropdownFilterType.ClearOptions();
		List<string> list = new List<string>();
		int num = 0;
		for (int num2 = 0; num2 < _lstModeData.Count; num2++)
		{
			MatchSwitcModeData matchSwitcModeData = _lstModeData.get_Item(num2);
			if (matchSwitcModeData.type == E_MatchSwitc_Type.Tower)
			{
				if (matchSwitcModeData.towerInfo.Id == _curTowerId)
				{
					num = num2;
				}
			}
			else if (matchSwitcModeData.modeConfig.Id == _curModeId)
			{
				num = num2;
			}
			ulong key = (ulong)((matchSwitcModeData.type == E_MatchSwitc_Type.Tower) ? matchSwitcModeData.towerInfo.TowerName : matchSwitcModeData.modeConfig.GameModeName.Value);
			string language = LocalizationManager.Instance.GetLanguage(key);
			list.Add(language);
		}
		dropdownFilterType.AddOptions(list);
		dropdownFilterType.value = num;
		dropdownFilterType.onValueChanged.RemoveAllListeners();
		dropdownFilterType.onValueChanged.AddListener(OnChangeMode);
		OnChangeMode(num);
	}

	private void OnChangeMode(int index)
	{
		MatchSwitcModeData matchSwitcModeData = _lstModeData.get_Item(index);
		_curModeId = ((matchSwitcModeData.type == E_MatchSwitc_Type.Match) ? matchSwitcModeData.modeConfig.Id : 1001);
		_curTowerId = ((matchSwitcModeData.type == E_MatchSwitc_Type.Tower) ? matchSwitcModeData.towerInfo.Id : 0);
		_isTower = _curModeId == 1001;
		_curTowerFloorId = 0;
		ResetMapList();
	}

	private void ResetMapList()
	{
		monoData.scrollList.Clear();
		monoData.scrollList.allowSwitchOff = !_isTower;
		UIUtils.SetActive(monoData.transCondition.gameObject, flag: false);
		List<MatchSwitcMapData> list = new List<MatchSwitcMapData>();
		int num = 0;
		if (_isTower)
		{
			List<TowerFloor> list2 = PbConfigManager.GetTables().TbTowerFloor.DataList.FindAll((TowerFloor r) => r.Tower == _curTowerId && (!_modelTower.IsChallengeOnce(_curTowerId, r.Id) || !_modelTower.IsLayerPassed(_curTowerId, r.Id))).ToList();
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				TowerFloor towerFloor = list2.get_Item(num2);
				list.Add(new MatchSwitcMapData(towerFloor));
				if (towerFloor.Id == _modelRoom.GetBattleTeam().modeParam)
				{
					num = num2;
				}
			}
		}
		else
		{
			foreach (SceneGameModeConfig item in PbConfigManager.GetTables().TbGameModesConfig.DataList.FindAll((SceneGameModeConfig r) => r.IdGameMode == _curModeId && r.IsMatch == 1).ToList())
			{
				list.Add(new MatchSwitcMapData(item));
			}
		}
		UIUtils.SetActive(monoData.btnConfirm.gameObject, list.Count > 0);
		if (list.Count <= 0)
		{
			monoData.scrollList.Clear();
			return;
		}
		monoData.scrollList.UpdateScrollView(list);
		monoData.scrollList.ScrollTo(num);
		monoData.scrollList.SetSelect(num);
		if (_isTower)
		{
			bool flag = _modelTower.IsLayerUnlock(_curTowerId, _curTowerFloorId);
			UIUtils.SetActive(monoData.transCondition.gameObject, !flag);
			UIUtils.SetActive(monoData.btnConfirm.gameObject, flag);
		}
	}

	public void SelectTowerFloor(int floorId, bool isUnlock)
	{
		if (_curTowerFloorId != floorId)
		{
			_curTowerFloorId = floorId;
			UIUtils.SetActive(monoData.transCondition.gameObject, !isUnlock);
			UIUtils.SetActive(monoData.btnConfirm.gameObject, isUnlock);
		}
	}

	private void OnBtnBgClick()
	{
		CloseUI();
	}

	private void OnBtnBackClick()
	{
		CloseUI();
	}

	private void OnBtnConfirmClick()
	{
		if (_modelRoom.GetBattleTeam().modeId != _curModeId || _modelRoom.GetBattleTeam().modeParam != _curTowerFloorId)
		{
			_modelRoom.CS_ModifyMatchTeam(_curModeId, _curTowerFloorId);
		}
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMatchSwitchModePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnBack.onClick.AddListener(OnBtnBackClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnBack.onClick.RemoveListener(OnBtnBackClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
