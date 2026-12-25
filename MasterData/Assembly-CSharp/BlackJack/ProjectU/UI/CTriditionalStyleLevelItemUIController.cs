using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleLevelItemUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelUnlockState;

	[AutoBind("./PassText", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_levelPassTag;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelName;

	public Action<int> ActionOnLevelClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelBtn.AddClickListener(OnLevelClick);
	}

	public void UpdateInfo(int p1, bool p2, bool p3)
	{
		m_levelId = p1;
		m_levelPassTag.SetActiveSafely(p3);
		m_levelUnlockState.SetToUIStateExtra(p2 ? "Unlock" : "Lock");
		ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(p1);
		m_levelName.SetTextSafely(configDataCTriditionalStyleLevelInfo.LevelName);
	}

	private void OnLevelClick()
	{
		ActionOnLevelClick?.Invoke(m_levelId);
	}
}
