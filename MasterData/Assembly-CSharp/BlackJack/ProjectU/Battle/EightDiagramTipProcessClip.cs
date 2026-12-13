using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class EightDiagramTipProcessClip : ProcessClip
{
	public static EightDiagramTipProcessClip Create()
	{
		return Singleton<ClassPoolManager>.Instance.Fetch<EightDiagramTipProcessClip>();
	}

	protected override void OnStartClip()
	{
		if (!isInstant)
		{
			EightDiagramInBattleTipUITask.StartUITask(() =>
			{
				End();
			});
		}
	}
}
