using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class SummonProcessAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_SummonOnceEnd;

	protected override void OnClose()
	{
		SingleBlockProcessAdapter singleBlockProcessAdapter = null;
		for (int i = 0; i < childList.Count; i++)
		{
			if (childList.get_Item(i) is SingleBlockProcessAdapter { processType: ProcessType.ProcessType_Summon } singleBlockProcessAdapter2)
			{
				singleBlockProcessAdapter = singleBlockProcessAdapter2;
				break;
			}
		}
		if (singleBlockProcessAdapter != null)
		{
			childList.Remove(singleBlockProcessAdapter);
			childList.Insert(0, singleBlockProcessAdapter);
		}
	}
}
