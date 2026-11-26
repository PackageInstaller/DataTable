using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapEntrustTaskNpcInfoNew : ModuleMapInfoBase
{
	private const string ICON_DETAIL = "icon_detail";

	private const string DESC = "desc";

	private const string SHOW_DESC = "show_desc";

	private const string MODULE_DOUBLE = "moduleDouble";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LImageBinderWrap<string> m_iconDetail;

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private GameObjectBinderWrapBool m_showDesc;

	private UIBindingBinderWrap<ModuleDoubleRewardTipItem> m_moduleDouble;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_BG = "rect_bg";

	private const string ACTIVITY = "activity";

	private RectTransform m_rectBg;

	private RectTransform m_activity;

	private MapEntrustTaskNode m_node;

	private ModuleGameActivityMapDetail m_gameActivityMapDetail;

	private Color m_hasTimeColor = new Color(157f / 255f, 113f / 255f, 78f / 255f);

	private Color m_noTimeColor = new Color(239f / 255f, 97f / 255f, 97f / 255f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_activity = bind.GetComponent<RectTransform>("activity");
		m_iconDetail = new LImageBinderWrap<string>("icon_detail", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_moduleDouble = new UIBindingBinderWrap<ModuleDoubleRewardTipItem>("moduleDouble", bind, this);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleDouble.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_gameActivityMapDetail = AddModule<ModuleGameActivityMapDetail, GameObject>(this, m_activity.gameObject);
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_gameActivityMapDetail);
		base.OnClose();
	}

	public override void InitModule()
	{
		m_node = Node as MapEntrustTaskNode;
		RefreshView();
	}

	private void OnClickGoto()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(173))
		{
			pageBigMap?.ExecuteNodeFunction();
		}
	}

	private void RefreshView()
	{
		if (m_node == null)
		{
			MJLog.LogError("ModuleMapEntrustTaskNpcInfoNew m_node is null", ELogModule.Map);
			return;
		}
		SetIconDetail(m_node.iconPath);
		SetShowDesc(!string.IsNullOrEmpty(m_node.desc));
		SetDesc(m_node.desc);
		m_top.Value.SetData(new MapCommonFrameTopData
		{
			IconPath = (m_node.iconPath ?? string.Empty),
			Name = (m_node.name ?? string.Empty),
			Site = (m_node.mapAreaName ?? string.Empty)
		});
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02"),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickGoto,
			OnClickSecondary = null
		});
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
		RefreshDoubleRewardTip();
	}

	private void RefreshDoubleRewardTip()
	{
		m_moduleDouble.Value.InitPage(m_hasTimeColor, m_noTimeColor);
	}

	private void SetIconDetail(string iconDetail)
	{
		m_iconDetail.Value = iconDetail;
	}

	private void SetDesc(string desc)
	{
		m_desc.Value = desc;
	}

	private void SetShowDesc(bool showDesc)
	{
		m_showDesc.Value = showDesc;
	}
}
