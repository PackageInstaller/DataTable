using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public interface IGameplaySceneArea : IGameplayArea
{
	int curRegionCid { get; }

	bool isSceneReady { get; }

	TNavigationController navigationCtrl { get; }

	bool isEntityUIHidden { get; }

	TCameraController cameraCtrl { get; }

	int curDisplayTimeHour { get; }

	TEntityGroupCtrl entityGroupCtrl { get; }

	ISceneController sceneCtrl { get; }

	TViewEntity interactFocusEntity { get; }

	int playerMapRoom { get; }

	CfgScene InitDataOfScene(object userData);

	TViewEntity GetPlayerAvatarEntity();

	TViewEntity GetEntityByMcid(int id);

	TViewEntity GetEntityById(int id);

	void SearchEntities(List<TViewEntity> result, Func<TViewEntity, bool> searchFunc);

	void GetEntitiesAround(List<TViewEntity> entities, float radius);

	bool IsPlayerMoving();

	TViewEntity GetTrackingEntity();

	UniTask MarkTrackingEntity(int entityId);

	UniTask TeleportToRegion(int regionCid, int portalMcid);

	UniTask<bool> SwitchPhasing(GameScenePhasing phasing, Vector3 mainPhasingPos = default(Vector3), float rotationY = 0f);

	UniTask ChangeDisplayTime(int hourBefore, int hour24);

	(bool, int) CheckCondition(int conditionCid, TViewEntity interactingEntity);

	UniTask SetEntityUIVisible(bool isVisible);

	UniTask PrepareMiniGame();

	UniTask RecoverSceneAfterMiniGame(Vector3 mainPos, float rotationY);
}
