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

	void IPointerClickHandler.OnPointerClick(PointerEventData _1)
	{
		if (ItemID > 0)
		{
			ItemGetApproachUITask.StartUITask(ItemTp, ItemID, taskIntent, ItemCost);
		}
	}

	public void SetMatItem(int _1, int _1, long _1)
	{
		ItemTp = ItemType.ItemType_Material;
		ItemID = _1;
		ItemCost = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			m_imgIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		ItemLackCount = (int)(_1 - _1);
		m_txttotalvalue.text = ((ItemLackCount > 0) ? UIUtility.AddColorTag(_1.ToString(), Color.red) : _1.ToString());
		m_txtconsumvalue.text = _1.ToString();
	}

	public void SetItem(int _1, ItemType _1, Sprite _1, int _1, long _1)
	{
		m_imgIcon.SetSpriteSafely(_1);
		ItemID = _1;
		ItemCost = _1;
		ItemTp = _1;
		ItemLackCount = (int)(_1 - _1);
		m_txttotalvalue.text = ((ItemLackCount > 0) ? UIUtility.AddColorTag(_1.ToString(), Color.red) : _1.ToString());
		m_txtconsumvalue.text = _1.ToString();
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
