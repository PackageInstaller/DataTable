using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_envDesc : MonoBehaviour
{
	public GameObject uiObj_buff;

	public GameObject uiObj_common;

	public UI2DSprite uiSprite_buff;

	public UILabel uiLabel_desc;

	public void RefreshData(string icon, string desc)
	{
		if (string.IsNullOrEmpty(icon))
		{
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_buff, in_enable: false);
			uiSprite_buff.sprite2D = null;
		}
		else
		{
			GLMisc.SetActive(uiObj_common, in_enable: false);
			GLMisc.SetActive(uiObj_buff, in_enable: true);
			uiSprite_buff.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Buff.GetSprite(icon);
		}
		uiLabel_desc.text = desc;
	}
}
