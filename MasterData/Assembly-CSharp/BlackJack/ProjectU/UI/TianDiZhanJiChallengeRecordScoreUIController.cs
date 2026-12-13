using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeRecordScoreUIController : UIControllerBase
{
	private readonly GameObjectPool<TianDiZhanJiChallengeRecordHeroScoreItemUIController> m_heroScoreItemPool = new GameObjectPool<TianDiZhanJiChallengeRecordHeroScoreItemUIController>();

	[AutoBind("./DescriptionScrollView/Viewport/Content/ScoreGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroScoreItem;

	[AutoBind("./DescriptionScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroScoreItemRoot;

	[AutoBind("./MonsterScoreTitleGroup/MonsterNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killScoreText;

	[AutoBind("./PickUpScoreTitleGroup/PickUpText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemScoreText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroScoreItem.SetActive(value: false);
		m_heroScoreItemPool.Setup(m_heroScoreItem, m_heroScoreItemRoot);
	}

	public void RefreshView(TianDiZhanJiChallengeLevelInfo _1)
	{
		m_killScoreText.text = _1.DetailScoreInfo.KillMonsterScore.ToString();
		m_itemScoreText.text = _1.DetailScoreInfo.PickUpItemScore.ToString();
		m_heroScoreItemPool.Deactive();
		foreach (TianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in _1.DetailScoreInfo.CharacterScoreInfos)
		{
			m_heroScoreItemPool.Allocate().RefreshView(characterScoreInfo.Turn, characterScoreInfo.Score);
		}
	}
}
