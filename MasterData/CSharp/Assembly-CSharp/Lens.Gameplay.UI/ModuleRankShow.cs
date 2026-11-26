using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRankShow : UIModule
{
	private const string IMG_RANK_ICON = "img_rankIcon";

	private const string FILL_AMOUT_BAR_CUR = "fillAmout_barCur";

	private const string FILL_AMOUT_BAR2 = "fillAmout_bar2";

	private const string TXT_POINTS = "txt_points";

	private const string BTN_QUESTION = "btn_question";

	private const string TXT_RANK = "txt_rank";

	private const string ACTIVE_RANK_SHOW_DOWN = "active_rankShowDown";

	private const string ACTOVE_RANK_SHOW_TIP = "actove_rankShowTip";

	private const string ACTIVE_RANK_SHOW_UP = "active_rankShowUp";

	private const string TXT_RANK_SHOW_UP = "txt_rankShowUp";

	private const string IMG_RANK_ICON_TIP = "img_rankIconTip";

	private const string TXT_RANK_TIP = "txt_rankTip";

	private const string ACTIVE_RANK_CHANGE = "active_rankChange";

	private const string ACTIVE_RANK_CHANGE_TOGGLE = "active_rankChangeToggle";

	private const string TXT_RANK_CHANGE = "txt_rankChange";

	private const string IS_ON_RANK_CHANGE_TOGGLE = "IsOn_rankChangeToggle";

	private const string ACTIVE_MULTI_WIN = "active_multiWin";

	private const string TXT_MULTI_WIN = "txt_multiWin";

	private const string ACTIVE_POINTS = "active_points";

	private const string FILL_AMOUT_BAR_UP = "fillAmout_barUp";

	private const string FILL_AMOUT_BAR_DOWN = "fillAmout_barDown";

	private const string ACTIVE_BAR_UP = "active_barUp";

	private const string ACTIVE_BAR_DOWN = "active_barDown";

	private const string ACTIVE_BTN_QUESTION = "active_btnQuestion";

	private LImageBinderWrap<string> m_imgRankIcon;

	private LImageBinderWrapFloat m_fillAmoutBarCur;

	private LImageBinderWrapFloat m_fillAmoutBar2;

	private LTextMeshProUGUIBinderWrap<string> m_txtPoints;

	private LButtonBinderWrap<UnityAction> m_btnQuestion;

	private LTextMeshProUGUIBinderWrap<string> m_txtRank;

	private GameObjectBinderWrapBool m_activeRankShowDown;

	private GameObjectBinderWrapBool m_actoveRankShowTip;

	private GameObjectBinderWrapBool m_activeRankShowUp;

	private LTextMeshProUGUIBinderWrap<string> m_txtRankShowUp;

	private LImageBinderWrap<string> m_imgRankIconTip;

	private LTextMeshProUGUIBinderWrap<string> m_txtRankTip;

	private GameObjectBinderWrapBool m_activeRankChange;

	private GameObjectBinderWrapBool m_activeRankChangeToggle;

	private LTextMeshProUGUIBinderWrap<string> m_txtRankChange;

	private LToggleBinderWrapBool m_isOnRankChangeToggle;

	private GameObjectBinderWrapBool m_activeMultiWin;

	private LTextMeshProUGUIBinderWrap<string> m_txtMultiWin;

	private GameObjectBinderWrapBool m_activePoints;

	private LImageBinderWrapFloat m_fillAmoutBarUp;

	private LImageBinderWrapFloat m_fillAmoutBarDown;

	private GameObjectBinderWrapBool m_activeBarUp;

	private GameObjectBinderWrapBool m_activeBarDown;

	private GameObjectBinderWrapBool m_activeBtnQuestion;

	private int m_curRank;

	private TDKiboDuelCompetitionRank m_conf;

	private int m_preRank;

	private TDKiboDuelCompetitionRank m_confPre;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRankIcon = new LImageBinderWrap<string>("img_rankIcon", bind);
		m_fillAmoutBarCur = new LImageBinderWrapFloat("fillAmout_barCur", bind);
		m_fillAmoutBar2 = new LImageBinderWrapFloat("fillAmout_bar2", bind);
		m_txtPoints = new LTextMeshProUGUIBinderWrap<string>("txt_points", bind);
		m_btnQuestion = new LButtonBinderWrap<UnityAction>("btn_question", bind);
		m_txtRank = new LTextMeshProUGUIBinderWrap<string>("txt_rank", bind);
		m_activeRankShowDown = new GameObjectBinderWrapBool("active_rankShowDown", bind);
		m_actoveRankShowTip = new GameObjectBinderWrapBool("actove_rankShowTip", bind);
		m_activeRankShowUp = new GameObjectBinderWrapBool("active_rankShowUp", bind);
		m_txtRankShowUp = new LTextMeshProUGUIBinderWrap<string>("txt_rankShowUp", bind);
		m_imgRankIconTip = new LImageBinderWrap<string>("img_rankIconTip", bind);
		m_txtRankTip = new LTextMeshProUGUIBinderWrap<string>("txt_rankTip", bind);
		m_activeRankChange = new GameObjectBinderWrapBool("active_rankChange", bind);
		m_activeRankChangeToggle = new GameObjectBinderWrapBool("active_rankChangeToggle", bind);
		m_txtRankChange = new LTextMeshProUGUIBinderWrap<string>("txt_rankChange", bind);
		m_isOnRankChangeToggle = new LToggleBinderWrapBool("IsOn_rankChangeToggle", bind);
		m_activeMultiWin = new GameObjectBinderWrapBool("active_multiWin", bind);
		m_txtMultiWin = new LTextMeshProUGUIBinderWrap<string>("txt_multiWin", bind);
		m_activePoints = new GameObjectBinderWrapBool("active_points", bind);
		m_fillAmoutBarUp = new LImageBinderWrapFloat("fillAmout_barUp", bind);
		m_fillAmoutBarDown = new LImageBinderWrapFloat("fillAmout_barDown", bind);
		m_activeBarUp = new GameObjectBinderWrapBool("active_barUp", bind);
		m_activeBarDown = new GameObjectBinderWrapBool("active_barDown", bind);
		m_activeBtnQuestion = new GameObjectBinderWrapBool("active_btnQuestion", bind);
	}

	public override void Created()
	{
		m_btnQuestion.Add = OnClickQuestion;
	}

	public void RefreshView(EKiboArenaRankShowType type, int curPoints, int prePoints = 0, bool isUp = false, int multiWin = 0)
	{
		m_curRank = CalRankByPoints(curPoints);
		m_conf = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(m_curRank);
		m_imgRankIcon.Value = m_conf.icon[0];
		m_imgRankIconTip.Value = m_conf.icon[0];
		int key = CalRankByPoints(prePoints);
		m_confPre = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(key);
		switch (type)
		{
		case EKiboArenaRankShowType.Entrance:
			RefreshRankShowEntrance(curPoints);
			break;
		case EKiboArenaRankShowType.Win:
			RefreshRankShowWin(curPoints, prePoints, multiWin);
			break;
		case EKiboArenaRankShowType.Lose:
			RefreshRankShowLose(curPoints, prePoints);
			break;
		case EKiboArenaRankShowType.ChangePre:
			RefreshRankShowChangePre(curPoints, isUp);
			break;
		case EKiboArenaRankShowType.ChangeEnd:
			RefreshRankShowChangeEnd(curPoints, isUp);
			break;
		case EKiboArenaRankShowType.RankReset:
			RefreshRankShowReset(curPoints);
			break;
		}
	}

	private void RefreshRankShowEntrance(int curPoints)
	{
		m_activeRankShowDown.Value = true;
		m_activePoints.Value = true;
		int rankStartScore = TDKiboDuelCompetitionRankTable.GetRankStartScore(m_curRank);
		int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(m_curRank);
		int num = curPoints - rankStartScore;
		int num2 = rankEndScore - rankStartScore;
		m_txtRank.Value = m_conf.name.value;
		m_txtPoints.Value = $"{curPoints}/{rankEndScore}";
		m_fillAmoutBarCur.Value = ((num2 == 0) ? 1f : ((float)num / (float)num2));
	}

	private void RefreshRankShowWin(int curPoints, int prePoints, int multiWin)
	{
		m_activeRankShowUp.Value = true;
		m_activePoints.Value = true;
		m_activeMultiWin.Value = multiWin > 1;
		m_txtMultiWin.Value = TDWordsTable.Get("ui_kiboDuel_70", multiWin);
		m_activeBarUp.Value = true;
		int rankStartScore = TDKiboDuelCompetitionRankTable.GetRankStartScore(m_curRank);
		int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(m_curRank);
		int num = curPoints - rankStartScore;
		int num2 = prePoints - rankStartScore;
		int num3 = rankEndScore - rankStartScore;
		m_txtRankShowUp.Value = m_conf.name.value;
		m_txtPoints.Value = $"{curPoints}(+{curPoints - prePoints})/{rankEndScore}";
		m_fillAmoutBarCur.Value = (float)num2 / (float)num3;
		m_fillAmoutBarUp.Value = (float)num / (float)num3;
	}

	private void RefreshRankShowLose(int curPoints, int prePoints)
	{
		m_activeRankShowUp.Value = true;
		m_activePoints.Value = true;
		m_activeBarDown.Value = true;
		string value = m_conf.rankTip.value;
		if (!string.IsNullOrEmpty(value))
		{
			m_actoveRankShowTip.Value = true;
			m_txtRankTip.Value = value;
		}
		int rankStartScore = TDKiboDuelCompetitionRankTable.GetRankStartScore(m_curRank);
		int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(m_curRank);
		int num = curPoints - rankStartScore;
		int num2 = prePoints - rankStartScore;
		int num3 = rankEndScore - rankStartScore;
		m_txtRankShowUp.Value = m_conf.name.value;
		m_txtPoints.Value = $"{curPoints}(-{prePoints - curPoints})/{rankEndScore}";
		m_fillAmoutBarCur.Value = (float)num / (float)num3;
		m_fillAmoutBarDown.Value = (float)num2 / (float)num3;
	}

	private void RefreshRankShowChangePre(int prePoints, bool isUp)
	{
		m_activeRankShowDown.Value = true;
		m_activeRankChange.Value = true;
		m_txtRankChange.Value = (isUp ? TDWordsTable.Get("ui_kiboDuel_68") : TDWordsTable.Get("ui_kiboDuel_69"));
		m_txtRank.Value = m_confPre.name.value;
		m_imgRankIcon.Value = m_confPre.icon[0];
		m_activeBtnQuestion.Value = false;
	}

	private void RefreshRankShowChangeEnd(int curPoints, bool isUp)
	{
		m_activeRankShowDown.Value = true;
		m_activeRankChangeToggle.Value = true;
		m_isOnRankChangeToggle.Value = isUp;
		m_txtRank.Value = m_conf.name.value;
		m_imgRankIcon.Value = m_conf.icon[0];
		m_activeBtnQuestion.Value = false;
	}

	private void RefreshRankShowReset(int curPoints)
	{
		m_activeRankShowUp.Value = true;
		m_txtRankShowUp.Value = m_conf.name.value;
	}

	private void OnClickQuestion()
	{
		UIManager.Open("pageKiboDuelRankShow");
	}

	private int CalRankByPoints(int points)
	{
		int count = TDKiboDuelCompetitionRankTable.GetCount();
		for (int i = 0; i < count; i++)
		{
			int id = TDKiboDuelCompetitionRankTable.GetId(i);
			int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(id);
			if (points < rankEndScore)
			{
				return id;
			}
		}
		return TDKiboDuelCompetitionRankTable.GetId(count - 1);
	}
}
