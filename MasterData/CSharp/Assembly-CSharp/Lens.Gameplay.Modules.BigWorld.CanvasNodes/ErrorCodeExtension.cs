namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

public static class ErrorCodeExtension
{
	public static string MToString(this EAIErrorCode code)
	{
		return code switch
		{
			EAIErrorCode.NONE => "成功", 
			EAIErrorCode.SKILL_IN_CD => "Skill正在CD", 
			EAIErrorCode.SKILL_CONDITION_NOT_MATCH => "技能条件未满足", 
			EAIErrorCode.NO_AI_TARGET => "没有AI目标", 
			EAIErrorCode.NO_AI_TARGET_POSITION => "没有AI锁定地点", 
			EAIErrorCode.NO_LOCK_TARGET => "没有技能锁定目标", 
			EAIErrorCode.SKILL_NOT_EXIST => "技能不存在", 
			EAIErrorCode.CASTING_SKILL => "正在释放技能", 
			EAIErrorCode.OUT_OF_SKILL_CAST_RANGE => "超出技能释放距离", 
			EAIErrorCode.SKILL_IN_GLOBAL_COOLDOWN => "技能在全局CD中", 
			EAIErrorCode.SKILL_TOKEN_NOT_ENOUGH => "技能Token不足", 
			EAIErrorCode.CONTROLLED_CANT_CAST_SKILL => "不能释放技能", 
			EAIErrorCode.SKILL_ANIMATION_CLIP_UNLOADED => "技能动画资源未加载", 
			_ => code.ToString(), 
		};
	}
}
