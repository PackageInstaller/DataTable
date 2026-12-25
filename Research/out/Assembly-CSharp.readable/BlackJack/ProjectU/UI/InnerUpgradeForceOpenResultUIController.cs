using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceOpenResultUIController : UIControllerBase
{
	private int m_endCount;

	private float m_duration;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/TopGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countTxt;

	[AutoBind("./Detail/TopGroup/FontGroup/Qi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./Detail/TopGroup/FontGroup/Jin", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./Detail/TopGroup/FontGroup/Chong", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text3;

	[AutoBind("./Detail/TopGroup/FontGroup/Ying", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void Update()
	{
		if (m_endCount < 1)
		{
			return;
		}
		m_duration += Time.unscaledDeltaTime;
		float num = 0.6f;
		if (!(m_duration < num))
		{
			float num2 = 1.2f;
			float num3 = m_duration - num;
			float f = Mathf.Lerp(0f, m_endCount, num3 / num2);
			if (num3 > num2)
			{
				f = m_endCount;
				m_duration = 0f;
				m_endCount = 0;
			}
			m_countTxt.text = Mathf.FloorToInt(f).ToString();
		}
	}

	public void StartCountAni(int p1)
	{
		m_endCount = (InnerFakeStaticActorHelper.GetStaticActor(p1)?._0024dnd())?.TotalCount ?? 0;
		m_duration = 0f;
	}

	public void ResetCountText(int p1)
	{
		int num = (InnerFakeStaticActorHelper.GetStaticActor(p1)?._0024dnd())?.TotalCount ?? 0;
		Dictionary<int, ConfigDataInnerForceRefinedCountInfo> allConfigDataInnerForceRefinedCountInfo = ConfigDataLoader.Instance.GetAllConfigDataInnerForceRefinedCountInfo();
		ConfigDataInnerForceRefinedCountInfo configDataInnerForceRefinedCountInfo = null;
		foreach (KeyValuePair<int, ConfigDataInnerForceRefinedCountInfo> item in allConfigDataInnerForceRefinedCountInfo)
		{
			if (item.Value.Count == num)
			{
				configDataInnerForceRefinedCountInfo = item.Value;
				break;
			}
		}
		m_countTxt.text = "0";
		m_endCount = 0;
		m_duration = 0f;
		if (configDataInnerForceRefinedCountInfo != null)
		{
			string text = ConfigDataUtils._0024Shb(configDataInnerForceRefinedCountInfo.DescStrKey);
			m_text1.text = ((text.Length > 0) ? text.Substring(0, 1) : "");
			m_text2.text = ((text.Length > 1) ? text.Substring(1, 1) : "");
			m_text3.text = ((text.Length > 2) ? text.Substring(2, 1) : "");
			m_text4.text = ((text.Length > 3) ? text.Substring(3, 1) : "");
		}
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
