using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class FriendModel : IDataModel
{
	private List<ProtoData_Friend__brief> _listFriendData = new List<ProtoData_Friend__brief>();

	private SortType _sortType = SortType.Offline;

	private SortOrder _sortOrder;

	public int Option { get; set; }

	public List<ProtoData_Friend__brief> ListData => _listFriendData;

	public void SetSortType(SortType type, SortOrder order)
	{
		_sortType = type;
		_sortOrder = order;
	}

	public void ResetFilter()
	{
		_sortType = SortType.Offline;
		_sortOrder = SortOrder.Descend;
	}

	public void UpdateFriendDataList(List<ProtoData_Friend__brief> friendList = null)
	{
		if (friendList != null)
		{
			_listFriendData = friendList;
			return;
		}
		_listFriendData.Clear();
		int userID = Singleton<PlayerManager>.Get().Master.UserID;
		if (Option == 1)
		{
			List<ProtoData_Friend__brief> listApply = Singleton<FriendManager>.Get().ListApply;
			if (listApply != null)
			{
				for (int i = 0; i < listApply.Count; i++)
				{
					if (listApply.get_Item(i).user_id != userID && !Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListBlack, listApply.get_Item(i).user_id))
					{
						_listFriendData.Add(listApply.get_Item(i));
					}
				}
			}
		}
		else if (Option == 2)
		{
			List<ProtoData_Friend__brief> listRecommend = Singleton<FriendManager>.Get().ListRecommend;
			if (listRecommend != null)
			{
				for (int j = 0; j < listRecommend.Count; j++)
				{
					if (listRecommend.get_Item(j).user_id != userID && !Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListBlack, listRecommend.get_Item(j).user_id))
					{
						_listFriendData.Add(listRecommend.get_Item(j));
					}
				}
			}
		}
		else if (Option == 3)
		{
			List<ProtoData_Friend__brief> listBlack = Singleton<FriendManager>.Get().ListBlack;
			if (listBlack != null)
			{
				for (int k = 0; k < listBlack.Count; k++)
				{
					if (listBlack.get_Item(k).user_id != userID)
					{
						_listFriendData.Add(listBlack.get_Item(k));
					}
				}
			}
		}
		else
		{
			List<ProtoData_Friend__brief> listFriend = Singleton<FriendManager>.Get().ListFriend;
			if (listFriend != null)
			{
				for (int l = 0; l < listFriend.Count; l++)
				{
					if (listFriend.get_Item(l).user_id != userID && !Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListBlack, listFriend.get_Item(l).user_id))
					{
						_listFriendData.Add(listFriend.get_Item(l));
					}
				}
			}
		}
		SortSuitList();
	}

	private void SortSuitList()
	{
		int order = ((_sortOrder != SortOrder.Descend) ? 1 : (-1));
		_listFriendData?.Sort((ProtoData_Friend__brief x, ProtoData_Friend__brief y) => (_sortType == SortType.Level) ? ((x.lvl == y.lvl) ? ((int)(x.last_login_at - y.last_login_at) * order) : ((x.lvl - y.lvl) * order)) : ((int)(x.last_login_at - y.last_login_at) * order));
	}

	public void Reset()
	{
		ResetFilter();
		_listFriendData.Clear();
		Option = 0;
	}

	public void Dispose()
	{
		_listFriendData.Clear();
	}
}
