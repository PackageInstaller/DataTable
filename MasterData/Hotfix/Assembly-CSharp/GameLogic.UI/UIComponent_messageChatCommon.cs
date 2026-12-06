using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_messageChatCommon : UIComponentBase
{
	public GameObject uiObj_tip;

	public GameObject uiObj_end;

	public UILabel uiLabel_desc;

	public override void Reset()
	{
		uiLabel_desc.text = string.Empty;
	}

	public void RefreshData(MessageData_System messageData)
	{
		if (messageData != null)
		{
			if (!string.IsNullOrEmpty(messageData.context))
			{
				GLMisc.SetActive(uiObj_tip, in_enable: true);
				GLMisc.SetActive(uiObj_end, in_enable: false);
				uiLabel_desc.text = Localization.Get(messageData.context);
			}
			else
			{
				GLMisc.SetActive(uiObj_tip, in_enable: false);
				GLMisc.SetActive(uiObj_end, in_enable: true);
			}
		}
	}
}
