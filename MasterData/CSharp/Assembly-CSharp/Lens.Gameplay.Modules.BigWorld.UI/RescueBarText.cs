using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Guide;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class RescueBarText : MonoBehaviour
{
	public TextMeshProUGUI m_LText;

	public TextMeshProUGUI m_RText;

	public GameObject m_MouseIcon;

	public GameObject m_KeyBoardIcon;

	public GameObject m_iconRoot;

	private string[] gamepadMainControlStrArray;

	private string[] keyboardMainControlStrArray;

	private bool isGamepad;

	public void FillText(bool isMainControl)
	{
		string text = ((!isMainControl) ? TDWordsTable.GetData("rescue_other_text").words.value : TDWordsTable.GetData("rescue_self_text").words.value);
		string[] array = text.Split("/");
		m_LText.text = array[0];
		m_RText.text = array[1];
		if (isMainControl)
		{
			m_MouseIcon.gameObject.SetActive(value: true);
			m_KeyBoardIcon.gameObject.SetActive(value: false);
		}
		else
		{
			m_MouseIcon.gameObject.SetActive(value: false);
			m_KeyBoardIcon.gameObject.SetActive(value: true);
		}
		m_MouseIcon.gameObject.SetActive(value: false);
		m_KeyBoardIcon.gameObject.SetActive(value: false);
		m_iconRoot.gameObject.SetActive(value: true);
		isGamepad = InputManager.IsEnableGamePad;
		string value3;
		if (isMainControl)
		{
			if (m_iconRoot != null && GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EMainAttack, out var value))
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_iconRoot, value, 5, m_iconRoot.transform as RectTransform, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
			}
			keyboardMainControlStrArray = array;
			string value2 = TDWordsTable.GetData("rescue_self_text_gamepad").words.value;
			gamepadMainControlStrArray = value2.Split("/");
			if (InputManager.IsEnableGamePad)
			{
				m_LText.text = gamepadMainControlStrArray[0];
				m_RText.text = gamepadMainControlStrArray[1];
			}
		}
		else if (m_iconRoot != null && GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EMainInteraction, out value3))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_iconRoot, value3, 5, m_iconRoot.transform as RectTransform, new Vector3(-11f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	public void UpdateControlScheme(bool isMainControl)
	{
		if (isMainControl && InputManager.IsEnableGamePad != isGamepad)
		{
			isGamepad = InputManager.IsEnableGamePad;
			if (isGamepad)
			{
				m_LText.text = gamepadMainControlStrArray[0];
				m_RText.text = gamepadMainControlStrArray[1];
			}
			else
			{
				m_LText.text = keyboardMainControlStrArray[0];
				m_RText.text = keyboardMainControlStrArray[1];
			}
		}
	}

	public void OnClear(bool isMainControl)
	{
		EInputKeyType key = (isMainControl ? EInputKeyType.EMainAttack : EInputKeyType.EMainInteraction);
		if (m_iconRoot != null && GuideConst.InputKey2ActionMap.TryGetValue(key, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)m_iconRoot, value, LuaCallMode.Self);
		}
	}
}
