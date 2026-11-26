using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI;

public class CellHomeCropReward : UIModule
{
	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected const string CELL_ICON_CIRCLE = "cellIconCircle";

	protected RectTransform m_cellIconCircle;

	private CellIconCircle m_cellIconCircleNode;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconCircle = bind.GetComponent<RectTransform>("cellIconCircle");
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
	}

	public override void Created()
	{
		m_cellIconCircleNode = AddModule<CellIconCircle, GameObject>(this, m_cellIconCircle.gameObject);
	}

	public void SetData(int itemId, int itemType, int itemNum)
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		m_imgIconFilter.Value = itemConfig.filterIcon;
		CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
		cellIconCircleParams.itemType = itemType;
		cellIconCircleParams.itemId = itemId;
		cellIconCircleParams.itemNum = itemNum;
		cellIconCircleParams.hideReduceNum = true;
		m_cellIconCircleNode.SetGeneralContent(itemType, itemId, cellIconCircleParams);
	}
}
