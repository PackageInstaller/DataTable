using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.Azur;

public class AOICostCtrl
{
	public int totalCost = -1;

	public int curCost;

	private ParamReader m_Reader = new ParamReader();

	public int enemyCost;

	public int npcCost;

	public int chestItemCost;

	public int normItemCost;

	public int breakItemCost;

	public int defaultCost;

	public void Init()
	{
		string text = TDGameTable.QueryString(ConstType.AOI_COST_PARAM, "57,48,22,12,3,5");
		m_Reader.SetStr(text);
		enemyCost = m_Reader.ReadInt();
		npcCost = m_Reader.ReadInt();
		chestItemCost = m_Reader.ReadInt();
		normItemCost = m_Reader.ReadInt();
		breakItemCost = m_Reader.ReadInt();
		defaultCost = m_Reader.ReadInt();
	}

	public bool CanCreate(int cost)
	{
		if (totalCost < 0)
		{
			return true;
		}
		return curCost + cost <= totalCost;
	}

	public void Reset()
	{
		totalCost = 0;
		curCost = 0;
	}
}
