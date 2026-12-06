using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_message : MonoBehaviour
{
	public UILabel uiLabel_title;

	private GameData_CharacterSMS _message;

	public void OnDestroy()
	{
		_message = null;
	}

	public void CB_Click()
	{
		if (_message != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Message_ReadDaily>()?.Invoke(_message.ID);
		}
	}

	public void RefreshInfo(GameData_CharacterSMS messageData)
	{
		_message = messageData;
		if (_message != null)
		{
			uiLabel_title.text = _message.title;
		}
		else
		{
			uiLabel_title.text = string.Empty;
		}
	}
}
