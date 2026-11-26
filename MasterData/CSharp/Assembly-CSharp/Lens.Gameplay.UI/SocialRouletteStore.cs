using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.SocialWheel;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class SocialRouletteStore : BaseStore
{
	public const int maxCount = 8;

	public const int initIndex = 1;

	private Dictionary<uint, SocialRouletteWheelData> socialRouletteWheel = new Dictionary<uint, SocialRouletteWheelData>();

	private Dictionary<int, List<SocialRouletteBagData>> socialRouletteBagClassify = new Dictionary<int, List<SocialRouletteBagData>>();

	private List<SocialRouletteBagData> allSocialRouletteBags = new List<SocialRouletteBagData>();

	private static string reddotLocalRecord = "";

	private uint currentWheelIndex;

	public override void Initialize()
	{
		socialRouletteWheel.Clear();
		uint num = 0u;
		for (uint num2 = 0u; num2 < 8; num2++)
		{
			num = num2 + 1;
			socialRouletteWheel.Add(num, new SocialRouletteWheelData(0u, num));
		}
	}

	public override void Clear()
	{
		socialRouletteWheel.Clear();
		uint num = 0u;
		for (uint num2 = 0u; num2 < 8; num2++)
		{
			num = num2 + 1;
			socialRouletteWheel.Add(num, new SocialRouletteWheelData(0u, num));
		}
		socialRouletteBagClassify.Clear();
		allSocialRouletteBags.Clear();
	}

	public List<SocialRouletteBagData> GetBagDatasByType(int type)
	{
		if (type == 0)
		{
			return GetAllBagDatas();
		}
		if (socialRouletteBagClassify.TryGetValue(type, out var value))
		{
			return value;
		}
		return new List<SocialRouletteBagData>();
	}

	public List<SocialRouletteBagData> GetAllBagDatas()
	{
		return allSocialRouletteBags;
	}

	public Dictionary<uint, SocialRouletteWheelData> GetSocialRouletteWheels()
	{
		return socialRouletteWheel;
	}

	public SocialRouletteWheelData GetSocialRouletteWheelByIndex(int index)
	{
		if (socialRouletteWheel.TryGetValue((uint)index, out var value))
		{
			return value;
		}
		return new SocialRouletteWheelData(0u, (uint)index);
	}

	public bool IsOnSocialRouletteWheelById(uint id)
	{
		foreach (KeyValuePair<uint, SocialRouletteWheelData> item in socialRouletteWheel)
		{
			if (id == item.Value.id)
			{
				return true;
			}
		}
		return false;
	}

	private void SetSyncData(SCPlayerSocialEmoticonsSync socialSync)
	{
		StoreManager.GetStore<SocialRouletteStore>();
		if (socialSync.infos != null && socialSync.infos.Count > 0)
		{
			foreach (SocialEmoticons info in socialSync.infos)
			{
				bool flag = false;
				foreach (SocialRouletteBagData allSocialRouletteBag in allSocialRouletteBags)
				{
					if (allSocialRouletteBag.id == info.id)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					TDSocialWheel data = TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetData((int)info.id);
					allSocialRouletteBags.Add(new SocialRouletteBagData(info.id));
					if (socialRouletteBagClassify.ContainsKey(data.type))
					{
						socialRouletteBagClassify.get_Item(data.type).Add(new SocialRouletteBagData(info.id));
						continue;
					}
					socialRouletteBagClassify.Add(data.type, new List<SocialRouletteBagData>());
					socialRouletteBagClassify.get_Item(data.type).Add(new SocialRouletteBagData(info.id));
				}
			}
			allSocialRouletteBags.Sort((SocialRouletteBagData socialDataA, SocialRouletteBagData socialDataB) => (socialDataA.id >= socialDataB.id) ? 1 : (-1));
			string text = "";
			foreach (SocialRouletteBagData allSocialRouletteBag2 in allSocialRouletteBags)
			{
				string text2 = text;
				uint id = allSocialRouletteBag2.id;
				text = text2 + "," + id;
			}
			reddotLocalRecord = AzurWorld.playerMgr.myPlayerId + text;
		}
		if (socialSync.socialWheels != null && socialSync.socialWheels.Count > 0)
		{
			foreach (SocialWheel socialWheel in socialSync.socialWheels)
			{
				socialRouletteWheel.set_Item(socialWheel.index, new SocialRouletteWheelData(socialWheel.id, socialWheel.index));
			}
			EventAdapter<EQuickRouletteEvent>.instance.Dispatch(EQuickRouletteEvent.updateWheelData);
		}
		if (socialSync.curEmoticonsId != 0 && !UIManager.IsPageShowed("pageSocialEditRoulette") && socialRouletteWheel.Count > 0 && socialRouletteWheel.ContainsKey(currentWheelIndex))
		{
			UIManager.Close("pageSocialQuickRoulette");
			SocialWheelPerformFacade.PlayLocal((int)socialSync.curEmoticonsId, 0uL);
		}
	}

	public static string GetReddotLocalRecord()
	{
		return reddotLocalRecord;
	}

	public void OnSocket_6580(int errorCode, SCPlayerSocialEmoticonsSync rsp)
	{
		if (errorCode == 0 && rsp != null)
		{
			SetSyncData(rsp);
		}
	}

	public void OnSocket_6583(int errorCode, SCNotifyEmoticon rsp)
	{
		if (errorCode == 0)
		{
			SocialWheelPerformFacade.OnServerNotify(rsp.playerId, rsp.emoticonsId);
		}
	}

	public void Req_UpdateEmotionsWheel(UnityAction callback, bool deleteAll = false)
	{
		CSUpdateEmoticonsWheel cSUpdateEmoticonsWheel = ProtoFactory.Get<CSUpdateEmoticonsWheel>();
		foreach (KeyValuePair<uint, SocialRouletteWheelData> item in socialRouletteWheel)
		{
			SocialWheel socialWheel = ProtoFactory.Get<SocialWheel>();
			socialWheel.index = item.Key;
			socialWheel.id = item.Value.id;
			cSUpdateEmoticonsWheel.wheelDatas.Add(socialWheel);
		}
		cSUpdateEmoticonsWheel.delAll = deleteAll;
		NetManager.SendMessage(CSProtoIDType.CSProtoUpdateEmoticonsWheel, cSUpdateEmoticonsWheel, (int errorCode, object msgData) =>
		{
			if (callback != null)
			{
				callback();
			}
		}, isMask: false);
	}

	public void RequestPlayByWheelSlot(uint wheelSlotIndex)
	{
		if (wheelSlotIndex != 0)
		{
			CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
			cSUint.u32 = wheelSlotIndex;
			NetManager.SendMessage(CSProtoIDType.CSProtoSelectEmoticons, cSUint, Res_PlayEmotion, isMask: false);
		}
	}

	public void Req_PlayEmotion(uint index)
	{
		RequestPlayByWheelSlot(index);
	}

	public void Res_PlayEmotion(int errorCode, object msgData)
	{
	}

	public void SetCurrentIndex(uint index)
	{
		currentWheelIndex = index;
	}

	public void SetSocialRouletteData(uint index, uint id, UnityAction callback = null, bool deleteAll = false)
	{
		if (deleteAll)
		{
			Req_UpdateEmotionsWheel(callback, deleteAll);
		}
		else if (socialRouletteWheel.ContainsKey(index))
		{
			socialRouletteWheel.set_Item(index, new SocialRouletteWheelData(id, index));
			Req_UpdateEmotionsWheel(callback);
		}
	}
}
