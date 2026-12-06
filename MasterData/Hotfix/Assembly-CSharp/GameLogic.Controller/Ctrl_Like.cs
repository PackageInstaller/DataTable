using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_Like : UIController<LikeModel>
{
	public Buddy CurrentBuddy => Model.CurrentBuddy;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeUpgrade_ClickItem>(CallBack_ClickItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeReward_GetReward>(CallBack_GetReward);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeUpgrade_ClickItem>(CallBack_ClickItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeReward_GetReward>(CallBack_GetReward);
	}

	public void RP_RequestLikeData()
	{
		Model.UpdateGiftPool();
		FlushData_RefreshLikeBaseData();
		FlushData_RefreshState();
		FlushData_RefreshLikeExp();
	}

	public void RP_RequestRewardData()
	{
		if (Model.CurrentBuddy != null)
		{
			Archive archive = Model.CurrentBuddy.Archive;
			List<GameData_CharacterLike> allLikeData = archive.GetAllLikeData();
			Singleton<SignalManager>.Get().Find<Signal_Flush_LikeReward_RefreshData>()?.Invoke(allLikeData);
			Singleton<SignalManager>.Get().Find<Signal_Flush_LikeReward_RefreshProg>()?.Invoke(archive.Like, archive.GotRewards);
		}
	}

	public void RP_GainDetail()
	{
		if (Model.CurrentBuddy != null)
		{
			Archive archive = Model.CurrentBuddy.Archive;
			(List<VecInt2> attrs, bool full) likeAttribute = archive.GetLikeAttribute(archive.Like + 1);
			List<VecInt2> item = likeAttribute.attrs;
			bool item2 = likeAttribute.full;
			List<VecInt2> listAll = archive.GetAttributes().ToValue();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_LikeAttribute });
			Singleton<SignalManager>.Get().Find<Signal_Flush_LikeAttribute_RefreshData>()?.Invoke(item, listAll, item2);
		}
	}

	public void RP_CheckReward()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_LikeReward });
	}

	public void RP_Reset()
	{
		Model.ClearGift();
		FlushData_RefreshGiftList();
		FlushData_RefreshLikeExp();
	}

	public void RP_QuitSend()
	{
		Model.ClearGift();
	}

	public void RP_Send()
	{
		if (Model.CurrentBuddy == null || Model.Select == null)
		{
			return;
		}
		bool love = false;
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < Model.Select.Count; i++)
		{
			if (Model.Select.get_Item(i).Item1.Valid() && Model.Select.get_Item(i).Item1.Proto.itemNum >= Model.Select.get_Item(i).Item2 && Model.Select.get_Item(i).Item2 > 0)
			{
				list.Add(new VecLongInt(Model.Select.get_Item(i).Item1.Proto.itemId, Model.Select.get_Item(i).Item2));
				if (!love && Model.CurrentBuddy.Archive.LoveGifts.Contains(Model.Select.get_Item(i).Item1.Item.ID))
				{
					love = true;
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int buddyId = Model.CurrentBuddy.ID;
		int likeBefore = Model.CurrentBuddy.Archive.Like;
		string url = Proto_Character_upgradeLike.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Character_upgradeLike proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId)?.Archive.Refresh(proto.DATA.level, proto.DATA.exp, 0);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.useItemList);
				Model.UpdateGiftPool();
				Model.ClearGift();
				FlushData_RefreshGiftList();
				FlushData_RefreshLikeExp();
				FlushData_RefreshState();
				int like = Model.CurrentBuddy.Archive.Like;
				if (likeBefore < like)
				{
					CharacterAttribute attributes = Model.CurrentBuddy.Archive.GetAttributes(likeBefore);
					CharacterAttribute attributes2 = Model.CurrentBuddy.Archive.GetAttributes(like);
					if (!CharacterAttribute.Equal(attributes, attributes2))
					{
						string title = Localization.Get("Prefab_AutoExportText180");
						string desc = Localization.Get("Prefab_AutoExportText261");
						CommonUI.OpenAttrPromoteTips(title, desc, likeBefore, like, attributes.ToValue(), attributes2.ToValue());
						Singleton<SignalManager>.Get().Subscribe<Signal_UI__CloseUICompletely>(CallBack_CloseUIPop);
						Singleton<SignalManager>.Get().Find<Signal_Like_Upgrade>()?.Invoke(Model.CurrentBuddy);
					}
					else
					{
						PlayPerformance(2);
					}
				}
				else
				{
					PlayPerformance(love ? 1 : 0);
				}
				if (Model.CurrentBuddy != null)
				{
					SSReport.LikeUpgrade(Model.CurrentBuddy.ID, Model.CurrentBuddy.BindChar.Name, likeBefore, like, proto.DATA.useItemList);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, buddyId, list);
	}

	private void CallBack_ClickItem(int cItemId, int count)
	{
		if (GetCurrentGiftExp().full)
		{
			if (count > 0)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Like_Full"));
				return;
			}
			Model.ReduceGift(cItemId, -count);
		}
		else if (count > 0)
		{
			Model.AddGift(cItemId, count);
		}
		else
		{
			Model.ReduceGift(cItemId, -count);
		}
		FlushData_RefreshLikeExp();
	}

	private void CallBack_GetReward(int like)
	{
		if (like == 0 || Model.CurrentBuddy == null)
		{
			return;
		}
		List<int> list = new List<int> { like };
		int buddyId = Model.CurrentBuddy.ID;
		string url = Proto_Character_getLikeReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Character_getLikeReward proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
				Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId)?.Archive.UpdateLikeRewardList(proto.DATA.success);
				Singleton<SignalManager>.Get().Find<Signal_Flush_LikeReward_FinishReward>()?.Invoke(proto.DATA.success);
				CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA.addItemList));
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, buddyId, list);
	}

	private void CallBack_CloseUIPop(UIBase uiBase)
	{
		if (!(uiBase == null) && !(uiBase.PrefabName != Name_UI.UI_UpgradeResult))
		{
			PlayPerformance(2);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__CloseUICompletely>(CallBack_CloseUIPop);
		}
	}

	private void FlushData_RefreshLikeBaseData()
	{
		if (Model.CurrentBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Like_RefreshBaseInfo>()?.Invoke(Model.CurrentBuddy);
		}
	}

	private void FlushData_RefreshState()
	{
		if (Model.CurrentBuddy != null)
		{
			Archive archive = Model.CurrentBuddy.Archive;
			bool full = false;
			if (archive.GetLikeData(archive.Like + 1) == null)
			{
				full = true;
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Like_RefreshState>()?.Invoke(full, Model.GiftList.Count > 0);
		}
	}

	private void FlushData_RefreshLikeExp()
	{
		if (Model.CurrentBuddy != null)
		{
			var (like, addLike, currentExp, addExp, maxExp, _, full) = GetCurrentGiftExp();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Like_RefreshLike>()?.Invoke(like, addLike, currentExp, maxExp, addExp, full);
		}
	}

	private void FlushData_RefreshGiftList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_LikeUpgrade_RefreshSelect>()?.Invoke();
	}

	private (int like, int likeAdd, int exp, int expAdd, int expMax, int rest, bool full) GetCurrentGiftExp()
	{
		if (Model.CurrentBuddy == null)
		{
			return (like: 0, likeAdd: 0, exp: 0, expAdd: 0, expMax: 0, rest: 0, full: false);
		}
		Archive archive = Model.CurrentBuddy.Archive;
		int like = archive.Like;
		int likeExp = archive.LikeExp;
		int item = 0;
		GameData_CharacterLike currentLikeData = archive.GetCurrentLikeData();
		if (currentLikeData != null)
		{
			item = currentLikeData.need_exp;
		}
		int selectGiftExp = GetSelectGiftExp();
		int num = 0;
		int num2 = selectGiftExp + likeExp;
		int num3 = 0;
		bool item2 = false;
		GameData_CharacterLike likeData = archive.GetLikeData(like + num3);
		while (num2 > 0 && num <= 100 && likeData != null)
		{
			int need_exp = likeData.need_exp;
			likeData = archive.GetLikeData(like + num3 + 1);
			if (need_exp <= num2 && likeData != null)
			{
				num3++;
			}
			num2 -= need_exp;
			num++;
		}
		GameData_CharacterLike likeData2 = archive.GetLikeData(like + num3);
		GameData_CharacterLike likeData3 = archive.GetLikeData(like + num3 + 1);
		if (likeData2 == null || (num2 >= likeData2.need_exp && likeData3 == null))
		{
			item2 = true;
		}
		return (like: like, likeAdd: num3, exp: likeExp, expAdd: selectGiftExp, expMax: item, rest: num2, full: item2);
	}

	private int GetSelectGiftExp()
	{
		int num = 0;
		if (Model.CurrentBuddy != null && Model.Select != null)
		{
			List<int> loveGifts = Model.CurrentBuddy.Archive.LoveGifts;
			for (int i = 0; i < Model.Select.Count; i++)
			{
				var (compLikeGift, num2) = Model.Select.get_Item(i);
				if (compLikeGift.Valid() && num2 > 0)
				{
					num += compLikeGift.Gift.offer_exp * num2;
					if (loveGifts.Contains(compLikeGift.Item.ID))
					{
						num += compLikeGift.Gift.extra_exp * num2;
					}
				}
			}
		}
		return num;
	}

	private void PlayPerformance(int state)
	{
		List<GameData_CharacterLikeMake> performaceList = Model.GetPerformaceList(state);
		if (performaceList != null)
		{
			int index = Random.Range(0, performaceList.Count);
			GameData_CharacterLikeMake makeData = performaceList.get_Item(index);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Like_RefreshPerformance>()?.Invoke(Model.CurrentBuddy, makeData);
		}
	}
}
