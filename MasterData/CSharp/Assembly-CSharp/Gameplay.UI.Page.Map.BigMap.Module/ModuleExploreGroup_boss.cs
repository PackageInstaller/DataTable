using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleExploreGroup_boss : UIModule
{
	private const string TOGGLE_FINISH = "toggle_finish";

	private const string TXT_NAME_ON = "txt_nameOn";

	private const string TXT_NAME_OFF = "txt_nameOff";

	private const string LIST_BOSS_DETAIL = "list_bossDetail";

	private LToggleBinderWrapBool m_toggleFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private LListBinderModuleWrap<CellExploreBoss> m_listBossDetail;

	private const string ShadowPathFormat = "UI/Atlas/Explore/tex_explore_icon_{0}_a.png";

	private readonly List<ExploreBossSightCellData> m_items = new List<ExploreBossSightCellData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_listBossDetail = new LListBinderModuleWrap<CellExploreBoss>("list_bossDetail", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBossDetail.Dispose();
	}

	public override void Created()
	{
		m_listBossDetail.SetOnAddAction(OnAddBossDetail);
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
				string firstResource = ExploreLuaHelper.GetFirstResource(groupDatum.exploreIcon);
				string iconOff = firstResource;
				string iconShadowToken = ExploreGroupUtility.GetIconShadowToken(firstResource);
				if (!string.IsNullOrEmpty(iconShadowToken))
				{
					iconOff = $"UI/Atlas/Explore/tex_explore_icon_{iconShadowToken}_a.png";
				}
				m_items.Add(new ExploreBossSightCellData
				{
					id = groupDatum.id,
					toggle_finish = flag,
					iconOn = firstResource,
					iconOff = iconOff,
					data = groupDatum,
					detailType = MapExploreDetailType.Boss
				});
				if (flag)
				{
					num++;
				}
				num2 += groupDatum.fillercount;
			}
		}
		int num4 = ((num > num2) ? num2 : num);
		string value = $"{data?.name ?? string.Empty}【{num4}/{num2}】";
		m_toggleFinish.Value = num >= num2 && num > 0;
		m_txtNameOn.Value = value;
		m_txtNameOff.Value = value;
		m_listBossDetail.Count = m_items.Count;
	}

	private void OnAddBossDetail(GameObject go, int index, bool isReload, CellExploreBoss cell)
	{
		if (cell != null && index >= 0 && index < m_items.Count)
		{
			cell.SetDataContent(m_items.get_Item(index), index);
		}
	}
}
