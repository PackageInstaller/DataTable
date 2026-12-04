using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class GuideModuleData
{
	public Dictionary<int, int> currentGuide { get; set; }

	public Dictionary<int, int> finishGuide { get; set; }

	public bool disableGuide { get; set; }

	public GuideModuleData(Dictionary<int, int> currentGuide, Dictionary<int, int> finishGuide, bool disableGuide)
	{
		this.currentGuide = currentGuide;
		this.finishGuide = finishGuide;
		this.disableGuide = disableGuide;
	}

	public void Clear()
	{
		currentGuide.Clear();
		finishGuide.Clear();
	}
}
