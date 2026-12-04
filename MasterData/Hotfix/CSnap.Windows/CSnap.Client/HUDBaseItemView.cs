using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HUDBaseItemView : AUIItemView
{
	[SerializeField]
	public CanvasGroup canvasGroup;

	private bool _isCanvasGroupValid;

	private bool _hasCheckedCanvasGroup;

	protected World OwnerWorld;

	protected bool IsCanvasGroupValid
	{
		get
		{
			if (!_hasCheckedCanvasGroup)
			{
				_isCanvasGroupValid = canvasGroup != null;
				_hasCheckedCanvasGroup = true;
			}
			return _isCanvasGroupValid;
		}
	}

	public bool bInit { get; private set; }

	public bool bActive { get; private set; } = true;

	public uint CacheOwnerEntityId { get; private set; }

	public Entity OwnerEntity
	{
		get
		{
			if (OwnerWorld == null || OwnerWorld.WorldState != EWorldState.Running)
			{
				return null;
			}
			if (CacheOwnerEntityId == 0)
			{
				return null;
			}
			Entity entity = OwnerWorld.GetEntity(CacheOwnerEntityId);
			if (entity == null)
			{
				return null;
			}
			return entity;
		}
	}

	protected EntityActor OwnerEntityActor
	{
		get
		{
			if (OwnerEntity == null)
			{
				return null;
			}
			return OwnerEntity.GetEntityActor<EntityActor>();
		}
	}

	protected PoolService PoolService => OwnerWorld?.GetService<IService>("NewPoolService") as PoolService;

	public virtual void OnCreate(uint ownerEntityId)
	{
		if (bInit)
		{
			Recycle();
		}
		OwnerWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		CacheOwnerEntityId = ownerEntityId;
		AddListeners();
		bInit = true;
	}

	public virtual void Recycle()
	{
		RemoveListeners();
		OwnerWorld = null;
		CacheOwnerEntityId = 0u;
		bInit = false;
	}

	public virtual void AddListeners()
	{
	}

	public virtual void RemoveListeners()
	{
	}

	public virtual void SetActive(bool bValue)
	{
		if (bActive != bValue)
		{
			if (IsCanvasGroupValid)
			{
				canvasGroup.alpha = (bValue ? 1 : 0);
			}
			bActive = bValue;
		}
	}

	public virtual void SetAlpha(float fValue)
	{
		if (IsCanvasGroupValid)
		{
			canvasGroup.alpha = fValue;
		}
	}

	public virtual float GetAlpha()
	{
		if (IsCanvasGroupValid)
		{
			return canvasGroup.alpha;
		}
		return 0f;
	}

	public virtual bool IsHudType(EHUDType eType)
	{
		return true;
	}

	public virtual void DoRefresh(float deltaTime)
	{
	}
}
