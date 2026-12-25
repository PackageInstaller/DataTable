using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponItemBtnUIController : UIControllerBase
{
	public ItemInfo m_itemInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButtton;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./ZhuanShu", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_zhuanshuTag;

	public event Action<ItemInfo> EventOnItemClick;

	public void ShowView(ItemInfo p1, int p2 = 0)
	{
		m_zhuanshuTag.SetActiveSafely(p2: false);
		if (p1 == null)
		{
			m_itemInfo = null;
			m_itemState.SetToUIStateExtra("Empty");
			return;
		}
		m_itemInfo = p1;
		gameObject.SetActiveSafely(p2: true);
		m_itemState.SetToUIStateExtra("Normal");
		UIUtility.SetItemIcon(m_itemImage, p1.ItemId, p1.ItemType);
		int count = p1.Count;
		long itemNum = BagUtilty.GetItemNum(p1.ItemId, p1.ItemType);
		if (m_zhuanshuTag != null && p2 > 0 && SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(p1.ItemId, out var _) && SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(p2, out var p4, out var _))
		{
			bool flag = itemNum + p4 >= count;
			m_valueText.SetTextSafely(string.Format("<color={0}>{1}</color>/{2}", flag ? "#ffd553" : "#F43028", itemNum + p4, count));
			m_zhuanshuTag.SetActiveSafely(p2: true);
		}
		else
		{
			UIUtility.SetNumberTextColor(m_valueText, (int)itemNum, count);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButtton.onClick.AddListener(() =>
		{
			if (EventOnItemClick != null)
			{
				EventOnItemClick(m_itemInfo);
			}
		});
	}
}
