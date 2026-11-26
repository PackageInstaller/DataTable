using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellCommonTabData
{
	public int tabId;

	public string txt_selectName;

	public string txt_unSelectName;

	public string redDotKey;

	public bool isLockShow;

	public UnityAction<int> callback_clickBlock;

	public CellCommonTabData(int id, string selectName, string unSelectName, string _redDotKey, bool _isLockShow)
	{
		tabId = id;
		txt_selectName = selectName;
		txt_unSelectName = unSelectName;
		redDotKey = _redDotKey;
		isLockShow = _isLockShow;
	}

	public CellCommonTabData(int id, string txt_show, bool _isLockShow, UnityAction<int> callBack)
	{
		tabId = id;
		txt_selectName = txt_show;
		txt_unSelectName = txt_show;
		isLockShow = _isLockShow;
		callback_clickBlock = callBack;
	}

	public CellCommonTabData(int id, string txt_show)
	{
		tabId = id;
		txt_selectName = txt_show;
		txt_unSelectName = txt_show;
	}
}
