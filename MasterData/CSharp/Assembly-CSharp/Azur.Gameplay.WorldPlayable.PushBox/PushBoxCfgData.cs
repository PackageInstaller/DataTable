using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBoxCfgData
{
	public class BoxData
	{
		public Vector2Int startPosition;

		public List<int> destinationId;
	}

	public struct DestinationData
	{
		public Vector2Int position;

		public int objId;
	}

	public struct ObstacleData
	{
		public Vector2Int position;

		public bool initOpen;

		public int objId;
	}

	public int boxInitInteractId;

	public int boxMoveInteractId;

	public int obstacleInteractId;

	public string boxInitBtnName;

	public string boxMoveBtnName;

	public string obstacleBtnName;

	public PushBoxCameraShakeData cameraShakeHit;

	public PushBoxCameraShakeData cameraShakeStop;

	public PushBoxCameraShakeData cameraShakeHitBlock;

	public PushBoxStateData stateData;

	public Action<int> onInit;

	public Action onArrive;

	public Action onStart;

	public Action onStop;

	public Action onFinish;

	public List<List<bool>> chessboardGrid;

	public int maxRowCount;

	public int maxColumnCount;

	public float rowSize;

	public float columnSize;

	public List<BoxData> boxDataList;

	public List<DestinationData> destinationDataList;

	public List<ObstacleData> obstacleDataList;

	public List<int> chestDataList;

	public float boxMoveSpeed;

	public float boxVerticalOffset;

	public AnimationCurve boxMoveSpeedCurve;
}
