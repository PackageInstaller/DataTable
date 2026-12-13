using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendHelperSettingUIController : UIControllerBase
{
	private readonly List<CharacterShowInfo> m_charList = new List<CharacterShowInfo>();

	private List<CharacterListItemUIController> m_charPool = new List<CharacterListItemUIController>();

	private const string StateOpen = "Open";

	private const string StateClose = "Close";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./MainRoot/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_charRoot;

	[AutoBind("./MainRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./MainRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	[AutoBind("./MainRoot/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	public event Action<int> EventOnCharClick;

	public void ShowView()
	{
		m_stateCtrl.SetToUIStateExtra("Open");
		ShowCharList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_bgBtn", delegate
		{
			ClosePanel();
		});
		m_easyPool.GetPoolInfoByName("HeroItem").prefab = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
	}

	private void ShowCharList()
	{
		m_charList.Clear();
		List<int> list = GameStaticVar.gamePlayer._0024wuD();
		foreach (IStaticActor item2 in GameStaticVar.gamePlayer._0024QmD())
		{
			if (!list.Contains(item2._0024MIC()) && item2._0024bFC() > 1)
			{
				CharacterShowInfo item = new CharacterShowInfo(item2 as StaticActor);
				m_charList.Add(item);
			}
		}
		CharacterUtil.HeroSort(m_charList, CharacterSortType.Power);
		m_scrollView.totalCount = m_charList.Count;
		m_scrollView.RefillCells();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CharacterListItemUIController characterListItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(_1);
		characterListItemUIController.Init();
		characterListItemUIController.RegisterItemClickEvent(OnCharClick);
		characterListItemUIController.RegisterItemNeedFillEvent(OnItemNeedFill);
		m_charPool.Add(characterListItemUIController);
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			int itemIndex = characterListItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_charList.Count)
			{
				CharacterShowInfo characterShowInfo = m_charList.get_Item(itemIndex);
				characterListItemUIController.Initialize(characterShowInfo, itemIndex, CharacterListItemUIController.CharacterListItemType.FriendAid);
			}
		}
	}

	private void OnCharClick(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null) && EventOnCharClick != null)
		{
			CharacterShowInfo showInfo = characterListItemUIController.ShowInfo;
			EventOnCharClick(showInfo.m_confInfo.ID);
		}
	}

	public UIProcess GetClosePanelProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, "Close", _1));
	}

	private void ClosePanel()
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_stateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			LockUITask.HideLockUI();
		});
	}
}
