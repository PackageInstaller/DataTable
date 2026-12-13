using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlopGameHeroUIController : UIControllerBase
{
	private GameObjectPool<FlopGameHeroItemUIController> m_itemInsPool = new GameObjectPool<FlopGameHeroItemUIController>();

	private int m_curHeroIndex;

	private List<CharacterShowInfo> m_unlockedList = new List<CharacterShowInfo>();

	public FlopGameHeroDetailUIController m_detailCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./LeftPanelGroup/HeroListPanel/HeroListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./LeftPanelGroup/HeroListPanel/HeroListScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./RightPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPanelGroup;

	[AutoBind("./LeftPanelGroup/HeroListPanel/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortText;

	[AutoBind("./LeftPanelGroup/HeroListPanel/OrderButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_orderButton;

	[AutoBind("./LeftPanelGroup/HeroListPanel/OrderButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_downImage;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "ShowDetail" : "ShowEvent", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<CharacterShowInfo> _1, int _1)
	{
		m_unlockedList = _1;
		ShowHeroList();
		ShowDetailUI();
		UpdateSortInfo();
	}

	public void CleanCache()
	{
		m_unlockedList.Clear();
		m_curHeroIndex = 0;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemInsPool.Setup(m_item.gameObject, m_itemContent);
		m_item.SetActiveSafely(_1: false);
		m_detailCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameHeroDetailUIController>(m_rightPanelGroup);
	}

	private void ShowHeroList()
	{
		m_itemInsPool.Deactive();
		for (int i = 0; i < m_unlockedList.Count; i++)
		{
			FlopGameHeroItemUIController flopGameHeroItemUIController = m_itemInsPool.Allocate(out var );
			if (flopGameHeroItemUIController != null)
			{
				flopGameHeroItemUIController.ShowView(m_unlockedList.get_Item(i), i);
				if ()
				{
					flopGameHeroItemUIController.EventOnHeroItemClick += HeroIconClick;
				}
			}
			flopGameHeroItemUIController.SetSelect(i == m_curHeroIndex);
		}
	}

	private void HeroIconClick(FlopGameHeroItemUIController _1)
	{
		List<FlopGameHeroItemUIController> list = m_itemInsPool.GetList();
		if (m_curHeroIndex < list.Count)
		{
			list.get_Item(m_curHeroIndex).SetSelect(_1: false);
		}
		_ = _1.m_chr;
		m_curHeroIndex = _1.IndexCtrl;
		_1.SetSelect(_1: true);
		ShowDetailUI();
	}

	public int GetCurHeroId()
	{
		List<FlopGameHeroItemUIController> list = m_itemInsPool.GetList();
		if (m_curHeroIndex < list.Count)
		{
			return list.get_Item(m_curHeroIndex).m_chr.m_info._0024QeC();
		}
		return 0;
	}

	private void ShowDetailUI()
	{
		if (m_curHeroIndex >= m_unlockedList.Count)
		{
			Debug.LogError("in ShowDetailUI, get conf error !!!");
		}
		else
		{
			m_detailCtrl.ShowView(m_unlockedList.get_Item(m_curHeroIndex).m_info);
		}
	}

	private void UpdateSortInfo()
	{
		int characterSortType = LocalUserConfig.Instance.Data.m_characterSortType;
		_ = LocalUserConfig.Instance.Data.m_isAscend;
		string charSortTypeStr = CharacterUtil.GetCharSortTypeStr((CharacterSortType)characterSortType);
		if (!string.IsNullOrEmpty(charSortTypeStr))
		{
			m_sortText.text = charSortTypeStr;
		}
	}
}
