using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CharacterAwaken : UIBase
{
	[Header("花瓣")]
	public UI2DSprite sprite_characterIcon;

	public UINode_AwakenFlower[] awakenFlowers;

	public Transform trans_arrowLeft;

	public Transform trans_arrowRight;

	public UICtrl_AwakenNodeList uICtrl_AwakenNodeList;

	[Header("详情界面")]
	public GameObject uiObj_detailPanel;

	public GameObject uiObj_mask;

	public UILabel label_awakenName;

	public UILabel label_awakenDesc;

	public GameObject uiObj_noCondition;

	public GameObject uiObj_awakened;

	public GameObject uiObj_awakening;

	public UINode_Coin uiNode_costIcon;

	public UILabel label_costNum;

	private Ctrl_CharacterAwake _control;

	private GameData_CharacterAwaken _currCharacterAwaken;

	private int _selectIndex;

	private bool _isItemEnough;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAwaken_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Character_refreshAwakenArrow>(CallBack_RefreshArrow);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAwaken_RefreshFlower>(CallBack_RefreshAwakenFlower);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAwaken_RefreshAwakenNode>(CallBack_RefreshAwakenNode);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAwaken_ShowBottomPanel>(CallBack_ShowBottomPanel);
		_control = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CharacterAwake>();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CharacterAwakeTitle", PrefabName);
		GLMisc.SetActive(uiObj_mask, in_enable: false);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAwaken_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Character_refreshAwakenArrow>(CallBack_RefreshArrow);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAwaken_RefreshFlower>(CallBack_RefreshAwakenFlower);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAwaken_RefreshAwakenNode>(CallBack_RefreshAwakenNode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAwaken_ShowBottomPanel>(CallBack_ShowBottomPanel);
	}

	public override void RequestData()
	{
		base.RequestData();
		_control.RequestData();
	}

	public void CallBack_RefreshBaseInfo(Buddy _buddy)
	{
		if (_buddy != null && _buddy.BindChar != null && _buddy.BindChar.Data != null)
		{
			string icon = _buddy.BindChar.Data.icon;
			GLMisc.SetUI2DSprite(sprite_characterIcon, MonoSingleton<UIAtlasMgr>.Get().AwakenIcon.GetSprite(icon));
		}
	}

	public void CallBack_RefreshAwakenFlower(int stageLevel, int selectIndex, bool red, bool waitAnim)
	{
		_selectIndex = selectIndex;
		for (int i = 0; i < awakenFlowers.Length; i++)
		{
			UINode_AwakenFlower flower = awakenFlowers[i];
			flower.RefreshData(i);
			bool select = i == selectIndex;
			if (waitAnim & select)
			{
				DelayInvoke(0.3f, () =>
				{
					flower.RefreshSelect(select);
				});
			}
			else
			{
				flower.RefreshSelect(select);
			}
			if (i == stageLevel)
			{
				awakenFlowers[i].RefreshFlower(active: false, current: true);
				awakenFlowers[i].RefreshRedPoint(red);
			}
			else if (i > stageLevel)
			{
				awakenFlowers[i].RefreshFlower(active: false, current: false);
				awakenFlowers[i].RefreshRedPoint(red: false);
			}
			else
			{
				awakenFlowers[i].RefreshFlower(active: true, current: false);
				awakenFlowers[i].RefreshRedPoint(red: false);
			}
		}
	}

	private void CallBack_RefreshAwakenNode(List<GameData_CharacterAwaken> list, int awakenLevel, bool showRed, bool firstEnter)
	{
		if (firstEnter)
		{
			uICtrl_AwakenNodeList.UpdateAwakenNodeList(list, awakenLevel, showRed);
			return;
		}
		uICtrl_AwakenNodeList.PlayRotateOutAnim();
		DelayInvoke(0.2f, () =>
		{
			uICtrl_AwakenNodeList.UpdateAwakenNodeList(list, awakenLevel, showRed);
		});
	}

	private void CallBack_ShowBottomPanel(bool show, Buddy buddy, GameData_CharacterAwaken characterAwaken)
	{
		SetAnimState("SHOW_BOTTOM", show);
		_currCharacterAwaken = characterAwaken;
		if (characterAwaken == null || !show || buddy == null)
		{
			uICtrl_AwakenNodeList.RefreshAwakenNodeEffect(null);
			return;
		}
		uICtrl_AwakenNodeList.RotateToTargetNode(characterAwaken);
		uICtrl_AwakenNodeList.RefreshAwakenNodeEffect(characterAwaken);
		_isItemEnough = true;
		GLMisc.SetText(label_awakenName, characterAwaken.name);
		GLMisc.SetText(label_awakenDesc, characterAwaken.description);
		int awaken = buddy.Awaken;
		int level = characterAwaken.level;
		if (level > awaken + 1)
		{
			GLMisc.SetActive(uiObj_noCondition, in_enable: true);
			GLMisc.SetActive(uiObj_awakening, in_enable: false);
			GLMisc.SetActive(uiObj_awakened, in_enable: false);
		}
		else if (level == awaken + 1)
		{
			List<ItemData> list = GLMisc.ParseItemListFromStr_noCache(characterAwaken.costItems);
			for (int i = 0; i < list.Count; i++)
			{
				ItemData itemData = list.get_Item(i);
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.itemId);
				string text = itemNumber.ToString();
				if (itemNumber < itemData.itemNum)
				{
					_isItemEnough = false;
					text = CommonColor.WRed(text);
				}
				GLMisc.SetText(label_costNum, text + "/" + itemData.itemNum);
				uiNode_costIcon.RefreshItem(itemData.itemId);
			}
			GLMisc.SetActive(uiObj_awakened, in_enable: false);
			GLMisc.SetActive(uiObj_awakening, in_enable: true);
			GLMisc.SetActive(uiObj_noCondition, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_noCondition, in_enable: false);
			GLMisc.SetActive(uiObj_awakening, in_enable: false);
			GLMisc.SetActive(uiObj_awakened, in_enable: true);
		}
	}

	private void CallBack_RefreshArrow(int index)
	{
		if (index == -2)
		{
			GLMisc.SetActive(trans_arrowLeft, in_enable: false);
			GLMisc.SetActive(trans_arrowRight, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_arrowLeft, index != -1);
			GLMisc.SetActive(trans_arrowRight, index != 1);
		}
	}

	public void CB_ClickLeftBtn()
	{
		_control.RP_SwitchBuddy(-1);
	}

	public void CB_ClickRightBtn()
	{
		_control.RP_SwitchBuddy(1);
	}

	public void ClickBtnAwaken()
	{
		if (!_isItemEnough)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_AwakenTip3"));
		}
		else
		{
			_control.RP_Proto__buddyAwaken(PlayAwakenSuccessEffect);
		}
	}

	private void PlayAwakenSuccessEffect()
	{
		float delay = 0.5f;
		if (_currCharacterAwaken != null)
		{
			uICtrl_AwakenNodeList.PlayAwakenNodeSuccessAnim(_currCharacterAwaken);
			if (_currCharacterAwaken.stageType == 1)
			{
				delay = 2f;
				CloseBottomDetailPanel();
				PlayAwakenFlowerSuccessEffect();
			}
		}
		PlayModelEffect();
		DelayInvoke(delay, () =>
		{
			_control.RP_SelectNextAwakenNode();
		});
	}

	private void PlayModelEffect()
	{
		Vector3 pos = new Vector3(0.15f, 1.5f, 0f);
		Vector3 rotate = new Vector3(0f, 90f, 0f);
		Vector3 scale = new Vector3(0.25f, 0.25f, 0f);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_PlayModelEffect>()?.Invoke("Effect_UI_Awakening", pos, rotate, scale);
		UI_GrowUp uI = MonoSingleton<UIMgr>.Get().GetUI<UI_GrowUp>(Name_UI.UI_GrowUp);
		if (uI != null)
		{
			uI.ModelPlayAwakenMatModifier();
		}
	}

	private void PlayAwakenFlowerSuccessEffect()
	{
		for (int i = 0; i < awakenFlowers.Length; i++)
		{
			if (i == _selectIndex)
			{
				awakenFlowers[i].PlayAwakenSuccessEffect();
			}
		}
	}

	private void CloseBottomDetailPanel()
	{
		SetAnimState("SHOW_BOTTOM", val: false);
		uICtrl_AwakenNodeList.ResetRotation();
		uICtrl_AwakenNodeList.RefreshAwakenNodeEffect(null);
	}

	public void CB_ClickViewBtn()
	{
		_control.RP_ShowAwakenView();
	}

	public void CB_ClickBottomCloseBtn()
	{
		if (uiObj_detailPanel.activeSelf)
		{
			CloseBottomDetailPanel();
		}
	}

	public override void CB_BottomBack()
	{
		if (uiObj_detailPanel.activeSelf)
		{
			CloseBottomDetailPanel();
		}
		else
		{
			base.CB_BottomBack();
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
