using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildNewInfoPanelCtrl : HotBehaviour
{
	public Image PlatformImage;

	public Text LvText;

	public Text NameText;

	public Text Name;

	public Text AdditionDesc;

	public Text Time;

	public GameObject ResGroup;

	public GameObject NewBuildBtn;

	public GameObject LockMask;

	private CallBackInt _callback;

	private int _id;

	private bool _canBuild;

	private bool _resEnough;

	private string[] _awardArr;

	public static void Show(int id, CallBackInt callback)
	{
		BuildNewInfoPanelCtrl buildNewInfoPanelCtrl = LogicUtils.AddChild<BuildNewInfoPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/BuildBase/BuildNewInfoPanel", -1, string.Empty);
		buildNewInfoPanelCtrl.Init(id, callback);
	}

	public void Init(int id, CallBackInt callback)
	{
		_callback = callback;
		_id = id;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicPlatformConfig.get_Item(_id);
		LvText.text = "01";
		NameText.text = readOnlyDictionary.get_Item("name");
		Name.text = readOnlyDictionary.get_Item("name") + HotBehaviour.LANG("1138");
		AdditionDesc.text = readOnlyDictionary.get_Item("addition_desc");
		Time.text = HotBehaviour.LANG("1139") + readOnlyDictionary.get_Item("time");
		if (string.IsNullOrEmpty(readOnlyDictionary.get_Item("sub_res")))
		{
			return;
		}
		_awardArr = readOnlyDictionary.get_Item("sub_res").Split(';');
		ResGroup.transform.DestroyAllChildren();
		for (int i = 0; i < _awardArr.Length; i++)
		{
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResGroup, (int resId) =>
			{
			});
			item.ShowResUI(_awardArr[i]);
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicPlatformConfig.get_Item(_id);
		if (readOnlyDictionary2.get_Item("move") == "0")
		{
			_canBuild = false;
		}
		else
		{
			_canBuild = true;
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		for (int num = 0; num < _awardArr.Length; num++)
		{
			string[] array = _awardArr[num].Split('-');
			_resEnough = resourceContainer.CheckResEnoughById(int.Parse(array[1]), int.Parse(array[2]));
			if (!_resEnough)
			{
				break;
			}
		}
	}

	public void OnClickClose()
	{
		HotBehaviour.Destroy(gameObject);
	}

	public void PressNewPlatform()
	{
		if (!_canBuild)
		{
			return;
		}
		if (!_resEnough)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("161"));
			return;
		}
		if (_callback != null)
		{
			_callback(_id);
		}
		OnClickClose();
	}
}
