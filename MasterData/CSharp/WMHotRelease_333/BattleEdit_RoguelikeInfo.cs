using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEdit_RoguelikeInfo : HotBehaviour
{
	public GameObject roguelikeRoomPreview;

	public InputField roomNumberImput;

	private int _curRoomId;

	private void Start()
	{
	}

	public void Init()
	{
		RefreshRogueInfo();
		roomNumberImput.onEndEdit.AddListener((string s) =>
		{
			PreviewRoom(_curRoomId = int.Parse(s));
		});
	}

	public void RefreshRogueInfo()
	{
		roguelikeRoomPreview.SetActive(MapGridLayout.inst.gridData.openRoguelike);
	}

	public void OnClickSubNumber()
	{
		_curRoomId--;
		_curRoomId = Mathf.Max(0, _curRoomId);
		PreviewRoom(_curRoomId);
	}

	public void OnClickAddNumber()
	{
		_curRoomId++;
		PreviewRoom(_curRoomId);
	}

	public void OnClickCancel()
	{
		BattleEditUtils.ClearAllColor();
	}

	private void PreviewRoom(int roomId)
	{
		roomNumberImput.text = roomId.ToString();
		BattleEditUtils.ClearAllColor();
		List<MapGridItemData> lstDatas = MapGridLayout.inst.gridData.lstDatas;
		for (int i = 0; i < lstDatas.Count; i++)
		{
			if (lstDatas.get_Item(i).roomId == roomId)
			{
				BattleEditUtils.SetGridEnableColor(lstDatas.get_Item(i).pos);
			}
		}
	}
}
