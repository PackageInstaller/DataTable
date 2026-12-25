using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChampionSetUIController : UIControllerBase
{
	private readonly List<WuDaoCupChampionCandidateData> m_candidateDataList = new List<WuDaoCupChampionCandidateData>();

	private const string CandidateItemPoolName = "CandidateItem";

	private int m_battleAssistId;

	private BattleAssistDetailInfoUIController m_assistDetailUICtrl;

	private List<int> m_allActorIds;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./BG/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./AssistDetail", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_assistDetail;

	[AutoBind("./Detail/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topStateCtrl;

	[AutoBind("./Detail/TopGroup/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_headButton;

	[AutoBind("./Detail/TopGroup/MiddleGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffDescText;

	[AutoBind("./Detail/TopGroup/HeadGroup/Image (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topHeadBgImage;

	[AutoBind("./Detail/TopGroup/HeadGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topHeadImage;

	[AutoBind("./Detail/TopGroup/HeadGroup/JobDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_jobDummy;

	[AutoBind("./Detail/TopGroup/HeadGroup/Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topLevelText;

	[AutoBind("./Detail/TopGroup/ShangZhenGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_battleAssistBtn;

	[AutoBind("./Detail/TopGroup/ShangZhenGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssist;

	[AutoBind("./Detail/BottomGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_noneText;

	[AutoBind("./Detail/BottomGroup/Scroll View", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_candidateLoopScroll;

	[AutoBind("./Detail/BottomGroup/Scroll View", AutoBindAttribute.InitState.NotInit, true)]
	public EasyObjectPool m_candidatePool;

	[AutoBind("./Detail/BottomGroup/Scroll View/Viewport/Content/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_candidateTemplate;

	public event Action<int> EventOnCandidateClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_candidateTemplate.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_candidateTemplate);
		GameObjectUtility.AddControllerToGameObject<WuDaoCupChampionCandidateUIController>(m_candidateTemplate);
		m_candidatePool.GetPoolInfoByName("CandidateItem").prefab = m_candidateTemplate;
		m_candidateTemplate.SetActiveSafely(p2: false);
		m_candidatePool.EventOnPoolObjectCreated += OnCandidatePoolObjectCreated;
		m_candidatePool.CreatePools();
		m_battleAssistBtn.OnClick.AddListener(OnBattleAssistClick);
		m_headButton.OnClick.AddListener(OnHeadCandidateClick);
	}

	protected override void OnDestroy()
	{
		if (m_candidatePool != null)
		{
			m_candidatePool.EventOnPoolObjectCreated -= OnCandidatePoolObjectCreated;
		}
		base.OnDestroy();
	}

	public override void Clear()
	{
		m_candidateDataList.Clear();
		base.Clear();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(WuDaoCupChampionSetViewData p1)
	{
		if (p1 == null)
		{
			UpdateCandidateItems(null);
			return;
		}
		string format = StringTableId.StringTableId_WuDaoCupTip5.GetString();
		format = string.Format(format, (p1.SectConfig != null) ? p1.SectConfig.Name : string.Empty);
		m_titleText.SetTextSafely(format);
		m_buffDescText.SetTextSafely(p1.ChampionBuffDesc);
		UpdateCurrentChampion(p1.ChampionCharId);
		UpdateCandidateItems(p1.Candidates);
	}

	private void UpdateCurrentChampion(int p1)
	{
		m_battleAssistId = 0;
		if (p1 <= 0)
		{
			m_topStateCtrl.SetToUIStateExtra("None", p2: true);
			m_battleAssistBtn.SetActiveSafely(p2: false);
			return;
		}
		m_topStateCtrl.SetToUIStateExtra("Head", p2: true);
		m_battleAssistBtn.SetActiveSafely(p2: true);
		UpdateActorVisual(p1, m_topHeadImage, m_topHeadBgImage, m_topLevelText);
		ActorSignCareerCtrl.SetInfo(p1, m_jobDummy);
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			return;
		}
		List<int> list = staticActor._0024TKC();
		if (!list.IsNullOrEmpty())
		{
			m_battleAssistId = list.get_Item(0);
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_battleAssistId);
			if (configDataBattleAssistInfo != null)
			{
				m_battleAssist.SetSpriteSafely(AssetUtility.GetSprite(configDataBattleAssistInfo.Icon));
				m_topStateCtrl.SetToUIStateExtra("ShangZhen", p2: true);
				m_battleAssistBtn.SetActiveSafely(p2: true);
			}
		}
	}

	private void UpdateCandidateItems(List<WuDaoCupChampionCandidateData> p1)
	{
		m_candidateDataList.Clear();
		if (p1 != null)
		{
			m_candidateDataList.AddRange(p1);
		}
		m_noneText.SetActiveSafely(m_candidateDataList.Count == 0);
		if (!(m_candidateLoopScroll == null))
		{
			m_candidateLoopScroll.totalCount = m_candidateDataList.Count;
			m_candidateLoopScroll.RefillCells();
		}
	}

	private void OnCandidatePoolObjectCreated(string p1, GameObject p2)
	{
		if (!(p1 != "CandidateItem"))
		{
			WuDaoCupChampionCandidateUIController component = p2.GetComponent<WuDaoCupChampionCandidateUIController>();
			component.EventOnClick -= OnCandidateClick;
			component.EventOnClick += OnCandidateClick;
			component.Init(OnCandidateItemNeedFill);
		}
	}

	private void OnCandidateItemNeedFill(UIControllerBase p1)
	{
		WuDaoCupChampionCandidateUIController wuDaoCupChampionCandidateUIController = p1 as WuDaoCupChampionCandidateUIController;
		if (!(wuDaoCupChampionCandidateUIController == null))
		{
			int itemIndex = wuDaoCupChampionCandidateUIController.ItemIndex;
			if (itemIndex < 0 || itemIndex >= m_candidateDataList.Count)
			{
				wuDaoCupChampionCandidateUIController.SetActiveSafely(p2: false);
				return;
			}
			wuDaoCupChampionCandidateUIController.SetActiveSafely(p2: true);
			wuDaoCupChampionCandidateUIController.UpdateItem(m_candidateDataList.get_Item(itemIndex));
		}
	}

	private void OnCandidateClick(int p1)
	{
		if (EventOnCandidateClick != null)
		{
			EventOnCandidateClick(p1);
		}
	}

	private void OnHeadCandidateClick()
	{
		OnCandidateClick(0);
	}

	private void OnBattleAssistClick()
	{
		if (m_battleAssistId <= 0)
		{
			return;
		}
		if (null == m_assistDetailUICtrl)
		{
			GameObject p = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleAssistDetailUIPrefab.prefab"), m_assistDetail);
			m_assistDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(p);
			m_assistDetailUICtrl.AddPointDescComponent();
		}
		if (m_allActorIds.IsNullOrEmpty())
		{
			if (m_allActorIds == null)
			{
				m_allActorIds = new List<int>();
			}
			foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
			{
				m_allActorIds.Add(item._0024IJC());
			}
		}
		m_assistDetailUICtrl.UpdateInfo(m_battleAssistId, p2: false, m_allActorIds);
	}

	internal static void UpdateActorVisual(int p1, Image p2, Image p3, Text p4)
	{
		if (p1 > 0)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
			if (staticActor != null)
			{
				UIUtility.SetSmallHeadIcon(p2, p3, p1);
				p4.SetTextSafely(staticActor._0024WgC());
			}
		}
	}
}
