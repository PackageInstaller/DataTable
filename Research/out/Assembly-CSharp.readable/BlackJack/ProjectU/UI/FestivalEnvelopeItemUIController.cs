using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalEnvelopeItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailState;

	[AutoBind("./Detail/From1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	[AutoBind("./Detail/From1/PlayerNameGroup/PlayerName", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_playerName;

	[AutoBind("./Detail/From2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_from2;

	public void ShowItem(ReceiveWordInfo p1)
	{
		m_detailState.SetToUIStateExtra((p1.m_source == ReceiveWordSource.Friend) ? "From1" : "From2");
		if (p1.m_source == ReceiveWordSource.Friend && FestivalStaticVar.GetUserById(p1.m_friendUserId) != null && m_playerName != null)
		{
			m_playerName.text = FestivalStaticVar.GetUserById(p1.m_friendUserId).Name;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(p1.m_wordId);
		m_valueText.text = configDataWordsAuspiciousInfo.Word;
	}

	public void SetShowState(Action p1)
	{
		m_panelState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
