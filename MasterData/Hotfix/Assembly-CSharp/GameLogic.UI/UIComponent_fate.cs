using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_fate : UIComponentBase
{
	private static readonly Color INACTIVABLE_COLOR = GLMisc.Color(255, 255, 255);

	private static readonly Color ACTIVABLE_COLOR = GLMisc.Color(255, 133, 96);

	[Header("未激活")]
	public GameObject uiObj_inactive;

	public UILabel uiLabel_attrInactive;

	public UILabel uiLabel_rateInactive;

	public UI2DSprite uiSprite_rewardIcon;

	public UILabel uiLabel_rewardCount;

	public UILabel uiLabel_nameInactive;

	[Header("可激活")]
	public GameObject uiObj_reach;

	public UILabel uiLabel_attrReach;

	public UILabel uiLabel_rateReach;

	public UILabel uiLabel_nameReach;

	[Header("已激活")]
	public GameObject uiObj_active;

	public UILabel uiLabel_attrActive;

	public UILabel uiLabel_rateActive;

	public UILabel uiLabel_nameActive;

	[Header("角色")]
	public UIComponent_buddySquare[] arrComponent_buddy = new UIComponent_buddySquare[4];

	public UIGrid[] arrGrid_line = new UIGrid[2];

	[Header("标签")]
	public GameObject uiObj_tagInactive;

	public GameObject uiObj_tagActivable;

	public GameObject uiObj_tagPromotable;

	public GameObject uiObj_tagMax;

	[Header("下级属性")]
	public GameObject uiObj_nextAttr;

	public UILabel uiLabel_nextAttrText;

	public UILabel uiLabel_nextAttr;

	private EFateState _state;

	private CompFate _data;

	private Action<int> _onClick;

	public int ID
	{
		get
		{
			if (_data == null)
			{
				return 0;
			}
			return _data.ID;
		}
	}

	public override void Reset()
	{
		_data = null;
		_onClick = null;
	}

	public void CB_Unlock()
	{
		if ((_state == EFateState.Activable || _state == EFateState.Prmotable) && _onClick != null)
		{
			_onClick(ID);
		}
	}

	public void RefreshData(CompFate data, Action<int> onClick)
	{
		if (data == null)
		{
			return;
		}
		_data = data;
		_onClick = onClick;
		for (int i = 0; i < arrComponent_buddy.Length; i++)
		{
			if (i < _data.listBuddy.Count)
			{
				GLMisc.SetActive(arrComponent_buddy[i].gameObject, in_enable: true);
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_data.listBuddy.get_Item(i));
				if (buddy == null)
				{
					buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(_data.listBuddy.get_Item(i));
					arrComponent_buddy[i].RefreshData(buddy, (Buddy b) =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
						HelperGotoUI.Go(10 + ";64");
					});
					arrComponent_buddy[i].RefreshGray(isGray: true, enableCollider: true);
				}
				else
				{
					arrComponent_buddy[i].RefreshData(buddy);
					arrComponent_buddy[i].RefreshGray(isGray: false, enableCollider: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrComponent_buddy[i].gameObject, in_enable: false);
			}
		}
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(_data.itemId);
		if (data2 != null)
		{
			uiSprite_rewardIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon);
		}
		uiLabel_rewardCount.text = "x" + _data.itemCount;
		for (int num = 0; num < arrGrid_line.Length; num++)
		{
			arrGrid_line[num].Reposition();
		}
		RefreshAttr();
		RefreshState();
	}

	public void RefreshAttr()
	{
		if (_data != null)
		{
			int attrType = _data.attrType;
			int in_value = ((_data.stage > 0) ? (_data.factor * (_data.stage - 1) + _data.attrVal) : _data.attrVal);
			uiLabel_nameInactive.text = _data.name;
			uiLabel_nameReach.text = _data.name;
			uiLabel_nameActive.text = _data.name;
			string text = _data.stage.ToString();
			uiLabel_rateInactive.text = text;
			uiLabel_rateReach.text = text;
			uiLabel_rateActive.text = text;
			string text2 = GLMisc.GetAttributeKeyText(attrType) + " " + GLMisc.GetAttributeValueText(attrType, in_value);
			uiLabel_attrActive.text = text2;
			uiLabel_attrReach.text = text2;
			uiLabel_attrInactive.text = text2;
			if (_data.stage >= FateSystem.MAX_STAGE || _data.stage <= 0)
			{
				GLMisc.SetActive(uiObj_nextAttr, in_enable: false);
				uiLabel_nextAttr.text = "--";
				return;
			}
			GLMisc.SetActive(uiObj_nextAttr, in_enable: true);
			int num = _data.stage + 1;
			int in_value2 = _data.factor * (num - 1) + _data.attrVal;
			string text3 = GLMisc.GetAttributeKeyText(attrType) + " " + GLMisc.GetAttributeValueText(attrType, in_value2);
			uiLabel_nextAttr.text = text3;
		}
	}

	public void RefreshState()
	{
		if (_data == null)
		{
			return;
		}
		int currentStage = GetCurrentStage();
		if (_data.stage <= 0)
		{
			if (currentStage > 0)
			{
				SetState(EFateState.Activable);
			}
			else
			{
				SetState(EFateState.Inactive);
			}
		}
		else if (_data.stage >= FateSystem.MAX_STAGE)
		{
			SetState(EFateState.Max);
		}
		else if (currentStage > _data.stage)
		{
			SetState(EFateState.Prmotable);
		}
		else
		{
			SetState(EFateState.Active);
		}
	}

	private void SetState(EFateState state)
	{
		_state = state;
		switch (state)
		{
		case EFateState.Inactive:
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
			GLMisc.SetActive(uiObj_reach, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_tagInactive, in_enable: true);
			GLMisc.SetActive(uiObj_tagActivable, in_enable: false);
			GLMisc.SetActive(uiObj_tagPromotable, in_enable: false);
			GLMisc.SetActive(uiObj_tagMax, in_enable: false);
			uiLabel_nextAttrText.color = INACTIVABLE_COLOR;
			uiLabel_nextAttr.color = INACTIVABLE_COLOR;
			break;
		case EFateState.Activable:
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_reach, in_enable: true);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_tagInactive, in_enable: false);
			GLMisc.SetActive(uiObj_tagActivable, in_enable: true);
			GLMisc.SetActive(uiObj_tagPromotable, in_enable: false);
			GLMisc.SetActive(uiObj_tagMax, in_enable: false);
			uiLabel_nextAttrText.color = ACTIVABLE_COLOR;
			uiLabel_nextAttr.color = ACTIVABLE_COLOR;
			break;
		case EFateState.Active:
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_reach, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_tagInactive, in_enable: false);
			GLMisc.SetActive(uiObj_tagActivable, in_enable: false);
			GLMisc.SetActive(uiObj_tagPromotable, in_enable: false);
			GLMisc.SetActive(uiObj_tagMax, in_enable: false);
			uiLabel_nextAttrText.color = INACTIVABLE_COLOR;
			uiLabel_nextAttr.color = INACTIVABLE_COLOR;
			break;
		case EFateState.Prmotable:
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_reach, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_tagInactive, in_enable: false);
			GLMisc.SetActive(uiObj_tagActivable, in_enable: false);
			GLMisc.SetActive(uiObj_tagPromotable, in_enable: true);
			GLMisc.SetActive(uiObj_tagMax, in_enable: false);
			uiLabel_nextAttrText.color = ACTIVABLE_COLOR;
			uiLabel_nextAttr.color = ACTIVABLE_COLOR;
			break;
		case EFateState.Max:
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_reach, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_tagInactive, in_enable: false);
			GLMisc.SetActive(uiObj_tagActivable, in_enable: false);
			GLMisc.SetActive(uiObj_tagPromotable, in_enable: false);
			GLMisc.SetActive(uiObj_tagMax, in_enable: true);
			uiLabel_nextAttrText.color = INACTIVABLE_COLOR;
			uiLabel_nextAttr.color = INACTIVABLE_COLOR;
			break;
		}
	}

	private int GetCurrentStage()
	{
		int num = -1;
		if (_data != null && _data.listBuddy.Count > 0)
		{
			for (int i = 0; i < _data.listBuddy.Count; i++)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_data.listBuddy.get_Item(i));
				if (buddy == null)
				{
					num = 0;
					break;
				}
				num = ((num < 0) ? (buddy.Awaken + 1) : Mathf.Min(num, buddy.Awaken + 1));
			}
		}
		else
		{
			num = 0;
		}
		return num;
	}
}
