using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellStaminaItem : UIModule
{
	protected const string TAG = "tag";

	protected const string TXT_TAG = "txtTag";

	protected const string MODULE_CELL_IOCN = "moduleCellIocn";

	protected GameObjectBinderWrapBool m_tag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTag;

	protected UIBindingBinderWrap<CellBasicItem> m_moduleCellIocn;

	private CellBasicItemParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tag = new GameObjectBinderWrapBool("tag", bind);
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txtTag", bind);
		m_moduleCellIocn = new UIBindingBinderWrap<CellBasicItem>("moduleCellIocn", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleCellIocn.Dispose();
	}

	public override void Created()
	{
		m_tag.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SetDataContent(CellBasicItemParams data, Action<CellBasicItemParams> callback = null)
	{
		m_data = data;
		if (data != null)
		{
			data.noReddot = true;
			data.limitType = 2;
			data.qualityLineActive = true;
			data.bShowNumZero = true;
			data.callback = callback;
			m_moduleCellIocn.Value.SetDataContent(data, -1);
		}
	}

	public CellBasicItemParams GetData()
	{
		return m_data;
	}

	public void SetGeneral(int type, int id, int num, Action<CellBasicItemParams> callback = null)
	{
		SetDataContent(new CellBasicItemParams
		{
			itemType = type,
			itemId = id,
			itemNum = num,
			deadTime = ((AzurWorld.BagMgr.getItemNumByItemId(id) > 0) ? AzurWorld.BagMgr.getItem(id).deadTime : 0),
			bShowNumZero = true
		}, callback);
	}

	public void SetSelect(bool isSelect)
	{
		if (bind != null)
		{
			m_moduleCellIocn.Value.setSel(isSelect);
		}
	}

	public int GetItemId()
	{
		if (m_data == null)
		{
			return 0;
		}
		return m_data.itemId;
	}

	public void SetTagLimitNum(int num, int maxNum)
	{
		if (bind != null)
		{
			m_tag.Value = GetItemId() == 1;
			m_txtTag.Value = TDWordsTable.Get("ui_pageStamina_01", $"{num}", $"{maxNum}");
		}
	}
}
