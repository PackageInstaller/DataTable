using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AffixDescController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Group1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Group1/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgBtn.AddClickListener(OnBgBtnClick);
	}

	public void Show(int _1, Transform _1)
	{
		gameObject.transform.position = _1.transform.position;
		ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(_1);
		if (configDataAffixInfo != null)
		{
			m_title.SetTextSafely(ConfigDataUtils._0024MGb(configDataAffixInfo.NameStrKey));
			m_desc.SetTextSafely(ConfigDataUtils._0024MGb(configDataAffixInfo.DescStrKey));
		}
		else
		{
			m_title.SetTextSafely(string.Empty);
			m_desc.SetTextSafely(string.Empty);
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	private void OnBgBtnClick()
	{
		m_mainState.SetToUIStateExtra("Close");
	}
}
