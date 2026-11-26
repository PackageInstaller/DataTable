using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellKeyboardKey : UIModule
{
	private const string TXT_KEY = "txt_key";

	private const string IMG_KEY = "img_key";

	private const string ACTIVE_ARROW = "active_arrow";

	private const string ACTIVE_IMG = "active_img";

	private LTextMeshProUGUIBinderWrap<string> m_txtKey;

	private LImageBinderWrap<string> m_imgKey;

	private GameObjectBinderWrapBool m_activeArrow;

	private GameObjectBinderWrapBool m_activeImg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtKey = new LTextMeshProUGUIBinderWrap<string>("txt_key", bind);
		m_imgKey = new LImageBinderWrap<string>("img_key", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_activeImg = new GameObjectBinderWrapBool("active_img", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string keyDesc, bool longPress = false)
	{
		TDGuideIcon dataByKeyCode = TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetDataByKeyCode(keyDesc);
		m_activeArrow.Value = longPress;
		if (dataByKeyCode == default(TDGuideIcon))
		{
			if (keyDesc.Length > 5)
			{
				keyDesc = keyDesc.Substring(0, 5);
			}
			m_activeImg.Value = false;
			m_txtKey.Value = keyDesc;
		}
		else if (dataByKeyCode.icon != null && dataByKeyCode.icon.Length != 0)
		{
			m_activeImg.Value = true;
			m_imgKey.Value = dataByKeyCode.icon[0];
			m_txtKey.Value = string.Empty;
		}
		else
		{
			string value = dataByKeyCode.disName.value;
			m_activeImg.Value = false;
			m_txtKey.Value = value;
		}
	}
}
