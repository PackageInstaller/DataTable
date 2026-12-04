#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class NavigateController
{
	private static NavigateController m_instance = new NavigateController();

	private static Dictionary<ENavigate, Type> s_dicNavigateType = new Dictionary<ENavigate, Type>
	{
		{
			ENavigate.OpenScreen,
			typeof(NavigateScreen)
		},
		{
			ENavigate.RoleMain,
			typeof(NavigateRole)
		},
		{
			ENavigate.RoleDetail,
			typeof(NavigateRole)
		},
		{
			ENavigate.RoleLevelReward,
			typeof(NavigateRole)
		},
		{
			ENavigate.RoleSkin,
			typeof(NavigateRole)
		},
		{
			ENavigate.RoleWeaponSkin,
			typeof(NavigateRole)
		},
		{
			ENavigate.RoleAvatarDecoration,
			typeof(NavigateRole)
		},
		{
			ENavigate.BDComp,
			typeof(NavigateBD)
		},
		{
			ENavigate.Warehosue,
			typeof(NavigateScreen)
		},
		{
			ENavigate.FriendMain,
			typeof(NavigateFriend)
		},
		{
			ENavigate.FriendList,
			typeof(NavigateFriend)
		},
		{
			ENavigate.FriendApplyList,
			typeof(NavigateFriend)
		},
		{
			ENavigate.FriendRecommended,
			typeof(NavigateFriend)
		},
		{
			ENavigate.FriendBlacklist,
			typeof(NavigateFriend)
		},
		{
			ENavigate.ShopMain,
			typeof(NavigateShop)
		},
		{
			ENavigate.Activity,
			typeof(NavigateActivity)
		},
		{
			ENavigate.MailLink,
			typeof(NavigateMailLink)
		},
		{
			ENavigate.GameModeLobby,
			typeof(NavigateGameModeLobby)
		},
		{
			ENavigate.PVELevelReward,
			typeof(GameModeReward)
		},
		{
			ENavigate.PlayerLevelReward,
			typeof(NavigateLevelReward)
		},
		{
			ENavigate.GotoHttp,
			typeof(NavigateLink)
		},
		{
			ENavigate.GotoLottery,
			typeof(NavigateLottery)
		},
		{
			ENavigate.Season,
			typeof(NavigateSeason)
		}
	};

	private Dictionary<ENavigate, NavigateBase> m_dicNavigateItem = new Dictionary<ENavigate, NavigateBase>();

	public static NavigateController Instance => m_instance;

	public void DoActivityNavigate(int taskId)
	{
		ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(taskId);
		if (activityTask != null && activityTask.Navigate != 0)
		{
			DoActivityNavigateByNavId(activityTask.Navigate);
		}
	}

	public void DoTaskBelongFuncNavigate(int taskId)
	{
		ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(taskId);
		if (activityTask != null && activityTask.ListNgate != 0)
		{
			DoActivityNavigateByNavId(activityTask.ListNgate);
		}
	}

	public void DoActivityNavigateByNavId(int navId)
	{
		if (navId == 0)
		{
			return;
		}
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(navId);
		if (navigate == null || (navigate.Type != 1 && navigate.Type < 10000 && !MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(navigate.Type, showTips: true)))
		{
			return;
		}
		if (navigate.Type == 10000)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
			return;
		}
		NavigateBase navigateBase = TryGetNavigate((ENavigate)navigate.Type);
		if (navigateBase != null)
		{
			if (!navigateBase.DoNavigate(navId) && navigate.UnlockTips.HasValue && navigate.UnlockTips != 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips((ulong)navigate.UnlockTips.Value);
			}
		}
		else
		{
			CSnapLogInstance.Error("功能跳转没有被承接，请程序检查对应跳转事件是否实现。功能ID：" + navId);
		}
	}

	public void DoNavigateByCustom(ENavigate type, string param1, string param2)
	{
		if (type == ENavigate.GoToLobby)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		}
		else
		{
			TryGetNavigate(type)?.DoCustomNavigate(param1, param2);
		}
	}

	public void DoNavigateByCustom(ENavigate type, int param1, int param2)
	{
		if (type == ENavigate.GoToLobby)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		}
		else
		{
			TryGetNavigate(type)?.DoCustomNavigate(param1, param2);
		}
	}

	private NavigateBase TryGetNavigate(ENavigate eType)
	{
		if (m_dicNavigateItem.TryGetValue(eType, out var value))
		{
			return value;
		}
		if (s_dicNavigateType.TryGetValue(eType, out var value2))
		{
			value = Activator.CreateInstance(value2) as NavigateBase;
			value.OnInit();
			m_dicNavigateItem.set_Item(eType, value);
			return value;
		}
		return null;
	}
}
