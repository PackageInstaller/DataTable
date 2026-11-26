using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld;

public class VisibleConst
{
	public enum EArtSceneHideReason
	{
		[Name("UI界面", 0)]
		UIHide,
		[Name("视频播放中", 0)]
		MoviePlaying,
		[Name("PlayableBehaviour", 0)]
		PlayableBehaviour,
		[Name("技能插件1", 0)]
		SkillBehaviour1,
		[Name("剧情播放", 0)]
		Story
	}

	public enum EWeatherHideReason
	{
		[Name("UI界面", 0)]
		UIHide,
		[Name("组队加载", 0)]
		TeamMatchLoading,
		[Name("剧情播放", 0)]
		Story
	}

	public enum EVisibleHandlerType
	{
		[Name("隐藏优先", 0)]
		HideAdvance,
		[Name("显示优先", 0)]
		ShowAdvance,
		[Name("优先级", 0)]
		Priority,
		[Name("堆顶优先", 0)]
		Stack
	}

	public enum EBattleBloodShowReason
	{
		InBattle,
		InBattlePerform,
		HomingBack,
		ServerHpRecover
	}

	public enum ECustomVisibleReason
	{
		None
	}

	public const string SnapShotVertexCount = "SnapShotMeshCount";
}
