#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace Model;

public class ModelTreasureChest : ModelBase
{
	private Dictionary<int, TimeTreasureChestSlot> _boxSlots = new Dictionary<int, TimeTreasureChestSlot>();

	private Dictionary<int, int> _tempCRBoxDic = new Dictionary<int, int>();

	private List<int> _boxOpenLinked = new List<int>();

	private long _linkedFisrtStartTime;

	private Dictionary<int, TimeTreasureChestSlot> _cacheBoxSlots = new Dictionary<int, TimeTreasureChestSlot>();

	private Dictionary<int, int> _cacheBoxNumMap = new Dictionary<int, int>();

	private long _cacheBoxOriginType;

	private const int gameConstId = 10025;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyTimerTreasureChest), On_SC_NotifyTimerTreasureChest);
		BindServerMessage(typeof(SC_GetTimeTreasureReward), On_SC_GetTimeTreasureReward);
		BindServerMessage(typeof(SC_NotifyTemporaryTimeTreasureId), On_SC_NotifyTemporaryTimeTreasureId);
		BindServerMessage(typeof(SC_NotifyTimeTreasureSlotTreasureId), On_SC_NotifyTimeTreasureSlotTreasureId);
		BindServerMessage(typeof(SC_GetTemporaryTimeTreasure), On_SC_GetTemporaryTimeTreasure);
		BindServerMessage(typeof(SC_AbandonTemporaryTimeTreasure), On_SC_AbandonTemporaryTimeTreasure);
		BindServerMessage(typeof(SC_UnlockTimeTreasureSlot), On_SC_UnlockTimeTreasureSlot);
		BindServerMessage(typeof(SC_NextUnlockTimeTreasureSlot), On_SC_NextUnlockTimeTreasureSlot);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_boxSlots.Clear();
		_boxOpenLinked.Clear();
		_tempCRBoxDic.Clear();
		ClearCacheBox();
		_cacheBoxOriginType = -999L;
		_linkedFisrtStartTime = 0L;
	}

	private void ClearBoxSlot(int id)
	{
		if (_boxSlots.ContainsKey(id))
		{
			_boxSlots.get_Item(id).TreasureChestId = 0;
			_boxSlots.get_Item(id).StartTime = 0L;
		}
		int num = _boxOpenLinked.IndexOf(id);
		if (num > -1)
		{
			_boxOpenLinked.RemoveAt(num);
		}
		CheckBoxOpenLinked();
	}

	private void CheckBoxOpenLinked()
	{
		if (_linkedFisrtStartTime == 0L)
		{
			_boxOpenLinked.Clear();
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int i = 0; i < _boxOpenLinked.Count; i++)
		{
			int num = _boxOpenLinked.get_Item(i);
			TimeTreasureChestSlot treasureChestInfo = GetTreasureChestInfo(num);
			if (treasureChestInfo == null)
			{
				CSnapLogInstance.Error($"!! 前后端队列不一致  id:{num}");
				return;
			}
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(treasureChestInfo.TreasureChestId);
			if (itemsBase == null)
			{
				CSnapLogInstance.Error($"!!! 致命异常 道具配表查询不到当前id   id:{treasureChestInfo.TreasureChestId}");
				return;
			}
			treasureChestInfo.StartTime = _linkedFisrtStartTime;
			int num2 = (int)(Util.GetServerTimeStampMs() - _linkedFisrtStartTime);
			int num3 = itemsBase.Param1 * 1000;
			if (num3 - num2 > 0)
			{
				for (int j = 0; j < list.Count; j++)
				{
					int item = list.get_Item(j);
					int num4 = _boxOpenLinked.IndexOf(item);
					if (num4 > -1)
					{
						_boxOpenLinked.RemoveAt(num4);
					}
				}
				return;
			}
			_linkedFisrtStartTime += num3;
			list.Add(num);
		}
		for (int k = 0; k < list.Count; k++)
		{
			int item2 = list.get_Item(k);
			int num5 = _boxOpenLinked.IndexOf(item2);
			if (num5 > -1)
			{
				_boxOpenLinked.RemoveAt(num5);
			}
		}
		_linkedFisrtStartTime = 0L;
	}

	public void PopSideCRBoxPanel()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController") || GetCacheBoxNum() <= 0)
		{
			ClearCacheBox();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("SideCRBoxPanelController");
		}
	}

	public void PopSideCRBoxShow(MapField<int, long> itemMap, int treasureChestId)
	{
		Dictionary<uint, RewardData> dictionary = new Dictionary<uint, RewardData>();
		foreach (KeyValuePair<int, long> item in itemMap)
		{
			dictionary.Add((uint)item.Key, new RewardData
			{
				id = (uint)item.Key,
				count = item.Value
			});
		}
		if (dictionary.Count == 0)
		{
			CSnapLogInstance.Error("TreasureChest ShowChestReward Error,RewardDataEmpty");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ObtainTreasureChestPanelController", new ObtainTreasureChestParameterData(dictionary, treasureChestId));
		}
	}

	public TimeTreasureChestSlot GetTreasureChestInfo(int cfgId)
	{
		if (cfgId == -1)
		{
			CSnapLogInstance.Error("临时格子不要在这里取值");
			return null;
		}
		if (_boxSlots.ContainsKey(cfgId))
		{
			return _boxSlots.get_Item(cfgId);
		}
		return null;
	}

	public int GetTreasureChestEmptyNum()
	{
		int num = 0;
		foreach (KeyValuePair<int, TimeTreasureChestSlot> boxSlot in _boxSlots)
		{
			if (boxSlot.Value.IsUnlock && boxSlot.Value.TreasureChestId == 0)
			{
				num++;
			}
		}
		return num;
	}

	public int GetIndexOfBoxOpenLinked(int id)
	{
		return _boxOpenLinked.IndexOf(id);
	}

	public List<int> GetTempCRBoxList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in _tempCRBoxDic)
		{
			for (int i = 0; i < item.Value; i++)
			{
				list.Add(item.Key);
			}
		}
		list.Sort(UIUtils.CommonItemSort);
		return list;
	}

	public int GetTempCRBoxDicCount()
	{
		return _tempCRBoxDic.Count;
	}

	public bool IsTempCRBoxDicContains(int id)
	{
		if (!_tempCRBoxDic.ContainsKey(id))
		{
			return false;
		}
		return _tempCRBoxDic.get_Item(id) > 0;
	}

	public void SetCRBoxImage<T>(int itemId, T image, ECRBoxImageType type) where T : Component
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		Sprite sprite = null;
		switch (type)
		{
		case ECRBoxImageType.Lobby:
		{
			GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10025);
			if (gameConst.MapData.ContainsKey(itemsBase.Icon))
			{
				int key = gameConst.MapData.get_Item(itemsBase.Icon);
				sprite = AssetFacade4Lobby.LoadSprite(PbConfigManager.GetTables().TBIcon.Get(key).SpritePath);
				if (sprite != null && image is Image image2)
				{
					image2.sprite = sprite;
				}
				else
				{
					CSnapLogInstance.Warning($"Image加载资源失败，请检查, 道具id:{itemId}");
				}
			}
			break;
		}
		case ECRBoxImageType.BigItemIcon:
		{
			Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon).TexturePath);
			if (texture != null && image is RawImage rawImage)
			{
				rawImage.texture = texture;
			}
			else
			{
				CSnapLogInstance.Warning($"Image加载资源失败，请检查, 道具id:{itemId}");
			}
			break;
		}
		case ECRBoxImageType.SFXShow:
			GetCRSFXTexture(image, 10025, itemsBase, "2");
			break;
		case ECRBoxImageType.SFXShowLid:
			GetCRSFXTexture(image, 10025, itemsBase, "1");
			break;
		case ECRBoxImageType.SFXShowBox:
			GetCRSFXTexture(image, 10025, itemsBase, "3");
			break;
		}
	}

	public void GetCRSFXTexture<T>(T image, int gameConstId, ItemsBase itemData, string suffix)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(gameConstId);
		if (gameConst.MapData.ContainsKey(itemData.Icon))
		{
			int key = gameConst.MapData.get_Item(itemData.Icon);
			Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(string.Format(PbConfigManager.GetTables().TBIcon.Get(key).TexturePath, suffix));
			if (texture != null && image is RawImage rawImage)
			{
				rawImage.texture = texture;
			}
			else
			{
				CSnapLogInstance.Warning($"Image加载资源失败，请检查, 道具id:{itemData.Id}");
			}
		}
	}

	public void Req_GetTimeTreasureReward(int slot)
	{
		CS_GetTimeTreasureReward cS_GetTimeTreasureReward = GenericPool<CS_GetTimeTreasureReward>.Get();
		cS_GetTimeTreasureReward.SlotId = slot;
		NetManager.Instance.Send(cS_GetTimeTreasureReward);
		GenericPool<CS_GetTimeTreasureReward>.Release(cS_GetTimeTreasureReward, collectionCheck: false);
	}

	public void Req_GetTemporaryTimeTreasureReward(int tmpTreasureChestId)
	{
		CS_GetTemporaryTimeTreasureReward cS_GetTemporaryTimeTreasureReward = GenericPool<CS_GetTemporaryTimeTreasureReward>.Get();
		cS_GetTemporaryTimeTreasureReward.TreasureChestId = tmpTreasureChestId;
		NetManager.Instance.Send(cS_GetTemporaryTimeTreasureReward);
		GenericPool<CS_GetTemporaryTimeTreasureReward>.Release(cS_GetTemporaryTimeTreasureReward, collectionCheck: false);
	}

	public void Req_AbandonTemporaryTimeTreasure(int tmpTreasureChestId)
	{
		CS_AbandonTemporaryTimeTreasure cS_AbandonTemporaryTimeTreasure = GenericPool<CS_AbandonTemporaryTimeTreasure>.Get();
		cS_AbandonTemporaryTimeTreasure.TreasureChestId = tmpTreasureChestId;
		NetManager.Instance.Send(cS_AbandonTemporaryTimeTreasure);
		GenericPool<CS_AbandonTemporaryTimeTreasure>.Release(cS_AbandonTemporaryTimeTreasure, collectionCheck: false);
	}

	public void Req_UnlockTimeTreasureSlot(int slotId)
	{
		CS_UnlockTimeTreasureSlot cS_UnlockTimeTreasureSlot = GenericPool<CS_UnlockTimeTreasureSlot>.Get();
		cS_UnlockTimeTreasureSlot.SlotId = slotId;
		NetManager.Instance.Send(cS_UnlockTimeTreasureSlot);
		GenericPool<CS_UnlockTimeTreasureSlot>.Release(cS_UnlockTimeTreasureSlot, collectionCheck: false);
	}

	public void Req_NextUnlockTimeTreasureSlot(int slot)
	{
		CheckBoxOpenLinked();
		CS_NextUnlockTimeTreasureSlot cS_NextUnlockTimeTreasureSlot = GenericPool<CS_NextUnlockTimeTreasureSlot>.Get();
		cS_NextUnlockTimeTreasureSlot.SlotId = slot;
		int queueIndex = 0;
		cS_NextUnlockTimeTreasureSlot.QueueIndex = queueIndex;
		NetManager.Instance.Send(cS_NextUnlockTimeTreasureSlot);
		GenericPool<CS_NextUnlockTimeTreasureSlot>.Release(cS_NextUnlockTimeTreasureSlot, collectionCheck: false);
	}

	private void On_SC_NotifyTimerTreasureChest(IMessage iMsg)
	{
		SC_NotifyTimerTreasureChest sC_NotifyTimerTreasureChest = (SC_NotifyTimerTreasureChest)iMsg;
		_boxSlots.Clear();
		_boxOpenLinked.Clear();
		_tempCRBoxDic.Clear();
		TimeTreasureChestSlotList timeTreasureChestSlotList = sC_NotifyTimerTreasureChest.TimeTreasureChestSlotList;
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		foreach (TimeTreasureChestSlot item in timeTreasureChestSlotList.TimeTreasureChestSlotList_)
		{
			if (RuntimeSetting<GameSetting>.inst.enableGuide && !MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(30) && item.TreasureChestId > 0)
			{
				Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(30, 0);
			}
			if (item.TreasureChestId > 0)
			{
				list.Add((uint)item.TreasureChestId);
			}
			_boxSlots.set_Item(item.Id, item);
			Signals.Get<FlowCheckTreasureChestDataRefresh>().Dispatch(list);
		}
		if (list.Count > 0)
		{
			Signals.Get<FlowCheckTreasureChestDataRefresh>().Dispatch(list);
			CollectionPool<List<uint>, uint>.Release(list);
		}
		GuideCheck();
		foreach (KeyValuePair<int, int> item2 in timeTreasureChestSlotList.TemporaryTimeTreasureChestMap)
		{
			if (item2.Value > 0)
			{
				_tempCRBoxDic.set_Item(item2.Key, item2.Value);
			}
		}
		if (_tempCRBoxDic.Count > 0)
		{
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandTreasureChestTemp>(), CommandConst.CommandPriority.CRBoxTemp);
		}
		for (int i = 0; i < timeTreasureChestSlotList.UnlockChestIdQueue.Count; i++)
		{
			_boxOpenLinked.Add(timeTreasureChestSlotList.UnlockChestIdQueue.get_Item(i));
		}
		if (timeTreasureChestSlotList.UnlockChestIdQueue.Count > 0)
		{
			int cfgId = timeTreasureChestSlotList.UnlockChestIdQueue.get_Item(0);
			TimeTreasureChestSlot treasureChestInfo = GetTreasureChestInfo(cfgId);
			if (treasureChestInfo != null)
			{
				_linkedFisrtStartTime = treasureChestInfo.StartTime;
			}
			else
			{
				_linkedFisrtStartTime = 0L;
			}
		}
		Signals.Get<TreasureChestDataRefresh>().Dispatch(-1);
	}

	private void On_SC_GetTimeTreasureReward(IMessage iMsg)
	{
		SC_GetTimeTreasureReward sC_GetTimeTreasureReward = (SC_GetTimeTreasureReward)iMsg;
		if (sC_GetTimeTreasureReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetTimeTreasureReward.ErrorCode);
			return;
		}
		int treasureChestId = GetTreasureChestInfo(sC_GetTimeTreasureReward.SlotId).TreasureChestId;
		ClearBoxSlot(sC_GetTimeTreasureReward.SlotId);
		Signals.Get<TreasureChestDataRefresh>().Dispatch(sC_GetTimeTreasureReward.SlotId);
		PopSideCRBoxShow(sC_GetTimeTreasureReward.ItemMap, treasureChestId);
	}

	private void On_SC_NotifyTemporaryTimeTreasureId(IMessage iMsg)
	{
		SC_NotifyTemporaryTimeTreasureId sC_NotifyTemporaryTimeTreasureId = (SC_NotifyTemporaryTimeTreasureId)iMsg;
		if (!_tempCRBoxDic.ContainsKey(sC_NotifyTemporaryTimeTreasureId.TreasureChestId))
		{
			_tempCRBoxDic.Add(sC_NotifyTemporaryTimeTreasureId.TreasureChestId, 0);
		}
		_tempCRBoxDic.get_Item(sC_NotifyTemporaryTimeTreasureId.TreasureChestId)++;
		ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandTreasureChestTemp>(), CommandConst.CommandPriority.CRBoxTemp);
	}

	private void On_SC_NotifyTimeTreasureSlotTreasureId(IMessage iMsg)
	{
		SC_NotifyTimeTreasureSlotTreasureId sC_NotifyTimeTreasureSlotTreasureId = (SC_NotifyTimeTreasureSlotTreasureId)iMsg;
		if (_cacheBoxOriginType != sC_NotifyTimeTreasureSlotTreasureId.Source)
		{
			ClearCacheBox();
			_cacheBoxOriginType = sC_NotifyTimeTreasureSlotTreasureId.Source;
		}
		TimeTreasureChestSlot timeTreasureChestSlot = new TimeTreasureChestSlot();
		timeTreasureChestSlot.Id = sC_NotifyTimeTreasureSlotTreasureId.SlotId;
		timeTreasureChestSlot.TreasureChestId = sC_NotifyTimeTreasureSlotTreasureId.TreasureChestId;
		timeTreasureChestSlot.StartTime = 0L;
		timeTreasureChestSlot.IsUnlock = true;
		_boxSlots.set_Item(sC_NotifyTimeTreasureSlotTreasureId.SlotId, timeTreasureChestSlot);
		AddCacheBox(sC_NotifyTimeTreasureSlotTreasureId.SlotId, timeTreasureChestSlot.Clone());
		Signals.Get<TreasureChestDataRefresh>().Dispatch(sC_NotifyTimeTreasureSlotTreasureId.SlotId);
		int source = sC_NotifyTimeTreasureSlotTreasureId.Source;
		if (source != 3 && source != 11 && source != 12)
		{
			PopSideCRBoxPanel();
		}
	}

	private void On_SC_GetTemporaryTimeTreasure(IMessage iMsg)
	{
		SC_GetTemporaryTimeTreasure sC_GetTemporaryTimeTreasure = (SC_GetTemporaryTimeTreasure)iMsg;
		if (sC_GetTemporaryTimeTreasure.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetTemporaryTimeTreasure.ErrorCode);
			return;
		}
		if (_tempCRBoxDic.ContainsKey(sC_GetTemporaryTimeTreasure.TreasureChestId))
		{
			_tempCRBoxDic.get_Item(sC_GetTemporaryTimeTreasure.TreasureChestId);
			_tempCRBoxDic.get_Item(sC_GetTemporaryTimeTreasure.TreasureChestId)--;
			if (_tempCRBoxDic.get_Item(sC_GetTemporaryTimeTreasure.TreasureChestId) <= 0)
			{
				_tempCRBoxDic.Remove(sC_GetTemporaryTimeTreasure.TreasureChestId);
			}
		}
		Signals.Get<TreasureChestTempDataRefresh>().Dispatch();
		PopSideCRBoxShow(sC_GetTemporaryTimeTreasure.ItemMap, sC_GetTemporaryTimeTreasure.TreasureChestId);
		if (_tempCRBoxDic.Count > 0)
		{
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandTreasureChestTemp>(), CommandConst.CommandPriority.CRBoxTemp);
		}
	}

	private void On_SC_AbandonTemporaryTimeTreasure(IMessage iMsg)
	{
		SC_AbandonTemporaryTimeTreasure sC_AbandonTemporaryTimeTreasure = (SC_AbandonTemporaryTimeTreasure)iMsg;
		if (sC_AbandonTemporaryTimeTreasure.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_AbandonTemporaryTimeTreasure.ErrorCode);
			return;
		}
		if (_tempCRBoxDic.ContainsKey(sC_AbandonTemporaryTimeTreasure.TreasureChestId) && _tempCRBoxDic.get_Item(sC_AbandonTemporaryTimeTreasure.TreasureChestId) - 1 <= 0)
		{
			_tempCRBoxDic.Remove(sC_AbandonTemporaryTimeTreasure.TreasureChestId);
		}
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(432uL);
	}

	private void On_SC_UnlockTimeTreasureSlot(IMessage iMsg)
	{
		SC_UnlockTimeTreasureSlot sC_UnlockTimeTreasureSlot = (SC_UnlockTimeTreasureSlot)iMsg;
		if (sC_UnlockTimeTreasureSlot.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UnlockTimeTreasureSlot.ErrorCode);
			return;
		}
		TimeTreasureChestSlot timeTreasureChestSlot = new TimeTreasureChestSlot();
		timeTreasureChestSlot.Id = sC_UnlockTimeTreasureSlot.SlotId;
		timeTreasureChestSlot.TreasureChestId = 0;
		timeTreasureChestSlot.StartTime = 0L;
		timeTreasureChestSlot.IsUnlock = true;
		_boxSlots.set_Item(sC_UnlockTimeTreasureSlot.SlotId, timeTreasureChestSlot);
		Signals.Get<TreasureChestDataRefresh>().Dispatch(sC_UnlockTimeTreasureSlot.SlotId);
	}

	private void On_SC_NextUnlockTimeTreasureSlot(IMessage iMsg)
	{
		SC_NextUnlockTimeTreasureSlot sC_NextUnlockTimeTreasureSlot = (SC_NextUnlockTimeTreasureSlot)iMsg;
		if (sC_NextUnlockTimeTreasureSlot.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_NextUnlockTimeTreasureSlot.ErrorCode);
			return;
		}
		for (int i = 0; i < sC_NextUnlockTimeTreasureSlot.UnlockChestIdQueue.Count; i++)
		{
			_boxOpenLinked.Add(sC_NextUnlockTimeTreasureSlot.UnlockChestIdQueue.get_Item(i));
		}
		_linkedFisrtStartTime = sC_NextUnlockTimeTreasureSlot.StartTime;
		CheckBoxOpenLinked();
		Signals.Get<TreasureChestCountTimeRefresh>().Dispatch(_boxOpenLinked.get_Item(0));
	}

	private void GuideCheck()
	{
		if (_boxSlots.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TimeTreasureChestSlot> boxSlot in _boxSlots)
		{
			int num = -1;
			TimeTreasureChestSlot value = boxSlot.Value;
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(value.TreasureChestId);
			if (itemsBase == null)
			{
				continue;
			}
			if (value.IsUnlock)
			{
				if (value.StartTime > 0)
				{
					int num2 = (int)((Util.GetServerTimeStampMs() - value.StartTime) / 1000);
					num = ((itemsBase.Param1 - num2 <= 0) ? 45 : 40);
				}
				else
				{
					num = 4;
				}
			}
			else
			{
				Log.Error("这里应该是宝箱槽位解锁？");
				num = 4;
			}
			if (num > 0 && !MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(num))
			{
				MonoSingleton<FunctionController>.Instance.PlayFunctionCommonGuide(num);
			}
			break;
		}
	}

	public void TimeCrossGuideCheck()
	{
		if (MonoSingleton<GuideManager>.Instance.Guiding && MonoSingleton<GuideManager>.Instance.GuideGroupId == 40)
		{
			CSnapLogInstance.Publish($"[ModelTreasureChest] TimeCrossGuideCheck player wait until box time run out. if player still in quick Open, jump! groupId:{MonoSingleton<GuideManager>.Instance.GuideGroupId} stepId:{MonoSingleton<GuideManager>.Instance.GuideStepId}");
			Signals.Get<FlowGuideGroupStepJumpForce>().Dispatch(41, 10);
		}
	}

	public int GetCacheBoxNum()
	{
		return _cacheBoxSlots.Count;
	}

	public Dictionary<int, TimeTreasureChestSlot> GetCacheBoxInfo()
	{
		return _cacheBoxSlots;
	}

	public bool IsNeedShowCacheBox(int slotId)
	{
		return _cacheBoxSlots.ContainsKey(slotId);
	}

	public bool IsNeedShowCacheBoxWithCfgId(int cfgId, bool isRemove)
	{
		if (_cacheBoxNumMap.ContainsKey(cfgId) && _cacheBoxNumMap.get_Item(cfgId) > 0)
		{
			if (isRemove)
			{
				_cacheBoxNumMap.get_Item(cfgId)--;
			}
			return true;
		}
		return false;
	}

	public void AddCacheBox(int slotId, TimeTreasureChestSlot data)
	{
		_cacheBoxSlots.set_Item(slotId, data);
		if (_cacheBoxNumMap.ContainsKey(data.TreasureChestId))
		{
			_cacheBoxNumMap.get_Item(data.TreasureChestId)++;
		}
		else
		{
			_cacheBoxNumMap.Add(data.TreasureChestId, 1);
		}
	}

	public void ClearCacheBox()
	{
		_cacheBoxSlots.Clear();
		_cacheBoxNumMap.Clear();
	}
}
