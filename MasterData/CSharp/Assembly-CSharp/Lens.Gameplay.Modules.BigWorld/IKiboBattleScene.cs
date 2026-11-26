using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IKiboBattleScene
{
	void SwitchEnterKiboDuel();

	bool IsInKiBoDuel();

	bool IsPrepareToKiboDuel();

	bool IsUseKiBoDuelData();

	void SetUseKiBoDuelData(bool isUseKiBoDuelData);

	void SetCurrentLevel(int level);

	int GetCurrentLevel();

	void SetCurrentLevelBuff(List<int> buffList);

	List<int> GetCurrentLevelBuff();

	bool CanSummon();

	bool CanSkill();

	void RestartDuel();

	KiboDuelSceneData GetMapData();

	void EndKiboDuel(bool isSelf);

	void StartBattle();

	void EndBattle();

	bool GetSimpleTerrainHeight(Vector3 pos, out float height);

	bool HasSimpleTerrain();

	void SetPerformanceObj(GameObject obj);

	void DestroyPerformanceObj();

	void CreatePlayerUnitAdapter();

	void DisposePlayerUnitAdapter();

	void SetSummonEnable(bool enable);

	void SetSkillEnable(bool enable);

	void SwitchBirdView();

	void ResumeKiboDuel(bool enable);

	Vector3 GetBluePos();

	void ShowEnemyNpcSummonAnim();

	bool IsInSelfSummonArea(Vector3 pos, float colliderParm, bool isGlobal);

	void GetSummonAreaLinePosList(ECampType campType, List<Vector3> linePosList);

	Vector3 GetPos(int groupId, int index);

	bool IsPosValid();

	int GetSelfTowerId();

	int GetEnemyTowerId();
}
