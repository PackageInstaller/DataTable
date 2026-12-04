using CSnap.UIFramework;

namespace CSnap.Client;

public class BossVoteRewardItem : AUIItemView
{
	private MonoBossVoteRewardItem monoData;

	private ComItem comItem;

	private UIButton mBtn;

	protected override void OnInit()
	{
		base.OnInit();
		InitMonoData();
	}

	private void InitMonoData()
	{
		monoData = GetComponent<MonoBossVoteRewardItem>();
		comItem = monoData.transComItem.GetComponent<ComItem>();
	}

	public void InitItem(int _id, int _num)
	{
		if (null == comItem)
		{
			InitMonoData();
		}
		comItem.ShowItemView(_id, _num, hideName: true);
	}
}
