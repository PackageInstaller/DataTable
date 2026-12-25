using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultTianDiZhanJiScoreUIController : BattleResultProcessUIController
{
	[AutoBind("./RecordText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_newRecordRoot;

	[AutoBind("./TotalGroup/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_finalScoreText;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_actorScorePool;

	[AutoBind("./MonsterKillGroup/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_killScoreText;

	[AutoBind("./PickUpScoreGroup/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_pickScoreText;

	[AutoBind("./ChallengeScoreBonusGroup/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_addScoreText;

	private bool m_canStart;

	private BattleResultDataCollection m_collection;

	public override bool canStart => m_canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorScorePool.Init(OnActorPoolInit);
	}

	private void OnActorPoolInit(GameObjectPool.PoolObjHolder p1)
	{
		BattleResultTianDiZhanJiActorScoreUIController p2 = GameObjectUtility.AddControllerToGameObject<BattleResultTianDiZhanJiActorScoreUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_canStart = true;
		m_collection = p1;
		if (p1.tianDiZhanJiLevelInfo == null || p1.tianDiZhanJiLevelInfo.DetailScoreInfo == null)
		{
			return;
		}
		TianDiZhanJiChallengeLevelDetailScoreInfo detailScoreInfo = p1.tianDiZhanJiLevelInfo.DetailScoreInfo;
		detailScoreInfo.CharacterScoreInfos.Sort((TianDiZhanJiChallengeLevelCharacterScoreInfo tianDiZhanJiChallengeLevelCharacterScoreInfo2, TianDiZhanJiChallengeLevelCharacterScoreInfo tianDiZhanJiChallengeLevelCharacterScoreInfo) => tianDiZhanJiChallengeLevelCharacterScoreInfo.Turn.CompareTo(tianDiZhanJiChallengeLevelCharacterScoreInfo2.Turn));
		foreach (TianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in detailScoreInfo.CharacterScoreInfos)
		{
			m_actorScorePool.FetchComponent<BattleResultTianDiZhanJiActorScoreUIController>().UpdateView(characterScoreInfo.Turn + 1, characterScoreInfo.Score);
		}
		int score = m_collection.tianDiZhanJiLevelInfo.Score;
		m_newRecordRoot.SetActiveSafely(score > m_collection.preFinalScore);
		m_finalScoreText.text = score.ToString();
		m_killScoreText.text = detailScoreInfo.KillMonsterScore.ToString();
		m_pickScoreText.text = detailScoreInfo.PickUpItemScore.ToString();
		m_addScoreText.text = $"+{GameStaticVar.gamePlayer._0024ReD(p1.tianDiZhanJiLevelInfo) / 100}%";
	}
}
