using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_goto : UIComponentBase
{
	public UILabel uiLabel_type;

	public UILabel uiLabel_path;

	public GameObject uiObj_btnGoto;

	private bool _isItemPage;

	private string _gotoPath;

	public override void Reset()
	{
		uiLabel_type.text = string.Empty;
		uiLabel_path.text = string.Empty;
	}

	public void RefreshData(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			_gotoPath = path;
			string[] array = path.Split('/');
			if (array.Length >= 2)
			{
				uiLabel_type.text = array[0];
				uiLabel_path.text = array[1];
			}
		}
	}

	public void CB_Goto()
	{
		HelperGotoUI.Go(_gotoPath);
		if (!_isItemPage)
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__CloseTipItem>()?.Invoke();
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { "UIPop_ItemPage" });
	}

	public void RePosition_ItemPage()
	{
		_isItemPage = true;
		Transform transform = uiLabel_type.transform;
		transform.localPosition = new Vector3(-270f, transform.localPosition.y);
		Transform transform2 = uiObj_btnGoto.transform;
		transform2.localPosition = new Vector3(500f, transform2.localPosition.y);
	}
}
