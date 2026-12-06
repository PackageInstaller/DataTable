using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class ShowGirlSystem
{
	private static readonly ShowScene[] SHOW_ORDER = new ShowScene[5]
	{
		ShowScene.ShowMain,
		ShowScene.ShowScene2,
		ShowScene.ShowSide,
		ShowScene.ShowScene5,
		ShowScene.ShowScene3
	};

	public static readonly int SHOWGIRL_MAX = 5;

	private Dictionary<int, ShowGirl> _showGilrPool = new Dictionary<int, ShowGirl>();

	private int[] _girls = new int[SHOWGIRL_MAX];

	private int[] _girlClone = new int[SHOWGIRL_MAX];

	public Player OwnerPlayer { get; }

	public bool Toggle { get; set; }

	public ShowGirlSystem(Player owner)
	{
		_showGilrPool.Clear();
		OwnerPlayer = owner;
		if (owner.BuddySubSystem.Main == null)
		{
			return;
		}
		int iD = owner.BuddySubSystem.Main.ID;
		_girls[3] = iD;
		Buddy buddy = OwnerPlayer.BuddySubSystem.GetBuddy(iD);
		if (buddy != null)
		{
			ShowGirl showGirl = new ShowGirl(buddy.BindChar);
			showGirl.SetShowScene(ShowScene.ShowMain);
			_showGilrPool.Add(iD, showGirl);
			return;
		}
		buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(iD);
		if (buddy != null)
		{
			ShowGirl showGirl2 = new ShowGirl(buddy.BindChar);
			showGirl2.SetShowScene(ShowScene.ShowMain);
			_showGilrPool.Add(iD, showGirl2);
		}
	}

	public void Dispose()
	{
		foreach (KeyValuePair<int, ShowGirl> item in _showGilrPool)
		{
			item.Value?.Term();
		}
		_showGilrPool.Clear();
	}

	public void Refresh(int[] girls)
	{
		if (girls == null || girls.Length == 0)
		{
			return;
		}
		for (int i = 0; i < _girls.Length; i++)
		{
			if (i < girls.Length)
			{
				_girls[i] = girls[i];
			}
			else
			{
				_girls[i] = 0;
			}
		}
	}

	public ShowGirl GetShowGirl(int seat)
	{
		if (seat >= _girls.Length)
		{
			return null;
		}
		int num = _girls[seat];
		ShowGirl showGirl = null;
		if (_showGilrPool.ContainsKey(num))
		{
			showGirl = _showGilrPool.get_Item(num);
			if (showGirl.Core == null)
			{
				Buddy buddy = OwnerPlayer.BuddySubSystem.GetBuddy(num);
				if (buddy == null)
				{
					buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(num);
				}
				if (buddy != null)
				{
					showGirl.Rebind(buddy.BindChar);
				}
			}
		}
		else
		{
			Buddy buddy2 = OwnerPlayer.BuddySubSystem.GetBuddy(num);
			if (buddy2 == null && num > 0)
			{
				buddy2 = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(num);
			}
			if (buddy2 != null)
			{
				showGirl = new ShowGirl(buddy2.BindChar);
				_showGilrPool.Add(num, showGirl);
			}
		}
		return showGirl;
	}

	public ShowGirl GetShowGirlById(int girlId)
	{
		ShowGirl showGirl = null;
		if (_showGilrPool.ContainsKey(girlId))
		{
			showGirl = _showGilrPool.get_Item(girlId);
			if (showGirl.Core == null)
			{
				Buddy buddy = OwnerPlayer.BuddySubSystem.GetBuddy(girlId);
				if (buddy == null)
				{
					buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(girlId);
				}
				if (buddy != null)
				{
					showGirl.Rebind(buddy.BindChar);
				}
			}
		}
		else
		{
			Buddy buddy2 = OwnerPlayer.BuddySubSystem.GetBuddy(girlId);
			if (buddy2 == null)
			{
				buddy2 = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(girlId);
			}
			if (buddy2 != null)
			{
				showGirl = new ShowGirl(buddy2.BindChar);
				_showGilrPool.Add(girlId, showGirl);
			}
		}
		return showGirl;
	}

	public List<ShowGirl> GetAllShowGirlActive()
	{
		List<ShowGirl> list = new List<ShowGirl>();
		for (int i = 0; i < _girls.Length; i++)
		{
			ShowGirl showGirlById = GetShowGirlById(_girls[i]);
			if (showGirlById != null)
			{
				list.Add(showGirlById);
			}
		}
		return list;
	}

	public int[] GetShowGirlList()
	{
		int[] array = new int[SHOWGIRL_MAX];
		for (int i = 0; i < SHOWGIRL_MAX; i++)
		{
			array[i] = _girls[i];
		}
		return array;
	}

	public void SwitchShowGirl(int seat, int girlId)
	{
		if (seat >= _girls.Length)
		{
			return;
		}
		if (girlId > 0)
		{
			int num = _girls[seat];
			for (int i = 0; i < _girls.Length; i++)
			{
				if (_girls[i] == girlId)
				{
					_girls[i] = num;
					break;
				}
			}
		}
		_girls[seat] = girlId;
		SetGirlShowScene();
	}

	public void RecordData(bool isEnter)
	{
		if (isEnter)
		{
			_girlClone = (int[])_girls.Clone();
		}
		else
		{
			_girls = (int[])_girlClone.Clone();
		}
	}

	public int GetGrilSeat(int girlId)
	{
		int result = -1;
		if (girlId > 0)
		{
			for (int i = 0; i < _girls.Length; i++)
			{
				if (_girls[i] == girlId)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	public void SetGirlShowScene()
	{
		for (int i = 0; i < _girls.Length; i++)
		{
			GetShowGirlById(_girls[i])?.SetShowScene((ShowScene)i);
		}
	}

	public void ResetGirlShow()
	{
		for (int i = 0; i < _girls.Length; i++)
		{
			GetShowGirlById(_girls[i])?.AdjustPositionInScene();
		}
	}

	public void CheckAndAddShowGirl()
	{
		List<SHOWGIRL_SET> list = Singleton<PlayerDataCacheManager>.Get().Load<SHOWGIRL_SET>();
		bool flag = false;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				SHOWGIRL_SET sHOWGIRL_SET = list.get_Item(i);
				if (sHOWGIRL_SET != null && sHOWGIRL_SET.player_id == Singleton<PlayerManager>.Get().Master.UserID)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
			for (int j = 0; j < collection.Length; j++)
			{
				CheckAndAddShowGirl(collection[j].ID);
			}
			if (Array.IndexOf(_girls, 0) == -1)
			{
				SHOWGIRL_SET sHOWGIRL_SET2 = new SHOWGIRL_SET();
				sHOWGIRL_SET2.player_id = Singleton<PlayerManager>.Get().Master.UserID;
				Singleton<PlayerDataCacheManager>.Get().Save(sHOWGIRL_SET2);
			}
		}
	}

	public void CheckAndAddShowGirl(int buddyId)
	{
		if (!GlobalConfig.OpendBuddyId.Contains(buddyId) || !GlobalConfig.OpenShowGirlId.Contains(buddyId) || buddyId == 0 || Array.IndexOf(_girls, buddyId) != -1 || Array.IndexOf(_girls, 0) == -1)
		{
			return;
		}
		for (int i = 0; i < SHOW_ORDER.Length; i++)
		{
			int num = (int)SHOW_ORDER[i];
			if (num < _girls.Length && _girls[num] == 0 && SeatIsOpen(SHOW_ORDER[i]))
			{
				_girls[num] = buddyId;
				UploadShowCaseData(null);
				Singleton<PlayerManager>.Get().Master.ShowGirlSystem.SetGirlShowScene();
				Singleton<SignalManager>.Get().Find<Signal_World__ReloadShowGirls>()?.Invoke();
				Singleton<PlayerManager>.Get().Master.ShowGirlSystem.ResetGirlShow();
				break;
			}
		}
	}

	private bool SeatIsOpen(ShowScene seat)
	{
		bool result = true;
		switch (seat)
		{
		case ShowScene.ShowSide:
		case ShowScene.ShowScene2:
			result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Member);
			break;
		case ShowScene.ShowScene3:
			result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Play);
			break;
		case ShowScene.ShowScene5:
			result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Investigate);
			break;
		}
		return result;
	}

	public void SetStaticShowGirl(int seat, int buddyId)
	{
		_girls[seat] = buddyId;
	}

	public void UploadShowCaseData(Action success)
	{
		int[] showGirlList = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirlList();
		string url = Proto_Player_setShowCase.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setShowCase proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, showGirlList);
	}
}
