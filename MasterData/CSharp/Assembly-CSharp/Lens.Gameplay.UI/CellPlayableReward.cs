using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("CellPlayableReward")]
public class CellPlayableReward : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_DESC = "txt_desc";

	private const string ACTIVE_IS_CHECK = "active_isCheck";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private GameObjectBinderWrapBool m_activeIsCheck;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_activeIsCheck = new GameObjectBinderWrapBool("active_isCheck", bind);
	}

	public override void Created()
	{
	}

	public void ShowReward(string iconPath, string descWordsKey, bool isDone)
	{
		m_imgIcon.Value = iconPath;
		m_txtDesc.Value = descWordsKey;
		m_activeIsCheck.Value = isDone;
	}
}
