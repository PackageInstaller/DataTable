using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleEndLessLevelUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelUnlockState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelName;

	[AutoBind("./Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxScore;

	public Action<int> ActionOnLevelClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelBtn.AddClickListener(OnLevelClick);
	}

	public void UpdateInfo(int _1, bool _1, int _1)
	{
		m_levelId = _1;
		m_maxScore.SetTextSafely(_1);
		ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(_1);
		m_levelName.SetTextSafely(configDataCTriditionalStyleLevelInfo.LevelName);
		CommonUIStateController levelUnlockState = m_levelUnlockState;
		string text;
		if (_1)
		{
			text = ((_1 > 0) ? "Number" : "Normal");
		}
		else
		{
			text = "Grey";
		}
		levelUnlockState.SetToUIStateExtra(text);
	}

	private void OnLevelClick()
	{
		ActionOnLevelClick?.Invoke(m_levelId);
	}
}
