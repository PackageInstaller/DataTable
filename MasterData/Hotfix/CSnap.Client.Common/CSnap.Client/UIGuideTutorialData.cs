using CSnap.UIFramework;

namespace CSnap.Client;

public class UIGuideTutorialData : IParameterData
{
	public GuideClickData data;

	public UIGuideTutorialData(GuideClickData data)
	{
		this.data = data;
	}
}
