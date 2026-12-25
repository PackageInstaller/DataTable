using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryEventDescItem : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_eventDescState;

	[AutoBind("./DescText/EventText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventDecsText;

	[AutoBind("./DescText/EffectText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventEffectText;

	[AutoBind("./DescText/EffectText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventEffectObj;

	[AutoBind("./End", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_endObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(Rarity p1, string p2, string p3 = null, bool p4 = false)
	{
		m_eventDecsText.SetActiveSafely(p2: true);
		m_eventDecsText.SetTextSafely(p2);
		if (p3 == null || p3.Length == 0)
		{
			m_eventEffectObj.SetActiveSafely(p2: false);
		}
		else
		{
			m_eventEffectObj.SetActiveSafely(p2: true);
			m_eventEffectText.SetTextSafely(p3);
		}
		m_endObj.SetActiveSafely(p4);
		if (p1 < Rarity.Rarity_R)
		{
			p1 = Rarity.Rarity_R;
		}
		m_eventDescState.SetToUIStateExtra(UIUtility.GetRarityStateName(p1));
	}
}
