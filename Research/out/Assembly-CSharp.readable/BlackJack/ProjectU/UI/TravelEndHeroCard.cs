using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelEndHeroCard : UIControllerBase
{
	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHead;

	[AutoBind("./LeaderTextGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_leaderTextGroup;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExpIncrease;

	[AutoBind("./ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgExpProgress;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetLeaderStyle(bool p1)
	{
		m_leaderTextGroup.SetActiveSafely(p1);
	}

	public void SetExpSlider(float p1)
	{
		m_imgExpProgress.SetFillAmountSafely(Mathf.Clamp01(p1));
	}

	public void SetExpIncreaseText(int p1)
	{
		m_txtExpIncrease.SetTextSafely(p1);
	}

	public void SetLevelText(int p1)
	{
		m_txtLevel.SetTextSafely(p1);
	}
}
