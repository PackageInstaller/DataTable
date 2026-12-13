using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.WorldMap;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianReviewItemUIController : UIControllerBase
{
	private ConfigDataWayPointEventInfo m_wayPointEventConf;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_reviewButton;

	public bool IsComplete { get; set; }

	public ConfigDataWayPointEventInfo EventConf => m_wayPointEventConf;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowView(ConfigDataWayPointEventInfo _1, ConfigDataWayPointChapterInfo _1, int _1)
	{
		m_wayPointEventConf = _1;
		m_nameText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_levelText.text = _1.ChapterIndex + "-" + _1;
		bool flag = m_playerContext.GamePlayer._0024LrD(_1.ID);
		m_reviewButton.SetActiveSafely(flag);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reviewButton.onClick.AddListener(OnReviewCb);
	}

	private void OnReviewCb()
	{
		int wayPointId = EventConf.GetWayPointId();
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024KrD(wayPointId);
		if (wayPointInfo == null)
		{
			Debug.LogError("in OnReviewCb, wayPointInfo is null !");
			return;
		}
		WayPointEventInfo info = new WayPointEventInfo(EventConf.ID, wayPointInfo);
		Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, info, wayPointInfo, null, info.m_battleSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(info.m_battleSceneId);
		string text = ((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.DefaultNpcLevel.ToString() : "");
		string format;
		if (string.IsNullOrEmpty(text))
		{
			format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_EventReviewTip1);
			format = string.Format(format, ConfigDataUtils._0024kGb(EventConf.NameStrKey));
		}
		else
		{
			format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ReViewWayPointEventTip);
			format = string.Format(format, ConfigDataUtils._0024kGb(EventConf.NameStrKey), text);
		}
		MessageBox.Show(format, () =>
		{
			Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
		}, null);
	}
}
