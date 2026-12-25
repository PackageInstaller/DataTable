using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DSUpgradeCostItemUICtrl : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txttotalvalue;

	[AutoBind("./Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtconsumvalue;

	public int ItemID;

	public ItemType ItemTp;

	public int ItemLackCount;

	public UIIntent taskIntent;

	public int ItemCost;

	void IPointerClickHandler.OnPointerClick(PointerEventData p1)
	{
		if (ItemID > 0)
		{
			ItemGetApproachUITask.StartUITask(ItemTp, ItemID, taskIntent, ItemCost);
		}
	}

	public void SetMatItem(int p1, int p2, long p3)
	{
		ItemTp = ItemType.ItemType_Material;
		ItemID = p1;
		ItemCost = p2;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			m_imgIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		ItemLackCount = (int)(p2 - p3);
		m_txttotalvalue.text = ((ItemLackCount > 0) ? UIUtility.AddColorTag(p3.ToString(), Color.red) : p3.ToString());
		m_txtconsumvalue.text = p2.ToString();
	}

	public void SetItem(int p1, ItemType p2, Sprite p3, int p4, long p5)
	{
		m_imgIcon.SetSpriteSafely(p3);
		ItemID = p1;
		ItemCost = p4;
		ItemTp = p2;
		ItemLackCount = (int)(p4 - p5);
		m_txttotalvalue.text = ((ItemLackCount > 0) ? UIUtility.AddColorTag(p5.ToString(), Color.red) : p5.ToString());
		m_txtconsumvalue.text = p4.ToString();
	}

	public void Reset()
	{
		ItemLackCount = 0;
		ItemCost = 0;
	}

	public bool CheckShowItemLack()
	{
		if (ItemLackCount <= 0)
		{
			return false;
		}
		if (ItemTp == ItemType.ItemType_Currency)
		{
			ItemGetApproachUITask.StartUITask(ItemType.ItemType_Currency, ItemID, taskIntent, ItemCost);
			return true;
		}
		if (ItemTp == ItemType.ItemType_Material)
		{
			ItemGetApproachUITask.StartUITask(ItemType.ItemType_Material, ItemID, taskIntent, ItemCost);
			return true;
		}
		return false;
	}
}
