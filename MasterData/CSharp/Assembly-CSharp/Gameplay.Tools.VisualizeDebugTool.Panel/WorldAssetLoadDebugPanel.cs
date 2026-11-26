using System.Collections.Generic;
using Azur.Gameplay.AssetLoadTest;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class WorldAssetLoadDebugPanel : MonoBehaviour
{
	public LDropDown m_PresetDropDown;

	public LButton m_TestButton;

	public LDropDown m_LoadEntityPresetDropDown;

	public LButton m_LoadEntityTestButton;

	public InputField m_ParallelCountInputField;

	public void Awake()
	{
		if ((bool)m_PresetDropDown)
		{
			m_PresetDropDown.options = new List<Dropdown.OptionData>
			{
				new Dropdown.OptionData("Test"),
				new Dropdown.OptionData("Asset_BRG"),
				new Dropdown.OptionData("Asset_Character"),
				new Dropdown.OptionData("Asset_Character_AnimatorTimeline"),
				new Dropdown.OptionData("Asset_Character_Prefab"),
				new Dropdown.OptionData("Asset_Config_Battle"),
				new Dropdown.OptionData("Asset_Config_PlayableConfig"),
				new Dropdown.OptionData("Asset_Config_World"),
				new Dropdown.OptionData("Asset_Effect_Battle"),
				new Dropdown.OptionData("Asset_Effect_World"),
				new Dropdown.OptionData("Asset_FieldItem_World"),
				new Dropdown.OptionData("Asset_Program"),
				new Dropdown.OptionData("Asset_Scene_Mobile_CommonResource"),
				new Dropdown.OptionData("Asset_Scene_Mobile_StreamingScene"),
				new Dropdown.OptionData("Asset_UI_Pages"),
				new Dropdown.OptionData("Asset_UI_Texture")
			};
		}
		if ((bool)m_TestButton)
		{
			m_TestButton.onClick.AddListener(OnClickApplyButton);
		}
		if ((bool)m_LoadEntityPresetDropDown)
		{
			m_LoadEntityPresetDropDown.options = new List<Dropdown.OptionData>
			{
				new Dropdown.OptionData("Entity_LoadMonster"),
				new Dropdown.OptionData("Entity_LoadMonster10"),
				new Dropdown.OptionData("Entity_LoadMonster100"),
				new Dropdown.OptionData("Entity_LoadWorldItem"),
				new Dropdown.OptionData("Entity_LoadNPC"),
				new Dropdown.OptionData("Entity_LoadAll")
			};
		}
		if ((bool)m_LoadEntityTestButton)
		{
			m_LoadEntityTestButton.onClick.AddListener(OnClickDoLoadEntityTestButton);
		}
		m_ParallelCountInputField.text = LoadTestCore.Runtime.ParallelCount.ToString();
		m_ParallelCountInputField.onValueChanged.AddListener(OnParallelCountInputFieldValueChanged);
	}

	private void OnClickApplyButton()
	{
		string text = m_PresetDropDown.options.get_Item(m_PresetDropDown.value).text;
		Debug.LogError("OnClickApplyButton:" + text);
		LoadTestCore.DoLoadTestByPreset(text);
	}

	private void OnClickDoLoadEntityTestButton()
	{
		string text = m_LoadEntityPresetDropDown.options.get_Item(m_LoadEntityPresetDropDown.value).text;
		Debug.LogError("OnClickDoLoadEntityTestButton:" + text);
		LoadTestCore.LoadEntityTestCore.StartTest(text);
	}

	private void OnParallelCountInputFieldValueChanged(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			int.TryParse(value, out var result);
			if (result < 1)
			{
				m_ParallelCountInputField.text = LoadTestCore.Runtime.ParallelCount.ToString();
			}
			else
			{
				LoadTestCore.Runtime.SetParallelCount(result);
			}
		}
	}
}
