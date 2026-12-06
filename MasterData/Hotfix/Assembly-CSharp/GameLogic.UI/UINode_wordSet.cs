using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_wordSet : MonoBehaviour
{
	public static readonly string UI_LOCALIZE_KEY = "UI_LocalizeWord_";

	public UILabel uiLabel_title;

	public GameObject uiObj_switch;

	public GameObject uiObj_using;

	private string _key = string.Empty;

	public string Key => _key;

	public void CB_Switch()
	{
		Singleton<SignalManager>.Get().Find<Signal_Set_SwitchLanguage>()?.Invoke(_key);
	}

	public void RefreshData(string localizeKey)
	{
		_key = localizeKey;
		RefreshTitle();
	}

	public void RefreshState(bool inUsing)
	{
		GLMisc.SetActive(uiObj_switch, !inUsing);
		GLMisc.SetActive(uiObj_using, inUsing);
	}

	private void RefreshTitle()
	{
		uiLabel_title.text = Localization.Get(UI_LOCALIZE_KEY + _key);
	}
}
