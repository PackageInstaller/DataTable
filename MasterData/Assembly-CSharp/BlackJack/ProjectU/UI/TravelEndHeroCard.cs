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

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetLeaderStyle(bool _1)
	{
		m_leaderTextGroup.SetActiveSafely(_1);
	}

	public void SetExpSlider(float _1)
	{
		m_imgExpProgress.SetFillAmountSafely(Mathf.Clamp01(_1));
	}

	public void SetExpIncreaseText(int _1)
	{
		m_txtExpIncrease.SetTextSafely(_1);
	}

	public void SetLevelText(int _1)
	{
		m_txtLevel.SetTextSafely(_1);
	}
}
