using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionalPackSelectPanelCtrl : WMBaseDialog
{
	public Text NameText;

	public ScrollRect ResScrollCtrl;

	public Transform ResAnchor;

	private int _resId;

	private int _useNum;

	private int _selectedResId = -1;

	private CallBackVoid _onUseResFinishCb;

	private Dictionary<int, OptionalPackSelectResItemCtrl> _itemsDic = new Dictionary<int, OptionalPackSelectResItemCtrl>();

	public static OptionalPackSelectPanelCtrl Show(int resId, int useNum, CallBackVoid onUseResFinishCb, int needResId = -1)
	{
		OptionalPackSelectPanelCtrl optionalPackSelectPanelCtrl = LogicUtils.AddChild<OptionalPackSelectPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Storage/OptionalPackSelectPanel", -1, string.Empty);
		optionalPackSelectPanelCtrl.InitAndRefreshUI(resId, useNum, onUseResFinishCb, needResId);
		return optionalPackSelectPanelCtrl;
	}

	private void InitAndRefreshUI(int resId, int useNum, CallBackVoid onUseResFinishCb, int needResId)
	{
		_resId = resId;
		_useNum = useNum;
		_onUseResFinishCb = onUseResFinishCb;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(resId);
		string[] array = readOnlyDictionary.get_Item("paras").Split(';');
		NameText.text = readOnlyDictionary.get_Item("name");
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			OptionalPackSelectResItemCtrl item = OptionalPackSelectResItemCtrl.GetItem(ResAnchor);
			item.Init(num, useNum, num == needResId, (int selectedResId) =>
			{
				if (_itemsDic.ContainsKey(_selectedResId))
				{
					_itemsDic.get_Item(_selectedResId).SelectedGo.SetActive(value: false);
				}
				_itemsDic.get_Item(selectedResId).SelectedGo.SetActive(value: true);
				_selectedResId = selectedResId;
			}, ResScrollCtrl);
			_itemsDic.Add(num, item);
		}
	}

	private void OnClickConfirm()
	{
		if (_selectedResId == -1)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1924"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("paras", (object)(LogicCache.DicResInfo.get_Item(_resId).get_Item("r_type") + "-" + _resId + "-" + _useNum));
		dictionary.set_Item("selectResId", (object)_selectedResId);
		RpcClient.inst.RpcWait("main.logic_res.on_subRes", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			ResFinalData data = new ResFinalData
			{
				ResList = (dictionary2.get_Item("resList") as List<object>)
			};
			CommonResSceneCtrl.inst.ShowAll(data, (bool isBoo) =>
			{
				if (_onUseResFinishCb != null)
				{
					_onUseResFinishCb();
				}
				HideDialog();
			}, isDrawCard: false);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
			Debug.LogError("OptionalPackSelectPanelCtrl.OnClickConfirm error: " + ex.ToString());
		});
	}

	private void OnClickMask()
	{
		HideDialog();
	}
}
