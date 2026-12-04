using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class UIBossBDSelectViewData : IParameterData
{
	public List<int> mShowBossBDCards;

	public UIBossBDSelectViewData(List<int> showBossBDCards)
	{
		mShowBossBDCards = showBossBDCards;
	}
}
