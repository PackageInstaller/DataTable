using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cell_section_boss : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string TOGGLE_FINISH = "toggle_finish";

	protected const string IMG_BOSS_ON = "img_bossOn";

	protected const string IMG_BOSS_OFF = "img_bossOff";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LToggleBinderWrapBool m_toggleFinish;

	protected LImageBinderWrap<string> m_imgBossOn;

	protected LImageBinderWrap<string> m_imgBossOff;

	private MapExplorationCommonItemData m_data;

	private bool m_openDetailOnClick;

	private bool m_clickRegistered;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_imgBossOn = new LImageBinderWrap<string>("img_bossOn", bind);
		m_imgBossOff = new LImageBinderWrap<string>("img_bossOff", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		UnregisterClickHandler();
		base.Destroy();
	}

	public void SetDataContent(MapExplorationCommonItemData data, int index = -1, bool openDetailOnClick = false)
	{
		m_data = data ?? new MapExplorationCommonItemData();
		m_openDetailOnClick = openDetailOnClick;
		m_toggleFinish.Value = m_data.Finished;
		m_imgBossOn.Value = m_data.IconOn ?? string.Empty;
		m_imgBossOff.Value = m_data.IconOff ?? string.Empty;
		RefreshClickHandler();
	}

	private void RefreshClickHandler()
	{
		UnregisterClickHandler();
		SetClickEnabled(m_openDetailOnClick);
		if (m_openDetailOnClick)
		{
			m_onClick.Add = OnClickOpenDetail;
			m_clickRegistered = true;
		}
	}

	private void UnregisterClickHandler()
	{
		if (m_clickRegistered)
		{
			m_onClick.Remove = OnClickOpenDetail;
			m_clickRegistered = false;
		}
	}

	private void SetClickEnabled(bool enabled)
	{
		LButton lButton = bind.Get<LButton>("onClick") ?? bind.uiBinding?.gameObject.GetComponent<LButton>();
		if (lButton != null)
		{
			lButton.interactable = enabled;
		}
	}

	private void OnClickOpenDetail()
	{
		if (m_openDetailOnClick && !(m_data?.ExploreData == null))
		{
			ExploreBossSightCellData data = new ExploreBossSightCellData
			{
				id = m_data.Id,
				toggle_finish = m_data.Finished,
				iconOn = (m_data.IconOn ?? string.Empty),
				iconOff = (m_data.IconOff ?? string.Empty),
				data = m_data.ExploreData,
				detailType = MapExploreDetailType.Boss
			};
			ExploreLuaHelper.OpenLegacyPageExplore(MapExploreDetailType.Boss, data);
		}
	}
}
