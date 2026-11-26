using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellShortcutGuideR : UIModule
{
	private const string TXT_TIP = "txt_tip";

	private const string TXT_TIP_LONG = "txt_tipLong";

	private const string GO_TXT_TIP = "go_txt_tip";

	private const string GO_TXT_TIP_LONG = "go_txt_tipLong";

	private const string END_LINE = "endLine";

	private const string CONENT_LINE = "conentLine";

	private LTextMeshProUGUIBinderWrap<string> m_txtTip;

	private LTextMeshProUGUIBinderWrap<string> m_txtTipLong;

	private GameObjectBinderWrapBool m_goTxtTip;

	private GameObjectBinderWrapBool m_goTxtTipLong;

	private GameObjectBinderWrapBool m_endLine;

	private GameObjectBinderWrapBool m_conentLine;

	private const string KEY_LIST = "keyList";

	private const string CELL_SHORTCUT_GUIDE_R = "cellShortcutGuideR";

	private const string ANI_CELL_SHORTCUT_GUIDE = "ani_cellShortcutGuide";

	private LList m_keyList;

	private UIDarkenSafeHelper m_cellShortcutGuideR;

	private Animation m_aniCellShortcutGuide;

	private ShortcutGuidePcParams m_shortcutGuidePcParams;

	private List<SingleShortcutParams> cacheCellShortcutKeyParams;

	private TableComponent<CellShortcutKey> m_cellShortcutKey;

	private int m_tdId;

	private bool m_childAniPlayInit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_keyList = bind.GetComponent<LList>("keyList");
		m_cellShortcutGuideR = bind.GetComponent<UIDarkenSafeHelper>("cellShortcutGuideR");
		m_aniCellShortcutGuide = bind.GetComponent<Animation>("ani_cellShortcutGuide");
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txt_tip", bind);
		m_txtTipLong = new LTextMeshProUGUIBinderWrap<string>("txt_tipLong", bind);
		m_goTxtTip = new GameObjectBinderWrapBool("go_txt_tip", bind);
		m_goTxtTipLong = new GameObjectBinderWrapBool("go_txt_tipLong", bind);
		m_endLine = new GameObjectBinderWrapBool("endLine", bind);
		m_conentLine = new GameObjectBinderWrapBool("conentLine", bind);
	}

	public override void Created()
	{
		m_keyList.onAddHandler = OnAddShortcutR;
		m_cellShortcutKey = AddComponent<TableComponent<CellShortcutKey>>();
		cacheCellShortcutKeyParams = new List<SingleShortcutParams>();
		m_aniCellShortcutGuide?.Play("anim_line_r_show");
	}

	public void Refresh(ShortcutGuidePcParams pcParams)
	{
		m_shortcutGuidePcParams = pcParams;
		m_childAniPlayInit = false;
		TDPcButtonHint data = TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetData(m_shortcutGuidePcParams.tdId);
		if (data == null)
		{
			return;
		}
		cacheCellShortcutKeyParams = AzurWorld.ShortcutGuidePcMgr.AnalysizeShortcutDesc(data.text.value);
		if (InputManager.IsEnableGamePad && m_shortcutGuidePcParams.tdId == 5 && SettingKeyMap.TryGet(SettingType.OpenFarm, out var info))
		{
			RefreshFarmGamepadKey(info.Action);
		}
		if (cacheCellShortcutKeyParams.Count <= 0)
		{
			return;
		}
		bool flag = m_tdId == 0;
		bool flag2 = !flag && m_tdId != m_shortcutGuidePcParams.tdId;
		if (flag | flag2)
		{
			m_childAniPlayInit = true;
			if (flag2)
			{
				m_aniCellShortcutGuide?.Play("anim_line_r_fresh");
			}
		}
		m_tdId = m_shortcutGuidePcParams.tdId;
		RefreshShow();
		if (pcParams.isGray)
		{
			m_cellShortcutGuideR.SetGray();
		}
		else
		{
			m_cellShortcutGuideR.ResetColors();
		}
	}

	private void RefreshFarmGamepadKey(string actionName)
	{
		for (int i = 0; i < cacheCellShortcutKeyParams.Count; i++)
		{
			SingleShortcutParams singleShortcutParams = cacheCellShortcutKeyParams.get_Item(i);
			EShortcutGuideType guideViewType = singleShortcutParams.guideViewType;
			if (guideViewType != EShortcutGuideType.keyBg && guideViewType != EShortcutGuideType.keyLong && guideViewType != EShortcutGuideType.keyDouble)
			{
				continue;
			}
			using InputManager.ShortcutKeyDescriptions.Enumerator enumerator = InputManager.GetShortcutKeyDescriptions(actionName).GetEnumerator();
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				singleShortcutParams.keyDesc = current;
				singleShortcutParams.keyCode = actionName;
			}
			break;
		}
	}

	public void RefreshGamepad(List<SingleShortcutParams> singleShortcutParamsList)
	{
		cacheCellShortcutKeyParams = singleShortcutParamsList;
		if (cacheCellShortcutKeyParams.Count > 0)
		{
			RefreshShow();
		}
	}

	private void RefreshShow()
	{
		if (cacheCellShortcutKeyParams.Count > 1 && (cacheCellShortcutKeyParams.get_Item(1).guideViewType == EShortcutGuideType.keyLong || cacheCellShortcutKeyParams.get_Item(1).guideViewType == EShortcutGuideType.keyDouble))
		{
			m_goTxtTip.Value = false;
			m_goTxtTipLong.Value = true;
			m_txtTipLong.Value = cacheCellShortcutKeyParams.get_Item(0).keyDesc;
		}
		else
		{
			m_goTxtTip.Value = true;
			m_goTxtTipLong.Value = false;
			m_txtTip.Value = cacheCellShortcutKeyParams.get_Item(0).keyDesc;
		}
		cacheCellShortcutKeyParams.RemoveAt(0);
		m_keyList.totalCount = cacheCellShortcutKeyParams.Count;
		m_keyList.ReloadData();
	}

	public void RefreshLine(bool isEnd)
	{
		m_endLine.Value = isEnd;
		m_conentLine.Value = !isEnd;
	}

	private void OnAddShortcutR(GameObject go, int index, bool _)
	{
		m_cellShortcutKey.Spawn(go, index).Refresh(cacheCellShortcutKeyParams.get_Item(index), m_childAniPlayInit);
	}

	public void OnInputAction(string inputEventType, bool isPress)
	{
		if (m_shortcutGuidePcParams.isGray)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellShortcutKey> cell in m_cellShortcutKey.GetCells())
		{
			CellShortcutKey value = cell.Value;
			string byShortType = value.GetByShortType();
			if (inputEventType.Equals(byShortType))
			{
				value.OnPlayAnimation(isPress);
			}
		}
	}
}
