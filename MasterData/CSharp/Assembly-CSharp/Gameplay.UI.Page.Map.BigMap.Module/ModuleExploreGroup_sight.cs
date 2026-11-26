using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleExploreGroup_sight : UIModule
{
	private const string TOGGLE_FINISH = "toggle_finish";

	private const string TXT_NAME_ON = "txt_nameOn";

	private const string TXT_NAME_OFF = "txt_nameOff";

	private const string LIST_SIGHT_DETAIL = "list_sightDetail";

	private LToggleBinderWrapBool m_toggleFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private LListBinderModuleWrap<CellExploreSight> m_listSightDetail;

	private readonly List<ExploreBossSightCellData> m_items = new List<ExploreBossSightCellData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_listSightDetail = new LListBinderModuleWrap<CellExploreSight>("list_sightDetail", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSightDetail.Dispose();
	}

	public override void Created()
	{
		m_listSightDetail.SetOnAddAction(OnAddSightDetail);
	}

	public void SetDataContent(ExploreGroupContentData data)
	{
		m_items.Clear();
		int num = 0;
		int num2 = 0;
		if (data?.groupData != null)
		{
			foreach (TDExplore groupDatum in data.groupData)
			{
				bool flag = ExploreGroupUtility.TryGetMissionInfo(groupDatum.id, out var complete, out var _) & complete;
				if (flag)
				{
					num++;
				}
				m_items.Add(new ExploreBossSightCellData
				{
					id = groupDatum.id,
					toggle_finish = flag,
					iconOn = ExploreLuaHelper.GetFirstResource(groupDatum.exploreIcon),
					iconOff = ExploreLuaHelper.GetFirstResource(groupDatum.exploreIcon),
					data = groupDatum,
					detailType = MapExploreDetailType.Sight
				});
				num2++;
			}
		}
		int num4 = ((num > num2) ? num2 : num);
		string value = $"{data?.name ?? string.Empty}【{num4}/{num2}】";
		m_toggleFinish.Value = num >= num2 && num > 0;
		m_txtNameOn.Value = value;
		m_txtNameOff.Value = value;
		m_listSightDetail.Count = m_items.Count;
	}

	private void OnAddSightDetail(GameObject go, int index, bool isReload, CellExploreSight cell)
	{
		if (cell != null && index >= 0 && index < m_items.Count)
		{
			cell.SetDataContent(m_items.get_Item(index), index);
		}
	}
}
