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

public class CharacterQuickChooseUIController : UIControllerBase
{
	private CharacterQuickChooseUITask.CharQuickType m_quickType;

	private int m_charId;

	private CharacterShowInfo m_chooseInfo;

	private readonly List<CharacterShowInfo> m_charList = new List<CharacterShowInfo>();

	private List<CharacterListItemUIController> m_charPool = new List<CharacterListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./MainRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./MainRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	public int CurSelCharId
	{
		get
		{
			if (m_chooseInfo == null)
			{
				return 0;
			}
			return m_chooseInfo.m_info._0024QeC();
		}
	}

	public event Action<CharacterShowInfo> EventOnCharClick;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(CharacterQuickChooseUITask.CharQuickType _1, int _1)
	{
		m_quickType = _1;
		m_charId = _1;
		ShowCharList();
	}

	public void CleanCache()
	{
		m_charId = 0;
		m_chooseInfo = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_easyPool.GetPoolInfoByName("heroItem");
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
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
				characterListItemUIController.Initialize(characterShowInfo, itemIndex, CharacterListItemUIController.CharacterListItemType.CharacterChg);
			}
		}
	}

	private void ShowCharList()
	{
		InitHeroData();
		m_scrollView.totalCount = m_charList.Count;
		m_scrollView.RefillCells();
	}

	private void InitHeroData()
	{
		m_charList.Clear();
		foreach (IStaticActor item2 in GameStaticVar.gamePlayer._0024AhD())
		{
			if (CheckCanAdd(item2 as StaticActor))
			{
				CharacterShowInfo item = new CharacterShowInfo(item2 as StaticActor);
				m_charList.Add(item);
			}
		}
		CharacterUtil.HeroSort(m_charList, CharacterSortType.StarLv);
	}

	private bool CheckCanAdd(StaticActor _1)
	{
		if (_1._0024QeC() == m_charId)
		{
			return false;
		}
		if (m_quickType == CharacterQuickChooseUITask.CharQuickType.Artifact)
		{
			bool flag = _1._0024pGd();
			bool flag2 = _1._0024RGd() != null;
			bool flag3 = ArtifactUtils.IsDivineQuestComplete(_1) && _1._0024fid().Grade >= 4;
			return flag & flag2 & flag3;
		}
		if (m_quickType == CharacterQuickChooseUITask.CharQuickType.Destiny)
		{
			return CharacterUtil.CheckCharacterDestinyOpen(_1);
		}
		_ = m_quickType;
		_ = 1;
		return true;
	}

	private void OnCharClick(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			m_chooseInfo = characterListItemUIController.ShowInfo;
			m_charPool.ForEach((CharacterListItemUIController characterListItemUIController2) =>
			{
				characterListItemUIController2.SetSelectIndex(characterListItemUIController2.ShowInfo.m_info._0024QeC() == CurSelCharId);
			});
		}
	}
}
