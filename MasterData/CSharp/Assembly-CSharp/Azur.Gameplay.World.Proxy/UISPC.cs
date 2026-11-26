using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.Proxy;

public class UISPC : SProxyComponent
{
	protected override void OnCreate()
	{
		InitPageRoot();
	}

	protected override void OnDispose()
	{
		LuaShitManager.GetTable("L_ResPool").DoAction("forceGarbage");
	}

	private void InitPageRoot()
	{
		if (targetProxy.proxyType == EWorldType.Home)
		{
			ExternalManager.DispatchEvent(EExternalEventType.PetHomeEnter);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.PetHomeExit);
		}
		EWorldType proxyType = targetProxy.proxyType;
		if (ProxyDefine.TryGetUIRoot(proxyType, out var uiRootData))
		{
			switch (proxyType)
			{
			case EWorldType.MultiDungeon:
			{
				PageMultipleTeam page2 = UIManager.GetPage<PageMultipleTeam>("PageMultipleTeam");
				bool flag2 = UIManager.IsPageShowed("loading");
				bool flag3 = StoreManager.GetStore<TeamMatchStore>().Beh.IsLockTeamPageing();
				if ((page2 != null && !flag2) & flag3)
				{
					UIManager.BackAllWithExclusion(new List<string> { "PageMultipleTeam" });
					UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Visible);
				}
				else
				{
					UIManager.OpenRoot(uiRootData.PageName);
				}
				break;
			}
			case EWorldType.KiboDuelArena:
			{
				Page page = UIManager.GetPage("pagePetDuelMain");
				bool flag = UIManager.IsPageShowed("loading");
				if (page != null)
				{
					if (!flag)
					{
						UIManager.BackAllWithExclusion(new List<string> { "pagePetDuelMain" });
					}
					else
					{
						UIManager.OpenRoot(uiRootData.PageName);
					}
				}
				else
				{
					UIManager.OpenRoot(uiRootData.PageName);
				}
				break;
			}
			default:
				UIManager.OpenRoot(uiRootData.PageName);
				break;
			}
		}
		else
		{
			MJLog.LogError("{0}玩法类型未配置根界面", targetProxy.proxyType, ELogModule.GameFlowTask);
		}
		UIManager.BackAllFree();
		LuaShitManager.GetTable("L_ResPool").DoAction("forceGarbage");
	}
}
