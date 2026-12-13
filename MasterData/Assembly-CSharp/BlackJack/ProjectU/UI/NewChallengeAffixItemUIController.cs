using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewChallengeAffixItemUIController : UIControllerBase
{
	public ConfigDataAffixInfo m_affixInfoConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public event Action<NewChallengeAffixItemUIController> OnClick;

	public void ShowView(ConfigDataAffixInfo _1)
	{
		m_affixInfoConf = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnButtonClick);
	}

	private void ShowInternal()
	{
		m_text.text = ConfigDataUtils._0024MGb(m_affixInfoConf.NameStrKey);
		m_ctrl.SetToUIStateExtra("White");
	}

	private void OnButtonClick()
	{
		if (OnClick != null)
		{
			OnClick(this);
		}
	}
}
