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

	public void UpdateItem(Rarity _1, string _1, string _1 = null, bool _1 = false)
	{
		m_eventDecsText.SetActiveSafely(_1: true);
		m_eventDecsText.SetTextSafely(_1);
		if (_1 == null || _1.Length == 0)
		{
			m_eventEffectObj.SetActiveSafely(_1: false);
		}
		else
		{
			m_eventEffectObj.SetActiveSafely(_1: true);
			m_eventEffectText.SetTextSafely(_1);
		}
		m_endObj.SetActiveSafely(_1);
		if (_1 < Rarity.Rarity_R)
		{
			_1 = Rarity.Rarity_R;
		}
		m_eventDescState.SetToUIStateExtra(UIUtility.GetRarityStateName(_1));
	}
}
