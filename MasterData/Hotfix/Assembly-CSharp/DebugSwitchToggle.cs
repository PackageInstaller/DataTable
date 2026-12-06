using System;
using System.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public struct DebugSwitchToggle
{
	[HideInInspector]
	public EBCNKEFEGNE SwitcherName;

	[HideInInspector]
	public int Order;

	public bool Toggled;

	[HideInInspector]
	public bool IsCtored;

	[HideInInspector]
	public string OriginalName;

	private void GIDNNCFDGLB(EBCNKEFEGNE JEBDFNHMFLL)
	{
		switch (JEBDFNHMFLL)
		{
		case EBCNKEFEGNE.TutorialDebug:
			Toggled = GameSettingConfig.GetInt("SkipTutorialToggle") == 0;
			break;
		case EBCNKEFEGNE.EnablePoco:
			Toggled = true;
			break;
		case EBCNKEFEGNE.PCLoginTest:
		case EBCNKEFEGNE.ForceDownloadStatic:
		case EBCNKEFEGNE.EnableLog:
		case EBCNKEFEGNE.HoldBattleGMSetting:
		case EBCNKEFEGNE.UseUnlockFunction:
		case EBCNKEFEGNE.ShowGMButton:
		case EBCNKEFEGNE.EnableDormDebugUI:
		case EBCNKEFEGNE.ShowCommandGMButton:
		case EBCNKEFEGNE.LuaJump:
		case EBCNKEFEGNE.PauseOnAbnormalAlert:
			Toggled = PlayerPrefs.GetInt(OriginalName, 1) != 0;
			break;
		default:
			Toggled = PlayerPrefs.GetInt(OriginalName, 0) != 0;
			break;
		}
	}

	public Color JNAOEIEMMII()
	{
		if (!Toggled)
		{
			return Color.yellow;
		}
		return new Color(0f, 0.75f, 0f);
	}

	public string NFOHNMBCPAM()
	{
		FieldInfo field = SwitcherName.GetType().GetField(SwitcherName.ToString());
		if (field != null)
		{
			LabelTextAttribute customAttribute = field.GetCustomAttribute<LabelTextAttribute>();
			if (customAttribute == null)
			{
				return SwitcherName.ToString();
			}
			return customAttribute.Text;
		}
		return SwitcherName.ToString();
	}

	public DebugSwitchToggle(EBCNKEFEGNE ELMABDKPPDE)
	{
		SwitcherName = ELMABDKPPDE;
		Order = (int)ELMABDKPPDE;
		IsCtored = true;
		OriginalName = ELMABDKPPDE.ToString();
		Toggled = false;
		GIDNNCFDGLB(SwitcherName);
	}
}
