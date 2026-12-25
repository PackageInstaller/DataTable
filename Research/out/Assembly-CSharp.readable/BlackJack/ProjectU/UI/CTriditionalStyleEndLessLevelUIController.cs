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

	public void UpdateInfo(int p1, bool p2, int p3)
	{
		m_levelId = p1;
		m_maxScore.SetTextSafely(p3);
		ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(p1);
		m_levelName.SetTextSafely(configDataCTriditionalStyleLevelInfo.LevelName);
		CommonUIStateController levelUnlockState = m_levelUnlockState;
		string p4;
		if (p2)
		{
			p4 = ((p3 > 0) ? "Number" : "Normal");
		}
		else
		{
			p4 = "Grey";
		}
		levelUnlockState.SetToUIStateExtra(p4);
	}

	private void OnLevelClick()
	{
		ActionOnLevelClick?.Invoke(m_levelId);
	}
}
