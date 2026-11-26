using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Cell;

public class CellEntriesInfo : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected const string RECT_CELL_ENTRIES_INFO = "rectCellEntriesInfo";

	protected RectTransform m_rectCellEntriesInfo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectCellEntriesInfo = bind.GetComponent<RectTransform>("rectCellEntriesInfo");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
	}

	public override void Created()
	{
	}

	public void SetPropertyId(int entryId)
	{
		int num = 0;
		if (TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetInstance().HasKey(entryId))
		{
			TDEnemyPropertyskill data = TDBaseTable<TDEnemyPropertyskillTable, TDEnemyPropertyskill, int>.GetData(entryId);
			if (data.elementId > 0)
			{
				num = data.elementId;
			}
			if (TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().HasKey(num))
			{
				TDBuffInfo data2 = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(num);
				string[] unitId = data2.unitId;
				if (unitId != null && unitId.Length != 0)
				{
					m_imgIcon.Value = unitId[0];
				}
				m_txtName.Value = data2.name.value;
				m_txtDesc.Value = data2.desc.value;
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectCellEntriesInfo);
			}
			else
			{
				MJLog.LogError("BuffInfoTable配置表中没有配置该buffId:{0}", num, ELogModule.Map);
			}
		}
		else
		{
			MJLog.LogError("EnemyPropertyskillTable配置表中没有配置该entryId:{0}", entryId, ELogModule.Map);
		}
	}
}
