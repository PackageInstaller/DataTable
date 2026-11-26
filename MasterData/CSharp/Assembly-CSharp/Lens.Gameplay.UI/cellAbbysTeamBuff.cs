using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellAbbysTeamBuff : UIModule
{
	private const string GO_SELECTLIGHT = "go_selectLight";

	private const string GO_SELECTTITLELIGHT = "go_selectTitleLight";

	private const string IMG_BUFFICON = "img_buffIcon";

	private const string TXT_BUFFTITLE = "txt_buffTitle";

	private const string TXT_BUFFCONTENT = "txt_buffContent";

	private const string BTN_SELECT = "btn_select";

	private GameObjectBinderWrapBool m_activeSelectLight;

	private GameObjectBinderWrapBool m_activeSelectTitleLight;

	private LImageBinderWrap<string> m_imgBuffIcon;

	private LTextMeshProUGUIBinderWrap<string> m_textBuffTitle;

	private LTextMeshProUGUIBinderWrap<string> m_textBuffContent;

	private LButtonBinderWrap<UnityAction> m_btnSelect;

	private AbbysStore m_abbysStore;

	private int m_curLevelIndex;

	private int m_editTeamIndex;

	private TDAbbysBuff m_buffCfg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelectLight = new GameObjectBinderWrapBool("go_selectLight", bind);
		m_activeSelectTitleLight = new GameObjectBinderWrapBool("go_selectTitleLight", bind);
		m_imgBuffIcon = new LImageBinderWrap<string>("img_buffIcon", bind);
		m_textBuffTitle = new LTextMeshProUGUIBinderWrap<string>("txt_buffTitle", bind);
		m_textBuffContent = new LTextMeshProUGUIBinderWrap<string>("txt_buffContent", bind);
		m_btnSelect = new LButtonBinderWrap<UnityAction>("btn_select", bind);
	}

	public override void Created()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_btnSelect.Add = OnSelectBuff;
	}

	private void OnSelectBuff()
	{
		if (m_abbysStore == null || m_abbysStore.AbbysRootNode == null || m_buffCfg == null)
		{
			m_activeSelectLight.Value = false;
			m_activeSelectTitleLight.Value = false;
			return;
		}
		AbbysTeamNode teamNode = m_abbysStore.AbbysRootNode.GetTeamNode(AbyssModeType.AbyssModeRotation, m_curLevelIndex, m_editTeamIndex);
		int id = m_buffCfg.id;
		if (teamNode.BuffId != id)
		{
			teamNode.BuffId = id;
		}
		AzurWorld.abbysManager.DispatchSelectBuff(m_buffCfg.id, m_editTeamIndex);
		(parent as moduleAbbysBuffEdit).OnRefreshBuffSelectState(m_buffCfg.id);
	}

	private void InitBuffState()
	{
		AbbysTeamNode teamNode = m_abbysStore.AbbysRootNode.GetTeamNode(AbyssModeType.AbyssModeRotation, m_curLevelIndex, m_editTeamIndex);
		if (teamNode == null || teamNode.BuffId == 0)
		{
			RefreshSelectState(show: false);
		}
		else
		{
			RefreshSelectState(teamNode.BuffId == m_buffCfg.id);
		}
	}

	public void RefreshUI(TDAbbysBuff buffCfg, int levelIndex, int teamIndex)
	{
		m_imgBuffIcon.Value = buffCfg.icon[0];
		m_textBuffTitle.Value = buffCfg.name.value;
		m_textBuffContent.Value = buffCfg.simpleDesc2.value;
		m_curLevelIndex = levelIndex;
		m_editTeamIndex = teamIndex;
		m_buffCfg = buffCfg;
		InitBuffState();
	}

	public int GetBuffId()
	{
		return m_buffCfg.id;
	}

	public void RefreshSelectState(bool show)
	{
		m_activeSelectLight.Value = show;
		m_activeSelectTitleLight.Value = show;
	}
}
