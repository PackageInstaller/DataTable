using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class CinemachineMixerHelper : MonoBehaviour
{
	public enum KiboArenaRoll
	{
		MyCharacter,
		EnemyCharacter,
		MyFirstKibo,
		EnemyFirstKibo
	}

	[Serializable]
	public class BodyTypeExceptions
	{
		public int configId;

		public int bodyType;
	}

	public KiboArenaRoll cameraRoll;

	public CinemachineMixingCamera mixingCamera;

	public BodyTypeExceptions[] exceptions;

	public Transform slogen;

	public Vector3[] slogenPositions;

	public Vector3[] slogenRotations;

	private void Start()
	{
		SetWeight();
	}

	private void SetWeight()
	{
		EntityHandle entityHandle = null;
		ulong value = 0uL;
		switch (cameraRoll)
		{
		case KiboArenaRoll.MyCharacter:
			entityHandle = AzurWorld.KiboDuelArenaMgr.GetMyPlayerControllingEntity();
			break;
		case KiboArenaRoll.EnemyCharacter:
			entityHandle = AzurWorld.KiboDuelArenaMgr.GetEnemyPlayerControllingEntity();
			break;
		case KiboArenaRoll.MyFirstKibo:
			StoreManager.GetStore<KiboArenaStore>().firstPickInfo.TryGetValue((int)AzurWorld.playerMgr.myPlayerId, out value);
			if (value != 0L)
			{
				entityHandle = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value);
			}
			break;
		case KiboArenaRoll.EnemyFirstKibo:
		{
			Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
			int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
			firstPickInfo.TryGetValue(enemyId, out value);
			if (value != 0L)
			{
				entityHandle = AzurWorld.KiboDuelArenaMgr.GetKiboBySourcePetGuid(value);
			}
			break;
		}
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return;
		}
		int configId = entityHandle.entity.data.configId;
		int num = entityHandle.GetData<AliveData>().unitConfig.kiboArenaBodyType;
		if (cameraRoll == KiboArenaRoll.MyFirstKibo || cameraRoll == KiboArenaRoll.EnemyFirstKibo)
		{
			num = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId).bodyType;
		}
		if (exceptions != null && exceptions.Length != 0)
		{
			for (int i = 0; i < exceptions.Length; i++)
			{
				if (exceptions[i].configId == configId)
				{
					num = exceptions[i].bodyType;
					break;
				}
			}
		}
		if (num != 0)
		{
			for (int j = 0; j < mixingCamera.ChildCameras.Length; j++)
			{
				mixingCamera.SetWeight(j, (j + 1 == num) ? 1f : 0f);
			}
			if ((bool)slogen && num <= mixingCamera.ChildCameras.Length)
			{
				slogen.SetParent(mixingCamera.ChildCameras[num - 1].transform);
				slogen.localPosition = slogenPositions[num - 1];
				slogen.localEulerAngles = ((slogenRotations != null && slogenRotations.Length >= num) ? slogenRotations[num - 1] : Vector3.zero);
			}
		}
	}
}
