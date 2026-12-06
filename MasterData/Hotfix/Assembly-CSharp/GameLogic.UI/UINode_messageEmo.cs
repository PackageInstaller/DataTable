using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_messageEmo : MonoBehaviour
{
	private static readonly string EMO_PATH = "Message/Emo";

	public UITexture uiTexture_emo;

	public Animation _animation;

	private int _index = -1;

	public void OnDestroy()
	{
		_index = -1;
	}

	public void CB_Click()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshSelectData>()?.Invoke(null, init: false);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_SelectOption>()?.Invoke(Singleton<ShortMessageManager>.Get().StepId, MessageOptionType.Select, _index);
	}

	public void RefreshInfo(MessageData_Select context, int index)
	{
		if (context != null)
		{
			_index = index;
			uiTexture_emo.mainTexture = GLMisc.LoadUITexture(context.key, EMO_PATH);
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
