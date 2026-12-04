#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using Newtonsoft.Json;
using UnityEngine;

namespace Model;

public class ModelCarouselPicture : ModelBase
{
	private enum LocalCarousel
	{
		Shop = -1
	}

	private string _url = string.Empty;

	private Dictionary<int, CarouselPictureInfo> _info = new Dictionary<int, CarouselPictureInfo>();

	private Dictionary<string, Texture2D> _dcDownloadTexture = new Dictionary<string, Texture2D>();

	private Dictionary<string, int> _dcDownloadingTexture = new Dictionary<string, int>();

	private Dictionary<string, List<Action<bool, Texture2D>>> _dcDownloadingCallback = new Dictionary<string, List<Action<bool, Texture2D>>>();

	protected override void Dtor()
	{
		base.Dtor();
		_info.Clear();
		_dcDownloadingCallback.Clear();
	}

	protected override void OnReset()
	{
	}

	public void RefreshData()
	{
		SetUrl(ModelFacade4All.GetModel<ModelLogin>().CarouseImageUrl);
	}

	public void SetUrl(string url)
	{
		_url = url;
		GetHttp();
	}

	public void GetHttp()
	{
		_info.Clear();
		CarouselPictureInfo localInfo = GetLocalInfo();
		_info.set_Item(localInfo.Id, localInfo);
		Signals.Get<CarouselPictureUpdateSignal>().Dispatch();
		if (!string.IsNullOrEmpty(_url))
		{
			NetManager.Instance.HttpGet(_url, OnGetInfo, 10);
		}
	}

	private void OnGetInfo(bool success, string content)
	{
		if (success)
		{
			_info.Clear();
			List<CarouselPictureInfo> list = JsonConvert.DeserializeObject<List<CarouselPictureInfo>>(content);
			for (int i = 0; i < list.Count; i++)
			{
				_info.set_Item(list.get_Item(i).Id, list.get_Item(i));
			}
			CarouselPictureInfo localInfo = GetLocalInfo();
			_info.set_Item(localInfo.Id, localInfo);
			Signals.Get<CarouselPictureUpdateSignal>().Dispatch();
		}
	}

	public ulong GetLocalTitle(int id)
	{
		_ = -1;
		return 5001uL;
	}

	private CarouselPictureInfo GetLocalInfo()
	{
		return new CarouselPictureInfo
		{
			Id = -1,
			Order = -2,
			StartTime = 0L,
			EndTime = 0L,
			JumpType = 1100,
			JumpId = 0.ToString(),
			Image = "Assets/GameRes/UI/Lobby/Image/Image512/Lobby/Img_Main_Shop_Banner_01.png",
			Tag = new List<int>(),
			Content = new Dictionary<string, string>()
		};
	}

	private int InfoSort(int a, int b)
	{
		CarouselPictureInfo info = GetInfo(a);
		CarouselPictureInfo info2 = GetInfo(b);
		int num = (info.Tag.Contains(2) ? 1 : 0);
		int num2 = (info2.Tag.Contains(2) ? 1 : 0);
		if (num != num2)
		{
			return num2 - num;
		}
		if (info.Order != info2.Order)
		{
			return info2.Order - info.Order;
		}
		if (a != b)
		{
			return b - a;
		}
		return 0;
	}

	public CarouselPictureInfo GetInfo(int id)
	{
		if (_info.ContainsKey(id))
		{
			return _info.get_Item(id);
		}
		return null;
	}

	public List<int> GetInfoList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CarouselPictureInfo> item in _info)
		{
			if (CheckTextureLegal(item.Value.Id))
			{
				list.Add(item.Key);
				if (item.Value.Id > 0)
				{
					GetTextureByUrl(item.Value.Image);
				}
			}
		}
		list.Sort(InfoSort);
		return list;
	}

	public string GetContent(int id)
	{
		CarouselPictureInfo info = GetInfo(id);
		if (info.Content == null)
		{
			return string.Empty;
		}
		if (info.Content.ContainsKey(RuntimeSetting<LocalizationSetting>.inst.languageSelectType))
		{
			return info.Content.get_Item(RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
		}
		if (info.Content.ContainsKey(RuntimeSetting<LocalizationSetting>.inst.languageType))
		{
			return info.Content.get_Item(RuntimeSetting<LocalizationSetting>.inst.languageType);
		}
		return string.Empty;
	}

	public CarouselPictureTagState GetShowTag(int id)
	{
		CarouselPictureInfo info = GetInfo(id);
		if (info.Tag.Contains(1) && info.JumpType == 10009 && int.TryParse(info.JumpId, out var result) && ModelFacade4Lobby.GetModel<ModelActivity>().GetActivityNewDot(result) > 0)
		{
			return CarouselPictureTagState.New;
		}
		if (info.Tag.Contains(2))
		{
			return CarouselPictureTagState.Hot;
		}
		return CarouselPictureTagState.None;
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
				CSnapLogInstance.Error("Failed to load image from bytes!" + ex);
				for (int l = 0; l < list.Count; l++)
				{
					list.get_Item(l)?.Invoke(arg1: false, null);
				}
			}
		}, 30);
		_dcDownloadingTexture.Add(url, value2);
	}

	public bool CheckTextureLegal(int id)
	{
		CarouselPictureInfo info = GetInfo(id);
		if (info == null)
		{
			return false;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (info.StartTime > 0 && serverTimeStampMs < info.StartTime)
		{
			return false;
		}
		if (info.EndTime > 0 && serverTimeStampMs > info.EndTime)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(info.WhiteList))
		{
			uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
			if (!info.WhiteList.Contains(userId.ToString()))
			{
				return false;
			}
		}
		if (info.JumpType == 10014)
		{
			ModelMail model = ModelFacade4Lobby.GetModel<ModelMail>();
			if (model == null)
			{
				return false;
			}
			List<QuestionnaireData> quesDataList = CollectionPool<List<QuestionnaireData>, QuestionnaireData>.Get();
			model.GetQuesDataList(ref quesDataList);
			bool flag = false;
			for (int i = 0; i < quesDataList.Count; i++)
			{
				if (quesDataList.get_Item(i).carouselId == id)
				{
					flag = true;
					break;
				}
			}
			CollectionPool<List<QuestionnaireData>, QuestionnaireData>.Release(quesDataList);
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}
