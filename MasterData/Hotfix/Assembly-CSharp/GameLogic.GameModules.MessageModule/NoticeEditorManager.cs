using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class NoticeEditorManager : IDisposable
{
	private List<ProtoData_NoticeData> _listCommonData;

	private List<ProtoData_NoticeData> _listMaintainData;

	public bool NetWait { get; private set; }

	private NoticeEditorManager()
	{
		NetWait = false;
	}

	public void Dispose()
	{
		_listCommonData?.Clear();
		_listMaintainData?.Clear();
	}

	public void RequestData()
	{
		NetWait = true;
		if (!MonoSingleton<NoticeSettingMainMgr>.Valid())
		{
			return;
		}
		NoticeSettingMainMgr noticeSettingMainMgr = MonoSingleton<NoticeSettingMainMgr>.Get();
		string url = Proto_NoticeContext_get.GetUrl(noticeSettingMainMgr.ServeId, noticeSettingMainMgr.GetFirstChannel(), noticeSettingMainMgr.GetPChannel(), noticeSettingMainMgr.GetOS());
		Singleton<GameOnlineManager>.Get().NoticeEditorRequest(url, (Proto_NoticeContext_get proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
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
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			NetWait = false;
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

	public bool SetNoticeSort(int current, byte fix)
	{
		if (_listCommonData == null || current == fix)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < _listCommonData.Count; i++)
		{
			if (_listCommonData.get_Item(i).ID == fix)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				$"[Sort: {fix}] 已存在",
				string.Empty
			});
			return false;
		}
		for (int j = 0; j < _listCommonData.Count; j++)
		{
			if (_listCommonData.get_Item(j).ID == current)
			{
				_listCommonData.get_Item(j).ID = fix;
				break;
			}
		}
		_listCommonData.Sort((ProtoData_NoticeData x, ProtoData_NoticeData y) => x.ID - y.ID);
		return true;
	}

	public void AddNotice(NoticeClassify classify, List<int> listChannel)
	{
		int num = ((!MonoSingleton<NoticeSettingMainMgr>.Valid()) ? 1 : MonoSingleton<NoticeSettingMainMgr>.Get().ServeId);
		string empty = string.Empty;
		ProtoData_NoticeData data = new ProtoData_NoticeData();
		if (classify != NoticeClassify.Maintain)
		{
			if (_listCommonData == null)
			{
				_listCommonData = new List<ProtoData_NoticeData>();
			}
			int num2 = 1;
			if (_listCommonData.Count > 0)
			{
				num2 = _listCommonData.get_Item(_listCommonData.Count - 1).ID + 1;
			}
			data.ID = (byte)num2;
			data.title = "公告";
			data.classify = (byte)classify;
		}
		else
		{
			if (_listMaintainData == null)
			{
				_listMaintainData = new List<ProtoData_NoticeData>();
			}
			int num3 = 1;
			if (_listMaintainData.Count > 0)
			{
				num3 = _listMaintainData.get_Item(_listMaintainData.Count - 1).ID + 1;
			}
			data.ID = (byte)num3;
			data.title = "维护公告";
			data.classify = 0;
		}
		data.Encode();
		try
		{
			empty = JsonUtility.ToJson(data);
		}
		catch (Exception)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				$"[Notice ID: {data.ID}] Json转换失败",
				string.Empty
			});
			return;
		}
		if (string.IsNullOrEmpty(empty))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				$"[Notice ID: {data.ID}] 内容为空",
				string.Empty
			});
			return;
		}
		string url = Proto_NoticeEditor_set.GetUrl();
		Singleton<GameOnlineManager>.Get().NoticeEditorRequest(url, (Proto_NoticeEditor_set proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (data != null)
				{
					data.noticeId = proto.DATA;
					if (classify != NoticeClassify.Maintain)
					{
						if (_listCommonData == null)
						{
							_listCommonData = new List<ProtoData_NoticeData>();
						}
						_listCommonData.Add(data);
					}
					else
					{
						if (_listMaintainData == null)
						{
							_listMaintainData = new List<ProtoData_NoticeData>();
						}
						_listMaintainData.Add(data);
					}
					Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_Add>()?.Invoke(data);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, data.classify, num, empty, listChannel);
	}

	public void DeleteNotice(int id, List<int> listChannel)
	{
		int num = ((!MonoSingleton<NoticeSettingMainMgr>.Valid()) ? 1 : MonoSingleton<NoticeSettingMainMgr>.Get().ServeId);
		string url = Proto_NoticeEditor_delete.GetUrl();
		Singleton<GameOnlineManager>.Get().NoticeEditorRequest(url, (Proto_NoticeEditor_delete proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (_listCommonData != null)
				{
					for (int i = 0; i < _listCommonData.Count; i++)
					{
						if (_listCommonData.get_Item(i).noticeId == id)
						{
							_listCommonData.RemoveAt(i);
							Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_Delete>()?.Invoke(id);
							break;
						}
					}
					for (int j = 0; j < _listMaintainData.Count; j++)
					{
						if (_listMaintainData.get_Item(j).noticeId == id)
						{
							_listMaintainData.RemoveAt(j);
							Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_Delete>()?.Invoke(id);
							break;
						}
					}
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id, num, listChannel);
	}

	public void UpdateNotice(int noticeId, List<int> listChannel)
	{
		ProtoData_NoticeData notice = null;
		for (int i = 0; i < _listMaintainData.Count; i++)
		{
			if (_listMaintainData.get_Item(i).noticeId == noticeId)
			{
				notice = _listMaintainData.get_Item(i);
				break;
			}
		}
		if (notice == null)
		{
			for (int j = 0; j < _listCommonData.Count; j++)
			{
				if (_listCommonData.get_Item(j).noticeId == noticeId)
				{
					notice = _listCommonData.get_Item(j);
					break;
				}
			}
		}
		if (notice == null)
		{
			return;
		}
		notice.timestamp = Misc.GetTimestamp();
		notice.Encode();
		bool maintain = notice.classify == 0;
		int num = ((!MonoSingleton<NoticeSettingMainMgr>.Valid()) ? 1 : MonoSingleton<NoticeSettingMainMgr>.Get().ServeId);
		string empty = string.Empty;
		try
		{
			empty = JsonUtility.ToJson(notice);
		}
		catch (Exception)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				$"[Notice ID: {noticeId}] Json转换失败",
				string.Empty
			});
			return;
		}
		if (string.IsNullOrEmpty(empty))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				$"[Notice ID: {noticeId}] 内容为空",
				string.Empty
			});
			return;
		}
		string url = Proto_NoticeEditor_update.GetUrl();
		Singleton<GameOnlineManager>.Get().NoticeEditorRequest(url, (Proto_NoticeEditor_update proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (notice != null)
				{
					if (maintain)
					{
						_listMaintainData.Sort((ProtoData_NoticeData x, ProtoData_NoticeData y) => x.ID - y.ID);
					}
					else
					{
						_listCommonData.Sort((ProtoData_NoticeData x, ProtoData_NoticeData y) => x.ID - y.ID);
					}
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
					{
						$"[Notice ID: {noticeId}] 提交成功",
						string.Empty
					});
					Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_SubmitSuccess>()?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, noticeId, num, empty, listChannel);
	}

	private string Parse_ProtoNoticeData(ProtoData_NoticeData notice)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (notice != null)
		{
			stringBuilder.Append("{\"ID\":");
			stringBuilder.Append(notice.ID);
			stringBuilder.Append(",\"timestamp\":");
			stringBuilder.Append(notice.timestamp);
			stringBuilder.Append(",\"open_time\":");
			stringBuilder.Append(notice.open_time);
			stringBuilder.Append(",\"type\":");
			stringBuilder.Append(notice.type);
			stringBuilder.Append(",\"classify\":");
			stringBuilder.Append(notice.classify);
			stringBuilder.Append(",\"title\":\"");
			stringBuilder.Append(notice.title);
			stringBuilder.Append("\",\"subtitle\":\"");
			stringBuilder.Append(notice.subtitle);
			stringBuilder.Append("\",\"brief\":\"");
			stringBuilder.Append(string.IsNullOrEmpty(notice.brief) ? "" : notice.brief.Replace("\n", "^|"));
			stringBuilder.Append("\",\"banner\":\"");
			stringBuilder.Append(notice.banner);
			stringBuilder.Append("\",\"items\":[");
			if (notice.items != null)
			{
				for (int i = 0; i < notice.items.Length; i++)
				{
					ProtoData_NoticeItemData protoData_NoticeItemData = notice.items[i];
					stringBuilder.Append("{\"item_tag\":");
					stringBuilder.Append(protoData_NoticeItemData.item_tag);
					stringBuilder.Append(",\"banner\":\"");
					stringBuilder.Append(protoData_NoticeItemData.banner);
					stringBuilder.Append("\",\"context\":\"");
					stringBuilder.Append(string.IsNullOrEmpty(protoData_NoticeItemData.context) ? "" : protoData_NoticeItemData.context.Replace("\n", "^|"));
					stringBuilder.Append("\",\"endings\":\"");
					stringBuilder.Append(string.IsNullOrEmpty(protoData_NoticeItemData.endings) ? "" : protoData_NoticeItemData.endings.Replace("\n", "^|"));
					stringBuilder.Append("\"}");
					if (i < notice.items.Length - 1)
					{
						stringBuilder.Append(",");
					}
				}
			}
			stringBuilder.Append("]}");
		}
		return stringBuilder.ToString();
	}
}
