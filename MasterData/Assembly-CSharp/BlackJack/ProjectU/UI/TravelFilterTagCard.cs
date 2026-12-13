using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelFilterTagCard : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggleTag;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTagName;

	[AutoBind("./BgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBg;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHighlight;

	public HomeTravelCharacterTagType Tag { get; private set; }

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void Inflate(HomeTravelCharacterTagType _1, bool _1, Action<UIControllerBase, bool> _1, ToggleGroup _1)
	{
		Tag = _1;
		SetToggleValueChangedListener("m_toggleTag", null);
		m_toggleTag.group = _1;
		m_toggleTag.isOn = _1;
		m_imgHighlight.SetActiveSafely(_1);
		TravelUIUtility.SetFilterTagNameText(m_txtTagName, _1);
		SetToggleValueChangedListener("m_toggleTag", _1);
	}
}
