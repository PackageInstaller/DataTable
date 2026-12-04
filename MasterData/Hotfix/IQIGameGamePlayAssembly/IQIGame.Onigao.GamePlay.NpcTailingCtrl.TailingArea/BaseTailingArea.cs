using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public abstract class BaseTailingArea : IReusableClass
{
	private static readonly Queue<Vector2> _vector2Pool = new Queue<Vector2>();

	private const int MAX_POOL_SIZE = 30;

	public TailingAreaType areaType;

	public Rect areaRect;

	public Vector3 myPos;

	protected List<TEntity> _entitysInArea;

	public uint MaxStore { get; }

	private static Vector2 GetVector2FromPool(float x, float y)
	{
		if (_vector2Pool.Count > 0)
		{
			Vector2 result = _vector2Pool.Dequeue();
			result.x = x;
			result.y = y;
			return result;
		}
		return new Vector2(x, y);
	}

	private static void ReturnVector2ToPool(Vector2 vector)
	{
		if (_vector2Pool.Count < 30)
		{
			_vector2Pool.Enqueue(vector);
		}
	}

	private static Vector2 GetEntityCheckPos(TEntity entity)
	{
		if (entity is TailingNpcEntity tailingNpcEntity)
		{
			return GetVector2FromPool(tailingNpcEntity.myTransform.position.x, tailingNpcEntity.myTransform.position.z);
		}
		if (entity is MiniGamePlayerAvatarEntity miniGamePlayerAvatarEntity)
		{
			return GetVector2FromPool(miniGamePlayerAvatarEntity.unityPosOfData.x, miniGamePlayerAvatarEntity.unityPosOfData.z);
		}
		return Vector2.zero;
	}

	public void CheckArea(TEntity entity)
	{
		Vector2 entityCheckPos = GetEntityCheckPos(entity);
		bool flag = false;
		if (entityCheckPos != Vector2.zero)
		{
			flag = areaRect.Contains(entityCheckPos);
			if (entityCheckPos != Vector2.zero)
			{
				ReturnVector2ToPool(entityCheckPos);
			}
		}
		if (_entitysInArea.Contains(entity))
		{
			if (!flag)
			{
				_entitysInArea.Remove(entity);
				OnExitArea(entity);
			}
		}
		else if (flag)
		{
			_entitysInArea.Add(entity);
			OnEnterArea(entity);
		}
	}

	public void OnReset()
	{
		areaRect = Rect.zero;
		_entitysInArea.Clear();
		_entitysInArea = null;
		myPos = Vector3.zero;
		OnDispose();
	}

	public virtual void Init(TailingAreaMono tailingAreaMono)
	{
		_entitysInArea = new List<TEntity>();
		areaRect = new Rect(Vector2.zero, tailingAreaMono.size);
		areaRect.center = new Vector2(tailingAreaMono.transform.position.x, tailingAreaMono.transform.position.z);
		myPos = tailingAreaMono.transform.position;
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public virtual void Restart()
	{
	}

	protected abstract void OnEnterArea(TEntity entity);

	protected abstract void OnExitArea(TEntity entity);

	protected abstract void OnDispose();
}
