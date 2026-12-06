using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class NoticeManager : IDisposable
{
	private List<ProtoData_NoticeData> _listCommonData;

	private List<ProtoData_NoticeData> _listMaintainData;

	private bool _sdkNoticeShown;

	public bool NetWait { get; private set; }

	public bool CanEnter { get; private set; }

	private NoticeManager()
	{
		NetWait = false;
	}

	public void Dispose()
	{
		_listCommonData?.Clear();
		_listMaintainData?.Clear();
	}

	public void RequestData(Action<ProtoData_NoticeData> callback = null)
	{
		string text = "android";
		int num = ((MonoSingleton<VGMain>.Get().LocalSI == null) ? 1 : MonoSingleton<VGMain>.Get().LocalSI.server_id);
		string url = Proto_NoticeContext_get.GetUrl(num, MonoSingleton<ChannelSDKBridge>.Get().GetChannelType(), MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType(), text);
		Singleton<GameOnlineManager>.Get().DirRequest(url, (Proto_NoticeContext_get proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				CanEnter = proto.DATA.flag == 1;
				ProtoData_Notice[] list = proto.DATA.list;
				if (list != null)
				{
					if (_listCommonData == null)
					{
						_listCommonData = new List<ProtoData_NoticeData>();
					}
					_listCommonData.Clear();
					if (_listMaintainData == null)
					{
						_listMaintainData = new List<ProtoData_NoticeData>();
					}
					_listMaintainData.Clear();
					for (int i = 0; i < list.Length; i++)
					{
						if (!string.IsNullOrEmpty(list[i].content))
						{
							try
							{
								list[i].content = list[i].content.Replace("^|", "\\n");
								ProtoData_NoticeData protoData_NoticeData = JsonUtility.FromJson<ProtoData_NoticeData>(list[i].content);
								if (protoData_NoticeData != null)
								{
									protoData_NoticeData.Decode();
									protoData_NoticeData.noticeId = list[i].id;
									if (protoData_NoticeData.classify != 0)
									{
										_listCommonData.Add(protoData_NoticeData);
									}
									else
									{
										_listMaintainData.Add(protoData_NoticeData);
									}
								}
							}
							catch
							{
							}
						}
					}
					_listCommonData.Sort((ProtoData_NoticeData x, ProtoData_NoticeData y) => x.ID - y.ID);
					_listMaintainData.Sort((ProtoData_NoticeData x, ProtoData_NoticeData y) => x.ID - y.ID);
				}
				ProtoData_NoticeData obj2 = null;
				if (_listMaintainData != null && _listMaintainData.Count > 0)
				{
					obj2 = _listMaintainData.get_Item(0);
				}
				callback?.Invoke(obj2);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				callback?.Invoke(null);
			}
		});
	}

	public List<ProtoData_NoticeData> GetMaintainData()
	{
		return _listMaintainData;
	}

	public List<ProtoData_NoticeData> GetCommonData()
	{
		return _listCommonData;
	}

	public ProtoData_NoticeData GetMaintainNoticeDetail(int id)
	{
		if (_listMaintainData == null)
		{
			return null;
		}
		ProtoData_NoticeData result = null;
		for (int i = 0; i < _listMaintainData.Count; i++)
		{
			if (_listMaintainData.get_Item(i).noticeId == id)
			{
				result = _listMaintainData.get_Item(i);
				break;
			}
		}
		return result;
	}

	public ProtoData_NoticeData GetCommonNoticeDetail(int id)
	{
		if (_listCommonData == null)
		{
			return null;
		}
		ProtoData_NoticeData result = null;
		for (int i = 0; i < _listCommonData.Count; i++)
		{
			if (_listCommonData.get_Item(i).noticeId == id)
			{
				result = _listCommonData.get_Item(i);
				break;
			}
		}
		return result;
	}

	public bool PlayNotice()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Notice))
		{
			return false;
		}
		List<NOTICE_CACHE> list = Singleton<PlayerDataCacheManager>.Get().Load<NOTICE_CACHE>();
		NOTICE_CACHE nOTICE_CACHE = null;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				NOTICE_CACHE nOTICE_CACHE2 = list.get_Item(i);
				if (nOTICE_CACHE2 != null && nOTICE_CACHE2.player_id == Singleton<PlayerManager>.Get().Master.UserID && nOTICE_CACHE2.ip == MonoSingleton<VGMain>.Get().Ip && nOTICE_CACHE2.server_id == ((MonoSingleton<VGMain>.Get().LocalSI == null) ? 1 : MonoSingleton<VGMain>.Get().LocalSI.server_id))
				{
					nOTICE_CACHE = nOTICE_CACHE2;
					break;
				}
			}
		}
		if (nOTICE_CACHE == null)
		{
			nOTICE_CACHE = new NOTICE_CACHE();
			nOTICE_CACHE.player_id = Singleton<PlayerManager>.Get().Master.UserID;
			nOTICE_CACHE.ip = MonoSingleton<VGMain>.Get().Ip;
			nOTICE_CACHE.server_id = ((MonoSingleton<VGMain>.Get().LocalSI == null) ? 1 : MonoSingleton<VGMain>.Get().LocalSI.server_id);
			list.Add(nOTICE_CACHE);
		}
		DateTime dateTime = Misc.Timestamp2DateTime(nOTICE_CACHE.show_at);
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		if (dateTime.Day < serverTime_dt.Day)
		{
			nOTICE_CACHE.show_at = Singleton<GameOnlineManager>.Get().ApiServerTimeSec;
			Singleton<PlayerDataCacheManager>.Get().Save(list);
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_Notice, WaitActionSort.Notice, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Notice });
			});
			return true;
		}
		return false;
	}

	public bool PlaySdkNotice()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Notice))
		{
			return false;
		}
		if (_sdkNoticeShown)
		{
			return false;
		}
		_sdkNoticeShown = true;
		string key = "InGameNotice";
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, key, WaitActionSort.Sdk, () =>
		{
			MonoSingleton<ChannelSDKBridge>.Get().openInGameNotice();
			MonoSingleton<UIMgr>.Get().FinishWaitAction(key);
		});
		return true;
	}
}
