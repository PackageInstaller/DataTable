using System;

namespace CustomGamePlay;

[Serializable]
public class SceneAIConfig
{
	public Seliz_float3 _Center;

	public Seliz_float3 _Rotation;

	public Seliz_float3 _MonsterGoWarPoint;

	public Seliz_float3 _MonsterGoWarRotation;

	public string _EventName;

	public int _MonsSpawnPointID;

	public int _MonsterGroupID;

	public int _MonsterGroupTypeID;

	public EditLevelType _MonsterLevelType;

	public float _SpawnRange;

	public int _PatrolLineID;

	public bool _bHatredInherit;

	public bool _bStaticSpawnPoint;

	public int _TauntMultiplier;

	public PerceptionSourceType PerceptionType;

	public ETeam team;

	public ECamp camp;

	public int _BelongExportAreaId;
}
