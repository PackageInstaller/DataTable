using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public static class TailingAreaFactory
{
	public static BaseTailingArea CreateTailingArea(TailingAreaMono tailingAreaMono)
	{
		BaseTailingArea baseTailingArea = null;
		switch (tailingAreaMono.AreaType)
		{
		case TailingAreaType.Safe:
			baseTailingArea = ClassPool<SafeArea>.Get();
			break;
		case TailingAreaType.Check:
			baseTailingArea = ClassPool<CheckArea>.Get();
			break;
		case TailingAreaType.Story:
			baseTailingArea = ClassPool<StoryArea>.Get();
			break;
		case TailingAreaType.Obstruct:
			baseTailingArea = ClassPool<ObstructArea>.Get();
			break;
		case TailingAreaType.Save:
			baseTailingArea = ClassPool<SaveArea>.Get();
			break;
		case TailingAreaType.Trigger:
			baseTailingArea = ClassPool<TriggerArea>.Get();
			break;
		}
		baseTailingArea?.Init(tailingAreaMono);
		return baseTailingArea;
	}
}
