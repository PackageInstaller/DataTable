using CSnap.Framework.PrefabPool;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoomModeBtnItemView : AUIItemView, IPoolable
{
	[SerializeField]
	private UITextMeshPro typeTxt;

	[SerializeField]
	private Button itemBtn;

	[SerializeField]
	private Transform lightTrans;

	private GameModeLobby _gameModeLobby;

	private const string COLOR_SELECTED_TXT = "000000";

	private const string COLOR_UNSELECTED_TXT = "C4D9D9";

	[FormerlySerializedAs("_modeId")]
	public int _modeLobbyId;

	private CreateRoomPanelController parentWin => _window as CreateRoomPanelController;

	public void Reset(int modeLobbyId, GameModeLobby cfg)
	{
		_modeLobbyId = modeLobbyId;
		_gameModeLobby = cfg;
		itemBtn.onClick.RemoveAllListeners();
		itemBtn.onClick.AddListener(OnClickItemBtn);
		OnReset();
		Select(selected: false);
	}

	protected override void OnInit()
	{
		itemBtn.onClick.AddListener(OnClickItemBtn);
	}

	protected override void OnClear()
	{
		itemBtn.onClick.RemoveListener(OnClickItemBtn);
	}

	public void OnReset()
	{
		if (parentWin != null)
		{
			if (LocalizationManager.Instance.TryGetLanguage((ulong)_gameModeLobby.GameModeName.Value, out var value))
			{
				string text = $"{value}:{_gameModeLobby.Id}";
				typeTxt.SetText(text);
			}
		}
		else
		{
			typeTxt.SetText((ulong)_gameModeLobby.GameModeName.Value);
		}
	}

	public void OnClickItemBtn()
	{
		Select(selected: true);
	}

	public void Select(bool selected)
	{
		lightTrans.gameObject.SetActive(selected);
	}

	public void OnSpawn()
	{
	}

	public void OnDespawn()
	{
		Clear();
	}
}
