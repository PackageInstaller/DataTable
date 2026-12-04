using Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class RoomTypeBtnItemView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI typeTxt;

	[SerializeField]
	private Button itemBtn;

	[SerializeField]
	private Transform lightTrans;

	private CreateRoomPanelController _window;

	private int _type;

	public void Init(int type, CreateRoomPanelController window)
	{
		_type = type;
		_window = window;
		itemBtn.onClick.AddListener(OnClickItemBtn);
		Reset();
		Select(selected: false);
	}

	public void Destroy()
	{
		itemBtn.onClick.RemoveListener(OnClickItemBtn);
	}

	public void Reset()
	{
		typeTxt.text = GetTypeStr((E_Battle_Room_Type)_type);
	}

	private string GetTypeStr(E_Battle_Room_Type type)
	{
		return type switch
		{
			E_Battle_Room_Type.PvP => "PVP", 
			E_Battle_Room_Type.PvE => "PVE", 
			_ => string.Empty, 
		};
	}

	public void OnClickItemBtn()
	{
		Select(selected: true);
	}

	public void Select(bool selected)
	{
		lightTrans.gameObject.SetActive(selected);
	}
}
