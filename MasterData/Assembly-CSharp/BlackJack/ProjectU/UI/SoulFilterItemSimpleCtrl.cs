using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterItemSimpleCtrl : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public Action<ConfigDataSoulSuitInfo> onsel;

	public ConfigDataSoulSuitInfo Cfg;

	public int m_iCount;

	public bool IsCount0Clickable;

	[AutoBind("./ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemstate;

	[AutoBind("./Num/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countTxt;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Selected", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_preChooseImg;

	[AutoBind("./ChooseBlueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chooseImg;

	public float Height
	{
		get
		{
			LayoutElement component = GetComponent<LayoutElement>();
			if (component != null && component.preferredHeight > 0f)
			{
				return component.preferredHeight;
			}
			return (transform as RectTransform).rect.height;
		}
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if ((m_iCount != 0 || IsCount0Clickable) && onsel != null)
		{
			onsel(Cfg);
		}
	}

	private int GetItemCount(List<SoulItemInfo> p1)
	{
		return SoulItemListFilterController.GetSoulNameCount(p1, Cfg);
	}

	public void Show(WeaponInfo p1, ConfigDataSoulSuitInfo p2, List<SoulItemInfo> p3)
	{
		Cfg = p2;
		m_nameTxt.text = ConfigDataUtils._0024Shb(p2.NameStrKey);
		m_imgItem.sprite = AssetUtility.GetAsset<Sprite>(p2.Icon);
		m_iCount = GetItemCount(p3);
		m_countTxt.text = m_iCount.ToString();
		if (p1 != null)
		{
			switch (SoulUIUtil.GetSoulItemState(p1, p2))
			{
			case SoulUIUtil.SoulsItemState.Tong:
				m_itemstate.SetToUIStateExtra("Tong");
				break;
			case SoulUIUtil.SoulsItemState.Recommend:
				m_itemstate.SetToUIStateExtra("Jian");
				break;
			default:
				m_itemstate.SetToUIStateExtra("Normal");
				break;
			}
		}
	}

	public void Select(bool p1, bool p2)
	{
		m_preChooseImg.SetActiveSafely(p1);
		m_chooseImg.SetActiveSafely(p2);
	}
}
