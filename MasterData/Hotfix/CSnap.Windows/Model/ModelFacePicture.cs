#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Newtonsoft.Json;
using UnityEngine;

namespace Model;

public class ModelFacePicture : ModelBase
{
	private Dictionary<int, FacePictureInfo> _facePictureInfoDic = new Dictionary<int, FacePictureInfo>();

	private List<int> _facePicShowList = new List<int>();

	private string _facePictureUrl = string.Empty;

	private Dictionary<string, Texture2D> _dcDownloadTexture = new Dictionary<string, Texture2D>();

	private Dictionary<string, int> _dcDownloadingTexture = new Dictionary<string, int>();

	private Dictionary<string, List<Action<bool, Texture2D>>> _dcDownloadingCallback = new Dictionary<string, List<Action<bool, Texture2D>>>();

	private Dictionary<int, int> _facePictureStateDic = new Dictionary<int, int>();

	protected override void Ctor()
	{
	}

	protected override void Dtor()
	{
		ReleaseTexture();
	}

	protected override void OnReset()
	{
		_facePictureInfoDic.Clear();
		_dcDownloadingCallback.Clear();
	}

	public bool CheckPopShow(FacePictureInfo data)
	{
		if (!LoadFacePictureFuncState())
		{
			return false;
		}
		if (data.Frequency > 0 && LoadFacePictureState(data.Id) >= data.Frequency)
		{
			return false;
		}
		if (data.Level > 0 && ModelFacade4All.GetModel<ModelPlayer>().UserData.Level < data.Level)
		{
			return false;
		}
		if (data.EndTime != 0L && Util.GetServerTimeStampMs() > data.EndTime)
		{
			return false;
		}
		return true;
	}

	public FacePictureInfo GetFacePicUI(int id)
	{
		if (_facePictureInfoDic.ContainsKey(id))
		{
			return _facePictureInfoDic.get_Item(id);
		}
		return new FacePictureInfo();
	}

	public void LookFacePictureInfo(FacePictureInfo info)
	{
	}

	public void SetUrl(string url)
	{
		_facePictureUrl = url;
	}

	public void GetHttp()
	{
		if (LoadFacePictureFuncState())
		{
			_facePicShowList.Clear();
			_facePictureInfoDic.Clear();
			if (!string.IsNullOrEmpty(_facePictureUrl))
			{
				NetManager.Instance.HttpGet(_facePictureUrl, OnGetInfo, 10);
			}
		}
	}

	private void OnGetInfo(bool success, string content)
	{
		if (!success)
		{
			CSnapLogInstance.Publish("<color=#FF5100>Get FacePicture Http Data!!!</color>");
			return;
		}
		List<FacePictureInfo> list = JsonConvert.DeserializeObject<List<FacePictureInfo>>(content);
		if (list == null)
		{
			return;
		}
		foreach (FacePictureInfo item in list)
		{
			_facePictureInfoDic.set_Item(item.Id, item);
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		foreach (KeyValuePair<int, FacePictureInfo> item2 in _facePictureInfoDic)
		{
			if (item2.Value.StartTime <= 0 || serverTimeStampMs < item2.Value.StartTime || item2.Value.EndTime <= 0 || serverTimeStampMs > item2.Value.EndTime)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(item2.Value.WhiteList))
			{
				uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
				if (!item2.Value.WhiteList.Contains(userId.ToString()))
				{
					continue;
				}
			}
			_facePicShowList.Add(item2.Key);
			GetTextureByUrl(item2.Value.Image);
		}
		_facePicShowList.Sort(FacePicSort);
		if (_facePicShowList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _facePicShowList.Count; i++)
		{
			FacePictureInfo data = _facePictureInfoDic.get_Item(_facePicShowList.get_Item(i));
			if (ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.FacePicture, _facePicShowList.get_Item(i)))
			{
				ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandFacePicture>().Init(data), CommandConst.CommandPriority.FacePicture);
			}
		}
	}

	public void GetTextureByUrl(string url, Action<bool, Texture2D> callback = null)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		if (callback != null)
		{
			if (_dcDownloadTexture.TryGetValue(url, out var value))
			{
				callback(arg1: true, value);
				return;
			}
			if (!_dcDownloadingCallback.ContainsKey(url))
			{
				_dcDownloadingCallback.Add(url, new List<Action<bool, Texture2D>>());
			}
			_dcDownloadingCallback.get_Item(url).Add(callback);
		}
		if (_dcDownloadingTexture.ContainsKey(url))
		{
			return;
		}
		int value2 = NetManager.Instance.HttpGetProto(url, (bool success, byte[] bytes) =>
		{
			_dcDownloadingTexture.Remove(url);
			List<Action<bool, Texture2D>> list = ((!_dcDownloadingCallback.ContainsKey(url)) ? new List<Action<bool, Texture2D>>() : _dcDownloadingCallback.get_Item(url));
			_dcDownloadingCallback.set_Item(url, new List<Action<bool, Texture2D>>());
			if (!success)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list.get_Item(i)?.Invoke(success, null);
				}
				return;
			}
			try
			{
				Texture2D texture2D;
				if (url.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
				{
					texture2D = new Texture2D(2, 2);
					if (!texture2D.LoadImage(bytes))
					{
						CSnapLogInstance.Error("Failed to load image from bytes!");
						for (int j = 0; j < list.Count; j++)
						{
							list.get_Item(j)?.Invoke(arg1: false, null);
						}
					}
				}
				else
				{
					PopImageData popImageData = new PopImageData();
					popImageData.Read(bytes);
					texture2D = new Texture2D(popImageData.header.width, popImageData.header.height, popImageData.header.textureFormat, popImageData.header.IsMipMap);
					texture2D.SetPixelData(popImageData.rawDatas, 0);
					texture2D.Apply(popImageData.header.IsMipMap, makeNoLongerReadable: false);
					texture2D.name = "GetTextureByUrl---" + url;
				}
				_dcDownloadTexture.set_Item(url, texture2D);
				for (int k = 0; k < list.Count; k++)
				{
					list.get_Item(k)?.Invoke(success, texture2D);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load image from bytes!" + ex);
				for (int l = 0; l < list.Count; l++)
				{
					list.get_Item(l)?.Invoke(arg1: false, null);
				}
			}
		}, 5000);
		_dcDownloadingTexture.Add(url, value2);
	}

	private int FacePicSort(int a, int b)
	{
		FacePictureInfo facePictureInfo = _facePictureInfoDic.get_Item(a);
		FacePictureInfo facePictureInfo2 = _facePictureInfoDic.get_Item(b);
		if (facePictureInfo.Order != facePictureInfo2.Order)
		{
			return facePictureInfo2.Order - facePictureInfo.Order;
		}
		return facePictureInfo2.Id - facePictureInfo.Id;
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

	public void SaveFacePictureFuncState(bool isOpen)
	{
		if (isOpen)
		{
			PlayerPrefsManager.SetInt("FacePictureFuncTodayState1", 0);
			return;
		}
		long nextServerRefreshUtc = Util.GetNextServerRefreshUtc(-1L);
		PlayerPrefsManager.SetInt("FacePictureFuncTodayState1", (int)nextServerRefreshUtc);
	}

	private bool LoadFacePictureFuncState()
	{
		int num = PlayerPrefsManager.GetInt("FacePictureFuncTodayState1", 0);
		if (num <= 0)
		{
			return true;
		}
		return Util.GetServerTimeStamp() > num;
	}

	public void CheckClearALLFacePictureState()
	{
		if (!PlayerPrefsManager.IsTodayNoTips("FacePictureShowInfoToday"))
		{
			PlayerPrefsManager.SetString("FacePictureShowInfo1", string.Empty);
			PlayerPrefsManager.SetTodayNoTips("FacePictureShowInfoToday");
		}
	}

	public void SaveFacePictureState(int id)
	{
		if (!_facePictureStateDic.ContainsKey(id))
		{
			_facePictureStateDic.Add(id, 0);
		}
		_facePictureStateDic.get_Item(id)++;
		string value = SerializeDictionary(_facePictureStateDic);
		PlayerPrefsManager.SetString("FacePictureShowInfo1", value);
	}

	private int LoadFacePictureState(int id)
	{
		CheckClearALLFacePictureState();
		if (_facePictureStateDic.Count == 0)
		{
			string text = PlayerPrefsManager.GetString("FacePictureShowInfo1", string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			_facePictureStateDic = JsonToDictionary(text);
		}
		if (_facePictureStateDic.ContainsKey(id))
		{
			return _facePictureStateDic.get_Item(id);
		}
		return 0;
	}

	private string SerializeDictionary(Dictionary<int, int> dict)
	{
		return JsonConvert.SerializeObject(dict);
	}

	private Dictionary<int, int> JsonToDictionary(string json)
	{
		if (json == null)
		{
			return new Dictionary<int, int>();
		}
		return JsonConvert.DeserializeObject<Dictionary<int, int>>(json);
	}
}
