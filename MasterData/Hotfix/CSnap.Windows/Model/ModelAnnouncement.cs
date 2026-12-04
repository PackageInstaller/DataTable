#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using Main.Client;
using Newtonsoft.Json;
using UnityEngine;

namespace Model;

public class ModelAnnouncement : ModelBase
{
	private const string READ_STATUS_PREFIX = "READED_";

	private string _announcementUrl;

	private int _curRedDotNum;

	private int _sysRedDotNum;

	private int _actRedDotNum;

	private List<AnnouncementData> _announcementGlobal = new List<AnnouncementData>();

	private List<AnnouncementData> _announcementAct = new List<AnnouncementData>();

	private List<AnnouncementData> _announcementSys = new List<AnnouncementData>();

	private Dictionary<string, Texture2D> _dcDownloadTexture = new Dictionary<string, Texture2D>();

	private Dictionary<string, int> _dcDownloadingTexture = new Dictionary<string, int>();

	private bool _isLoading;

	private bool _isLoadingGlobal;

	private bool _hasAnnouncement;

	private int _httpId = -1;

	private int _globalHttpId = -1;

	private List<AnnouncementData> _lstCachedActAnno = new List<AnnouncementData>();

	private List<AnnouncementData> _lstCachedSysAnno = new List<AnnouncementData>();

	public string AnnouncementUrl => _announcementUrl;

	public bool IsLoading
	{
		get
		{
			if (_isLoading)
			{
				return !_hasAnnouncement;
			}
			return false;
		}
	}

	public int SysRedDotNum
	{
		get
		{
			return _sysRedDotNum;
		}
		set
		{
			_sysRedDotNum = value;
			_curRedDotNum = _sysRedDotNum + _actRedDotNum;
			Signals.Get<RefreshAnnouncementRedDotSignal>().Dispatch();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAnnouncement);
		}
	}

	public int ActRedDotNum
	{
		get
		{
			return _actRedDotNum;
		}
		set
		{
			_actRedDotNum = value;
			_curRedDotNum = _sysRedDotNum + _actRedDotNum;
			Signals.Get<RefreshAnnouncementRedDotSignal>().Dispatch();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAnnouncement);
		}
	}

	public int CurRedDotNum => _curRedDotNum;

	protected override void Ctor()
	{
		_announcementGlobal = CollectionPool<List<AnnouncementData>, AnnouncementData>.Get();
		_announcementAct = CollectionPool<List<AnnouncementData>, AnnouncementData>.Get();
		_announcementSys = CollectionPool<List<AnnouncementData>, AnnouncementData>.Get();
		_lstCachedActAnno = CollectionPool<List<AnnouncementData>, AnnouncementData>.Get();
		_lstCachedSysAnno = CollectionPool<List<AnnouncementData>, AnnouncementData>.Get();
		_dcDownloadTexture = CollectionPool<Dictionary<string, Texture2D>, KeyValuePair<string, Texture2D>>.Get();
		_dcDownloadingTexture = CollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get();
	}

	protected override void Dtor()
	{
		StopHttpGet();
		ReleaseTexture();
		if (_announcementGlobal != null)
		{
			CollectionPool<List<AnnouncementData>, AnnouncementData>.Release(_announcementGlobal);
			_announcementGlobal = null;
		}
		if (_announcementAct != null)
		{
			CollectionPool<List<AnnouncementData>, AnnouncementData>.Release(_announcementAct);
			_announcementAct = null;
		}
		if (_announcementSys != null)
		{
			CollectionPool<List<AnnouncementData>, AnnouncementData>.Release(_announcementSys);
			_announcementSys = null;
		}
		if (_lstCachedActAnno != null)
		{
			CollectionPool<List<AnnouncementData>, AnnouncementData>.Release(_lstCachedActAnno);
			_lstCachedActAnno = null;
		}
		if (_lstCachedSysAnno != null)
		{
			CollectionPool<List<AnnouncementData>, AnnouncementData>.Release(_lstCachedSysAnno);
			_lstCachedSysAnno = null;
		}
		if (_dcDownloadingTexture != null)
		{
			CollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Release(_dcDownloadingTexture);
			_dcDownloadingTexture = null;
		}
		if (_dcDownloadTexture != null)
		{
			CollectionPool<Dictionary<string, Texture2D>, KeyValuePair<string, Texture2D>>.Release(_dcDownloadTexture);
			_dcDownloadTexture = null;
		}
	}

	protected override void OnReset()
	{
		StopHttpGet();
		ReleaseTexture();
		ReleaseAnnouncement();
		_announcementUrl = string.Empty;
		_isLoading = false;
		_isLoadingGlobal = false;
		GetGlobalAnnouncement();
	}

	private void StopHttpGet()
	{
		if (_httpId >= 0)
		{
			NetManager.Instance.StopHttpGet(_httpId);
			_httpId = -1;
		}
		if (_globalHttpId >= 0)
		{
			NetManager.Instance.StopHttpGet(_globalHttpId);
			_globalHttpId = -1;
		}
	}

	private void OnGetGlobalAnnouncement(bool success, string content)
	{
		_globalHttpId = -1;
		if (!success)
		{
			_isLoadingGlobal = false;
			CSnapLogInstance.Publish("<color=#FF5100>Get Global Announcement Http Data Error!!!</color>");
			return;
		}
		_announcementGlobal.Clear();
		List<AnnouncementData> source = JsonConvert.DeserializeObject<List<AnnouncementData>>(content);
		_announcementGlobal = source.ToList();
		AddGlobalAnnouncement();
		_announcementAct.Sort((AnnouncementData p1, AnnouncementData p2) => p2.order.CompareTo(p1.order));
		_announcementSys.Sort((AnnouncementData p1, AnnouncementData p2) => p2.order.CompareTo(p1.order));
		_hasAnnouncement = _announcementAct.Count > 0 || _announcementSys.Count > 0;
		RefreshRedDot();
		Signals.Get<RefreshAnnouncementSignal>().Dispatch();
		_isLoadingGlobal = false;
	}

	private void AddGlobalAnnouncement()
	{
		foreach (AnnouncementData item in _announcementGlobal)
		{
			if (item.announcementType == AnnouncementType.Activity || item.announcementType == AnnouncementType.LoginActivity)
			{
				_announcementAct.Add(item);
			}
			if (item.announcementType == AnnouncementType.System || item.announcementType == AnnouncementType.LoginSystem)
			{
				_announcementSys.Add(item);
			}
		}
	}

	private void OnGetAnnouncement(bool success, string content)
	{
		_httpId = -1;
		if (!success)
		{
			CSnapLogInstance.Publish("<color=#FF5100>Get Announcement Http Data Error!!!</color>");
			_isLoading = false;
			return;
		}
		ReleaseAnnouncement();
		List<AnnouncementData> source = JsonConvert.DeserializeObject<List<AnnouncementData>>(content);
		_announcementAct = source.Where((AnnouncementData a) => a.announcementType == AnnouncementType.Activity || a.announcementType == AnnouncementType.LoginActivity).ToList();
		_announcementSys = source.Where((AnnouncementData a) => a.announcementType == AnnouncementType.System || a.announcementType == AnnouncementType.LoginSystem).ToList();
		AddGlobalAnnouncement();
		_announcementAct.Sort((AnnouncementData p1, AnnouncementData p2) => p2.order.CompareTo(p1.order));
		_announcementSys.Sort((AnnouncementData p1, AnnouncementData p2) => p2.order.CompareTo(p1.order));
		_hasAnnouncement = _announcementAct.Count > 0 || _announcementSys.Count > 0;
		RefreshRedDot();
		_isLoading = false;
		Signals.Get<RefreshAnnouncementSignal>().Dispatch();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 2)
		{
			foreach (AnnouncementData announcementSy in _announcementSys)
			{
				if (announcementSy.order == 0 && !IsRead(announcementSy) && announcementSy.announcementType == AnnouncementType.System)
				{
					if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AnnouncementPanelController"))
					{
						CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("AnnouncementPanelController");
					}
					return;
				}
			}
			{
				foreach (AnnouncementData item in _announcementAct)
				{
					if (item.order == 0 && !IsRead(item) && item.announcementType == AnnouncementType.Activity)
					{
						if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AnnouncementPanelController"))
						{
							CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("AnnouncementPanelController");
						}
						break;
					}
				}
				return;
			}
		}
		foreach (AnnouncementData announcementSy2 in _announcementSys)
		{
			if (announcementSy2.order == 0 && !IsRead(announcementSy2))
			{
				ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandAnnouncement>(), CommandConst.CommandPriority.Announcement);
				return;
			}
		}
		foreach (AnnouncementData item2 in _announcementAct)
		{
			if (item2.order == 0 && !IsRead(item2))
			{
				ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandAnnouncement>(), CommandConst.CommandPriority.Announcement);
				break;
			}
		}
	}

	private void ReleaseAnnouncement()
	{
		_announcementAct.Clear();
		_announcementSys.Clear();
		_dcDownloadTexture.Clear();
		_dcDownloadingTexture.Clear();
		_hasAnnouncement = false;
	}

	private void ReleaseTexture()
	{
		foreach (Texture2D value in _dcDownloadTexture.Values)
		{
			UnityEngine.Object.Destroy(value);
		}
		_dcDownloadTexture.Clear();
		foreach (int value2 in _dcDownloadingTexture.Values)
		{
			NetManager.Instance.StopHttpGet(value2);
		}
		_dcDownloadingTexture.Clear();
	}

	private bool InOpenTime(AnnouncementData data)
	{
		if (data.duration_start_time <= 0 && data.duration_end_time <= 0)
		{
			return true;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (data.duration_start_time <= 0)
		{
			return serverTimeStampMs <= data.duration_end_time;
		}
		if (data.duration_end_time <= 0)
		{
			return serverTimeStampMs >= data.duration_start_time;
		}
		if (serverTimeStampMs <= data.duration_end_time)
		{
			return serverTimeStampMs > data.duration_start_time;
		}
		return false;
	}

	public void GetGlobalAnnouncement()
	{
		if (!_isLoadingGlobal)
		{
			_isLoadingGlobal = true;
			if (Debug.isDebugBuild)
			{
				_globalHttpId = NetManager.Instance.HttpGet(RuntimeSetting<GameSetting>.inst.debugGlobalAnnUrl, OnGetGlobalAnnouncement, 5000);
			}
			else
			{
				_globalHttpId = NetManager.Instance.HttpGet(RuntimeSetting<GameSetting>.inst.releaseGlobalAnnUrl, OnGetGlobalAnnouncement, 5000);
			}
		}
	}

	public void SetUrl(string url)
	{
		_announcementUrl = url;
		GetAnnouncement();
	}

	public void GetAnnouncement()
	{
		if (!_isLoading)
		{
			_isLoading = true;
			_httpId = NetManager.Instance.HttpGet(_announcementUrl, OnGetAnnouncement, 5000);
		}
	}

	public void RefreshAnnouncement()
	{
		if (ModelLogin.IsFirstIn)
		{
			ModelLogin.IsFirstIn = false;
		}
		else
		{
			SetUrl(ModelFacade4All.GetModel<ModelLogin>().AnnoUrl);
		}
	}

	public List<AnnouncementData> GetActAnno()
	{
		_lstCachedActAnno.Clear();
		for (int i = 0; i < _announcementAct.Count; i++)
		{
			AnnouncementData announcementData = _announcementAct.get_Item(i);
			if (announcementData.language == RuntimeSetting<LocalizationSetting>.inst.languageSelectType && InOpenTime(announcementData))
			{
				if (ModelLogin.IsLogined)
				{
					_lstCachedActAnno.Add(announcementData);
				}
				else if (announcementData.announcementType == AnnouncementType.Activity)
				{
					_lstCachedActAnno.Add(announcementData);
				}
			}
		}
		return _lstCachedActAnno;
	}

	public List<AnnouncementData> GetSysAnno()
	{
		_lstCachedSysAnno.Clear();
		for (int i = 0; i < _announcementSys.Count; i++)
		{
			AnnouncementData announcementData = _announcementSys.get_Item(i);
			if (announcementData.language == RuntimeSetting<LocalizationSetting>.inst.languageSelectType && InOpenTime(announcementData))
			{
				if (ModelLogin.IsLogined)
				{
					_lstCachedSysAnno.Add(announcementData);
				}
				else if (announcementData.announcementType == AnnouncementType.System)
				{
					_lstCachedSysAnno.Add(announcementData);
				}
			}
		}
		return _lstCachedSysAnno;
	}

	public Texture2D GetLoadedTextureByUrl(string url)
	{
		if (_dcDownloadTexture.TryGetValue(url, out var value))
		{
			return value;
		}
		return null;
	}

	public void GetTextureByUrl(string url)
	{
		if (_dcDownloadTexture.TryGetValue(url, out var _))
		{
			Signals.Get<RefreshAnnouncementTextureSignal>().Dispatch(url, arg2: true);
		}
		else
		{
			if (_dcDownloadingTexture.ContainsKey(url))
			{
				return;
			}
			int value2 = NetManager.Instance.HttpGetProto(url, (bool success, byte[] bytes) =>
			{
				_dcDownloadingTexture.Remove(url);
				if (!success)
				{
					Signals.Get<RefreshAnnouncementTextureSignal>().Dispatch(url, success);
					return;
				}
				try
				{
					Texture2D texture2D;
					if (url.EndsWith(".bytes"))
					{
						PopImageData popImageData = new PopImageData();
						popImageData.Read(bytes);
						texture2D = new Texture2D(popImageData.header.width, popImageData.header.height, popImageData.header.textureFormat, popImageData.header.IsMipMap);
						texture2D.SetPixelData(popImageData.rawDatas, 0);
						texture2D.Apply(popImageData.header.IsMipMap, makeNoLongerReadable: false);
					}
					else
					{
						texture2D = new Texture2D(2, 2);
						if (!texture2D.LoadImage(bytes))
						{
							throw new Exception("Failed to load standard image format");
						}
					}
					Debug.Log($"Loaded texture: {texture2D.width}x{texture2D.height}, format: {texture2D.format}");
					texture2D.name = "GetTextureByUrl" + url;
					_dcDownloadTexture.Add(url, texture2D);
					Signals.Get<RefreshAnnouncementTextureSignal>().Dispatch(url, arg2: true);
				}
				catch (Exception ex)
				{
					Debug.LogError("Failed to load image from bytes! Exception:" + ex.Message);
					Signals.Get<RefreshAnnouncementTextureSignal>().Dispatch(url, success);
				}
			}, 5000);
			_dcDownloadingTexture.Add(url, value2);
		}
	}

	public bool IsRead(AnnouncementData itemData)
	{
		return PlayerPrefs.HasKey(GenerateKey(itemData));
	}

	public void MarkAsRead(AnnouncementData itemData)
	{
		string key = GenerateKey(itemData);
		if (!PlayerPrefs.HasKey(key))
		{
			PlayerPrefs.SetInt(key, 1);
			AnnouncementType announcementType = itemData.announcementType;
			if (announcementType == AnnouncementType.Activity || announcementType == AnnouncementType.LoginActivity)
			{
				ActRedDotNum--;
			}
			else
			{
				SysRedDotNum--;
			}
			PlayerPrefs.Save();
		}
	}

	public void RefreshRedDot()
	{
		_sysRedDotNum = 0;
		_actRedDotNum = 0;
		for (int i = 0; i < _announcementSys.Count; i++)
		{
			AnnouncementData announcementData = _announcementSys.get_Item(i);
			if (!IsRead(announcementData) && announcementData.language == RuntimeSetting<LocalizationSetting>.inst.languageSelectType && InOpenTime(announcementData))
			{
				if (ModelLogin.IsLogined)
				{
					_sysRedDotNum++;
				}
				else if (announcementData.announcementType == AnnouncementType.System)
				{
					_sysRedDotNum++;
				}
			}
		}
		for (int j = 0; j < _announcementAct.Count; j++)
		{
			AnnouncementData announcementData2 = _announcementAct.get_Item(j);
			if (!IsRead(announcementData2) && announcementData2.language == RuntimeSetting<LocalizationSetting>.inst.languageSelectType && InOpenTime(announcementData2))
			{
				if (ModelLogin.IsLogined)
				{
					_actRedDotNum++;
				}
				else if (announcementData2.announcementType == AnnouncementType.Activity)
				{
					_actRedDotNum++;
				}
			}
		}
		_curRedDotNum = _sysRedDotNum + _actRedDotNum;
		Signals.Get<RefreshAnnouncementRedDotSignal>().Dispatch();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAnnouncement);
	}

	private string GenerateKey(AnnouncementData itemData)
	{
		return string.Format("{0}_{1}_{2}", "READED_", itemData.name, itemData.time);
	}

	public int GetRedDotNum()
	{
		return _curRedDotNum;
	}
}
