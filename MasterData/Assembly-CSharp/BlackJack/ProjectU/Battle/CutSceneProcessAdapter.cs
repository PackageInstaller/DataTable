using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class CutSceneProcessAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_CutSceneEnd;
}
