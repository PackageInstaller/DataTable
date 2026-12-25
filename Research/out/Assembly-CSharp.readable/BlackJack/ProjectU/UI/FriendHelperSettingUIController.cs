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
		SetButtonClickListener("m_bgBtn", (UIControllerBase p1) =>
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
		List<int> list = GameStaticVar.gamePlayer._0024yvD();
		foreach (IStaticActor item2 in GameStaticVar.gamePlayer._0024SnD())
		{
			if (!list.Contains(item2._0024IJC()) && item2._0024WgC() > 1)
			{
				CharacterShowInfo item = new CharacterShowInfo(item2 as StaticActor);
				m_charList.Add(item);
			}
		}
		CharacterUtil.HeroSort(m_charList, CharacterSortType.Power);
		m_scrollView.totalCount = m_charList.Count;
		m_scrollView.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		CharacterListItemUIController characterListItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p2);
		characterListItemUIController.Init();
		characterListItemUIController.RegisterItemClickEvent(OnCharClick);
		characterListItemUIController.RegisterItemNeedFillEvent(OnItemNeedFill);
		m_charPool.Add(characterListItemUIController);
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		CharacterListItemUIController characterListItemUIController = p1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			int itemIndex = characterListItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_charList.Count)
			{
				CharacterShowInfo p2 = m_charList.get_Item(itemIndex);
				characterListItemUIController.Initialize(p2, itemIndex, CharacterListItemUIController.CharacterListItemType.FriendAid);
			}
		}
	}

	private void OnCharClick(UIControllerBase p1)
	{
		CharacterListItemUIController characterListItemUIController = p1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null) && EventOnCharClick != null)
		{
			CharacterShowInfo showInfo = characterListItemUIController.ShowInfo;
			EventOnCharClick(showInfo.m_confInfo.ID);
		}
	}

	public UIProcess GetClosePanelProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, "Close", p1));
	}

	private void ClosePanel()
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_stateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			LockUITask.HideLockUI();
		});
	}
}
