using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultRefinerBloodUIController : BattleResultProcessUIController
{
	private BattleResultDataCollection m_collection;

	[AutoBind("./BloodGroup1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText0;

	[AutoBind("./BloodGroup1/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressBar0;

	[AutoBind("./BloodGroup2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText1;

	[AutoBind("./BloodGroup2/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressBar1;

	public override bool canStart => false;

	protected override void OnBeforeStartProcess()
	{
		if (m_collection.battleType == BattleType.BattleType_XiyouStory || m_collection.battleType == BattleType.BattleType_XiyouStoryBoss)
		{
			this.SetActiveSafely(p2: true);
			base.OnBeforeStartProcess();
		}
	}

	protected override void OnStartProcess()
	{
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_collection = p1;
		this.SetActiveSafely(p2: false);
		if (p1.battleType == BattleType.BattleType_XiyouStory || p1.battleType == BattleType.BattleType_XiyouStoryBoss)
		{
			XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
			int mosterRefinerHpMax = xiyouGameInfo.MosterRefinerHpMax;
			int beforeBattleRefinnerHp = p1.beforeBattleRefinnerHp;
			int mosterRefinerCurHp = xiyouGameInfo.MosterRefinerCurHp;
			m_valueText0.text = $"{beforeBattleRefinnerHp.ToString()}/{mosterRefinerHpMax.ToString()}";
			m_progressBar0.value = (float)beforeBattleRefinnerHp * 1f / (float)mosterRefinerHpMax;
			m_valueText1.text = $"{mosterRefinerCurHp.ToString()}/{mosterRefinerHpMax.ToString()}";
			m_progressBar1.value = (float)mosterRefinerCurHp * 1f / (float)mosterRefinerHpMax;
		}
	}
}
