using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssAffixItemController : UIControllerBase
{
	private int m_affixId;

	public Action<int> ActionOnAffixBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_affixBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_affixBtn.AddClickListener(OnAffixBtnClick);
	}

	public void FillItem(int p1)
	{
		m_affixId = p1;
		ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(p1);
		m_affixName.SetTextSafely(ConfigDataUtils._0024Shb(configDataAffixInfo.NameStrKey));
	}

	private void OnAffixBtnClick()
	{
		if (ActionOnAffixBtnClick != null && m_affixId > 0)
		{
			ActionOnAffixBtnClick(m_affixId);
		}
	}
}
