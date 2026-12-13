using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentFiltrateTypeEnumItemUIController : UIControllerBase
{
	private Type m_filtrateType;

	private int m_filtrateTypeEnum;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public event Action<Type, int> EventOnButtonClick;

	public void InitItem(Type _1, int _1)
	{
		m_filtrateType = _1;
		m_filtrateTypeEnum = _1;
		EventOnButtonClick = null;
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(List<int> _1)
	{
		bool flag = EnchantmentFiltrateInfo.IsFiltrateTypeEnumUnlock(m_filtrateType, m_filtrateTypeEnum);
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra((_1 != null && _1.Contains(m_filtrateTypeEnum)) ? "Select" : "Normal");
		}
	}

	private void OnButtonClick()
	{
		if (EnchantmentFiltrateInfo.IsFiltrateTypeEnumUnlock(m_filtrateType, m_filtrateTypeEnum) && EventOnButtonClick != null)
		{
			EventOnButtonClick(m_filtrateType, m_filtrateTypeEnum);
		}
	}
}
