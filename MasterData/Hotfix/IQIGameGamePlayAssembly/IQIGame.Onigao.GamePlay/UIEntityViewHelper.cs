using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEntityViewHelper : IReusableClass
{
	private string assetPath;

	private Action<UIEntityView> callSuccessLoaded;

	private Color rawImageColor = Color.white;

	[ClassPoolCheckIgnore]
	private int _loadVersion;

	public UIEntityView entity { get; private set; }

	private bool isLoaded
	{
		get
		{
			if (entity != null)
			{
				return entity.isLoaded;
			}
			return false;
		}
	}

	public uint MaxStore => 3u;

	public UIEntityViewHelper Sync(Action<UIEntityView> funcSuccessLoaded)
	{
		callSuccessLoaded = funcSuccessLoaded;
		return this;
	}

	public void ShowModel(string assetPath, GameObject gobjParent)
	{
		ShowModel(assetPath, gobjParent.transform);
	}

	public void ShowModel(string assetPath, Transform parent)
	{
		LoadModelAsync(assetPath, parent).Forget();
	}

	public UniTask ShowModelAsync(string assetPath, Transform parent)
	{
		return LoadModelAsync(assetPath, parent);
	}

	private async UniTask LoadModelAsync(string assetPath, Transform parent)
	{
		if (parent == null)
		{
			return;
		}
		if (this.assetPath == assetPath && isLoaded)
		{
			callSuccessLoaded?.Invoke(entity);
			return;
		}
		HideModel();
		int startVersion = _loadVersion;
		this.assetPath = assetPath;
		UIEntityView loadedEntity = (UIEntityView)ManagerCenter.Entity.Get(assetPath, 7);
		int loadedEntityId = loadedEntity.Id;
		entity = loadedEntity;
		EntityLoadState entityLoadState = await loadedEntity.Load();
		if (entity != loadedEntity || loadedEntity.Id != loadedEntityId || startVersion != _loadVersion)
		{
			return;
		}
		if (entityLoadState == EntityLoadState.Error)
		{
			LogGame.LogError($"UIEntityViewHelper LoadModelAsync 加载失败,assetPath = {assetPath} , type = {loadedEntity.GetType()} , state = {entityLoadState}");
			return;
		}
		if (parent == null)
		{
			HideModel();
			return;
		}
		loadedEntity.transform.SetParent(parent, worldPositionStays: false);
		if (entity != loadedEntity || loadedEntity.Id != loadedEntityId || startVersion != _loadVersion)
		{
			return;
		}
		callSuccessLoaded?.Invoke(loadedEntity);
		if (entity == loadedEntity && loadedEntity.Id == loadedEntityId && startVersion == _loadVersion && loadedEntity.rawImage != null)
		{
			for (int i = 0; i < loadedEntity.rawImage.Length; i++)
			{
				loadedEntity.rawImage[i].color = rawImageColor;
			}
		}
	}

	private void HideModel()
	{
		_loadVersion++;
		UIEntityView uIEntityView = entity;
		assetPath = null;
		entity = null;
		if (uIEntityView != null)
		{
			ManagerCenter.Entity.HideEntity(uIEntityView);
		}
	}

	public void Clear()
	{
		callSuccessLoaded = null;
		HideModel();
	}

	public void SetRawImageColor(Color color)
	{
		rawImageColor = color;
		if (isLoaded && entity.rawImage != null)
		{
			for (int i = 0; i < entity.rawImage.Length; i++)
			{
				entity.rawImage[i].color = color;
			}
		}
	}

	public void OnReset()
	{
		Clear();
		rawImageColor = Color.white;
	}

	public void Put2Pool()
	{
		ClassPool.PutAutoType(this);
	}

	public static UIEntityViewHelper NewFromPool()
	{
		return ClassPool<UIEntityViewHelper>.Get();
	}
}
