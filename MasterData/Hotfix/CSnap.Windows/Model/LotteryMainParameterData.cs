using CSnap.UIFramework;

namespace Model;

public class LotteryMainParameterData : IParameterData
{
	public int id;

	public int Param;

	public bool showAnim;

	public LotteryMainParameterData(int id)
	{
		this.id = id;
	}

	public LotteryMainParameterData(int id, bool isAnim)
	{
		this.id = id;
		showAnim = isAnim;
	}
}
