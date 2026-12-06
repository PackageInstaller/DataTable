using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfrasLevelUpPanelCtrl : HotBehaviour
{
	public ToggleGroup ItemToggleGroup;

	public GameObject[] ItemPos;

	private List<PlatformType> _platformTypes = new List<PlatformType>
	{
		PlatformType.Control,
		PlatformType.Power,
		PlatformType.Mining,
		PlatformType.Transport,
		PlatformType.Dormitory,
		PlatformType.Refinery
	};

	private List<PlatformEnterBtnCtrl> _itemList = new List<PlatformEnterBtnCtrl>();

	private CallBackInt _clickCallBack;

	public void Init(CallBackInt clickCallBack)
	{
		_clickCallBack = clickCallBack;
		if (_itemList.Count == 0)
		{
			LoadItem();
		}
		WMUIAnimationUtil.GetInstance().PlaySceneCustomAnimation(gameObject, "InfrasLevelUpPanel2");
		for (int i = 0; i < _itemList.Count; i++)
		{
			_itemList.get_Item(i).Init(_platformTypes.get_Item(i), (int platType) =>
			{
				WMUIAnimationUtil.GetInstance().PlaySceneCustomAnimation(gameObject, "InfrasLevelUpPanel");
				if (_clickCallBack != null)
				{
					_clickCallBack(platType);
				}
			});
		}
	}

	public void LoadItem()
	{
		_itemList.Clear();
		for (int i = 0; i < _platformTypes.Count; i++)
		{
			PlatformEnterBtnCtrl item = PlatformEnterBtnCtrl.GetItem(ItemPos[i]);
			item.Toggle.group = ItemToggleGroup;
			_itemList.Add(item);
		}
	}
}
