using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cell_section_photo : UIModule
{
	protected const string IMG_PHOTO = "img_photo";

	protected const string GO_LOCK = "go_lock";

	protected const string ONCLICK_LOCK = "onclick_lock";

	protected const string IMG_LOCK_PHOTO = "img_lockPhoto";

	protected const string GO_UNLOCK = "go_unlock";

	protected const string ONCLICK_UN_LOCK = "onclick_unLock";

	protected LImageBinderWrap<string> m_imgPhoto;

	protected GameObjectBinderWrapBool m_goLock;

	protected LButtonBinderWrap<UnityAction> m_onclickLock;

	protected LImageBinderWrap<string> m_imgLockPhoto;

	protected GameObjectBinderWrapBool m_goUnlock;

	protected LButtonBinderWrap<UnityAction> m_onclickUnLock;

	private MapExplorationCommonItemData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPhoto = new LImageBinderWrap<string>("img_photo", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_onclickLock = new LButtonBinderWrap<UnityAction>("onclick_lock", bind);
		m_imgLockPhoto = new LImageBinderWrap<string>("img_lockPhoto", bind);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_onclickUnLock = new LButtonBinderWrap<UnityAction>("onclick_unLock", bind);
	}

	public override void Created()
	{
		m_onclickLock.Add = OnClickLock;
		m_onclickUnLock.Add = OnClickLock;
	}

	public override void Destroy()
	{
		m_onclickLock.Remove = OnClickLock;
		m_onclickUnLock.Remove = OnClickLock;
		base.Destroy();
	}

	public void SetDataContent(MapExplorationCommonItemData data, int index = -1)
	{
		m_data = data ?? new MapExplorationCommonItemData();
		string text = ((!string.IsNullOrEmpty(m_data.IconOn)) ? m_data.IconOn : m_data.IconPath);
		m_imgPhoto.Value = text ?? string.Empty;
		m_imgLockPhoto.Value = text ?? string.Empty;
		m_goUnlock.Value = m_data.Finished;
		m_goLock.Value = !m_data.Finished;
	}

	private void OnClickLock()
	{
		if (!(m_data?.ExploreData == null))
		{
			ExploreBossSightCellData data = new ExploreBossSightCellData
			{
				id = m_data.Id,
				toggle_finish = m_data.Finished,
				iconOn = (m_data.IconOn ?? string.Empty),
				iconOff = (m_data.IconOff ?? string.Empty),
				data = m_data.ExploreData,
				detailType = MapExploreDetailType.Sight
			};
			ExploreLuaHelper.OpenLegacyPageExplore(MapExploreDetailType.Sight, data);
		}
	}
}
