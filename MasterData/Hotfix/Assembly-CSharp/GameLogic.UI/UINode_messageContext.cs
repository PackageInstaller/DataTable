using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_messageContext : MonoBehaviour
{
	private static readonly string PLAYER_NAME_SIGN = "{#PLAYERNAME}";

	public UILabel uiLabel_select;

	public UILabel uiLabel_unselect;

	public Animation _animation;

	private int _index = -1;

	private bool _active;

	public void OnDestroy()
	{
		_index = -1;
	}

	public void CB_Click()
	{
		if (_active)
		{
			_active = false;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshSelectData>()?.Invoke(null, init: false);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_SelectOption>()?.Invoke(Singleton<ShortMessageManager>.Get().StepId, MessageOptionType.Select, _index);
		}
	}

	public void RefreshInfo(MessageData_Select context, int index)
	{
		if (context != null)
		{
			_index = index;
			_active = true;
			string newValue = Singleton<PlayerManager>.Get().Master.Name;
			string text = Localization.Get(context.key);
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_BACKSLASH, "\\");
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_COMMA, ",");
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_QUOT, "\"");
			text = text.Replace(PLAYER_NAME_SIGN, newValue);
			uiLabel_select.text = text;
			uiLabel_unselect.text = text;
		}
	}

	public void PlayOpenAnim()
	{
		GLMisc.PlayAnimation(_animation.transform, "UIPop_MessageChat_BtnInst_Open");
	}

	public void PlayCloseAnim()
	{
		GLMisc.PlayAnimation(_animation.transform, "UIPop_MessageChat_BtnInst_Close");
	}
}
