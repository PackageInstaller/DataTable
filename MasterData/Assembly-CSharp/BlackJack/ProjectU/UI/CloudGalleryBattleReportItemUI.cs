using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleReportItemUI : UIControllerBase
{
	public GameObjectPool<CloudGalleryBattleReportActorItem> m_actorPool = new GameObjectPool<CloudGalleryBattleReportActorItem>();

	[AutoBind("./AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./AmountGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreTextNone;

	[AutoBind("./HeroGroup/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroItem;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./BGGroup/TextMask/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_indexText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorPool.Setup(m_heroItem, m_heroGroup);
	}

	public void RefreshUI(CloudGalleryLevelInfo p1, int p2)
	{
		m_actorPool.Deactive();
		m_indexText.text = UIUtility.GetOneToTenNumText(p2 + 1);
		if (p1.CompleteCharIdList.Count == 0)
		{
			m_scoreText.SetActiveSafely(p2: false);
			m_scoreTextNone.SetActiveSafely(p2: true);
			m_scoreTextNone.text = StringTableId.StringTableId_temporarilyNone.GetString();
			for (int i = 0; i < 5; i++)
			{
				m_actorPool.Allocate().SetEmpty();
			}
			return;
		}
		m_scoreTextNone.SetActiveSafely(p2: false);
		m_scoreText.SetActiveSafely(p2: true);
		m_scoreText.text = p1.ObtainedScore.ToString();
		for (int j = 0; j < 5; j++)
		{
			CloudGalleryBattleReportActorItem cloudGalleryBattleReportActorItem = m_actorPool.Allocate();
			if (j < p1.CompleteCharIdList.Count)
			{
				int p3 = p1.CompleteCharIdList.get_Item(j);
				cloudGalleryBattleReportActorItem.RefreshUI(p3);
			}
			else
			{
				cloudGalleryBattleReportActorItem.SetEmpty();
			}
		}
	}
}
