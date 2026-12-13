using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OldRegionUIController : UIControllerBase
{
	public OldRegionLevelUIController m_singleLvCtrl;

	public OldRegionLevelUIController m_teamLvCtrl;

	public OldRegionLevelUIController m_futuLvCtrl;

	public ConfigDataOldRegionCopyInfo m_curLvCfg;

	private UIItemList<OldRegionRwdItemDecalUIController> rwddecalItemLst = new UIItemList<OldRegionRwdItemDecalUIController>();

	private UIItemList<OldRegionRwdItemUIController> rwdItemList = new UIItemList<OldRegionRwdItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./EnterState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiEnterState;

	[AutoBind("./Detail/LeaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leaveButton;

	[AutoBind("./Detail/EnterRoot/EnterButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_enterButton;

	[AutoBind("./Detail/ToggleDetail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLvDetail;

	[AutoBind("./Detail/ToggleDetail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goLvDetailState;

	[AutoBind("./Detail/ToggleDetail/TitleGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel1;

	[AutoBind("./Detail/ToggleDetail/TitleGroup/TextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel2;

	[AutoBind("./Detail/ToggleDetail/TitleGroup/TextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel3;

	[AutoBind("./Detail/ToggleDetail/TitleGroup/SingerOrDouble/single", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSingleTag;

	[AutoBind("./Detail/ToggleDetail/TitleGroup/SingerOrDouble/double", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDoubleTag;

	[AutoBind("./Detail/ToggleDetail/ImageGroup/BGImage2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgSingleTag;

	[AutoBind("./Detail/ToggleDetail/ImageGroup/BGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgDoubleTag;

	[AutoBind("./Detail/ToggleDetail/ImageGroup/BGImage3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgFutuTag;

	[AutoBind("./Detail/ToggleDetail/ListScrollViewPanel/", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRc;

	[AutoBind("./Detail/ToggleDetail/ListScrollViewPanel/Viewport/Content/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDes;

	[AutoBind("./Detail/ToggleDetail/RewardGroup/ItemGroup/ViewPort/Content/PatternGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwdDecalRoot;

	[AutoBind("./Detail/ToggleDetail/RewardGroup/ItemGroup/ViewPort/Content/PatternGroup/PatternImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwdDecal;

	[AutoBind("./Detail/ToggleDetail/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwdItem;

	[AutoBind("./Detail/ToggleDetail/RewardGroup/ItemGroup/ViewPort/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwdItemRoot;

	[AutoBind("./Detail/ToggleDetail/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTime;

	[AutoBind("./Detail/Locked", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateLocked;

	[AutoBind("./Detail/Locked", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLockedObj;

	[AutoBind("./Detail/Locked/Detail/Detail/BorderImage/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLockDes;

	[AutoBind("./Detail/ToggleGroup/GaoDiDummy/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSingleLevelObj;

	[AutoBind("./Detail/ToggleGroup/TianQianDummy/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTeamLevelObj;

	[AutoBind("./Detail/ToggleGroup/FuTuChengDummy/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goFutuObj;

	[AutoBind("./Detail/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shopButton;

	[AutoBind("./Detail/ShopButton/Main", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_shopMian;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, bool _1, OldRegionCopyType _1)
	{
		ConfigDataOldRegionCopyInfo curLvCfg = m_curLvCfg;
		m_curLvCfg = null;
		rwddecalItemLst.ClearItem();
		rwdItemList.ClearItem();
		ConfigDataOldRegionInfo configDataOldRegionInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(_1);
		if (configDataOldRegionInfo != null)
		{
			m_singleLvCtrl.InitDefault();
			m_teamLvCtrl.InitDefault();
			m_futuLvCtrl.InitDefault();
			for (int i = 0; i < configDataOldRegionInfo.CopyList.Count; i++)
			{
				int num = configDataOldRegionInfo.CopyList.get_Item(i);
				ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(num);
				if (configDataOldRegionCopyInfo != null)
				{
					if (configDataOldRegionCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Single)
					{
						m_singleLvCtrl.Show(configDataOldRegionCopyInfo);
					}
					else if (configDataOldRegionCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
					{
						m_teamLvCtrl.Show(configDataOldRegionCopyInfo);
					}
					else if (configDataOldRegionCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha)
					{
						m_futuLvCtrl.Show(configDataOldRegionCopyInfo);
					}
				}
			}
			SlectLevelInternal(curLvCfg, _1, _1);
		}
		else
		{
			m_goSingleLevelObj.SetActiveSafely(_1: false);
			m_goTeamLevelObj.SetActiveSafely(_1: false);
			m_goLvDetail.SetActiveSafely(_1: false);
		}
	}

	private void SlectLevelInternal(ConfigDataOldRegionCopyInfo _1, bool _1, OldRegionCopyType _1)
	{
		if (_1 != null)
		{
			if (!m_singleLvCtrl.mbLocked && _1.Equals(m_singleLvCtrl.mCfg))
			{
				OnSelectLevel(m_singleLvCtrl, _1);
			}
			else if (!m_teamLvCtrl.mbLocked && _1.Equals(m_teamLvCtrl.mCfg))
			{
				OnSelectLevel(m_teamLvCtrl, _1);
			}
			else if (m_futuLvCtrl.mCfg != null && _1.Equals(m_futuLvCtrl.mCfg))
			{
				OnSelectLevel(m_futuLvCtrl, _1);
			}
		}
		else if (_1 == OldRegionCopyType.OldRegionCopyType_None)
		{
			if (!m_singleLvCtrl.mbLocked)
			{
				OnSelectLevel(m_singleLvCtrl, _1);
			}
			else if (!m_teamLvCtrl.mbLocked)
			{
				OnSelectLevel(m_teamLvCtrl, _1);
			}
			else if (m_futuLvCtrl.mCfg != null)
			{
				OnSelectLevel(m_futuLvCtrl, _1);
			}
		}
		else if (!m_singleLvCtrl.mbLocked && _1 == OldRegionCopyType.OldRegionCopyType_Single)
		{
			OnSelectLevel(m_singleLvCtrl, _1);
		}
		else if (!m_teamLvCtrl.mbLocked && _1 == OldRegionCopyType.OldRegionCopyType_Team)
		{
			OnSelectLevel(m_teamLvCtrl, _1);
		}
		else if (m_futuLvCtrl.mCfg != null && _1 == OldRegionCopyType.OldRegionCopyType_Buddha)
		{
			OnSelectLevel(m_futuLvCtrl, _1);
		}
	}

	public void OnSelectLevel(OldRegionLevelUIController _1, bool _1)
	{
		if (_1.mCfg != null && (_1 || m_curLvCfg == null || !m_curLvCfg.Equals(_1.mCfg)))
		{
			if (m_singleLvCtrl.mCfg != null)
			{
				m_singleLvCtrl.SetSelected(m_singleLvCtrl == _1);
			}
			if (m_teamLvCtrl.mCfg != null)
			{
				m_teamLvCtrl.SetSelected(m_teamLvCtrl == _1);
			}
			if (m_futuLvCtrl.mCfg != null)
			{
				m_futuLvCtrl.SetSelected(m_futuLvCtrl == _1);
			}
			m_curLvCfg = _1.mCfg;
			UpdateLevelDetail(_1, _1);
		}
	}

	public void UpdateLevelDetail(OldRegionLevelUIController _1, bool _1)
	{
		if (_1.mCfg == null)
		{
			m_uiState.SetToUIStateExtra("Lock", !_1);
			m_txtLockDes.text = "";
			m_uiStateLocked.SetToUIStateExtra("Locked");
			m_enterButton.interactable = false;
			return;
		}
		if (_1.mbLocked)
		{
			m_uiState.SetToUIStateExtra("Lock", !_1);
			if (!_1)
			{
				m_goLvDetail.SetActiveSafely(_1: false);
				m_uiStateLocked.SetToUIStateExtra("Locked");
			}
			m_txtLockDes.text = ConfigDataUtils._0024kGb(_1.mCfg.LockDesStrKey);
			m_enterButton.interactable = false;
			return;
		}
		m_uiState.SetToUIStateExtra("Show", !_1);
		if (!_1)
		{
			m_goLockedObj.SetActiveSafely(_1: false);
			m_goLvDetailState.SetToUIStateExtra("Show");
		}
		m_enterButton.interactable = true;
		m_txtLevel1.text = "";
		m_txtLevel2.text = ConfigDataUtils._0024kGb(_1.mCfg.NameDescStrKey);
		m_txtLevel3.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OldRegionTip2), _1.mCfg.Level);
		m_scrollRc.verticalNormalizedPosition = 1f;
		m_txtDes.text = ConfigDataUtils._0024kGb(_1.mCfg.DescDescStrKey);
		m_txtTime.text = _1.mCfg.OpenTimeDesc;
		m_goSingleTag.SetActiveSafely(_1: false);
		m_imgSingleTag.SetActiveSafely(_1: false);
		m_goDoubleTag.SetActiveSafely(_1: false);
		m_imgDoubleTag.SetActiveSafely(_1: false);
		m_imgFutuTag.SetActiveSafely(_1: false);
		if (_1.mCfg.CopyType == OldRegionCopyType.OldRegionCopyType_Single)
		{
			m_goSingleTag.SetActiveSafely(_1: true);
			m_imgSingleTag.SetActiveSafely(_1: true);
		}
		else if (_1.mCfg.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha)
		{
			m_goSingleTag.SetActiveSafely(_1: true);
			m_imgFutuTag.SetActiveSafely(_1: true);
		}
		else
		{
			m_goDoubleTag.SetActiveSafely(_1: true);
			m_imgDoubleTag.SetActiveSafely(_1: true);
		}
		rwddecalItemLst.ClearItem();
		rwdItemList.ClearItem();
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.mCfg.PreviewDropId, out var _2);
		for (int i = 0; i < _2.Count; i++)
		{
			if (i < _2.Count - 1)
			{
				rwddecalItemLst.CreateItem();
			}
			rwdItemList.CreateItem().ShowItem(_2.get_Item(i));
		}
	}

	public UIProcess CreateEnterUIProcess()
	{
		if (m_curLvCfg == m_singleLvCtrl.mCfg)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiEnterState, "Gaodi", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		if (m_curLvCfg == m_teamLvCtrl.mCfg)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_uiEnterState, "Tianqian", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo2);
		}
		UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_uiEnterState, "TuFuCheng", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo3);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		rwddecalItemLst.Create(m_goRwdDecalRoot, m_goRwdDecalRoot.transform, m_goRwdDecal, 3);
		rwdItemList.Create(m_goRwdItemRoot, m_goRwdItemRoot.transform, m_goRwdItem, 3);
		m_singleLvCtrl = GameObjectUtility.AddControllerToGameObject<OldRegionLevelUIController>(m_goSingleLevelObj);
		m_teamLvCtrl = GameObjectUtility.AddControllerToGameObject<OldRegionLevelUIController>(m_goTeamLevelObj);
		m_futuLvCtrl = GameObjectUtility.AddControllerToGameObject<OldRegionLevelUIController>(m_goFutuObj.gameObject);
		m_singleLvCtrl.onSelect = (OldRegionLevelUIController oldRegionLevelUIController) =>
		{
			OnSelectLevel(oldRegionLevelUIController, _1: false);
		};
		m_teamLvCtrl.onSelect = (OldRegionLevelUIController oldRegionLevelUIController) =>
		{
			OnSelectLevel(oldRegionLevelUIController, _1: false);
		};
		m_futuLvCtrl.onSelect = (OldRegionLevelUIController oldRegionLevelUIController) =>
		{
			OnSelectLevel(oldRegionLevelUIController, _1: false);
		};
		m_shopButton.enabled = true;
		m_shopMian.SetActiveSafely(_1: false);
	}
}
