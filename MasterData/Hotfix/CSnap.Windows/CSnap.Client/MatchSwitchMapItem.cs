using System.Collections;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MatchSwitchMapItem : AUISelectLoopCell
{
	private MatchSwitcMapData _data;

	private new MatchSwitchModePanelController _window;

	private MonoMatchSwitchMapItem _monoData;

	private bool _isUnlock;

	private ModelTower _modelTower;

	private UIButton _uiBtn;

	private AudioUIExtend _audio;

	public override void OnInitCell()
	{
		_monoData = GetComponent<MonoMatchSwitchMapItem>();
		UIComponentBase uIComponentBase = _selectHandler as UIComponentBase;
		_window = uIComponentBase.Window as MatchSwitchModePanelController;
		_uiBtn = GetComponent<UIButton>();
		_audio = GetComponent<AudioUIExtend>();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_data = (MatchSwitcMapData)dataList.get_Item(index);
		DoSelected(_selectHandler.CheckIsSelect(index));
		Reset();
	}

	public override void OnSelected(bool selected)
	{
		DoSelected(selected);
	}

	private void DoSelected(bool selected)
	{
		if (_data.type != E_MatchSwitc_Type.Match)
		{
			UIUtils.SetActive(_monoData.imgSelected.gameObject, selected);
			if (selected)
			{
				_window.SelectTowerFloor(_data.floorConfig.Id, _isUnlock);
			}
		}
	}

	public void Reset()
	{
		if (_data.type == E_MatchSwitc_Type.Match)
		{
			_isUnlock = true;
			BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(_data.mapConfig.IdScene);
			ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(_data.mapConfig.IdGameMode);
			_monoData.txtName.SetText((ulong)baseSceneConfig.Name.Value);
			_monoData.txtMode.SetText((ulong)modeSceneConfig.GameModeName.Value);
			UIUtils.SetActive(_monoData.transLock.gameObject, flag: false);
			UIUtils.SetActive(_monoData.transImgIcon.gameObject, flag: false);
			Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(baseSceneConfig.Icon);
			_monoData.rawimgMap.texture = texture;
			UIUtils.SetRawImageColor(_monoData.rawimgMap, "ffffff");
			UIUtils.SetActive(_monoData.imgSelected.gameObject, flag: false);
			_audio.clickAudio = false;
			_audio.disableClickAudio = false;
		}
		else
		{
			_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
			_isUnlock = _modelTower.IsLayerUnlock(_data.floorConfig.Tower, _data.floorConfig.Id);
			_monoData.txtName.SetText((ulong)_data.floorConfig.Name);
			TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(_data.floorConfig.Tower);
			_monoData.txtMode.SetText((ulong)towerMain.TowerName);
			UIUtils.SetActive(_monoData.transLock.gameObject, !_isUnlock);
			Texture texture2 = AssetFacade4Lobby.LoadAsset<Texture>(PbConfigManager.GetTables().TBIcon.Get(_data.floorConfig.Icon).TexturePath);
			_monoData.rawimgMap.texture = texture2;
			_audio.clickAudio = true;
			_audio.disableClickAudio = true;
			_uiBtn.isGrey = !_isUnlock;
			string hex = (_isUnlock ? "ffffff" : "434343");
			UIUtils.SetRawImageColor(_monoData.rawimgMap, hex);
			bool flag = _modelTower.GetTowerDefaultLayer(_data.floorConfig.Tower) == _data.floorConfig.Id;
			UIUtils.SetActive(_monoData.transImgIcon.gameObject, flag);
		}
	}
}
