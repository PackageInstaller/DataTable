using System.ComponentModel;

public enum CMFGFMOBFNH
{
	None,
	[Description("清除目标召唤的法术场，移除所有，不关心区域")]
	ByTargetCreated,
	[Description("直接清除，不关心召唤者，并且只移除覆盖区域，通过技能范围")]
	ClearDirectBySkillRange,
	[Description("直接清除，不关心召唤者，并且只移除覆盖区域，通过buff范围")]
	ClearDirectByBuffRange,
	[Description("移除符合ID")]
	ById,
	[Description("刷新成新的ID")]
	Flush2NewId
}
