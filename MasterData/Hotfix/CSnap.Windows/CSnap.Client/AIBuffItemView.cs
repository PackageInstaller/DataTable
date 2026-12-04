#define LOG_PUBLISH
using System;
using CSnap.Core;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class AIBuffItemView : MonoBehaviour
{
	public MonoAIBuffItemView Data;

	private Action<IUserAsset, object> _afterLoadSpriteAction;

	private string _iconPath = string.Empty;

	private IUserAsset _userAsset;

	public void Init()
	{
		Data = GetComponent<MonoAIBuffItemView>();
		if (Data == null)
		{
			Log.Error("[AI][Monster]AIBuffItemView没有MonoData");
		}
		_afterLoadSpriteAction = AfterLoadSpriteAction;
	}

	public void SetIcon(Sprite sprite)
	{
		if ((bool)Data && sprite != null)
		{
			Data.imgicon.sprite = sprite;
		}
	}

	public void SetIcon(string iconPath)
	{
		if (_userAsset != null)
		{
			_userAsset.Release();
		}
		_iconPath = iconPath;
		_userAsset = AssetFacade4Battle.LoadAssetAsync<Sprite>(iconPath, _afterLoadSpriteAction, iconPath);
	}

	public void AfterLoadSpriteAction(IUserAsset userAsset, object param)
	{
		if (userAsset != null && param is string text && text.Equals(_iconPath))
		{
			SetIcon(userAsset.GetAssetObject<Sprite>());
		}
	}
}
