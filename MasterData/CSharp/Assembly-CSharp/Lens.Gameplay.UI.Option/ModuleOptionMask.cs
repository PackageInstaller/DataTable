using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI.Option;

public class ModuleOptionMask : UIModule
{
	protected const string ANIMATION = "animation";

	protected Animation m_animation;

	private SettingItem_ChangeKey curItem;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
	}

	public override void Created()
	{
		EventAdapter<ESetItemEvent>.GetInstance().RegisterEvent(ESetItemEvent.StartChangeKey, OnStartChangeKey);
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.StartChangeKey, OnStartChangeKey);
	}

	private void OnStartChangeKey(ESetItemEvent e, VarList v)
	{
		Enter();
		SettingType settingType = (SettingType)v.GetObject(0);
		StartRebind(settingType);
	}

	private void StartRebind(SettingType settingType)
	{
		if (!SettingKeyMap.TryGet(settingType, out var info))
		{
			return;
		}
		SettingItem_ChangeKey setItem = GameSettingManager.GetSettingData(settingType) as SettingItem_ChangeKey;
		TDOptionData optionTD = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)settingType);
		curItem = setItem;
		string action = info.Action;
		int bindIndex = info.Index;
		InputAction action2 = InputManager.GetAction(action);
		string curPath = null;
		if (bindIndex >= 0 && bindIndex < action2.bindings.Count)
		{
			int index = bindIndex;
			curPath = action2.bindings.get_Item(index).effectivePath;
		}
		bool needEnable = false;
		if (action2.enabled)
		{
			needEnable = true;
			action2.Disable();
		}
		InputManager.StartRebind(action2, bindIndex, (int newIndex, InputActionRebindingExtensions.RebindingOperation operation) =>
		{
			if (newIndex == -1)
			{
				FinishRebind(setItem);
			}
			else
			{
				if (needEnable)
				{
					action2.Enable();
				}
				string effectivePath = action2.bindings.get_Item(newIndex).effectivePath;
				string keyEffectiveName = InputManager.GetKeyEffectiveName(action2, newIndex);
				TDKeyCode keyCodeTD = TDKeyCodeTable.GetKeyCodeTD(keyEffectiveName);
				if (keyCodeTD.canBeUsed == 1)
				{
					List<SettingType> list = new List<SettingType>();
					List<SettingType> list2 = new List<SettingType>();
					foreach (KeyValuePair<SettingType, SettingItemBase> item in GameSettingManager.Instance.AllSetting)
					{
						SettingItemBase value = item.Value;
						if (value is SettingItem_ChangeKey && value.settingType != settingType)
						{
							TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)value.settingType);
							if ((data.buttonbindid == 0 || data.buttonbindid != optionTD.buttonbindid) && SettingKeyMap.TryGet(item.Key, out var info2))
							{
								string action3 = info2.Action;
								int index2 = info2.Index;
								InputAction action4 = InputManager.GetAction(action3);
								if (action4 != null)
								{
									string keyEffectiveName2 = InputManager.GetKeyEffectiveName(action4, index2);
									if (keyEffectiveName == keyEffectiveName2)
									{
										list2.Add(item.Key);
									}
								}
							}
						}
					}
					list.Add(settingType);
					foreach (KeyValuePair<int, TDOptionData> item2 in TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetInstance())
					{
						int buttonbindid = item2.Value.buttonbindid;
						if (item2.Key != (int)settingType && buttonbindid != 0 && buttonbindid == optionTD.buttonbindid)
						{
							list.Add((SettingType)item2.Key);
						}
					}
					if (list2.Count > 0)
					{
						action2.RemoveBindingOverride(bindIndex);
						if (!string.IsNullOrEmpty(curPath))
						{
							action2.ApplyBindingOverride(bindIndex, curPath);
						}
						bool flag = true;
						string arg = "";
						foreach (SettingType item3 in list2)
						{
							TDOptionData data2 = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)item3);
							bool flag2 = data2.allowChange == 0;
							flag &= !flag2;
							if (flag2)
							{
								arg = data2.optionName.value;
								break;
							}
						}
						if (flag)
						{
							UIManager.Open<PageKeyboardOptionTip>(new KeyboardOptionTipParams
							{
								from = list,
								to = list2,
								onConfirmClose = () =>
								{
									FinishRebind(setItem);
								},
								onCancelClose = () =>
								{
									FinishRebind(setItem);
								}
							});
						}
						else
						{
							WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_unallowed_repetition", keyCodeTD.shortKey, arg));
							FinishRebind(setItem);
						}
					}
					else
					{
						foreach (SettingType item4 in list)
						{
							if (SettingKeyMap.TryGet(item4, out var info3))
							{
								if (TDOptionDataTable.isActive(TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)item4)) == 0)
								{
									continue;
								}
								string action5 = info3.Action;
								int index3 = info3.Index;
								SettingKeyMap.ApplyKeyboardBindingOverride(action5, index3, effectivePath);
							}
							GameSettingManager.RefreshUI(item4);
						}
						FinishRebind(setItem);
					}
				}
				else
				{
					action2.RemoveBindingOverride(bindIndex);
					if (!string.IsNullOrEmpty(curPath))
					{
						action2.ApplyBindingOverride(bindIndex, curPath);
					}
					if (keyEffectiveName != "escape")
					{
						WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_setting_keycode_none"));
					}
					FinishRebind(setItem);
				}
			}
		});
	}

	public void FinishRebind(SettingItemBase setItem = null)
	{
		GameSettingManager.keyDirty = true;
		setItem = setItem ?? curItem;
		setItem?.RefreshUI();
		AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		Exit();
	}

	public void ShowOrHide(bool isShow)
	{
		if (isShow)
		{
			m_timer.RemoveTimer("closeMask");
			gameObject?.SetActive(isShow);
			return;
		}
		m_animation.Play("anim_option_top_hide");
		m_timer.RemoveTimer("closeMask");
		m_timer.AddTimerOnce("closeMask", (float f) =>
		{
			if (gameObject != null)
			{
				gameObject.SetActive(isShow);
			}
		}, 0.165f);
	}

	public void Enter()
	{
		ShowOrHide(isShow: true);
	}

	public void Exit()
	{
		curItem = null;
		ShowOrHide(isShow: false);
	}

	public bool isEnable()
	{
		return gameObject.activeSelf;
	}
}
