using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleMapLvCompareRow : UIModule
{
	private const string ACTIVE_TEXT = "active_Text";

	private const string TXT_VALUE = "txt_Value";

	private const string ACTIVE_ICON = "active_Icon";

	private const string IMG_ICON = "img_Icon";

	private const string ACTIVE_ARROW_UP = "active_ArrowUp";

	private const string ACTIVE_ARROW_DOWN = "active_ArrowDown";

	private const string TXT_Title = "txt_title";

	private GameObjectBinderWrapBool m_activeText;

	private LTextMeshProUGUIBinderWrap<string> m_txtValue;

	private GameObjectBinderWrapBool m_activeIcon;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_activeArrowUp;

	private GameObjectBinderWrapBool m_activeArrowDown;

	private LTextMeshProUGUIBinderWrap<string> m_txt_title;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeText = new GameObjectBinderWrapBool("active_Text", bind);
		m_txtValue = new LTextMeshProUGUIBinderWrap<string>("txt_Value", bind);
		m_activeIcon = new GameObjectBinderWrapBool("active_Icon", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_Icon", bind);
		m_activeArrowUp = new GameObjectBinderWrapBool("active_ArrowUp", bind);
		m_activeArrowDown = new GameObjectBinderWrapBool("active_ArrowDown", bind);
		m_txt_title = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
	}

	public void SetData(in MapLvCompareRowViewData data)
	{
		bool flag = !string.IsNullOrEmpty(data.ValueText);
		ref LTextMeshProUGUIBinderWrap<string> txtValue = ref m_txtValue;
		string value = (m_txtValue.Value = (flag ? (data.ValueText ?? string.Empty) : string.Empty));
		txtValue.Value = value;
		m_activeText.Value = flag;
		if (!string.IsNullOrEmpty(data.Title))
		{
			m_txt_title.Value = data.Title;
		}
		bool flag2 = !string.IsNullOrEmpty(data.IconPath);
		m_activeIcon.Value = flag2;
		m_imgIcon.Value = (flag2 ? data.IconPath : string.Empty);
		switch (data.Arrow)
		{
		case MapLvCompareRowArrow.Up:
			m_activeArrowUp.Value = true;
			m_activeArrowDown.Value = false;
			break;
		case MapLvCompareRowArrow.Down:
			m_activeArrowUp.Value = false;
			m_activeArrowDown.Value = true;
			break;
		default:
			m_activeArrowUp.Value = false;
			m_activeArrowDown.Value = false;
			break;
		}
	}
}
