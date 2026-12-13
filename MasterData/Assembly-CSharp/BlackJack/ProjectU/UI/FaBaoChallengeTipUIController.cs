using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeTipUIController : UIControllerBase
{
	public CloseSelfUIWhenClickOut m_closeSelfUI;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descGroup;

	[AutoBind("./DescGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeSelfUI = m_descGroup.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUI.AddSelfUIFromRoot(gameObject);
		m_closeSelfUI.EventOnCloseUI += () =>
		{
			m_descGroup.SetActiveSafely(_1: false);
		};
		m_btn.OnClick.AddListener(() =>
		{
			if (!m_closeSelfUI.m_isOpen)
			{
				m_descGroup.SetActiveSafely(_1: true);
				m_closeSelfUI.OpenUI();
			}
		});
	}

	public void Init()
	{
		m_descGroup.SetActiveSafely(_1: false);
		BattleActorFaBao battleActorFaBao = BattleHelper._0024TUb();
		ConfigDataFaBaoLevelInfo levelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(battleActorFaBao._0024Hj()).GetLevelInfo(battleActorFaBao._0024hj().CurLevel.Level);
		ConfigDataFaBaoChallengeFabaoLevelInfo configDataFaBaoChallengeFabaoLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeFabaoLevelInfo(levelInfo.ID);
		if (configDataFaBaoChallengeFabaoLevelInfo != null)
		{
			m_text.text = configDataFaBaoChallengeFabaoLevelInfo.RecoveDesc;
		}
	}
}
