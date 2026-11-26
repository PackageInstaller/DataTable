using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellElementGroup : UIModule
{
	protected const string ACTIVE_SINGLE_ELEMENT = "active_SingleElement";

	protected const string IMG_MAIN_ELEMENT_BG = "img_MainElementBG";

	protected const string IMG_SUB_ELEMENT_BG = "img_SubElementBG";

	protected const string IMG_ELEMENT_BG = "img_ElementBG";

	protected const string ACTIVE_DOUBLE_ELEMENT = "active_DoubleElement";

	protected GameObjectBinderWrapBool m_activeSingleElement;

	protected LImageBinderWrap<string> m_imgMainElementBg;

	protected LImageBinderWrap<string> m_imgSubElementBg;

	protected LImageBinderWrap<string> m_imgElementBg;

	protected GameObjectBinderWrapBool m_activeDoubleElement;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSingleElement = new GameObjectBinderWrapBool("active_SingleElement", bind);
		m_imgMainElementBg = new LImageBinderWrap<string>("img_MainElementBG", bind);
		m_imgSubElementBg = new LImageBinderWrap<string>("img_SubElementBG", bind);
		m_imgElementBg = new LImageBinderWrap<string>("img_ElementBG", bind);
		m_activeDoubleElement = new GameObjectBinderWrapBool("active_DoubleElement", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void Refresh(int heroConfigID, int iconType = 1)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigID);
		if (data == null)
		{
			m_activeSingleElement.Value = false;
			m_activeDoubleElement.Value = false;
			return;
		}
		TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element);
		if (data2 == null || data2.elementIcon == null)
		{
			m_activeSingleElement.Value = false;
			m_activeDoubleElement.Value = false;
			return;
		}
		int subElement = data.subElement;
		if (subElement > 0)
		{
			m_activeSingleElement.Value = false;
			m_activeDoubleElement.Value = true;
			TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(subElement);
			switch (iconType)
			{
			case 1:
				if (data2.elementIcon.Length >= 1)
				{
					m_imgMainElementBg.Value = data2.elementIcon[0];
				}
				if (data3 != null && data3.elementIcon != null && data3.elementIcon.Length >= 2)
				{
					m_imgSubElementBg.Value = data3.elementIcon[1];
				}
				break;
			case 2:
				if (data2.teamElementIcon.Length >= 1)
				{
					m_imgMainElementBg.Value = data2.teamElementIcon[0];
				}
				if (data3 != null && data3.teamElementIcon != null && data3.teamElementIcon.Length >= 2)
				{
					m_imgSubElementBg.Value = data3.teamElementIcon[1];
				}
				break;
			}
			return;
		}
		m_activeSingleElement.Value = true;
		m_activeDoubleElement.Value = false;
		switch (iconType)
		{
		case 1:
			if (data2.elementIcon.Length >= 3)
			{
				m_imgElementBg.Value = data2.elementIcon[2];
			}
			break;
		case 2:
			if (data2.teamElementIcon.Length >= 3)
			{
				m_imgElementBg.Value = data2.teamElementIcon[2];
			}
			break;
		}
	}
}
