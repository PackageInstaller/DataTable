using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class FailGotoTip : MonoBehaviour
{
	public static readonly string ICON_FOLDER = "GotoIcon";

	public UILabel uiLabel_text;

	public GameObject uiObj_suggest;

	public GameObject uiObj_btnGo;

	public UITexture uiTexture_icon;

	private string _gotoStr = string.Empty;

	public void Init(string in_content)
	{
		if (!string.IsNullOrEmpty(in_content))
		{
			string[] array = in_content.Split('#');
			if (array.Length == 3)
			{
				uiObj_suggest.SetActive(array[0] == "1");
				uiLabel_text.text = Localization.Get(array[1]);
				uiTexture_icon.mainTexture = GLMisc.LoadUITexture(array[1], ICON_FOLDER);
				_gotoStr = array[2];
				uiObj_btnGo.SetActive(!string.IsNullOrEmpty(array[2]));
			}
		}
	}

	public void CB_go()
	{
	}
}
