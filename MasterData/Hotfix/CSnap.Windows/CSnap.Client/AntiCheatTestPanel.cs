using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class AntiCheatTestPanel : APanelController
{
	private MonoAntiCheatTestPanel monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
		LevelUtils.ChecKWorldValid(MonoSingleton<UIViewManager>.Instance.GetWorld());
	}

	protected override void OnHide()
	{
	}

	private void OnBtnCheatAbilityCdClick()
	{
	}

	private void OnBtnCheatTimerClick()
	{
	}

	private void OnBtnCheatWeaponClick()
	{
	}

	private void OnBtnCheatWeaponClipClick()
	{
	}

	private void OnBtnAntiCheatAllClick()
	{
	}

	private void OnBtnAntiCheatWeaponClick()
	{
	}

	private void OnBtnAntiCheatTransformClick()
	{
	}

	private void OnBtnAntiCheatTimerClick()
	{
	}

	private void OnBtnAntiCheatKillClick()
	{
	}

	private void OnClickAntiCheat(AntiCheatSwitchSingletonComponent antiCheatSwitchSingletonComponent, EAntiCheatSwitchType type)
	{
		antiCheatSwitchSingletonComponent.SwitchList.set_Item((int)type, !antiCheatSwitchSingletonComponent.SwitchList.get_Item((int)type));
		SendGm((int)type, antiCheatSwitchSingletonComponent.SwitchList.get_Item((int)type));
	}

	private void RefreshColor(UIButton button, bool flag)
	{
		if (flag)
		{
			button.GetComponent<Image>().color = Color.yellow;
		}
		else
		{
			button.GetComponent<Image>().color = Color.white;
		}
	}

	private void SendGm(int type, bool isOn)
	{
		InGameGmPanelController.SendGMCommand(InGameGmPanelController.BuildCommandString(new Command
		{
			name = "SetServerAntiCheat",
			paramList = new List<string>
			{
				type.ToString(),
				(isOn ? 1 : 0).ToString()
			}
		}));
	}

	private void LogBtnEvent(string btn, bool set, bool isOn)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAntiCheatTestPanel>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCheatAbilityCd.onClick.AddListener(OnBtnCheatAbilityCdClick);
		monoData.btnCheatTimer.onClick.AddListener(OnBtnCheatTimerClick);
		monoData.btnCheatWeapon.onClick.AddListener(OnBtnCheatWeaponClick);
		monoData.btnCheatWeaponClip.onClick.AddListener(OnBtnCheatWeaponClipClick);
		monoData.btnAntiCheatAll.onClick.AddListener(OnBtnAntiCheatAllClick);
		monoData.btnAntiCheatWeapon.onClick.AddListener(OnBtnAntiCheatWeaponClick);
		monoData.btnAntiCheatTransform.onClick.AddListener(OnBtnAntiCheatTransformClick);
		monoData.btnAntiCheatTimer.onClick.AddListener(OnBtnAntiCheatTimerClick);
		monoData.btnAntiCheatKill.onClick.AddListener(OnBtnAntiCheatKillClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCheatAbilityCd.onClick.RemoveListener(OnBtnCheatAbilityCdClick);
		monoData.btnCheatTimer.onClick.RemoveListener(OnBtnCheatTimerClick);
		monoData.btnCheatWeapon.onClick.RemoveListener(OnBtnCheatWeaponClick);
		monoData.btnCheatWeaponClip.onClick.RemoveListener(OnBtnCheatWeaponClipClick);
		monoData.btnAntiCheatAll.onClick.RemoveListener(OnBtnAntiCheatAllClick);
		monoData.btnAntiCheatWeapon.onClick.RemoveListener(OnBtnAntiCheatWeaponClick);
		monoData.btnAntiCheatTimer.onClick.RemoveListener(OnBtnAntiCheatTimerClick);
		monoData.btnAntiCheatKill.onClick.RemoveListener(OnBtnAntiCheatKillClick);
	}
}
