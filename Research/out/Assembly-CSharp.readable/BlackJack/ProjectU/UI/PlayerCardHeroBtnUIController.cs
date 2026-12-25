using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PlayerCardHeroBtnUIController : UIControllerBase
{
	private CharSimplestInfo m_charSimplestInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./NoHero", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_noHero;

	public int Index { get; private set; }

	public bool IsMySelf { get; private set; }

	public event Action<CharSimplestInfo, int> EventOnShowSimpleInfo;

	public void UpdateView(CharSimplestInfo p1, int p2, bool p3)
	{
		m_charSimplestInfo = p1;
		Index = p2;
		IsMySelf = p3;
		m_noHero.SetActiveSafely((m_charSimplestInfo == null) & p3);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnHeroClick);
	}

	private void OnHeroClick()
	{
		if ((IsMySelf || m_charSimplestInfo != null) && EventOnShowSimpleInfo != null)
		{
			EventOnShowSimpleInfo(m_charSimplestInfo, Index);
		}
	}
}
