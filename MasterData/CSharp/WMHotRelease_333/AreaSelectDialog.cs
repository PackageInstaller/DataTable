using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AreaSelectDialog : HotBehaviour
{
	public GridLayoutGroup grid;

	public ScrollGridAutoSetup autoSetup;

	private CallBackString _cbSelect;

	public static void Show(Transform parent, CallBackString cbSelect)
	{
		AreaSelectDialog areaSelectDialog = LogicUtils.AddChild<AreaSelectDialog>(parent, "UIPrefabsScenes/AreaSelectDialog/AreaSelectDialog", -1, string.Empty);
		areaSelectDialog.Init(cbSelect);
	}

	private void Init(CallBackString cbSelect)
	{
		_cbSelect = cbSelect;
		RpcHttpClient.inst.RpcHttpWait("logon.logic_ServerLine.on_getAreaInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("areaInfo") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				string areaId = list.get_Item(i).ToString();
				AreaSelectItem.Show(grid.transform, areaId, (string selectMapId) =>
				{
					cbSelect(areaId);
				});
			}
			autoSetup.RefreshGrid();
		}, (string err) =>
		{
			Debug.LogError(err);
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				Init(cbSelect);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	public void OnClickMask()
	{
		Object.Destroy(gameObject);
	}
}
