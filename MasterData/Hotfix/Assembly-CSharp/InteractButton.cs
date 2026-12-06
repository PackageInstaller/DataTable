using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class InteractButton : ButtonBase
{
	public GameObject uiObj_none;

	public GameObject uiObj_dialog;

	public GameObject uiObj_trigger;

	public GameObject[] arrObj_effect;

	private void Awake()
	{
		GLMisc.SetActive(uiObj_none, in_enable: true);
		GLMisc.SetActive(uiObj_dialog, in_enable: false);
		GLMisc.SetActive(uiObj_trigger, in_enable: false);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
	}

	protected override void DoClick(bool isPressed)
	{
		Singleton<SignalManager>.Get().Find<Signal_Explore__exploreButtonClick>()?.Invoke();
	}

	public override void Show(bool enabled, bool withAnim)
	{
		base.Show(enabled, withAnim);
		if (arrObj_effect == null)
		{
			return;
		}
		for (int i = 0; i < arrObj_effect.Length; i++)
		{
			if (enabled)
			{
				Misc.SetLayer(arrObj_effect[i], 8);
			}
			else
			{
				Misc.SetLayer(arrObj_effect[i], 31);
			}
		}
	}

	private void sig_Combat__CommonUseMessage(int msgType, int msgId, string msgStr)
	{
		if (msgType != 5 || msgStr.IsNullOrEmpty())
		{
			return;
		}
		string[] array = msgStr.Split('|');
		if (array.Length == 2)
		{
			if (msgStr.Contains("true"))
			{
				int num = array[1].ToInt();
				GLMisc.SetActive(uiObj_none, in_enable: false);
				GLMisc.SetActive(uiObj_dialog, num == 1);
				GLMisc.SetActive(uiObj_trigger, num == 2);
			}
			else
			{
				GLMisc.SetActive(uiObj_none, in_enable: true);
				GLMisc.SetActive(uiObj_dialog, in_enable: false);
				GLMisc.SetActive(uiObj_trigger, in_enable: false);
			}
		}
	}
}
