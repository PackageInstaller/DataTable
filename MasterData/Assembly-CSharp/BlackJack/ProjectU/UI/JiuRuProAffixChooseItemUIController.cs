using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProAffixChooseItemUIController : UIControllerBase
{
	private int m_affixId;

	private int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Select", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	public event Action<int, int> EventOnButtonClick;

	public void Init()
	{
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1, int _1, bool _1, bool _1)
	{
		m_affixId = _1;
		m_index = _1;
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal");
		m_stateCtrl.SetToUIStateExtra(_1 ? "Active" : "Normal");
		ConfigDataJiuRuProAffixInfo configDataJiuRuProAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(m_affixId);
		if (configDataJiuRuProAffixInfo != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(configDataJiuRuProAffixInfo.Icon);
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_affixId, m_index);
		}
	}
}
