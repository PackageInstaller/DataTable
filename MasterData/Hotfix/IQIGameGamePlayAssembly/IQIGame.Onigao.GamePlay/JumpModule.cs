using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class JumpModule : Singleton<JumpModule>
{
	public async UniTaskVoid JumpTo(int jumpCid, params int[] args)
	{
		List<CfgJump> jumpList = GetJumpList(jumpCid);
		if (jumpList == null || jumpList.Count <= 0)
		{
			LogGame.LogError($"JumpModule JumpToByParams jumpCid:{jumpCid} jumpList is null or empty");
			ListPool<CfgJump>.Put(jumpList);
			return;
		}
		try
		{
			for (int num = jumpList.Count - 1; num >= 0; num--)
			{
				if (!Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(jumpList.get_Item(num).FunctionOpen))
				{
					return;
				}
			}
			for (int i = jumpList.Count - 1; i >= 0; i--)
			{
				CfgJump cfgJump = jumpList.get_Item(i);
				try
				{
					if (i != 0 || args.Length == 0)
					{
						await OpenWindow(cfgJump, cfgJump.Params);
					}
					else
					{
						await OpenWindow(cfgJump, args.ToList());
					}
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
				}
			}
		}
		finally
		{
			ListPool<CfgJump>.Put(jumpList);
		}
	}

	private JumpModule()
	{
	}

	private List<CfgJump> GetJumpList(int jumpCid)
	{
		List<CfgJump> list = ListPool<CfgJump>.Get();
		CfgJump cfgJump = TableCenter.jump.Get(jumpCid);
		if (cfgJump != null)
		{
			list.Add(cfgJump);
			while (cfgJump.ParentJump > 0)
			{
				cfgJump = TableCenter.jump.Get(cfgJump.ParentJump);
				if (cfgJump == null)
				{
					break;
				}
				list.Add(cfgJump);
			}
		}
		return list;
	}

	private async UniTask OpenWindow(CfgJump cfgJump, IReadOnlyList<int> args)
	{
		switch (cfgJump.JumpType)
		{
		case JumpType.Scene:
		{
			int targetEntityMcId = 0;
			if (args.Count > 1)
			{
				targetEntityMcId = args.get_Item(1);
			}
			JumpSceneData data3 = JumpSceneData.Create(args.get_Item(0), targetEntityMcId);
			if (data3 != null)
			{
				JumpSceneData jumpSceneData = data3;
				await GameScenePlayUtil.TeleportInGame(jumpSceneData.targetRegionCid, jumpSceneData.targetEntityMcId);
				ClassPool<JumpSceneData>.Put(data3);
			}
			else
			{
				LogGame.LogError($"JumpModule OpenWindow jumpType:{cfgJump.JumpType} data is not JumpSceneData");
			}
			break;
		}
		case JumpType.HeroList:
			LogGame.LogError($"JumpModule HeroList jumpType:{cfgJump.JumpType} is abandoned");
			break;
		case JumpType.HeroInfo:
		{
			int indexTab = ((args.Count > 0) ? args.get_Item(0) : 0);
			UD_HeroInfo uD_HeroInfo = UD_HeroInfo.NewFromPool();
			uD_HeroInfo.Sync(null, isShowList: true, 0, indexTab);
			await ManagerCenter.UI.ShowWindowAsync<UIHeroInfo>(uD_HeroInfo);
			break;
		}
		case JumpType.Pet:
		{
			UD_PetWarehouse data = UD_PetWarehouse.Create(null);
			await ManagerCenter.UI.ShowWindowAsync<UIPetWarehouse>(data);
			break;
		}
		case JumpType.Setting:
		{
			UD_Setting data2 = UD_Setting.Create((args.Count > 0) ? ((UISettingTabType)args.get_Item(0)) : UISettingTabType.SettingGame);
			await ManagerCenter.UI.ShowWindowAsync<UISetting>(data2);
			break;
		}
		case JumpType.Warehouse:
		{
			int index = ((args.Count > 0) ? args.get_Item(0) : 0);
			await ManagerCenter.UI.ShowWindowAsync<UIWarehouse>(UD_UIWarehouse.NewFromPool().Sync(index));
			break;
		}
		case JumpType.Formation:
			await ManagerCenter.UI.ShowWindowAsync<UIFormation>();
			break;
		case JumpType.Mall:
		{
			UD_UIMall uD_UIMall = ClassPool<UD_UIMall>.Get();
			uD_UIMall.mallTypeCid = ((args.Count > 0) ? args.get_Item(0) : 0);
			await ManagerCenter.UI.ShowWindowAsync<UIMallNormal>(uD_UIMall);
			break;
		}
		case JumpType.BuyPanel:
			if (args.Count < 1)
			{
				LogGame.LogError($"JumpModule UIBuyPanel jumpType:{cfgJump.JumpType} params count is less than 1");
				break;
			}
			await ManagerCenter.UI.ShowWindowAsync<UIBuyPanel>(UD_BuyPanel.Create(args.get_Item(0), showItemGet: false));
			await ManagerCenter.UI.GetInteractTaskUI<UIBuyPanel>().AwaitOperation();
			break;
		case JumpType.EquipList:
			await ManagerCenter.UI.ShowWindowAsync<UIEquipList>(UD_EquipList.NewFromPool());
			break;
		case JumpType.PetHatching:
			await ManagerCenter.UI.ShowWindowAsync<UIPetHatchSelect>();
			break;
		case JumpType.Quest:
		{
			int questType = ((args.Count > 0) ? args.get_Item(0) : 0);
			await ManagerCenter.UI.ShowWindowAsync<UIQuest>(UD_Quest.GetFromPool(0, (QuestType)questType));
			break;
		}
		case JumpType.Map:
			UIMapUtil.OpenMap(Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid);
			break;
		case JumpType.MapSelect:
			UIMapUtil.OpenMap((args.Count > 0) ? args.get_Item(0) : Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid);
			break;
		case JumpType.Friend:
		{
			UD_Friend uD_Friend = ClassPool<UD_Friend>.Get();
			uD_Friend.index = ((args.Count > 0) ? args.get_Item(0) : 0);
			await ManagerCenter.UI.ShowWindowAsync<UIFriend>(uD_Friend);
			break;
		}
		case JumpType.Girl:
			await ManagerCenter.UI.ShowWindowAsync<UIGirl>();
			break;
		case JumpType.Lottery:
		{
			int defaultSelectLotteryCid = ((args.Count > 0) ? args.get_Item(0) : 0);
			await ManagerCenter.UI.ShowWindowAsync<UILottery>(UD_Lottery.Create(0, defaultSelectLotteryCid));
			break;
		}
		case JumpType.Trial:
		{
			if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
			{
				NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_JumpScene, () =>
				{
					JumpTo(APIUIChallenge.JumpCid).Forget();
				});
				break;
			}
			UD_UITrial uD_UITrial = UD_UITrial.NewFromPool();
			if (args.Count > 0)
			{
				TrialTabEnumType trialTabEnumType = (TrialTabEnumType)args.get_Item(0);
				int num = ((args.Count > 1) ? args.get_Item(1) : 0);
				switch (trialTabEnumType)
				{
				case TrialTabEnumType.Challenge:
					uD_UITrial.Sync(trialTabEnumType, num);
					break;
				case TrialTabEnumType.Tower:
					uD_UITrial.Sync(trialTabEnumType, 0, num);
					break;
				case TrialTabEnumType.PetEggChallenge:
					uD_UITrial.Sync(trialTabEnumType, 0, 0, num);
					break;
				case TrialTabEnumType.ResidentActivities:
					uD_UITrial.Sync(trialTabEnumType, 0, 0, 0, num);
					break;
				}
			}
			await ManagerCenter.UI.ShowWindowAsync<UITrial>(uD_UITrial);
			break;
		}
		case JumpType.ActivitySign:
			await ManagerCenter.UI.ShowWindowAsync<UIActivitySign>();
			break;
		case JumpType.Mail:
			await ManagerCenter.UI.ShowWindowAsync<UIMail>();
			break;
		case JumpType.Main2DBgm:
		{
			UD_Main2DBgm uD_Main2DBgm = ClassPool<UD_Main2DBgm>.Get();
			uD_Main2DBgm.index = ((args.Count <= 0) ? 1 : args.get_Item(0));
			await ManagerCenter.UI.ShowWindowAsync<UIMain2DBgm>(uD_Main2DBgm);
			break;
		}
		case JumpType.PlayerProfileSetting:
		{
			UD_PlayerProfileSetting uD_PlayerProfileSetting = ClassPool<UD_PlayerProfileSetting>.Get();
			uD_PlayerProfileSetting.index = ((args.Count > 0) ? args.get_Item(0) : 0);
			await ManagerCenter.UI.ShowWindowAsync<UIPlayerProfileSetting>(uD_PlayerProfileSetting);
			break;
		}
		case JumpType.ExchangeCode:
			await ManagerCenter.UI.ShowWindowAsync<UIExchangeCode>();
			break;
		case JumpType.Chat:
			await ManagerCenter.UI.ShowWindowAsync<UIChat>();
			break;
		default:
			LogGame.LogError($"JumpModule OpenWindow jumpType:{cfgJump.JumpType} not support");
			break;
		}
	}
}
