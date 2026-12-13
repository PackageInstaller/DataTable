using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProAffixTagItemUIController : UIControllerBase
{
	private int m_affixId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public void Init()
	{
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1)
	{
		m_affixId = _1;
		ConfigDataJiuRuProAffixInfo configDataJiuRuProAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(m_affixId);
		if (configDataJiuRuProAffixInfo != null)
		{
			m_stateCtrl.SetToUIStateExtra(string.IsNullOrEmpty(configDataJiuRuProAffixInfo.StateName) ? "Common" : configDataJiuRuProAffixInfo.StateName);
			m_nameText.SetTextSafely(configDataJiuRuProAffixInfo.Name);
		}
	}

	private void OnButtonClick()
	{
		JiuRuProAffixDescUITask.StartUITask(m_affixId, gameObject);
	}
}
