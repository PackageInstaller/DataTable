using System.ComponentModel;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

public enum EPetCatchResultType
{
	[Description("一次成功")]
	First_Sucess,
	[Description("两次成功")]
	Second_Sucess,
	[Description("三次成功")]
	Third_Sucess,
	[Description("一次失败")]
	First_Faild,
	[Description("两次失败")]
	Second_Faild,
	[Description("三次失败")]
	Third_Faild
}
