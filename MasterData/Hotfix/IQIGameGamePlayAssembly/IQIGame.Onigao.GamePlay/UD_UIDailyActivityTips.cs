using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIDailyActivityTips : UIBaseData
{
	public string description { get; set; }

	public static UD_UIDailyActivityTips Create(string description)
	{
		UD_UIDailyActivityTips uD_UIDailyActivityTips = ClassPool<UD_UIDailyActivityTips>.Get();
		uD_UIDailyActivityTips.description = description;
		return uD_UIDailyActivityTips;
	}

	public override void OnPoolReset()
	{
		description = null;
	}
}
