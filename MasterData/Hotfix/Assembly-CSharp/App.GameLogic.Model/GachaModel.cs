using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace App.GameLogic.Model;

public class GachaModel : IDataModel
{
	private List<ProtoData_Gacha__getPool> gachaPoolDatas;

	private List<ProtoData_Gacha__optionalInfo> gachaOptionalInfos;

	public List<GachaCardInfo> _gachaCardInfos = new List<GachaCardInfo>();

	private List<GameData_GachaDetail> _allGachaDetailList = new List<GameData_GachaDetail>();

	private int _nowDetailPage;

	public List<ProtoData_Gacha__getPool> GachaGETPools => gachaPoolDatas;

	public List<ProtoData_Gacha__optionalInfo> GachaOptionalInfos => gachaOptionalInfos;

	public List<GachaCardInfo> GachaCardInfos => _gachaCardInfos;

	public List<GameData_GachaDetail> AllGachaDetailList => _allGachaDetailList;

	public int NowDetailPage
	{
		get
		{
			return _nowDetailPage;
		}
		set
		{
			_nowDetailPage = value;
		}
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
	}

	public void InitGachaDetailList()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GachaDetail> dataList);
		_allGachaDetailList.Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(dataList.get_Item(i).detailId);
			if (IsGachaPoolActive(data))
			{
				_allGachaDetailList.Add(dataList.get_Item(i));
			}
		}
		_allGachaDetailList.Sort((GameData_GachaDetail left, GameData_GachaDetail right) =>
		{
			if (left.order > right.order)
			{
				return 1;
			}
			return (left != right) ? (-1) : 0;
		});
	}

	public GameData_GachaDetail GetCurrGachaDetail()
	{
		if (_nowDetailPage >= 0 && _nowDetailPage < _allGachaDetailList.Count)
		{
			return _allGachaDetailList.get_Item(_nowDetailPage);
		}
		return null;
	}

	public ProtoData_Gacha__getPool GetGachaPoolInfo(int poolId)
	{
		if (gachaPoolDatas != null)
		{
			for (int i = 0; i < gachaPoolDatas.Count; i++)
			{
				if (gachaPoolDatas.get_Item(i).id == poolId)
				{
					return gachaPoolDatas.get_Item(i);
				}
			}
		}
		return null;
	}

	public ProtoData_Gacha__optionalInfo GetGachaOptionalInfo(int type)
	{
		if (gachaOptionalInfos != null)
		{
			for (int i = 0; i < gachaOptionalInfos.Count; i++)
			{
				if (gachaOptionalInfos.get_Item(i).id == type)
				{
					return gachaOptionalInfos.get_Item(i);
				}
			}
		}
		return new ProtoData_Gacha__optionalInfo
		{
			id = type,
			count = 0,
			rewardCount = 0
		};
	}

	public void Proto_GetGachaPoolList(Action action)
	{
		string url = Proto_Gacha__getPoolList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Gacha__getPoolList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto._DATA != null && proto._DATA.pool != null && proto._DATA.select != null)
				{
					gachaPoolDatas = new List<ProtoData_Gacha__getPool>(proto._DATA.pool);
					gachaOptionalInfos = new List<ProtoData_Gacha__optionalInfo>(proto._DATA.select);
					action?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_GachaLottery(int poolId, int count, int coinId, Action action = null)
	{
		string url = Proto_Gacha__lotterys.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Gacha__lotterys proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ProtoData_Gacha__lotteryResult dATA = proto.DATA;
				if (dATA != null)
				{
					UpdatePoolInfo(poolId, count);
					GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(poolId);
					if (data != null)
					{
						UpdateOptionalInfo(data.Type, count, 0);
					}
					action?.Invoke();
					UpdateGachaCardInfo(dATA._GET_ITEM_LIST);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(dATA._USE_ITEM_LIST);
					List<ProtoData_Item> list = new List<ProtoData_Item>();
					for (int i = 0; i < _gachaCardInfos.Count; i++)
					{
						list.Add(_gachaCardInfos.get_Item(i).protoData._mainItem);
						list.Add(_gachaCardInfos.get_Item(i).protoData._subItem);
					}
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(list.ToArray());
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaInteractionAnim });
					Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_ShowGotAnim>()?.Invoke(_gachaCardInfos, coinId, count, () =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UICloseComplete>(new object[1] { Name_UI.UI_GachaInteractionAnim });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaResult });
						Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_ShowGot>()?.Invoke(_gachaCardInfos, poolId, coinId, count);
					});
					Singleton<RedManager>.Get().UpdateGachaPoolTenTimesRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Gacha>()?.Invoke();
					SSReport.gacha_lottery(poolId, count, dATA._USE_ITEM_LIST, list);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, poolId, count);
	}

	public void proto_Gacha__selectReward(int type, int target, Action action)
	{
		string url = Proto_Gacha__selectReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Gacha__selectReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateOptionalInfo(type, 0, 1);
				if (proto.DATA.character.portrait != null)
				{
					List<Proto_Player_PortraitState> list = new List<Proto_Player_PortraitState>();
					for (int i = 0; i < proto.DATA.character.portrait.Length; i++)
					{
						list.Add(new Proto_Player_PortraitState
						{
							id = proto.DATA.character.portrait[i],
							expire = 0L
						});
					}
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.AddPortraits(list.ToArray());
				}
				if (proto.DATA.character.characterInfo != null)
				{
					int id = proto.DATA.character.characterInfo.id;
					CommonUI.ShowCharacterCardAnim(new List<ProtoData_Item>
					{
						new ProtoData_Item(1000 + id, 1)
					}, null);
					PackageSystem.Proto_regetPlayerBuddyInfo(null);
				}
				if (proto.DATA.AddItemList != null)
				{
					CommonUI.ShowCharacterCardAnim(new List<ProtoData_Item>
					{
						new ProtoData_Item(target, 1)
					}, () =>
					{
						CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA.AddItemList));
					});
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.AddItemList);
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, type, target);
	}

	private void UpdatePoolInfo(int poolId, int _count)
	{
		if (gachaPoolDatas == null)
		{
			return;
		}
		for (int i = 0; i < gachaPoolDatas.Count; i++)
		{
			if (gachaPoolDatas.get_Item(i).id == poolId)
			{
				gachaPoolDatas.get_Item(i).count += _count;
				return;
			}
		}
		gachaPoolDatas.Add(new ProtoData_Gacha__getPool
		{
			id = poolId,
			count = _count
		});
	}

	private void UpdateOptionalInfo(int poolType, int _count, int _rewardCount)
	{
		if (gachaOptionalInfos == null)
		{
			return;
		}
		for (int i = 0; i < gachaOptionalInfos.Count; i++)
		{
			if (gachaOptionalInfos.get_Item(i).id == poolType)
			{
				gachaOptionalInfos.get_Item(i).count += _count;
				gachaOptionalInfos.get_Item(i).rewardCount += _rewardCount;
				return;
			}
		}
		gachaOptionalInfos.Add(new ProtoData_Gacha__optionalInfo
		{
			id = poolType,
			count = _count,
			rewardCount = _rewardCount
		});
	}

	private void UpdateGachaCardInfo(ProtoData_Gacha__gotCard[] protoData_Gacha__GotCards)
	{
		_gachaCardInfos.Clear();
		if (protoData_Gacha__GotCards == null)
		{
			return;
		}
		List<int> list = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ProtoData_Gacha__gotCard protoData_Gacha__gotCard in protoData_Gacha__GotCards)
		{
			int cItemId = protoData_Gacha__gotCard.mainItem.cItemId;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
			if (data == null)
			{
				continue;
			}
			GachaCardInfo gachaCardInfo = new GachaCardInfo(protoData_Gacha__gotCard);
			_gachaCardInfos.Add(gachaCardInfo);
			bool flag = CheckGachaItemIsNew(data);
			if (flag && !list.Contains(cItemId))
			{
				gachaCardInfo.isNew = flag;
				list.Add(cItemId);
			}
			if (data.itemType != 14)
			{
				continue;
			}
			gachaCardInfo.characterId = DataMisc.GetItemEffectValue(cItemId);
			if (gachaCardInfo.isNew)
			{
				continue;
			}
			GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(cItemId);
			if (data2 != null)
			{
				string[] array = data2.ext1.Split(';');
				if (array.Length >= 2)
				{
					int pieceId = Convert.ToInt32(array[0]);
					int pieceNum = Convert.ToInt32(array[1]);
					gachaCardInfo.pieceId = pieceId;
					gachaCardInfo.pieceNum = pieceNum;
				}
			}
			List<ItemData> itemUseRewardShow = DataMisc.GetItemUseRewardShow(gachaCardInfo.pieceId);
			if (itemUseRewardShow.Count <= 0)
			{
				continue;
			}
			gachaCardInfo.coinId = itemUseRewardShow.get_Item(0).itemId;
			int itemNum = itemUseRewardShow.get_Item(0).itemNum;
			int num = 0;
			int characterAwakenMaxNeedShard = DataMisc.GetCharacterAwakenMaxNeedShard(gachaCardInfo.pieceId);
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(gachaCardInfo.pieceId);
			dictionary.TryGetValue(gachaCardInfo.pieceId, out var value);
			itemNumber += value;
			if (itemNumber + gachaCardInfo.pieceNum > characterAwakenMaxNeedShard)
			{
				num = ((itemNumber < characterAwakenMaxNeedShard) ? (itemNumber + gachaCardInfo.pieceNum - characterAwakenMaxNeedShard) : gachaCardInfo.pieceNum);
				if (!dictionary.ContainsKey(gachaCardInfo.pieceId))
				{
					dictionary.Add(gachaCardInfo.pieceId, 0);
				}
				dictionary.get_Item(gachaCardInfo.pieceId) += gachaCardInfo.pieceNum;
				gachaCardInfo.pieceChangeNum = num;
				gachaCardInfo.coinRateValue = itemNum;
				gachaCardInfo.coinNum = num * itemNum;
			}
		}
	}

	public void TryGetGachaHIstoryStr()
	{
		Proto_GachaHistoryPage();
	}

	public void Proto_GachaHistoryPage()
	{
		GameData_GachaDetail detail = GetCurrGachaDetail();
		if (detail == null)
		{
			return;
		}
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(detail.detailId);
		if (data == null)
		{
			return;
		}
		GameData_GachaPoolEx data2 = Singleton<DataHub>.Get().GetData<GameData_GachaPoolEx>(detail.detailId);
		if (data2 == null)
		{
			return;
		}
		List<int> sameTypeList = GetSameHistoryTypeGacha(data2.historyType);
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_GACHA_HISTORY_SIZE);
		string url = Proto_Gacha__HistoryPage.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Gacha__HistoryPage proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				List<GachaHistory> list = new List<GachaHistory>();
				if (proto.DATA.list != null && detail != null)
				{
					for (int i = 0; i < proto.DATA.list.Length; i++)
					{
						GachaHistory gachaHistory = JsonUtility.FromJson<GachaHistory>(proto.DATA.list[i]);
						if (sameTypeList.Contains(gachaHistory.poolId))
						{
							list.Add(gachaHistory);
						}
					}
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_InitHistoryData>()?.Invoke(detail, list);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, 0, num, data.Type);
	}

	private List<int> GetSameHistoryTypeGacha(int historyType)
	{
		List<int> list = new List<int>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GachaPoolEx> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).historyType == historyType)
			{
				list.Add(dataList.get_Item(i).ID);
			}
		}
		return list;
	}

	public bool IsGachaPoolActive(GameData_GachaPool gachaPool)
	{
		if (gachaPool == null)
		{
			return false;
		}
		GameData_GachaPoolEx data = Singleton<DataHub>.Get().GetData<GameData_GachaPoolEx>(gachaPool.ID);
		if (data == null)
		{
			return false;
		}
		if (GLMisc.CheckInDateTime(data.previewDate, gachaPool.endDate) && JudgeInCount(gachaPool))
		{
			return GLMisc.CheckSystemOpen(gachaPool.conditionOpen);
		}
		return false;
	}

	private bool JudgeInCount(GameData_GachaPool gachaPool)
	{
		if (gachaPool == null)
		{
			return true;
		}
		ProtoData_Gacha__getPool poolInfo = GetPoolInfo(gachaPoolDatas, gachaPool.ID);
		if (poolInfo != null)
		{
			return poolInfo.count < gachaPool.maxLotteryCount;
		}
		return true;
	}

	private ProtoData_Gacha__getPool GetPoolInfo(List<ProtoData_Gacha__getPool> pools, int id)
	{
		if (pools != null)
		{
			for (int i = 0; i < pools.Count; i++)
			{
				if (pools.get_Item(i).id == id)
				{
					return pools.get_Item(i);
				}
			}
		}
		return null;
	}

	private bool CheckGachaItemIsNew(GameData_Item item)
	{
		if (item != null)
		{
			if (item.itemType == 14)
			{
				int itemEffectValue = DataMisc.GetItemEffectValue(item.ID);
				return Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(itemEffectValue) == null;
			}
			return Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(item.ID) == null;
		}
		return false;
	}
}
