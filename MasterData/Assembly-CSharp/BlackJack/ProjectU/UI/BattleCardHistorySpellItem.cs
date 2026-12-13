using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHistorySpellItem : BattleCardHistoryItemUIBase
{
	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_desScrollView;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDecText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetLinkTextEvent(Action<string, string> _1)
	{
		m_skillDecText.OnLinkClick.RemoveAllListeners();
		m_skillDecText.OnLinkClick.AddListener((string arg, string arg2) =>
		{
			if (_1 != null)
			{
				_1(arg, arg2);
			}
		});
	}

	public override void RefreshUI(CardRecord _1)
	{
		base.RefreshUI(_1);
		m_desScrollView.ScrollToTop();
		m_skillDecText.text = m_cardInstanceIfo.SpellCardConfig.EffectDesc;
	}
}
