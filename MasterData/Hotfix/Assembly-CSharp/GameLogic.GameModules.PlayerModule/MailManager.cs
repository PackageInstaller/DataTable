using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class MailManager : IDisposable
{
	private int _mail_limit;

	private int _mail_total;

	private List<ProtoData_Mail_BaseInfo> _data = new List<ProtoData_Mail_BaseInfo>();

	private List<ProtoData_Mail_BaseInfo> _unread = new List<ProtoData_Mail_BaseInfo>();

	private List<ProtoData_Mail_BaseInfo> _readButNotRecive = new List<ProtoData_Mail_BaseInfo>();

	private List<ProtoData_Mail_BaseInfo> _read = new List<ProtoData_Mail_BaseInfo>();

	public List<ProtoData_Mail_BaseInfo> GetData => _data;

	public List<ProtoData_Mail_BaseInfo> GetUnRead => _unread;

	public List<ProtoData_Mail_BaseInfo> GetreadButNotRecive => _readButNotRecive;

	public List<ProtoData_Mail_BaseInfo> GetRead => _read;

	public int Mail_Limit => _mail_limit;

	public int Mail_Total => _mail_total;

	public void Dispose()
	{
	}

	public void Refresh(Action in_action)
	{
		GetMailList(in_action);
	}

	public void GetMailList(Action in_action)
	{
		string url = Proto_Mail_Getlist.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail_Getlist proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				_mail_limit = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAIL_LIMIT_COUNT);
				_mail_total = proto.DATA.total;
				InitData(proto.DATA._list, firstInit: true);
				Singleton<RedManager>.Get().UpdateMailReadAndGetRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Mail>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			if (in_action != null)
			{
				in_action();
			}
		});
	}

	public void ReadMail(int mailId)
	{
		string url = Proto_Mail_Read.GetUrl();
		_ = mailId;
		List<int> list = new List<int> { mailId };
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail_Read proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				bool flag = false;
				for (int i = 0; i < _data.Count; i++)
				{
					ProtoData_Mail_BaseInfo protoData_Mail_BaseInfo = _data.get_Item(i);
					if (protoData_Mail_BaseInfo.id == mailId)
					{
						protoData_Mail_BaseInfo.status = 1;
						flag = protoData_Mail_BaseInfo._itemList != null && protoData_Mail_BaseInfo._itemList.Length != 0 && protoData_Mail_BaseInfo.status != 2;
						break;
					}
				}
				ProtoData_Mail_BaseInfo[] list2 = _data.ToArray();
				InitData(list2);
				if (!flag)
				{
					Singleton<RedManager>.Get().RemoveMailRed(mailId);
				}
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Mail>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void Receive(int mailId, int mailtype, Action finish = null)
	{
		string url = Proto_Mail_Receive.GetUrl();
		List<int> list = new List<int> { mailId };
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail_Receive proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < _data.Count; i++)
				{
					if (proto.DATA._successList.ArrayContains(_data.get_Item(i).id))
					{
						_data.get_Item(i).status = 2;
					}
				}
				ProtoData_Mail_BaseInfo[] list2 = _data.ToArray();
				InitData(list2);
				List<ProtoData_Item> list3 = new List<ProtoData_Item>(proto.DATA._itemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(list3.ToArray());
				if (list3.Count > 0)
				{
					CommonUI.ShowRewardList(list3);
				}
				Singleton<RedManager>.Get().RemoveMailRed(mailId);
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Mail>()?.Invoke();
				finish?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void ReceiveALL(Action finishAction = null)
	{
		string url = Proto_Mail_Receive.GetUrl();
		List<int> list = new List<int>();
		foreach (ProtoData_Mail_BaseInfo datum in _data)
		{
			if (datum._itemList != null && datum._itemList.Length != 0 && datum.status != 2)
			{
				list.Add(datum.id);
			}
		}
		if (list.Count == 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_Mail_ReceiveALLEmpty"));
			return;
		}
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail_Receive proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int num = _data.Count - 1; num >= 0; num--)
				{
					if (proto.DATA._successList.ArrayContains(_data.get_Item(num).id))
					{
						_data.get_Item(num).status = 2;
						Singleton<RedManager>.Get().RemoveMailRed(_data.get_Item(num).id);
					}
				}
				InitData(_data.ToArray());
				List<ProtoData_Item> list2 = new List<ProtoData_Item>(proto.DATA._itemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(list2.ToArray());
				CommonUI.ShowRewardList(list2);
				finishAction?.Invoke();
				Singleton<RedManager>.Get().UpdateMailReadAndGetRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Mail>()?.Invoke();
			}
			else if (proto.RESULT != -10063 && proto.RESULT != -10126)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void DelMailAll(Action finishAction = null)
	{
		List<int> list = new List<int>();
		foreach (ProtoData_Mail_BaseInfo datum in _data)
		{
			if (datum._itemList != null && datum._itemList.Length != 0)
			{
				if (datum.status == 2)
				{
					list.Add(datum.id);
				}
			}
			else if (datum.status == 1 || datum.status == 2)
			{
				list.Add(datum.id);
			}
		}
		string url = Proto_Mail_Del.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail_Del proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < proto._DATA.Length; i++)
				{
					for (int j = 0; j < _data.Count; j++)
					{
						if (_data.get_Item(j).id == proto._DATA[i])
						{
							_data.RemoveAt(j);
							break;
						}
					}
				}
				ProtoData_Mail_BaseInfo[] list2 = _data.ToArray();
				InitData(list2);
				finishAction?.Invoke();
			}
			else if (proto.RESULT != -10063 && proto.RESULT != -10126)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void DelMail(int mailId, int mailtype)
	{
		string url = Proto_Mail_Del.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail_Del proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < _data.Count; i++)
				{
					if (_data.get_Item(i).id == mailId)
					{
						_data.RemoveAt(i);
						break;
					}
				}
				ProtoData_Mail_BaseInfo[] list = _data.ToArray();
				InitData(list);
			}
			else if (proto.RESULT != -10063 && proto.RESULT != -10126)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, mailId);
	}

	public void Send(int mailId)
	{
		string url = Proto_Mail__clientRequestSend.GetUrl(mailId);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Mail__clientRequestSend proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Refresh(null);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private void InitData(ProtoData_Mail_BaseInfo[] list, bool firstInit = false)
	{
		_data.Clear();
		_unread.Clear();
		_readButNotRecive.Clear();
		_read.Clear();
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAIL_LIMIT_COUNT);
		List<ProtoData_Mail_BaseInfo> list2 = new List<ProtoData_Mail_BaseInfo>(list);
		list2.Sort((ProtoData_Mail_BaseInfo a, ProtoData_Mail_BaseInfo b) => a.created_at.CompareTo(b.created_at));
		if (list2.Count > num)
		{
			list2.RemoveRange(0, list2.Count - num);
		}
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			_data.Add(list2.get_Item(num2));
			if (list2.get_Item(num2).status == 0)
			{
				_unread.Add(list2.get_Item(num2));
			}
			else if (list2.get_Item(num2).status == 1)
			{
				if (list2.get_Item(num2)._itemList != null && list2.get_Item(num2)._itemList.Length != 0)
				{
					_readButNotRecive.Add(list2.get_Item(num2));
				}
				else
				{
					_read.Add(list2.get_Item(num2));
				}
			}
			else
			{
				_read.Add(list2.get_Item(num2));
			}
		}
	}
}
