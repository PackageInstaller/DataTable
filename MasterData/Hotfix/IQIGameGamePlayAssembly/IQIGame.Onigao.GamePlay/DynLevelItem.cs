using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DynLevelItem
{
	public long id { get; private set; }

	public int cid { get; private set; }

	public int num { get; private set; }

	public int usedNum { get; private set; }

	public long createTime { get; private set; }

	private DynLevelItem()
	{
	}

	public virtual void InitByPOD(ItemPOD pod)
	{
		id = pod.id;
		cid = pod.cid;
		usedNum = pod.usedNum;
		createTime = pod.createTime;
	}

	public static DynLevelItem Create(ItemPOD pod)
	{
		DynLevelItem dynLevelItem = new DynLevelItem();
		dynLevelItem.InitByPOD(pod);
		return dynLevelItem;
	}
}
