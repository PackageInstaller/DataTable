using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandInteractComponent : TComponent
{
	private HomeLandFurnitureEntity _homeLandFurnitureEntity;

	private int capacity = 1;

	private Dictionary<Vector2Int, int> _logicTriggerPosList = new Dictionary<Vector2Int, int>();

	private Dictionary<Vector2Int, Vector3> _realTriggerPosList = new Dictionary<Vector2Int, Vector3>();

	private readonly List<Vector3> _interactWorldPointBuffer = new List<Vector3>(4);

	public HomeLandInteractType interactType { get; private set; }

	public Vector2Int GetTriggerLogicPos()
	{
		if (!_homeLandFurnitureEntity.inScene)
		{
			return HomelandConstant.CantTriggerPos;
		}
		foreach (KeyValuePair<Vector2Int, int> logicTriggerPos in _logicTriggerPosList)
		{
			if (logicTriggerPos.Value == 0 && Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(_homeLandFurnitureEntity.Floor, logicTriggerPos.Key.x, logicTriggerPos.Key.y))
			{
				return logicTriggerPos.Key;
			}
		}
		return HomelandConstant.CantTriggerPos;
	}

	public Vector2Int GetTriggerLogicPosById(int npcId)
	{
		foreach (KeyValuePair<Vector2Int, int> logicTriggerPos in _logicTriggerPosList)
		{
			if (logicTriggerPos.Value == npcId)
			{
				return logicTriggerPos.Key;
			}
		}
		return HomelandConstant.CantTriggerPos;
	}

	public bool CanInteractPos(Vector2Int targetLogicPos, int npcId = 0)
	{
		foreach (KeyValuePair<Vector2Int, int> logicTriggerPos in _logicTriggerPosList)
		{
			if (logicTriggerPos.Key == targetLogicPos && (logicTriggerPos.Value == 0 || logicTriggerPos.Value == npcId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HaveTriggerPos(int npcId)
	{
		if (!_homeLandFurnitureEntity.inScene)
		{
			return false;
		}
		foreach (KeyValuePair<Vector2Int, int> logicTriggerPos in _logicTriggerPosList)
		{
			if ((logicTriggerPos.Value == 0 || logicTriggerPos.Value == npcId) && Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(_homeLandFurnitureEntity.Floor, logicTriggerPos.Key.x, logicTriggerPos.Key.y))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetRealTriggerPos(Vector2Int logicPos, out Vector3 realPos)
	{
		return _realTriggerPosList.TryGetValue(logicPos, out realPos);
	}

	public virtual bool Interact(HomeLandNpcEntity npc, Vector2Int triggerPos)
	{
		if (npc == null)
		{
			return false;
		}
		if (_logicTriggerPosList.TryGetValue(triggerPos, out var value) && (value == 0 || value == npc.id))
		{
			_logicTriggerPosList.set_Item(triggerPos, npc.id);
			return true;
		}
		return false;
	}

	public void ExitInteract(HomeLandNpcEntity npc)
	{
		foreach (KeyValuePair<Vector2Int, int> logicTriggerPos in _logicTriggerPosList)
		{
			if (logicTriggerPos.Value == npc.id)
			{
				_logicTriggerPosList.set_Item(logicTriggerPos.Key, 0);
				break;
			}
		}
	}

	public void RefreshInteractPoints()
	{
		_realTriggerPosList.Clear();
		_logicTriggerPosList.Clear();
		_interactWorldPointBuffer.Clear();
		if (_homeLandFurnitureEntity == null)
		{
			return;
		}
		_homeLandFurnitureEntity.PresentationEntity?.GetInteractWorldPoints(_interactWorldPointBuffer);
		for (int i = 0; i < _interactWorldPointBuffer.Count; i++)
		{
			Vector3 vector = _interactWorldPointBuffer.get_Item(i);
			Vector2Int vector2Int = HomeLandUtils.WorldToGrid(vector);
			if (!Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(_homeLandFurnitureEntity.Floor, vector2Int.x, vector2Int.y))
			{
				vector2Int = HomeLandUtils.FindNearestPoint(_homeLandFurnitureEntity.Floor, vector2Int);
			}
			if (!(vector2Int == HomelandConstant.CantTriggerPos) && _logicTriggerPosList.TryAdd(vector2Int, 0))
			{
				_realTriggerPosList.set_Item(vector2Int, vector);
			}
		}
	}

	protected override void OnDispose()
	{
		_homeLandFurnitureEntity = null;
		_logicTriggerPosList.Clear();
		_realTriggerPosList.Clear();
		_interactWorldPointBuffer.Clear();
	}

	public override void OnCreate(TEntity entity)
	{
		if (entity is HomeLandFurnitureEntity homeLandFurnitureEntity)
		{
			_homeLandFurnitureEntity = homeLandFurnitureEntity;
			interactType = HomeLandInteractType.Interaction;
		}
		else
		{
			LogGame.LogError("entity 不是 HomeLandFurnitureEntity");
		}
	}
}
