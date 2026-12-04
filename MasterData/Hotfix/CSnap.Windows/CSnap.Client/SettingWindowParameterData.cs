using CSnap.UIFramework;

namespace CSnap.Client;

public class SettingWindowParameterData : IParameterData
{
	public int mainPage;

	public int subPage;

	public SettingWindowParameterData(int mainPage, int subPage)
	{
		this.mainPage = mainPage;
		this.subPage = subPage;
	}
}
