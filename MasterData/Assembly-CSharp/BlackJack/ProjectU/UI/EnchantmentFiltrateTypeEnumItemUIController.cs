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

	public void InitItem(Type p1, int p2)
	{
		m_filtrateType = p1;
		m_filtrateTypeEnum = p2;
		EventOnButtonClick = null;
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(List<int> p1)
	{
		bool flag = EnchantmentFiltrateInfo.IsFiltrateTypeEnumUnlock(m_filtrateType, m_filtrateTypeEnum);
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra((p1 != null && p1.Contains(m_filtrateTypeEnum)) ? "Select" : "Normal");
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
