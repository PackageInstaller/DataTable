using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_Buddy : DynamicList_Scale
{
	public enum BuddyListType
	{
		Growup
	}

	private GrowupModel _model;

	private List<GameData_CharacterPlayer> _listBuddy;

	private static readonly float START_OFFSET_X = -240f;

	private BuddyListType _type;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		if (_model != null)
		{
			_model.SortData();
			_listBuddy = _model.GetBuddyList();
			InitList(_listBuddy.Count);
			SetDefalutSelectItem();
			ResetOtherItemPos();
		}
	}

	public void SetBuddyListType(BuddyListType type)
	{
		_type = type;
	}

	public void ResetDList()
	{
		ResetList();
		SetDefalutSelectItem();
		ResetOtherItemPos();
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		GameData_CharacterPlayer gameData_CharacterPlayer = _model.GetBuddyData(_model.Current);
		if (gameData_CharacterPlayer == null && _listBuddy.Count > 0)
		{
			gameData_CharacterPlayer = _model.GetBuddyDataByIndex(0);
			if (gameData_CharacterPlayer != null)
			{
				_model.SwitchBuddy(gameData_CharacterPlayer.ID);
			}
			else
			{
				_model.SwitchBuddy(0);
			}
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(gameData_CharacterPlayer);
		}
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_buddy uIComponent_buddy = gameObject.GetComponent<UIComponent_buddy>();
			if (uIComponent_buddy == null)
			{
				uIComponent_buddy = gameObject.AddComponent<UIComponent_buddy>();
			}
			GameData_CharacterPlayer data = null;
			int num = startData + i;
			if (num >= 0 && num < _listBuddy.Count)
			{
				data = _listBuddy.get_Item(startData + i);
			}
			if (data != null)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				RefreshRedPoint(uIComponent_buddy, data);
				Buddy buddy = _model.GetOptionBuddy(data.ID);
				if (buddy == null)
				{
					buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(data.ID);
				}
				if (buddy != null)
				{
					uIComponent_buddy.RefreshData(buddy, (UIComponent_buddy c) =>
					{
						if (GetDataIndex(c.gameObject) > -1)
						{
							_model.SwitchBuddy(data.ID);
							GameData_CharacterPlayer buddyData = _model.GetBuddyData(_model.Current);
							for (int j = 0; j < componentPool.Count; j++)
							{
								UIComponent_buddy uiComp = componentPool.get_Item(j).GetComponent<UIComponent_buddy>();
								int dataIndex = GetDataIndex(componentPool.get_Item(j));
								GameData_CharacterPlayer buddyDataByIndex = _model.GetBuddyDataByIndex(dataIndex);
								if (buddyDataByIndex != null)
								{
									if (buddyDataByIndex.ID == buddyData.ID)
									{
										AutoRectifyMove(dataIndex, () =>
										{
											uiComp.RefreshSelect(select: true);
											SetSelectItem(uiComp.gameObject);
											ResetOtherItemPos();
										});
										Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(buddyDataByIndex);
									}
									else
									{
										uiComp.RefreshSelect(select: false);
									}
								}
								else
								{
									uiComp.RefreshSelect(select: false);
								}
							}
							GLMisc.PlayCharacterVoice(data.ID, CharacterVoiceType.GrowUpSelect);
						}
					});
				}
				else
				{
					uIComponent_buddy.RefreshData(data, (UIComponent_buddy c) =>
					{
						if (GetDataIndex(c.gameObject) > -1)
						{
							_model.SwitchBuddy(data.ID);
							GameData_CharacterPlayer buddyData = _model.GetBuddyData(_model.Current);
							for (int j = 0; j < componentPool.Count; j++)
							{
								UIComponent_buddy uiComp = componentPool.get_Item(j).GetComponent<UIComponent_buddy>();
								int dataIndex = GetDataIndex(componentPool.get_Item(j));
								GameData_CharacterPlayer indexData = _model.GetBuddyDataByIndex(dataIndex);
								if (indexData != null)
								{
									if (indexData.ID == buddyData.ID)
									{
										AutoRectifyMove(dataIndex, () =>
										{
											uiComp.RefreshSelect(select: true);
											SetSelectItem(uiComp.gameObject);
											ResetOtherItemPos();
											Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(indexData);
										});
									}
									else
									{
										uiComp.RefreshSelect(select: false);
									}
								}
								else
								{
									uiComp.RefreshSelect(select: false);
								}
							}
						}
					});
				}
				if (gameData_CharacterPlayer != null)
				{
					if (data.ID == gameData_CharacterPlayer.ID)
					{
						uIComponent_buddy.RefreshSelect(select: true);
					}
					else
					{
						uIComponent_buddy.RefreshSelect(select: false);
					}
				}
				else
				{
					uIComponent_buddy.RefreshSelect(select: false);
				}
			}
			else
			{
				GLMisc.SetActive(uIComponent_buddy, in_enable: false);
				uIComponent_buddy.RefreshData(null);
			}
		}
	}

	private void SetDefalutSelectItem()
	{
		GameData_CharacterPlayer buddyData = _model.GetBuddyData(_model.Current);
		if (buddyData == null && _model.GetBuddyList().Count > 0)
		{
			buddyData = _model.GetBuddyDataByIndex(0);
			_model.Current = buddyData.ID;
		}
		List<GameData_CharacterPlayer> buddyList = _model.GetBuddyList();
		if (buddyList == null)
		{
			return;
		}
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == _model.Current)
			{
				AutoRectifyMove(i, () =>
				{
					Invoke("ReposeComp", 0.02f);
				});
				break;
			}
		}
	}

	private void ReposeComp()
	{
		GameObject selectItem = null;
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_buddy component = componentPool.get_Item(i).GetComponent<UIComponent_buddy>();
			if (component != null && component.ID == _model.Current)
			{
				selectItem = componentPool.get_Item(i);
				break;
			}
		}
		SetSelectItem(selectItem);
		ResetOtherItemPos();
	}

	private void RefreshRedPoint(UIComponent_buddy comp, GameData_CharacterPlayer data)
	{
		if (comp != null && _type == BuddyListType.Growup)
		{
			int iD = data.ID;
			bool flag = Singleton<RedManager>.Get().CheckCharacterRed(iD);
			bool flag2 = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Train);
			flag &= flag2;
			GLMisc.SetRedPoint(comp.trans_scale, flag, -30, 190);
		}
	}

	private void AutoRectifyMove(int index, Action finish)
	{
		if (uiPanel.GetViewSize().x < columnSpace)
		{
			finish?.Invoke();
			return;
		}
		Vector3 pos = uiPanel.gameObject.transform.localPosition;
		float duration = 0.3f;
		float distance = 0f;
		float num = uiPanel.GetViewSize().x / 2f;
		float num2 = START_OFFSET_X + columnSpace * (float)index - uiPanel.clipOffset.x + columnSpace;
		if (num2 < num)
		{
			distance = Mathf.Min(num - num2, uiPanel.clipOffset.x);
		}
		else
		{
			distance = Mathf.Max(num - num2, (0f - columnSpace) * (float)Count - MOVE_LENGTH + uiPanel.GetViewSize().x + uiPanel.clipOffset.x - START_OFFSET_X);
		}
		if (distance == 0f)
		{
			finish?.Invoke();
			return;
		}
		float oriPosX = pos.x;
		GameTimer.CreateOnce(name, duration, (float past, float delta) =>
		{
			if (uiPanel == null)
			{
				GameTimer.ClearOnce(name, ignoreAction: true);
			}
			else
			{
				float num3 = delta / duration * distance;
				pos = uiPanel.gameObject.transform.localPosition;
				pos.x += num3;
				uiPanel.gameObject.transform.localPosition = pos;
				Vector2 clipOffset = uiPanel.clipOffset;
				clipOffset.x -= num3;
				uiPanel.clipOffset = clipOffset;
			}
		}, () =>
		{
			if (uiPanel != null)
			{
				pos = uiPanel.gameObject.transform.localPosition;
				pos.x = oriPosX + distance;
				uiPanel.gameObject.transform.localPosition = pos;
				Vector2 clipOffset = uiPanel.clipOffset;
				clipOffset.x = 0f - (oriPosX + distance);
				uiPanel.clipOffset = clipOffset;
				finish?.Invoke();
			}
		});
	}
}
