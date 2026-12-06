using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class FriendDetailModel : IDataModel
{
	private List<CompShowBuddyData> _showBuddy = new List<CompShowBuddyData>();

	private ProtoData_Friend__brief _brief = new ProtoData_Friend__brief();

	public ProtoData_Friend__brief Brief
	{
		get
		{
			return _brief;
		}
		set
		{
			if (_brief == null)
			{
				_brief = new ProtoData_Friend__brief();
			}
			_brief.user_id = value.user_id;
			_brief.user_name = value.user_name;
			_brief.lvl = value.lvl;
			_brief.portrait_0 = value.portrait_0;
			_brief.portrait_1 = value.portrait_1;
			_brief.user_code = value.user_code;
			_brief.user_exp = value.user_exp;
			_brief.phrase = value.phrase;
			_brief.tower = value.tower;
			_brief.send_gift = value.send_gift;
			_brief.receive_gift = value.receive_gift;
			_brief.achieve_num_s = value.achieve_num_s;
			_brief.achieve_num_ss = value.achieve_num_ss;
			_brief.achieve_num_sss = value.achieve_num_sss;
			_brief.player_cover = value.player_cover;
			if (_brief != null)
			{
				if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListBlack, _brief.user_id))
				{
					Option = 3;
				}
				else if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListFriend, _brief.user_id))
				{
					Option = 0;
				}
				else if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListRecommend, _brief.user_id))
				{
					Option = 2;
				}
				else if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListApply, _brief.user_id))
				{
					Option = 1;
				}
				else
				{
					Option = 2;
				}
			}
			else
			{
				Option = 2;
			}
		}
	}

	public List<CompShowBuddyData> ShowBuddy => _showBuddy;

	public byte Option { get; private set; }

	public void SetShowBuddy(ProtoData_Friend_BuddyInfo[] shows)
	{
		_showBuddy.Clear();
		if (shows == null)
		{
			return;
		}
		for (int i = 0; i < shows.Length; i++)
		{
			CompShowBuddyData item = new CompShowBuddyData(shows[i]);
			if (item.Valid())
			{
				_showBuddy.Add(item);
			}
		}
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
		_brief = null;
		_showBuddy.Clear();
		_showBuddy = null;
		Option = 4;
	}
}
