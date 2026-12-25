using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoFuMoPropertyItemUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void Init()
	{
	}

	public void Refresh(ConfigDataActorBufInfo p1)
	{
		if (p1 != null)
		{
			m_descTxt.text = ConfigDataUtils._0024Shb(p1.BuffDescStrKey);
		}
		else
		{
			m_descTxt.text = string.Empty;
		}
	}

	public void Refresh(string p1)
	{
		m_descTxt.text = p1;
	}
}
