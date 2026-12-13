using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBattleTopUICtrl : UIControllerBase
{
	private const string StateIn = "In";

	private const string StateOut = "Out";

	private int m_leftScore;

	private int m_rightScore;

	private TaiWuXiShuaiBattleTopProcessUICtrl m_leftProcessCtrl;

	private TaiWuXiShuaiBattleTopProcessUICtrl m_rightProcessCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./LeftNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_leftNameText;

	[AutoBind("./RightNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rightNameText;

	[AutoBind("./SorceText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText;

	[AutoBind("./LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftGroup;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftProcessCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiBattleTopProcessUICtrl>(m_leftGroup);
		m_rightProcessCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiBattleTopProcessUICtrl>(m_rightGroup);
	}

	public override void Clear()
	{
		m_leftProcessCtrl?.Clear();
		m_rightProcessCtrl?.Clear();
		base.Clear();
	}

	public void ShowPrepare()
	{
		Reset();
		m_state.SetToUIStateExtra("Out");
	}

	public void ShowReplay()
	{
		Reset();
		m_state.SetToUIStateExtra("In");
	}

	public void RefreshFighterNames(string _1, string _1)
	{
		m_leftNameText.text = _1;
		m_rightNameText.text = _1;
	}

	public void AddScore(bool _1)
	{
		if (_1)
		{
			m_leftScore++;
		}
		else
		{
			m_rightScore++;
		}
		RefreshScore();
	}

	public void RefreshProcess(bool _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		(_1 ? m_leftProcessCtrl : m_rightProcessCtrl)?.Refresh(_1, _1, _1, _1, _1, _1, _1);
	}

	private void Reset()
	{
		RefreshFighterNames(string.Empty, string.Empty);
		m_leftScore = 0;
		m_rightScore = 0;
		RefreshScore();
		m_leftProcessCtrl?.Reset();
		m_rightProcessCtrl?.Reset();
	}

	private void RefreshScore()
	{
		m_scoreText.text = $"{m_leftScore}:{m_rightScore}";
	}
}
