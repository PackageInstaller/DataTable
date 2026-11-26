using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class MapLvPetEcologyCell : UIModule
{
	protected const string IMG_ICON = "img_Icon";

	protected const string ACTIVE_LOCK = "active_Lock";

	protected const string ACTIVE_ICON = "active_Icon";

	protected const string IMG_ICON_LOCK = "img_iconLock";

	protected const string TXT_NAME = "txt_name";

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeIcon;

	protected LImageBinderWrap<string> m_imgIconLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_Icon", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_Lock", bind);
		m_activeIcon = new GameObjectBinderWrapBool("active_Icon", bind);
		m_imgIconLock = new LImageBinderWrap<string>("img_iconLock", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void SetData(in MapLvPetEcologyCellData data)
	{
		m_activeLock.Value = data.ShowLocked;
		m_activeIcon.Value = !data.ShowLocked;
		m_imgIconLock.Value = (string.IsNullOrEmpty(data.IconPath) ? string.Empty : data.IconPath);
		m_imgIcon.Value = (string.IsNullOrEmpty(data.IconPath) ? string.Empty : data.IconPath);
		m_txtName.Value = (data.ShowLocked ? "???" : (data.PetName ?? string.Empty));
	}
}
