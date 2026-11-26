using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;

namespace Azur.Gameplay.ErrorCode;

public enum EClientErrorCode
{
	[Rename("未知异常")]
	Unknown = -1,
	None = 0,
	[Rename("子模块错误")]
	GameFlowUnhandled = 200,
	[Rename("缺少场景数据")]
	MissingLoadSceneArgs = 201,
	[Rename("缺少传送数据")]
	MissingTransferTaskArgs = 202,
	[Rename("卸载前场景Table出错")]
	ClearSubTablesExceptLoadedCityFailed = 203,
	[Rename("Task超时")]
	Overtime = 204,
	[Rename("Task严重超时")]
	OvertimeCritical = 205,
	[Rename("碰撞加载:HLOD文件路径为空")]
	MissingHLODInfoPath = 206,
	[Rename("模拟器上下文异常")]
	SimulatorContextFailure = 207,
	[Rename("加载场景数据错误")]
	LoadSceneDataError = 208,
	[Rename("玩家创建失败")]
	PlayerCreateFailed = 209,
	[Rename("玩家Unit恢复失败")]
	PlayerResumeFailed = 210,
	[Rename("GameManager初始化失败")]
	GameMgrsInitFailed = 211,
	[Rename("场景地形加载失败")]
	LoadSceneTerrainFailed = 212,
	[Rename("场景碰撞加载失败")]
	LoadSceneColliderFailed = 213,
	[Rename("场景寻路加载失败")]
	LoadSceneNavMeshFailed = 214,
	[Rename("英雄模型加载失败")]
	HeroModelLoadFailed = 215,
	[Rename("英雄动画加载失败")]
	HeroAnimationLoadFailed = 216,
	[Rename("宠物创建失败")]
	PetCreateFailed = 217,
	[Rename("宠物模型加载失败")]
	PetModelLoadFailed = 218,
	[Rename("宠物动画加载失败")]
	PetAnimationLoadFailed = 219,
	[Rename("消息派发异常")]
	EventSystemException = 300
}
