#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoomItemView : AUISelectLoopCell
{
	private RoomData _curRoomData;

	private MonoRoomItem _monoData;

	public override void OnInitCell()
	{
		_monoData = GetComponent<MonoRoomItem>();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_curRoomData = (RoomData)dataList.get_Item(index);
		DoSelected(IsSelect);
		Reset();
	}

	public override void OnReleaseCell()
	{
	}

	public void Reset()
	{
		LocalizationManager.Instance.TryGetLanguage(32uL, out var value);
		string text = string.Format(value, _curRoomData.roomName);
		_monoData.txtRoomName.SetText(text);
		if (_curRoomData.roomSetting.ContainsKey(0))
		{
			_monoData.txtRoomID.SetText($"ID:{LongToStringCache.ToStringCached(_curRoomData.roomId)}");
			_monoData.txtRoomID.gameObject.SetActive(value: true);
		}
		else
		{
			_monoData.txtRoomID.gameObject.SetActive(value: false);
		}
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(_curRoomData.modeId);
		if (modeSceneConfig == null)
		{
			Log.Error("No Mode in config! id:{0}.", _curRoomData.modeId);
			return;
		}
		_monoData.txtPlayName.SetText((ulong)modeSceneConfig.GameModeName.Value);
		_monoData.txtPlayer.SetText(GetStateStr(_curRoomData.state));
		UIUtils.SetActive(_monoData.grpWatcherNum.gameObject, flag: false);
		if (_curRoomData.state >= E_Battle_Room_State.Fighting)
		{
			_monoData.txtPlayer.SetText(27uL);
			UIUtils.SetActive(_monoData.txtPlayerNum.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goFightBg, flag: true);
			UIUtils.SetActive(_monoData.goNormalBg, flag: false);
		}
		else
		{
			_monoData.txtPlayer.SetText(110107uL);
			UIUtils.SetActive(_monoData.txtPlayerNum.gameObject, flag: true);
			_monoData.txtPlayerNum.SetText($"{_curRoomData.curUserNum}/{_curRoomData.maxUserNum}");
			UIUtils.SetActive(_monoData.goFightBg, flag: false);
			UIUtils.SetActive(_monoData.goNormalBg, flag: true);
		}
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(_curRoomData.mapCfgId);
		if (baseSceneConfig == null)
		{
			Log.Error("No map in config! id:{0}.", _curRoomData.mapCfgId);
			return;
		}
		string value2 = string.Empty;
		if (_curRoomData.matchType == E_Room_Match_Type.Match)
		{
			LocalizationManager.Instance.TryGetLanguage(118uL, out value2);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)baseSceneConfig.Name.Value, out value2);
		}
		_monoData.txtMapName.SetText(value2.ToString());
		Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(baseSceneConfig.Icon);
		_monoData.rawimgMap.texture = texture;
		SetTxtColor();
	}

	private string GetTypeStr(E_Battle_Room_Type type)
	{
		string value = string.Empty;
		switch (type)
		{
		case E_Battle_Room_Type.PvP:
			LocalizationManager.Instance.TryGetLanguage(5004uL, out value);
			break;
		case E_Battle_Room_Type.PvE:
			LocalizationManager.Instance.TryGetLanguage(5003uL, out value);
			break;
		}
		return value;
	}

	private string GetStateStr(E_Battle_Room_State type)
	{
		string value = string.Empty;
		switch (type)
		{
		case E_Battle_Room_State.Created:
			LocalizationManager.Instance.TryGetLanguage(28uL, out value);
			break;
		case E_Battle_Room_State.Waiting:
			LocalizationManager.Instance.TryGetLanguage(121uL, out value);
			break;
		case E_Battle_Room_State.Fighting:
			LocalizationManager.Instance.TryGetLanguage(27uL, out value);
			break;
		}
		return value;
	}

	public override void OnSelected(bool selected)
	{
		DoSelected(selected);
		if (selected && _monoData.transSelFrame.TryGetComponent<Animation>(out var component))
		{
			component.Play();
		}
	}

	private void SetTxtColor()
	{
		Color color = ((_curRoomData.state >= E_Battle_Room_State.Fighting) ? Color.black : Color.white);
		_monoData.txtRoomName.color = color;
		_monoData.txtRoomID.color = color;
		_monoData.txtPlayName.color = color;
		_monoData.txtMapName.color = color;
		_monoData.txtPlayer.color = color;
		_monoData.txtPlayerNum.color = color;
		_monoData.txtWatcher.color = color;
		_monoData.txtWatcherNum.color = color;
	}

	private void DoSelected(bool selected)
	{
		_monoData.transSelFrame.gameObject.SetActive(selected);
	}
}
