using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public abstract class Res : SimpleRC, IRes, IRefCounter, IEnumeratorTask, IReusableClass, IAsyncTask
{
	protected string _assetName;

	private ResState _resState;

	protected UnityEngine.Object _asset;

	public string AssetName
	{
		get
		{
			return _assetName;
		}
		protected set
		{
			_assetName = value;
		}
	}

	public ResState State
	{
		get
		{
			return _resState;
		}
		protected set
		{
			_resState = value;
			if (State == ResState.Ready)
			{
				NotifyResEvent(result: true);
				if (RefCount <= 0)
				{
					ResManager.NotifyResManagerClear();
				}
			}
		}
	}

	public abstract ResType ResType { get; }

	public virtual UnityEngine.Object Asset
	{
		get
		{
			return _asset;
		}
		protected set
		{
			_asset = value;
		}
	}

	public float Progress => State switch
	{
		ResState.Loading => CalculateProgress(), 
		ResState.Ready => 1f, 
		_ => 0f, 
	};

	public virtual uint MaxStore => 30u;

	private event Action<bool, IAsyncTask> _resListener;

	protected virtual float CalculateProgress()
	{
		return 0f;
	}

	protected Res(string assetName)
	{
		AssetName = assetName;
	}

	public Res()
	{
	}

	protected bool CheckLoadAble()
	{
		return State == ResState.Waiting;
	}

	protected void WarnCancelSyncLoad()
	{
	}

	public virtual IEnumerator DoIEnumeratorTask(Action finishCallback)
	{
		finishCallback();
		yield break;
	}

	public virtual List<IRes> GetAndRetainDependResList()
	{
		return null;
	}

	public virtual void InitAssetType(Type resType)
	{
	}

	public virtual bool Load()
	{
		return false;
	}

	public virtual void LoadAsync()
	{
	}

	private void NotifyResEvent(bool result)
	{
		if (_resListener != null)
		{
			Action<bool, IAsyncTask> action = _resListener;
			_resListener = null;
			action(result, this);
		}
	}

	protected void OnResLoadFaild()
	{
		State = ResState.Waiting;
		NotifyResEvent(result: false);
		if (RefCount <= 0)
		{
			ResManager.NotifyResManagerClear();
		}
	}

	public bool ReleaseRes()
	{
		if (State == ResState.Loading)
		{
			return false;
		}
		OnReleaseRes();
		_resListener = null;
		return true;
	}

	protected virtual void OnReleaseRes()
	{
		if (Asset != null)
		{
			if (!(Asset is GameObject))
			{
				Resources.UnloadAsset(Asset);
			}
			Asset = null;
		}
		State = ResState.Waiting;
	}

	protected override void OnZeroRef()
	{
		if (State != ResState.Loading)
		{
			ReleaseRes();
		}
	}

	public void DoAsyncTask()
	{
		if (State == ResState.Ready)
		{
			NotifyResEvent(result: true);
		}
		else if (CheckLoadAble())
		{
			LoadAsync();
		}
	}

	public void RegisterAsyncTaskCallback(Action<bool, IAsyncTask> listener)
	{
		if (listener != null)
		{
			_resListener += listener;
		}
	}

	public void RemoveAsyncTaskCallback(Action<bool, IAsyncTask> listener)
	{
		if (listener != null && _resListener != null)
		{
			_resListener -= listener;
		}
	}

	public override string ToString()
	{
		return $"ResType:{ResType.ToString()}\t Name:{AssetName}\t State:{State}\t RefCount:{RefCount}";
	}

	public virtual void OnReset()
	{
		_assetName = null;
		State = ResState.Waiting;
		_resListener = null;
		_asset = null;
	}

	public abstract void Put2Pool();
}
