using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaResultActorItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_expValueText;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headImage;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_expFillImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetInfo(BattleResultDataCollection.ActorResultInfo _1)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1.id);
		UIUtility.SetHeadIcon(m_headImage, _1.id);
		m_expValueText.text = LevelExpUtility.GetDifferenceTotalExp(LevelExpUtility.EExpType.Character, staticActor._0024fbC(), staticActor._0024bGd(), _1.preLevel, _1.preExp).ToString();
		m_levelText.text = staticActor._0024fbC().ToString();
		int levelExp = LevelExpUtility.GetLevelExp(LevelExpUtility.EExpType.Character, staticActor._0024fbC());
		if (levelExp > 0)
		{
			m_expFillImage.fillAmount = Mathf.Clamp01((float)staticActor._0024bGd() / (float)levelExp);
		}
		else
		{
			m_expFillImage.fillAmount = 1f;
		}
	}
}
