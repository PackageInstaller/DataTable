using CSnap.UIFramework;

namespace Model;

public class OpenBDCompData : IParameterData
{
	public int eBDCompTabType;

	public int param;

	public OpenBDCompData(int param1, int param2)
	{
		eBDCompTabType = param1;
		param = param2;
	}
}
