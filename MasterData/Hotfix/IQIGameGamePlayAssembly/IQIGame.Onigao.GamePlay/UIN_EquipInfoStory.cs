using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoStory : UIBaseNode
{
	protected class UIB_UIN_EquipInfoStory
	{
		public ExText textDes { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject lockItem { get; protected set; }

		public GameObject unlockItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDes", out var value);
			textDes = value;
			__binding.TryGetVariableValue<GameObject>("star", out var value2);
			star = value2;
			__binding.TryGetVariableValue<GameObject>("lockItem", out var value3);
			lockItem = value3;
			__binding.TryGetVariableValue<GameObject>("unlockItem", out var value4);
			unlockItem = value4;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _starList;

	protected UIB_UIN_EquipInfoStory ui { get; set; }

	public static bool initRefreshing { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoStory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_starList = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarShow);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void Show(bool isLock, string desc, int starNum)
	{
		Show();
		ui.lockItem.SetActive(isLock);
		ui.unlockItem.SetActive(!isLock);
		ui.textDes.text = (isLock ? string.Empty : (desc ?? string.Empty));
		_starList.RefillCells(isLock ? starNum : 0);
		if (initRefreshing)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)gameObject.transform);
		}
	}

	private void OnStarShow(UIN_CommonDarkLight item, int index)
	{
		item.Show(isLight: true);
	}

	protected override void OnDispose()
	{
		_starList = null;
	}
}
