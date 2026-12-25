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

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void Inflate(HomeTravelCharacterTagType p1, bool p2, Action<UIControllerBase, bool> p3, ToggleGroup p4)
	{
		Tag = p1;
		SetToggleValueChangedListener("m_toggleTag", null);
		m_toggleTag.group = p4;
		m_toggleTag.isOn = p2;
		m_imgHighlight.SetActiveSafely(p2);
		TravelUIUtility.SetFilterTagNameText(m_txtTagName, p1);
		SetToggleValueChangedListener("m_toggleTag", p3);
	}
}
