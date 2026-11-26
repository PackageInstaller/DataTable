using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleAbbysLevelInfo : UIModule
{
	private const string TXT_LEVELMODE_NAME = "txt_levelMode_Name";

	private const string TXT_LEVELNAME = "txt_levelName";

	private LTextMeshProUGUIBinderWrap<string> m_txtLevelModeName;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevelName;

	private const string RECT_MAPABBYSBUFFINFO = "rect_MapAbbysBuffInfo";

	private const string RECT_ABBYSLEVELCONDITIONINFO = "rect_AbbysLevelConditionInfo";

	private RectTransform m_rectMapAbbysBuffInfo;

	private RectTransform m_rectAbbysLevelConditionInfo;

	private CellMapAbbysBuffInfo m_mapAbbysBuffInfo;

	private cellAbbysLevelConditionInfo m_AbbysLevelConditionInfo;

	private TDAbbysLevel m_levelCfg;

	private AbbysStore m_abbysStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevelModeName = new LTextMeshProUGUIBinderWrap<string>("txt_levelMode_Name", bind);
		m_txtLevelName = new LTextMeshProUGUIBinderWrap<string>("txt_levelName", bind);
		m_rectMapAbbysBuffInfo = bind.GetComponent<RectTransform>("rect_MapAbbysBuffInfo");
		m_rectAbbysLevelConditionInfo = bind.GetComponent<RectTransform>("rect_AbbysLevelConditionInfo");
	}

	public override void Created()
	{
		m_mapAbbysBuffInfo = AddModule<CellMapAbbysBuffInfo, GameObject>(this, m_rectMapAbbysBuffInfo.gameObject);
		m_AbbysLevelConditionInfo = AddModule<cellAbbysLevelConditionInfo, GameObject>(this, m_rectAbbysLevelConditionInfo.gameObject);
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	public void InitModule(TDAbbysLevel levelConfig, TDAbbysBuff abbysBuff, int level)
	{
		AbbysLevelItemData singleLevelInfo = m_abbysStore.AbbysLevelData.GetSingleLevelInfo((AbyssModeType)levelConfig.mode, (uint)levelConfig.id);
		m_levelCfg = levelConfig;
		m_txtLevelModeName.Value = DataConst.Number2Roma.get_Item(level);
		m_txtLevelName.Value = m_levelCfg.name.value;
		m_mapAbbysBuffInfo.RefreshBuff(isShow: true, abbysBuff, abbysBuff.simpleDesc1.value, (AbyssModeType)m_levelCfg.mode);
		m_AbbysLevelConditionInfo.OnRefreshUI(levelConfig, singleLevelInfo);
	}
}
