using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class MultiFlyMsgLimit
{
	private List<Func<EFlyMsgLimitType, bool>> m_CanShowMsgList = new List<Func<EFlyMsgLimitType, bool>>();

	private List<EWorldType> m_CanShowMsgWorldTypeList = new List<EWorldType>
	{
		EWorldType.Dungeon,
		EWorldType.MultiDungeon,
		EWorldType.NestCoop,
		EWorldType.KiboDuel,
		EWorldType.HomeDorm,
		EWorldType.HomeStory,
		EWorldType.Home,
		EWorldType.Rogue,
		EWorldType.Abyss,
		EWorldType.CulTrial
	};

	private List<Func<bool>> m_CanResponsekeyList = new List<Func<bool>>();

	private readonly List<string> m_CanShowUINameList = new List<string>
	{
		"pageBattleFailed", "pagePhoto", "pageCustomPlayer", "pageActivityNDaySign", "pagePetEvo", "pageBattlePetCatch", "pageGetPet", "pageShop", "pageTimeLoop", "pageFishing",
		"pageCommonWeb", "pageQTELine", "pageFullScreenWeb", "pageMusicGame", "pageStandeeShoot", "pageSituation", "pageGachaShow", "pageGachaResult"
	};

	private readonly List<string> m_CanResponseUINameList = new List<string> { "pageCommonWeb", "pageFullScreenWeb", "pageGachaShow", "pageGachaResult" };

	public void Init()
	{
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CheckUIShowCondition());
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CanShowInLoading());
		m_CanShowMsgList.Add(CansShowInDungeon);
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CanShowInStory());
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CanShowInTeaching());
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CanShowInGuide());
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CanShowInKiboDuel());
		m_CanShowMsgList.Add((EFlyMsgLimitType _) => CanShowInKiboDuelPage());
		m_CanResponsekeyList.Add(CheckUIResponseCondition);
		m_CanResponsekeyList.Add(CheckDungeonCondition);
		m_CanResponsekeyList.Add(CanShowInPlay);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
	}

	public void Destroy()
	{
		m_CanShowMsgList.Clear();
		m_CanResponsekeyList.Clear();
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
	}

	public bool CanShowMultiFlyMsg()
	{
		return CanShowMultiFlyMsg(EFlyMsgLimitType.Default);
	}

	public bool CanShowMultiFlyMsg(EFlyMsgLimitType limitType)
	{
		for (int i = 0; i < m_CanShowMsgList.Count; i++)
		{
			if (!m_CanShowMsgList.get_Item(i)(limitType))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanResponseMultiFlyMsg()
	{
		for (int i = 0; i < m_CanResponsekeyList.Count; i++)
		{
			if (!m_CanResponsekeyList.get_Item(i)())
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckUIShowCondition()
	{
		for (int i = 0; i < m_CanShowUINameList.Count; i++)
		{
			if (UIManager.IsPageShowed(m_CanShowUINameList.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private bool CanShowInLoading()
	{
		if (GameFlow.inLoading)
		{
			return false;
		}
		return true;
	}

	private bool CansShowInDungeon(EFlyMsgLimitType limitType)
	{
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		for (int i = 0; i < m_CanShowMsgWorldTypeList.Count; i++)
		{
			if (proxyType == m_CanShowMsgWorldTypeList.get_Item(i) && (limitType != EFlyMsgLimitType.KiboDuel || (proxyType != EWorldType.Home && proxyType != EWorldType.HomeDorm)))
			{
				return false;
			}
		}
		return true;
	}

	private bool CanShowInKiboDuel()
	{
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			return false;
		}
		return true;
	}

	private bool CanShowInStory()
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		return true;
	}

	private bool CanShowInGuide()
	{
		if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		return true;
	}

	private bool CanShowInTeaching()
	{
		if (AzurWorld.DungeonMgr.CheckIsInTeaching())
		{
			return false;
		}
		return true;
	}

	private bool CanShowInPlay()
	{
		bool result = FunctionJumpManager.Instance.Open(50001);
		FunctionJumpManager.Instance.Close(50001);
		return result;
	}

	private bool CanShowInKiboDuelPage()
	{
		bool result = true;
		bool flag = false;
		List<Page> allPages = UIManager.GetAllPages(EUIGroup.Stack);
		for (int i = 0; i < allPages.Count; i++)
		{
			if (allPages.get_Item(i).config.name == "pageNestTeam")
			{
				flag = true;
				break;
			}
		}
		if (UIManager.IsPageShowed("pagePetDuelMain") && !flag)
		{
			result = false;
		}
		return result;
	}

	private bool CheckUIResponseCondition()
	{
		for (int i = 0; i < m_CanResponseUINameList.Count; i++)
		{
			if (UIManager.IsPageShowed(m_CanResponseUINameList.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckDungeonCondition()
	{
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70003 }, null);
		bool flag = AzurWorld.ConditionMgr.CheckCond(condId);
		if (!flag)
		{
			string text = AzurWorld.ConditionMgr.GetCond(condId).ShowMsg();
			if (!string.IsNullOrEmpty(text))
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", text);
			}
		}
		return flag;
	}

	private void OnPagePreOpen(EUIStatus status, VarList args)
	{
		if (args.GetString(0).Equals("pageMusicGame"))
		{
			AzurWorld.FlymsgManager.ClearFlymsg();
		}
	}
}
