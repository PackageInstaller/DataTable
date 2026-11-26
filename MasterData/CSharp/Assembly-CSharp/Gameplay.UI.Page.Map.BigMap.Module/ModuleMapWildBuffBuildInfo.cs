using System;
using System.Text;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.Util;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapWildBuffBuildInfo : ModuleMapInfoBase
{
	private const string TXT_DESC = "txt_desc";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string TraceText = "TRACE";

	private const string CancelText = "CANCEL";

	private MapStore m_mapStore;

	private MapWildBuffBuildNode WildBuffNode => Node as MapWildBuffBuildNode;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		m_top.Dispose();
		m_bottom.Dispose();
		base.UnBindComponent();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	private void RefreshView()
	{
		MapWildBuffBuildNode wildBuffNode = WildBuffNode;
		if (wildBuffNode == null)
		{
			return;
		}
		int collectionId = wildBuffNode.GetCollectionId();
		int worldFilterMarkId = wildBuffNode.GetWorldFilterMarkId();
		if (worldFilterMarkId <= 0)
		{
			MJLog.LogError("collection:{0}, worldFilterMarkId is empty", collectionId);
			return;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(worldFilterMarkId);
		if (data.id == 0)
		{
			MJLog.LogError("worldFilterMark config missing, id:{0}", worldFilterMarkId);
			return;
		}
		var (flag, num) = wildBuffNode.GetIsHadBuild();
		if (flag && num > 0)
		{
			TDHomeBuildingBuffWorld data2 = TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(num);
			if (data2.id != 0)
			{
				m_top.Value.SetData(new MapCommonFrameTopData
				{
					IconPath = (GetFirst(data.iconBg) ?? string.Empty),
					Name = (data.name.value ?? string.Empty),
					Site = $"{data2.name.value}Lv.{data2.level}"
				});
				m_txtDesc.Value = GetCurrentBuffContent(data2);
			}
			else
			{
				SetUnbuiltState(data);
			}
		}
		else
		{
			SetUnbuiltState(data);
		}
		RefreshTraceState();
	}

	private void SetUnbuiltState(TDWorldFilterMark worldFilterMark)
	{
		m_top.Value.SetData(new MapCommonFrameTopData
		{
			IconPath = (GetFirst(worldFilterMark.iconBg) ?? string.Empty),
			Name = (worldFilterMark.name.value ?? string.Empty),
			Site = GameUtil.FillColor(TDWordsTable.GetValue("ui_moduleMapCollectionInfo_03"), "#ffffff")
		});
		m_txtDesc.Value = worldFilterMark.des.value;
	}

	private void RefreshTraceState()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		bool flag = IsCurrentTraceNode(traceInfo);
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (IsCurrentTraceNode(traceInfo) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			PrimaryTextE = (flag ? "CANCEL" : "TRACE"),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	private bool IsCurrentTraceNode(NodeTargetInfo traceInfo)
	{
		if (traceInfo != null && traceInfo.id > 0 && traceInfo.nodeType == Node.type)
		{
			return traceInfo.id == Node.id;
		}
		return false;
	}

	private void OnClickTrace()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		if (!IsCurrentTraceNode(traceInfo))
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else
		{
			m_mapStore?.DisposeNodeTarget();
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshTraceState();
	}

	private static string GetCurrentBuffContent(TDHomeBuildingBuffWorld buffBuildTpl)
	{
		if (buffBuildTpl.buffId == null || buffBuildTpl.buffId.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < buffBuildTpl.buffId.Count; i++)
		{
			int key = buffBuildTpl.buffId.get_Item(i);
			int num = 0;
			if (buffBuildTpl.buffParams != null && i < buffBuildTpl.buffParams.Count && buffBuildTpl.buffParams.get_Item(i) != null && buffBuildTpl.buffParams.get_Item(i).Count > 0)
			{
				num = buffBuildTpl.buffParams.get_Item(i).get_Item(0);
			}
			TDHomeBuff data = TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(key);
			if (data.id != 0 && data.type == 2)
			{
				num /= 100;
			}
			string desc = string.Empty;
			if (buffBuildTpl.upgradeDesc != null && i < buffBuildTpl.upgradeDesc.Count)
			{
				desc = buffBuildTpl.upgradeDesc.get_Item(i).value;
			}
			string value = FormatBuffDesc(desc, num);
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	private static string FormatBuffDesc(string desc, int buffValue)
	{
		if (desc == null)
		{
			desc = string.Empty;
		}
		string text = buffValue.ToString();
		try
		{
			return string.Format(desc, text);
		}
		catch (FormatException ex)
		{
			MJLog.LogError("WildBuffBuild desc format invalid. desc={0}, value={1}, err={2}", desc, text, ex.Message);
			return Regex.Replace(desc, "\\{0[^}]*\\}", text);
		}
	}

	private static string GetFirst(string[] values)
	{
		if (values == null || values.Length == 0)
		{
			return string.Empty;
		}
		return values[0];
	}
}
