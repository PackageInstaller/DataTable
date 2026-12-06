using System.Collections.Generic;
using UnityEngine;

public class BattleEdit_EffectParamEditCtrl : HotBehaviour
{
	public Transform itemsAnchor;

	private WMCallBackString _modifiedCb;

	private List<BattleEdit_EffectParamEditItemCtrl> _itemCtrls = new List<BattleEdit_EffectParamEditItemCtrl>();

	private string _originParam;

	public void Refresh(WMCallBackString modifiedCb, BattleEditLogicEffectTagCtrl effectTagCtrl, MapGridItemData itemData)
	{
		gameObject.SetActive(value: true);
		Clear();
		_modifiedCb = modifiedCb;
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(itemData.pos);
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(effectTagCtrl.effectId, LogicCache.DicMapGridEffectConfig);
		string[] array = dicByKey.get_Item("param_tip").TrimEnd(';').Split(';');
		_originParam = effectTagCtrl.paramInput.text;
		string[] array2 = _originParam.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string param = ((array2.Length > i) ? array2[i] : "0");
			EffectParamEditItemData data = new EffectParamEditItemData(array[i], param, byPos);
			_itemCtrls.Add(BattleEdit_EffectParamEditItemCtrl.Show(itemsAnchor, data));
		}
		effectTagCtrl.destroyCB = OnClose;
	}

	private void Clear()
	{
		Common.ClearChilds(itemsAnchor);
		_itemCtrls.Clear();
	}

	private string CombineParams()
	{
		string text = string.Empty;
		for (int i = 0; i < _itemCtrls.Count; i++)
		{
			text = text + _itemCtrls.get_Item(i).paramInput.text + ";";
		}
		return text.TrimEnd(';');
	}

	public void SaveModified()
	{
		string text = CombineParams();
		if (text != _originParam && _modifiedCb != null)
		{
			_modifiedCb(text);
		}
	}

	public void OnClose()
	{
		if (BattleEditScene.inst != null)
		{
			BattleEditScene.inst.addUnitParamSettingCtrl.Hide();
		}
		SaveModified();
		gameObject.SetActive(value: false);
	}
}
