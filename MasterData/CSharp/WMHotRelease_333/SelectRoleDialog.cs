using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectRoleDialog : HotBehaviour
{
	public GridLayoutGroup grid;

	public ScrollGridAutoSetup autoSetup;

	private CallBackInt _cbSelect;

	public static void Show(Transform parent, CallBackInt cbSelect)
	{
		SelectRoleDialog selectRoleDialog = LogicUtils.AddChild<SelectRoleDialog>(parent, "UIPrefabsScenes/MainScene/SelectRoleDialog", -1, string.Empty);
		selectRoleDialog.Init(cbSelect);
	}

	private void Init(CallBackInt cbSelect)
	{
		_cbSelect = cbSelect;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardConfig)
		{
			int result = 0;
			if (int.TryParse(item.Value.get_Item("id"), out result))
			{
				SelectRoleItem.Show(grid.transform, result, (int selectCardId) =>
				{
					cbSelect(selectCardId);
				});
			}
		}
		autoSetup.RefreshGrid();
	}

	public void OnClickMask()
	{
		Object.Destroy(gameObject);
	}
}
