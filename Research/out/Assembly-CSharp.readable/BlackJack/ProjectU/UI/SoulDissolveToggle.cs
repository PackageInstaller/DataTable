using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulDissolveToggle : UIControllerBase
{
	public bool m_bChecked;

	private Rarity m_soulRarity;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCheck;

	[AutoBind("./Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnCheck.AddClickListener(OnClick);
	}

	public void UpdateView(Rarity p1)
	{
		m_soulRarity = p1;
		if (m_bChecked)
		{
			m_uiStateCtrl.SetToUIStateExtra("Select");
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("Unselect");
		}
		List<Rarity> list = new List<Rarity>();
		if (p1 != Rarity.Rarity_None)
		{
			list.Add(p1);
		}
		int count = GameStaticVar.gamePlayer.GetCanDecomposeSouls(list, p1 == Rarity.Rarity_None).Count;
		m_itemCount.SetTextSafely(count);
	}

	public void OnClick()
	{
		m_bChecked = !m_bChecked;
		UpdateView(m_soulRarity);
	}
}
