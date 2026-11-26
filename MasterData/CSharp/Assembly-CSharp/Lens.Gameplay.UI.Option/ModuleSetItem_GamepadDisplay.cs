using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_GamepadDisplay : ModuleSetItemBase
{
	protected const string IMG_PAD = "img_pad";

	protected const string ACTIVE_UPPER_DPAD = "active_upper_dpad";

	protected const string ACTIVE_LOWER_DPAD = "active_lower_dpad";

	protected const string TXT_BUTTON_NORTH = "txt_button_north";

	protected const string TXT_BUTTON_WEST = "txt_button_west";

	protected const string TXT_BUTTON_EAST = "txt_button_east";

	protected const string TXT_BUTTON_SOUTH = "txt_button_south";

	protected const string TXT_RB = "txt_rb";

	protected const string TXT_RT = "txt_rt";

	protected const string TXT_LB = "txt_lb";

	protected const string TXT_LT = "txt_lt";

	protected const string TXT_DPAD_L_UPPER = "txt_dpad_l_upper";

	protected const string TXT_DPAD_L_LOWER = "txt_dpad_l_lower";

	protected const string LIST_COMPOSITE = "list_composite";

	protected LRawImageBinderWrap<string> m_imgPad;

	protected GameObjectBinderWrapBool m_activeUpperDpad;

	protected GameObjectBinderWrapBool m_activeLowerDpad;

	protected LTextMeshProUGUIBinderWrap<string> m_txtButtonNorth;

	protected LTextMeshProUGUIBinderWrap<string> m_txtButtonWest;

	protected LTextMeshProUGUIBinderWrap<string> m_txtButtonEast;

	protected LTextMeshProUGUIBinderWrap<string> m_txtButtonSouth;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRb;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLb;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDpadLUpper;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDpadLLower;

	protected LListBinderModuleWrap<CellGamepadDisplayKey> m_listComposite;

	private static readonly Dictionary<SettingType, string> s_descBySetting = new Dictionary<SettingType, string>
	{
		{
			SettingType.PadAttack,
			"ui_option_pad_desc_attack"
		},
		{
			SettingType.PadSkill,
			"ui_option_pad_desc_skill"
		},
		{
			SettingType.PadUltimateSkill,
			"ui_option_pad_desc_ultimateskill"
		},
		{
			SettingType.PadPetSkill,
			"ui_option_pad_desc_petskill"
		},
		{
			SettingType.PadJump,
			"ui_option_pad_desc_jump"
		},
		{
			SettingType.PadCountermeasures,
			"ui_option_pad_desc_counter"
		},
		{
			SettingType.PadDodge2,
			"ui_option_pad_desc_dodge"
		}
	};

	private static readonly Dictionary<EInputKeyType, string> s_descByKeyType = new Dictionary<EInputKeyType, string>
	{
		{
			EInputKeyType.EMainHideShowPet,
			"ui_option_pad_desc_pethideshow"
		},
		{
			EInputKeyType.EMainCallMount,
			"ui_option_pad_desc_petride"
		},
		{
			EInputKeyType.EMainPetCatch,
			"ui_option_pad_desc_petcatch"
		},
		{
			EInputKeyType.EMainPetSkillRoulette,
			"ui_option_pad_desc_petpuzzle"
		},
		{
			EInputKeyType.EMainCameraZoom,
			"ui_option_pad_desc_camerazoom"
		}
	};

	private static readonly List<EInputKeyType> s_displayComposites = new List<EInputKeyType>
	{
		EInputKeyType.EMainHideShowPet,
		EInputKeyType.EMainCallMount,
		EInputKeyType.EMainPetCatch,
		EInputKeyType.EMainPetSkillRoulette,
		EInputKeyType.EMainCameraZoom
	};

	private static readonly Dictionary<EInputKeyType, string> s_compositesKey2 = new Dictionary<EInputKeyType, string> { 
	{
		EInputKeyType.EMainCameraZoom,
		"RS/UpDown"
	} };

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPad = new LRawImageBinderWrap<string>("img_pad", bind);
		m_activeUpperDpad = new GameObjectBinderWrapBool("active_upper_dpad", bind);
		m_activeLowerDpad = new GameObjectBinderWrapBool("active_lower_dpad", bind);
		m_txtButtonNorth = new LTextMeshProUGUIBinderWrap<string>("txt_button_north", bind);
		m_txtButtonWest = new LTextMeshProUGUIBinderWrap<string>("txt_button_west", bind);
		m_txtButtonEast = new LTextMeshProUGUIBinderWrap<string>("txt_button_east", bind);
		m_txtButtonSouth = new LTextMeshProUGUIBinderWrap<string>("txt_button_south", bind);
		m_txtRb = new LTextMeshProUGUIBinderWrap<string>("txt_rb", bind);
		m_txtRt = new LTextMeshProUGUIBinderWrap<string>("txt_rt", bind);
		m_txtLb = new LTextMeshProUGUIBinderWrap<string>("txt_lb", bind);
		m_txtLt = new LTextMeshProUGUIBinderWrap<string>("txt_lt", bind);
		m_txtDpadLUpper = new LTextMeshProUGUIBinderWrap<string>("txt_dpad_l_upper", bind);
		m_txtDpadLLower = new LTextMeshProUGUIBinderWrap<string>("txt_dpad_l_lower", bind);
		m_listComposite = new LListBinderModuleWrap<CellGamepadDisplayKey>("list_composite", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listComposite.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_listComposite.SetOnAddAction(OnCompositeAdd);
		m_listComposite.SetOnDeleteAction(OnCompositeDelete);
	}

	public override void InitShow()
	{
	}

	public override void RefreshShow()
	{
		if (InputManager.IsPsStyleGamepadPrompt())
		{
			m_activeLowerDpad.Value = false;
			m_activeUpperDpad.Value = true;
		}
		else
		{
			m_activeUpperDpad.Value = false;
			m_activeLowerDpad.Value = true;
		}
		m_imgPad.Value = InputManager.GetCurrentPadDisplayImagePath();
		HandlePadKeyDesc();
		m_listComposite.Count = s_displayComposites.Count;
	}

	private void HandlePadKeyDesc()
	{
		foreach (KeyValuePair<SettingType, SettingType> item in SettingKeyMap.GamepadKeyMap)
		{
			if (GameSettingManager.GetSettingData(item.Key) == null || !SettingKeyMap.TryGet(item.Value, out var info))
			{
				continue;
			}
			InputAction action = InputManager.GetAction(info.Action);
			if (action == null)
			{
				continue;
			}
			List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(action);
			if (bindingsForCurrentScheme.Count > 0)
			{
				string text = bindingsForCurrentScheme.get_Item(0).ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
				if (InputManager.GamepadAssetsConfigInstance.KeyRedirect.TryGetValue(text, out var value))
				{
					text = value;
				}
				string value2 = null;
				if (s_descBySetting.TryGetValue(item.Key, out var value3))
				{
					value2 = GetText(value3);
				}
				switch (text)
				{
				case "X":
					m_txtButtonWest.Value = value2;
					break;
				case "Y":
					m_txtButtonNorth.Value = value2;
					break;
				case "A":
					m_txtButtonSouth.Value = value2;
					break;
				case "B":
					m_txtButtonEast.Value = value2;
					break;
				case "RB":
					m_txtRb.Value = value2;
					break;
				case "RT":
					m_txtRt.Value = value2;
					break;
				case "LB":
					m_txtLb.Value = value2;
					break;
				case "LT":
					m_txtLt.Value = value2;
					break;
				case "D-Pad/Left":
					m_txtDpadLLower.Value = value2;
					m_txtDpadLUpper.Value = value2;
					break;
				}
			}
		}
	}

	private string GetText(string textKey)
	{
		TDWords data = TDWordsTable.GetData(textKey);
		if (!(data != null))
		{
			return textKey;
		}
		return data.words?.value;
	}

	private void OnCompositeAdd(GameObject go, int index, bool isReload, CellGamepadDisplayKey cell)
	{
		if (index < s_displayComposites.Count && GuideConst.InputKey2ActionMap.TryGetValue(s_displayComposites.get_Item(index), out var value))
		{
			string spKeyImg = null;
			if (s_compositesKey2.TryGetValue(s_displayComposites.get_Item(index), out var value2))
			{
				spKeyImg = value2;
			}
			string desc = null;
			if (s_descByKeyType.TryGetValue(s_displayComposites.get_Item(index), out var value3))
			{
				desc = GetText(value3);
			}
			cell.SetData(value, desc, null, spKeyImg);
		}
	}

	private void OnCompositeDelete(GameObject go, int index, bool isReload, CellGamepadDisplayKey cell)
	{
	}

	public override bool IsGamepadSelectable()
	{
		return true;
	}

	public override bool IsSelectedEffectNeeded()
	{
		return false;
	}
}
