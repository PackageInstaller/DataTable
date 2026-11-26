using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleHomeCenterCrop : UIModule
{
	private const string GRL_HOME_CROP = "grl_homeCrop";

	private LListBinderModuleWrap<CellHomeCenterCropItem> m_grlHomeCrop;

	private const string RECT_CONTENT = "rect_content";

	private RectTransform m_rectContent;

	public ModuleHomeCenterCropData m_UIData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_grlHomeCrop = new LListBinderModuleWrap<CellHomeCenterCropItem>("grl_homeCrop", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_grlHomeCrop.Dispose();
	}

	public override void Created()
	{
		m_grlHomeCrop.SetOnAddAction(OnHomeCropAdd);
	}

	private void OnHomeStoreSync(EHomeStoreEvent id, VarList args)
	{
		RefreshData();
		RefreshView();
	}

	private void OnHomeCropAdd(GameObject go, int idx, bool arg2, CellHomeCenterCropItem cell)
	{
		cell.RefreshView(m_UIData.BuildList.get_Item(idx), idx);
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeStoreSync);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeStoreSync);
	}

	public override void OnShow()
	{
		RefreshData();
		RefreshView();
	}

	public override void OnClose()
	{
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeStoreSync);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeStoreSync);
	}

	public void RefreshData()
	{
		m_UIData.BuildList = HomeUtil.GetAllBuildGuidByGroupId(2017);
	}

	public void RefreshView()
	{
		RefreshBuildList();
	}

	private void RefreshBuildList()
	{
		if (m_UIData.BuildList == null)
		{
			m_grlHomeCrop.Count = 0;
		}
		else
		{
			m_grlHomeCrop.Count = m_UIData.BuildList.Count;
		}
	}
}
