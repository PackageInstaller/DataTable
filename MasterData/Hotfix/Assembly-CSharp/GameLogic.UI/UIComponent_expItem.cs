using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_expItem : UIComponentBase
{
	public UIComponent_item uiScript_item;

	public UILabel uiLabel_exp;

	[Header("角色突破")]
	public GameObject[] arrObj_showNode;

	public GameObject[] arrObj_hidNode;

	private int _citemId = -1;

	private long _itemId = -1L;

	private int _itemMax;

	private int _itemNeed;

	private int _chooseCount;

	private int _expEach;

	private bool _isEnough = true;

	public int CitemId => _citemId;

	public long ItemId => _itemId;

	public int ChooseCount => _chooseCount;

	public bool IsEnough => _isEnough;

	public override void Reset()
	{
		_itemId = -1L;
		_itemMax = 0;
		_chooseCount = 0;
		_expEach = 0;
		uiScript_item.Reset();
		uiLabel_exp.text = string.Empty;
	}

	public override void DoClick()
	{
		base.DoClick();
	}

	public void Init(GameData_Item in_itemData, Action<GameObject> in_choose, Action<GameObject> in_longPress, Action<GameObject> in_reduce)
	{
		if (in_itemData != null)
		{
			_citemId = in_itemData.ID;
			ProtoData_Item myItem = DataMisc.GetMyItem(in_itemData.ID);
			if (myItem != null)
			{
				_itemId = myItem.itemId;
				_itemMax = myItem.itemNum;
			}
			uiScript_item.RefreshData(in_itemData, in_choose, in_longPress, in_reduce);
			uiScript_item.RefreshCount(DataMisc.GetMyItemNumber(in_itemData.ID));
			if (DataMisc.GetMyItemNumber(in_itemData.ID) == 0)
			{
				uiScript_item.SetDisable();
			}
			GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(in_itemData.ID);
			if (data != null)
			{
				uiLabel_exp.text = "+";
				_expEach = data.value;
				uiLabel_exp.text += ((_expEach >= 1000) ? (_expEach / 1000 + "k") : _expEach.ToString());
			}
			GLMisc.SetSpriteGray(uiScript_item.uiSprite_icon.gameObject, myItem == null);
		}
	}

	private void setBreakStage()
	{
		if (_itemMax < _itemNeed)
		{
			_isEnough = false;
		}
		for (int i = 0; i < arrObj_hidNode.Length; i++)
		{
			if (arrObj_hidNode[i] != null)
			{
				GLMisc.SetActive(arrObj_hidNode[i], in_enable: false);
			}
		}
		for (int j = 0; j < arrObj_showNode.Length; j++)
		{
			if (arrObj_showNode[j] != null)
			{
				GLMisc.SetActive(arrObj_showNode[j], in_enable: true);
			}
		}
	}

	public void SetBreakNeedNum(int needNum)
	{
		_itemNeed = needNum;
		setBreakStage();
	}

	public int GetExpOfChoose()
	{
		return _chooseCount * _expEach;
	}

	public int GetCoinOfChoose()
	{
		int num = 0;
		GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(_citemId);
		if (data != null)
		{
			List<Vector4> showItemsByString = DataMisc.GetShowItemsByString(data.costItem);
			if (showItemsByString.Count == 0)
			{
				return 0;
			}
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>((int)showItemsByString.get_Item(0).x);
			if (data2 != null && data2.itemType == 2)
			{
				num = (int)showItemsByString.get_Item(0).y;
			}
		}
		return _chooseCount * num;
	}

	public void CallBack_ChooseAdd()
	{
		if (_itemId >= 0)
		{
			_chooseCount = Mathf.Min(_chooseCount + 1, _itemMax);
		}
	}

	public void CallBack_ChooseReduce()
	{
		if (_itemId >= 0)
		{
			_chooseCount = Mathf.Max(_chooseCount - 1, 0);
			_chooseCount = 0;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character__refresh>()?.Invoke();
		}
	}

	public void CallBack_Choose(int in_count)
	{
		if (_itemId >= 0)
		{
			_chooseCount = Mathf.Clamp(in_count, 0, _itemMax);
		}
	}

	public void CallBack_ChooseReduceToZero()
	{
		if (_itemId >= 0)
		{
			_chooseCount = 0;
		}
	}
}
