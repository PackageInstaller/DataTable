using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Guide : UIBaseData
{
	public int guideId { get; set; }

	public int guideSubId { get; set; }

	public UD_Guide Sync(int guideId, int guideSubId)
	{
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		return this;
	}

	public void Clear()
	{
		guideId = 0;
		guideSubId = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_Guide NewFromPool()
	{
		return ClassPool<UD_Guide>.Get();
	}
}
