using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class PageGachaChooseOptions : UIOptions
{
	public TDGachaPool tDGachaPool;

	public TDGacha tDGacha;

	public GachaPoolInfo poolInfo;

	public override void OnReset()
	{
		base.OnReset();
		tDGachaPool = default;
		tDGacha = default;
		poolInfo = null;
	}
}
