using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_GachaPoolPanel : UIBaseData
{
	public int gachaPoolEventCid { get; set; }

	public UD_GachaPoolPanel Sync(int gachaPoolEventId)
	{
		gachaPoolEventCid = gachaPoolEventId;
		return this;
	}

	public void Clear()
	{
		gachaPoolEventCid = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_GachaPoolPanel NewFromPool()
	{
		return ClassPool<UD_GachaPoolPanel>.Get();
	}
}
