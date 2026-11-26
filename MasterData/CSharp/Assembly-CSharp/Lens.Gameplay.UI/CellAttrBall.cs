using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAttrBall : UIModule
{
	private const string ON_CLICK = "onClick";

	private const string IMG_BALL = "img_ball";

	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string TXT_INFO = "txt_info";

	private const string ACTIVE_SELECTED = "active_selected";

	private const string ACTIVE_BUTTON = "active_button";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LImageBinderWrap<string> m_imgBall;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtValue;

	private GameObjectBinderWrapBool m_activeSelected;

	private GameObjectBinderWrapBool m_activeButton;

	private CellAttrBallParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgBall = new LImageBinderWrap<string>("img_ball", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtValue = new LTextMeshProUGUIBinderWrap<string>("txt_info", bind);
		m_activeSelected = new GameObjectBinderWrapBool("active_selected", bind);
		m_activeButton = new GameObjectBinderWrapBool("active_button", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnBtnClick;
	}

	public void SetData(CellAttrBallParams data)
	{
		m_data = data;
		if (data != null)
		{
			if (!string.IsNullOrEmpty(data.imgBall))
			{
				m_imgBall.Value = data.imgBall;
			}
			if (!string.IsNullOrEmpty(data.imgIcon))
			{
				m_imgIcon.Value = data.imgIcon;
			}
			m_txtName.Value = data.attrName;
			m_txtValue.Value = data.attrInfo;
			m_activeSelected.Value = data.isSelected;
			if (data.onClickCallback == null)
			{
				m_activeButton.Value = false;
			}
			else
			{
				m_activeButton.Value = true;
			}
		}
	}

	public void SetAddName(string name)
	{
		m_txtName.Value += name;
	}

	public void SetSelected(bool selected)
	{
		if (m_data != null)
		{
			if (selected && m_data.isSelected)
			{
				m_data.isSelected = false;
			}
			else
			{
				m_data.isSelected = selected;
			}
		}
		m_activeSelected.Value = m_data.isSelected;
	}

	private void OnBtnClick()
	{
		if (m_data != null && m_data.onClickCallback != null)
		{
			m_data.onClickCallback(m_data.index);
		}
	}
}
