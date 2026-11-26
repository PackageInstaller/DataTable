using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellGachaMatItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string GO_EXTRA = "go_extra";

	protected const string TEXT_REWARD = "text_reward";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goExtra;

	protected LTextMeshProUGUIBinderWrap<string> m_textReward;

	protected const string CELL_ICON_CIRCLE = "cellIconCircle";

	protected RectTransform m_cellIconCircle;

	private RewardItemInfo data;

	private CellIconCircle m_cellIconCircleComp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconCircle = bind.GetComponent<RectTransform>("cellIconCircle");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goExtra = new GameObjectBinderWrapBool("go_extra", bind);
		m_textReward = new LTextMeshProUGUIBinderWrap<string>("text_reward", bind);
	}

	public override void Created()
	{
		m_cellIconCircleComp = AddModule<CellIconCircle, GameObject>(this, m_cellIconCircle.gameObject);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(RewardItemInfo data, bool isTransform)
	{
		this.data = data;
		if (data != null)
		{
			if (m_cellIconCircleComp != null)
			{
				CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
				cellIconCircleParams.itemType = (int)data.itemType;
				cellIconCircleParams.itemId = (int)data.itemId;
				cellIconCircleParams.itemNum = (int)data.itemNum;
				cellIconCircleParams.hideReduceNum = true;
				cellIconCircleParams.noTip = true;
				m_cellIconCircleComp.SetGeneralContent((int)data.itemType, (int)data.itemId, cellIconCircleParams);
			}
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig((int)data.itemType, (int)data.itemId);
			m_txtName.Value = itemConfig.name;
			m_textReward.Value = TDWordsTable.GetValue(isTransform ? "ui_item_change" : "ui_item_additional_gain");
		}
	}

	private void OnClickDetail()
	{
		_ = data;
	}

	public void SetExtraVisible(bool visible)
	{
	}
}
