using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CoreAwaken : UIBase
{
	public UILabel uilabel_title;

	[Header("珖影信息")]
	public UITexture texture_core;

	public Transform trans_locked;

	public Transform trans_unlock;

	public UI2DSprite sprite_element;

	public UILabel uilabel_rare;

	public Transform trans_awakenNodeList;

	public UILabel uilabel_skillDesc;

	public Transform trans_attrMainList;

	public Transform trans_attrDevilList;

	public Transform trans_NoMaxPanel;

	public Transform trans_awakenLeft;

	public Transform trans_awakenRight;

	public Transform trans_MaxPanel;

	[Header("珖影列表")]
	public NewCommonLoopScrollList loopScrollList;

	private List<CompWeaponData> _showCompDataList = new List<CompWeaponData>();

	public Transform trans_btnAwaken;

	public Transform trans_btnAwakenGray;

	public UILabel uilabel_tips;

	public CompWeaponData _currComData;

	private List<CompWeaponData> _selectComDataList = new List<CompWeaponData>();

	private Transform trans_selectItem;

	private List<GameObject> itemObjList = new List<GameObject>();

	private Ctrl_EquipAwake _ctrl_awake;

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = RefreshCoreItem;
		_ctrl_awake = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipAwake>();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CoreAwaken_InitPanel>(InitPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CoreAwaken_AwakenSuccess>(CallBack_AwakenSuccess);
	}

	public override void Term()
	{
		base.Term();
		ReleaseItems();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CoreAwaken_InitPanel>(InitPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CoreAwaken_AwakenSuccess>(CallBack_AwakenSuccess);
	}

	public void InitPanel(CompWeaponData compWeaponData)
	{
		_currComData = compWeaponData;
		if (!_currComData.Valid())
		{
			closeMe();
			return;
		}
		RefreshTopCoreInfo();
		RefreshMiddlePanel();
		RefreshAwakenLeft();
		RefreshAwakenRight();
		RefreshAttrAddValue();
	}

	public void RefreshTopCoreInfo()
	{
		if (!_currComData.Valid())
		{
			return;
		}
		GLMisc.SetText(uilabel_title, _currComData.Item.name);
		GLMisc.SetTexture_Core(texture_core, _currComData.Item.icon);
		int awake = _currComData.Proto.awake;
		for (int i = 1; i < 5; i++)
		{
			GLMisc.SetActive(trans_awakenNodeList, "spriteAwake" + i, awake >= i);
		}
		GLMisc.SetText(uilabel_rare, GLMisc.GetRarityText(_currComData.Item.rare));
		GLMisc.SetUI2DSprite(sprite_element, GLMisc.GetTraitSprite(_currComData.Weapon.charType));
		GLMisc.SetText(uilabel_skillDesc, (_currComData.WeaponAwake != null) ? _currComData.WeaponAwake.effectDesc : "");
		GameData_EquipAwake weaponAwake = _currComData.WeaponAwake;
		List<VecStrInt> equipAwakeAttrMainList = DataMisc.GetEquipAwakeAttrMainList(weaponAwake);
		for (int j = 0; j < 2; j++)
		{
			Transform child = GLMisc.GetChild(trans_attrMainList, "Attr" + j);
			if (equipAwakeAttrMainList.Count > j)
			{
				VecStrInt vecStrInt = equipAwakeAttrMainList.get_Item(j);
				GLMisc.SetText(child, "label_Title", vecStrInt.x);
				GLMisc.SetText(child, "label_Value", GLMisc.Get10kPercentValueText(vecStrInt.y));
				GLMisc.SetText(child, "label_Null", string.Empty);
			}
			else
			{
				GLMisc.SetText(child, "label_Title", string.Empty);
				GLMisc.SetText(child, "label_Value", string.Empty);
				GLMisc.SetText(child, "label_Null", "---/---");
			}
		}
		List<VecInt2> equipAwakeAttrDevilList = DataMisc.GetEquipAwakeAttrDevilList(weaponAwake);
		for (int k = 0; k < 2; k++)
		{
			Transform child2 = GLMisc.GetChild(trans_attrDevilList, "Attr" + k);
			if (equipAwakeAttrDevilList.Count > k)
			{
				VecInt2 vecInt = equipAwakeAttrDevilList.get_Item(k);
				GLMisc.SetText(child2, "label_Title", GLMisc.GetAttributeKeyText(vecInt.x));
				GLMisc.SetText(child2, "label_Value", GLMisc.GetAttributeValueText(vecInt.x, vecInt.y));
				GLMisc.SetText(child2, "label_Null", string.Empty);
			}
			else
			{
				GLMisc.SetText(child2, "label_Title", string.Empty);
				GLMisc.SetText(child2, "label_Value", string.Empty);
				GLMisc.SetText(child2, "label_Null", "---/---");
			}
		}
	}

	public void RefreshCoreLock(bool isLock)
	{
		GLMisc.SetActive(trans_locked, isLock);
		GLMisc.SetActive(trans_unlock, !isLock);
	}

	public void RefreshAttrAddValue()
	{
		if (_selectComDataList.Count == 0)
		{
			for (int i = 0; i < 2; i++)
			{
				GLMisc.SetText(GLMisc.GetChild(trans_attrMainList, "Attr" + i), "label_Add", string.Empty);
				GLMisc.SetText(GLMisc.GetChild(trans_attrDevilList, "Attr" + i), "label_Add", string.Empty);
			}
			return;
		}
		int count = _selectComDataList.Count;
		GameData_EquipAwake weaponAwake = _currComData.WeaponAwake;
		GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(_currComData.Proto.cItemId, _currComData.Proto.awake + count);
		List<VecStrInt> equipAwakeAttrMainList = DataMisc.GetEquipAwakeAttrMainList(weaponAwake);
		List<VecStrInt> equipAwakeAttrMainList2 = DataMisc.GetEquipAwakeAttrMainList(equipAwakeData);
		for (int j = 0; j < 2; j++)
		{
			Transform child = GLMisc.GetChild(trans_attrMainList, "Attr" + j);
			if (equipAwakeAttrMainList.Count > j && equipAwakeAttrMainList2.Count > j)
			{
				VecStrInt vecStrInt = equipAwakeAttrMainList.get_Item(j);
				int num = equipAwakeAttrMainList2.get_Item(j).y - vecStrInt.y;
				if (num > 0)
				{
					GLMisc.SetText(child, "label_Add", "+" + GLMisc.Get10kPercentValueText(num));
				}
			}
			else
			{
				GLMisc.SetText(child, "label_Add", string.Empty);
			}
		}
		List<VecInt2> equipAwakeAttrDevilList = DataMisc.GetEquipAwakeAttrDevilList(weaponAwake);
		List<VecInt2> equipAwakeAttrDevilList2 = DataMisc.GetEquipAwakeAttrDevilList(equipAwakeData);
		for (int k = 0; k < 2; k++)
		{
			Transform child2 = GLMisc.GetChild(trans_attrDevilList, "Attr" + k);
			if (equipAwakeAttrDevilList.Count > k && equipAwakeAttrDevilList2.Count > k)
			{
				VecInt2 vecInt = equipAwakeAttrDevilList.get_Item(k);
				int num2 = equipAwakeAttrDevilList2.get_Item(k).y - vecInt.y;
				if (num2 > 0)
				{
					GLMisc.SetText(child2, "label_Add", "+" + GLMisc.GetAttributeValueText(vecInt.x, num2));
				}
			}
			else
			{
				GLMisc.SetText(child2, "label_Add", string.Empty);
			}
		}
	}

	public void RefreshMiddlePanel()
	{
		int equipMaxAwake = DataMisc.GetEquipMaxAwake(_currComData.Proto.cItemId);
		if (_currComData.Proto.awake == equipMaxAwake)
		{
			GLMisc.SetActive(trans_MaxPanel, in_enable: true);
			GLMisc.SetActive(trans_NoMaxPanel, in_enable: false);
			GLMisc.SetText(uilabel_tips, Localization.Get("CS_AutoExportText127"));
			GLMisc.SetActive(trans_btnAwaken, in_enable: false);
			GLMisc.SetActive(trans_btnAwakenGray, in_enable: true);
			return;
		}
		GLMisc.SetActive(trans_MaxPanel, in_enable: false);
		GLMisc.SetActive(trans_NoMaxPanel, in_enable: true);
		InitCoreDataList();
		if (_showCompDataList.Count == 0)
		{
			GLMisc.SetActive(trans_btnAwaken, in_enable: false);
			GLMisc.SetActive(trans_btnAwakenGray, in_enable: true);
			GLMisc.SetText(uilabel_tips, Localization.Get("CS_AutoExportText128"));
		}
		else
		{
			GLMisc.SetActive(trans_btnAwaken, in_enable: true);
			GLMisc.SetActive(trans_btnAwakenGray, in_enable: false);
			GLMisc.SetText(uilabel_tips, string.Empty);
		}
	}

	public void RefreshAwakenLeft()
	{
		int awake = _currComData.Proto.awake;
		SetAwakenNodeList(trans_awakenLeft, awake);
	}

	public void RefreshAwakenRight()
	{
		int awakenLv = _currComData.Proto.awake + _selectComDataList.Count;
		SetAwakenNodeList(trans_awakenRight, awakenLv);
	}

	private void SetAwakenNodeList(Transform trans, int awakenLv)
	{
		for (int i = 1; i < 5; i++)
		{
			GLMisc.SetActive(trans, "spriteAwake" + i, awakenLv >= i);
		}
	}

	public void InitCoreDataList()
	{
		int cItemId = _currComData.Proto.cItemId;
		long itemId = _currComData.Proto.itemId;
		_showCompDataList.Clear();
		List<CompWeaponData> allCoreDataList = GLMisc.GetAllCoreDataList();
		for (int i = 0; i < allCoreDataList.Count; i++)
		{
			CompWeaponData item = allCoreDataList.get_Item(i);
			if (item.Wear == null && cItemId == item.Proto.cItemId && itemId != item.Proto.itemId)
			{
				_showCompDataList.Add(item);
			}
		}
		RefreshCoreList();
	}

	public void RefreshCoreList()
	{
		ReleaseItems();
		int count = _showCompDataList.Count;
		_selectComDataList.Clear();
		loopScrollList.RefreshList(count);
	}

	public void RefreshCoreItem(int dataIndex, Transform trans)
	{
		if (_showCompDataList.Count <= dataIndex)
		{
			return;
		}
		Transform child = GLMisc.GetChild(trans, "spriteSelect", isActive: false);
		CompWeaponData data = _showCompDataList.get_Item(dataIndex);
		if (_selectComDataList.Contains(data))
		{
			GLMisc.SetActive(child, in_enable: true);
			trans_selectItem = child;
		}
		Transform child2 = GLMisc.GetChild(trans, "Icon");
		GameObject gameObject = GLMisc.GetChild(child2, "ItemIcon")?.gameObject;
		if (gameObject != null)
		{
			GLMisc.ReleaseItem(gameObject);
		}
		gameObject = GLMisc.CreateItem(data, child2, (GameObject o) =>
		{
			if (_selectComDataList.Contains(data))
			{
				_selectComDataList.Remove(data);
				GLMisc.SetActive(trans, "spriteSelect", in_enable: false);
				RefreshAwakenRight();
				RefreshAttrAddValue();
			}
			else if (CheckItemSelectMax())
			{
				_selectComDataList.Add(data);
				GLMisc.SetActive(trans, "spriteSelect", in_enable: true);
				RefreshAwakenRight();
				RefreshAttrAddValue();
			}
		});
		if (gameObject != null)
		{
			gameObject.name = "ItemIcon";
			itemObjList.Add(gameObject);
		}
	}

	public void CallBack_AwakenSuccess(CompWeaponData compWeaponData)
	{
		_currComData = compWeaponData;
		RefreshTopCoreInfo();
		RefreshMiddlePanel();
		RefreshAwakenLeft();
		RefreshAwakenRight();
		RefreshAttrAddValue();
	}

	public void CallBack_ClickLockBtn()
	{
		if (_currComData.Valid())
		{
			Singleton<EquipManager>.Get().UnlockEquip(_currComData.Proto.itemId, () =>
			{
				RefreshCoreLock(isLock: false);
				RefreshCoreList();
				Singleton<SignalManager>.Get().Find<Signal_UIPop_CoreAwaken_CoreLock>()?.Invoke();
			}, () =>
			{
			});
		}
	}

	public void CallBack_ClickUnlockBtn()
	{
		if (_currComData.Valid())
		{
			Singleton<EquipManager>.Get().LockEquip(_currComData.Proto.itemId, () =>
			{
				RefreshCoreLock(isLock: true);
				RefreshCoreList();
				Singleton<SignalManager>.Get().Find<Signal_UIPop_CoreAwaken_CoreLock>()?.Invoke();
			}, () =>
			{
			});
		}
	}

	public void CB_ClickBtnAwaken()
	{
		if (!_currComData.Valid())
		{
			return;
		}
		if (_selectComDataList.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.MaterialEmpty));
			return;
		}
		if (!CheckItemCostEnough())
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.GoldNotEnough));
			return;
		}
		if (CheckSelectlockedItem())
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UIPop_CoreAwakenText1"));
			return;
		}
		long itemId = _currComData.Proto.itemId;
		List<VecLongInt> itemList = GetVecLongInts();
		if (CheckSelectAwakenedItem())
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("UI_AwakeSelectAwakenedItem"), Localization.Get("CS_AutoExportText129"), () =>
			{
				_ctrl_awake.RP_AwakenCore(itemId, itemList, ShowAwakeCoreSuccessEffect);
			});
		}
		else
		{
			_ctrl_awake.RP_AwakenCore(itemId, itemList, ShowAwakeCoreSuccessEffect);
		}
	}

	private void ShowAwakeCoreSuccessEffect()
	{
		MonoSingleton<UIMgr>.Get().RetainProhibit();
		int count = _selectComDataList.Count;
		int num = _currComData.Proto.awake - count;
		int awake = _currComData.Proto.awake;
		for (int i = num + 1; i <= awake; i++)
		{
			Transform child = GLMisc.GetChild(trans_awakenRight, "spriteAwake" + i);
			GLMisc.PlayUIEffect("eff_UI_CoreAwaken", child);
		}
	}

	private bool CheckSelectAwakenedItem()
	{
		for (int i = 0; i < _selectComDataList.Count; i++)
		{
			if (_selectComDataList.get_Item(i).Proto.awake > 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckSelectlockedItem()
	{
		for (int i = 0; i < _selectComDataList.Count; i++)
		{
			if (_selectComDataList.get_Item(i).Proto.locked == 1)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckItemCostEnough()
	{
		List<ItemData> itemUseCostItems = DataMisc.GetItemUseCostItems(_currComData.Proto.cItemId);
		int count = _selectComDataList.Count;
		for (int i = 0; i < itemUseCostItems.Count; i++)
		{
			int itemId = itemUseCostItems.get_Item(i).itemId;
			int itemNum = itemUseCostItems.get_Item(i).itemNum;
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemId) < itemNum * count)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckItemSelectMax()
	{
		int equipMaxAwake = DataMisc.GetEquipMaxAwake(_currComData.Proto.cItemId);
		if (_currComData.Proto.awake + _selectComDataList.Count >= equipMaxAwake)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.AwakeMax));
			return false;
		}
		return true;
	}

	private List<VecLongInt> GetVecLongInts()
	{
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < _selectComDataList.Count; i++)
		{
			list.Add(new VecLongInt(_selectComDataList.get_Item(i).Proto.itemId, 1));
		}
		return list;
	}

	private void ReleaseItems()
	{
		for (int i = 0; i < itemObjList.Count; i++)
		{
			GLMisc.ReleaseItem(itemObjList.get_Item(i));
		}
		itemObjList.Clear();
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
