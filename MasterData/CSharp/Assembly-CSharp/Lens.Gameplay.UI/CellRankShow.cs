using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRankShow : UIModule
{
	protected const string TEXT_POINTS = "text_points";

	protected const string IMG_ICON = "img_icon";

	protected const string TEXT_RANK = "text_rank";

	protected const string ACTIVE_CUR = "active_cur";

	protected const string COLOR_POINTS = "color_points";

	protected const string COLOR_RANK = "color_rank";

	protected LTextMeshProUGUIBinderWrap<string> m_textPoints;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_textRank;

	protected GameObjectBinderWrapBool m_activeCur;

	protected LTextMeshProUGUIBinderWrapColor m_colorPoints;

	protected LTextMeshProUGUIBinderWrapColor m_colorRank;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textPoints = new LTextMeshProUGUIBinderWrap<string>("text_points", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_textRank = new LTextMeshProUGUIBinderWrap<string>("text_rank", bind);
		m_activeCur = new GameObjectBinderWrapBool("active_cur", bind);
		m_colorPoints = new LTextMeshProUGUIBinderWrapColor("color_points", bind);
		m_colorRank = new LTextMeshProUGUIBinderWrapColor("color_rank", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void Refresh(int rank, int curRank)
	{
		int rankStartScore = TDKiboDuelCompetitionRankTable.GetRankStartScore(rank);
		int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(rank);
		if (rankStartScore == rankEndScore)
		{
			m_textPoints.Value = $"{rankStartScore}";
		}
		else
		{
			m_textPoints.Value = $"{rankStartScore}——{rankEndScore}";
		}
		TDKiboDuelCompetitionRank data = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(rank);
		m_textRank.Value = data.name.value;
		m_imgIcon.Value = data.rankTipIcon[0];
		bool flag = rank == curRank;
		m_activeCur.Value = flag;
		if (flag)
		{
			ColorUtility.TryParseHtmlString("#527CAB", out var color);
			m_colorPoints.Value = color;
			ColorUtility.TryParseHtmlString("#8B4D4D", out var color2);
			m_colorRank.Value = color2;
		}
	}
}
