using System.Collections.Generic;
using LogEngine;

public class KOCGJLLLBNO : global::KDLFMENFPNE<int, int>
{
	public Dictionary<uint, Dictionary<uint, int>> KBJPCBGAOCI = new Dictionary<uint, Dictionary<uint, int>>();

	public new void GCOIBHGFMOC()
	{
		KBJPCBGAOCI.Clear();
		KBJPCBGAOCI = null;
		base.GCOIBHGFMOC();
	}

	public int KDDDCGCEPLC(uint PAPJDGEPNMB)
	{
		int num = 0;
		if (KBJPCBGAOCI.TryGetValue(PAPJDGEPNMB, out var value) && value.Count > 0)
		{
			foreach (int value2 in value.Values)
			{
				if (value2 < 0)
				{
					return -1;
				}
				if (value2 > num)
				{
					num = value2;
				}
			}
		}
		return num;
	}

	public int BMDHINEFKFN(uint GLMHFKJLMDP, uint MFEDIPDEJIO)
	{
		LKPKEOCIFAI.FNPOJNAPLOK.ForcePreLoadAll();
		List<BCOHIELDCBH> list = LKPKEOCIFAI.FNPOJNAPLOK.GetList();
		int num = LPLGDGAKOGJ.get_Item(11);
		foreach (BCOHIELDCBH item in list)
		{
			if (item.KOPEKKOAHAD == GLMHFKJLMDP && item.MFEDIPDEJIO == MFEDIPDEJIO)
			{
				return (int)item.PNBLDENEGLI - num;
			}
		}
		LoggerHelper.Error($"rouge_preset中找不到GunId:{GLMHFKJLMDP}-Grade:{MFEDIPDEJIO}相匹配的预设强固消耗配置，请策划检查表数据！");
		return 0;
	}

	public void NIJCKENBIHJ()
	{
		KBJPCBGAOCI.Clear();
		GGMBBFPLMHH();
	}

	public KOCGJLLLBNO(EJLFDCCKODJ KADCDHIPMLG)
	{
	}

	public bool MHHLLECIEKH(uint PAPJDGEPNMB)
	{
		if (KBJPCBGAOCI.TryGetValue(PAPJDGEPNMB, out var value) && value.Count > 0)
		{
			return true;
		}
		return false;
	}
}
