using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class NpcTailingEntityManager
{
	private List<TailingNpcEntity> _allTailingNpcEntityList;

	private TailingNpcEntity _targetTailingNpcEntity;

	private MiniGamePlayerAvatarEntity _playerAvatarEntity;

	private NpcTailingController _npcTailingController;

	public NpcTailingEntityManager(TailingMono tailingMono, NpcTailingController controller)
	{
		_npcTailingController = controller;
		_allTailingNpcEntityList = new List<TailingNpcEntity>();
		foreach (Transform item in tailingMono.transform.Find("NpcNode"))
		{
			TailingNpcEntity tailingNpcEntity = TailingNpcEntity.Create();
			tailingNpcEntity.Init(item.GetComponent<TailingNpcMono>());
			_allTailingNpcEntityList.Add(tailingNpcEntity);
			if (tailingNpcEntity.isTrackingTarget)
			{
				_targetTailingNpcEntity = tailingNpcEntity;
			}
		}
	}

	public void OnUpdate(float deltaTime)
	{
		foreach (TailingNpcEntity allTailingNpcEntity in _allTailingNpcEntityList)
		{
			allTailingNpcEntity.CheckEntityInSight(_playerAvatarEntity, deltaTime);
			allTailingNpcEntity.OnUpdate(deltaTime);
		}
		_npcTailingController.CheckNpcTailingAreaEvent(_targetTailingNpcEntity);
	}

	public void OnDispose()
	{
		foreach (TailingNpcEntity allTailingNpcEntity in _allTailingNpcEntityList)
		{
			ClassPool.PutAutoType(allTailingNpcEntity);
		}
		_allTailingNpcEntityList.Clear();
	}

	public void SetPlayerAvatarEntity(MiniGamePlayerAvatarEntity playerAvatarEntity)
	{
		_playerAvatarEntity = playerAvatarEntity;
	}

	public Vector3 GetTargetNpcForward()
	{
		if (_targetTailingNpcEntity == null)
		{
			return Vector3.zero;
		}
		return _playerAvatarEntity.unityPosOfData - _targetTailingNpcEntity.myTransform.position;
	}

	public void SetTargetTailingNpcWarn(bool isWarn)
	{
		if (_targetTailingNpcEntity != null && isWarn != _targetTailingNpcEntity.isWarning)
		{
			_targetTailingNpcEntity.SetWarnState(isWarn);
			if (_npcTailingController.checkBubbleIds.Count > 0)
			{
				_targetTailingNpcEntity.ShowBubble(_npcTailingController.checkBubbleIds.get_Item(Random.Range(0, _npcTailingController.checkBubbleIds.Count)));
			}
		}
	}

	public void Reset()
	{
		foreach (TailingNpcEntity allTailingNpcEntity in _allTailingNpcEntityList)
		{
			allTailingNpcEntity.ResetAll();
		}
	}

	public void ReStart(int savePath)
	{
		foreach (TailingNpcEntity allTailingNpcEntity in _allTailingNpcEntityList)
		{
			if (allTailingNpcEntity.isTrackingTarget)
			{
				allTailingNpcEntity.ReStart(savePath);
			}
			else
			{
				allTailingNpcEntity.ReStart();
			}
		}
	}
}
