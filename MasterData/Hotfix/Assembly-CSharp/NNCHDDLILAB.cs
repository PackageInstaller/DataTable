using System.Collections.Generic;

public class NNCHDDLILAB(BDMBBEEBBJP CLIKMHMGOEF) : LBLOGPKEDLI(CLIKMHMGOEF)
{
	private int OBENGNMNCCP;

	private Dictionary<int, uint> HKBLNEFDJHP = new Dictionary<int, uint>();

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private void HHKMEIBAIPJ(JGPJCNIDCEF JCHFKGHKDAF)
	{
		string text = JCHFKGHKDAF.PEMFHGIGLOO;
		if (!int.TryParse(text, out OBENGNMNCCP))
		{
			ICGIBJMKKJL.HCACLDKOOCC("探索门探索值不足弹条Hint配置不对:{0}", text);
		}
	}

	private void EKJEONBNCLP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		if (JCHFKGHKDAF.DFDLCIEFJNF == null || JCHFKGHKDAF.DFDLCIEFJNF.Count < 2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("探索门所属房间配置有问题:{0}", JCHFKGHKDAF.DFDLCIEFJNF);
			return;
		}
		PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM);
		int num = (int)JCHFKGHKDAF.DFDLCIEFJNF.get_Item(0);
		int num2 = (int)JCHFKGHKDAF.DFDLCIEFJNF.get_Item(1);
		if (dataById.KGFCOPPDAJH.Count < num || dataById.KGFCOPPDAJH.Count < num2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("探索门关联的地图房间探索值消耗配置有问题:{0}", dataById.KGFCOPPDAJH);
			return;
		}
		uint value = dataById.KGFCOPPDAJH[num - 1];
		uint value2 = dataById.KGFCOPPDAJH[num2 - 1];
		HKBLNEFDJHP.Add(num, value2);
		HKBLNEFDJHP.Add(num2, value);
	}

	public bool LBJMMPOJDAK(int MNPCJJGEFCM, out uint HJIEKEMOAPE)
	{
		return HKBLNEFDJHP.TryGetValue(MNPCJJGEFCM, out HJIEKEMOAPE);
	}

	public sealed override bool AINICGNNCEE()
	{
		int key = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.DNFLJBBMKBJ;
		if (!HKBLNEFDJHP.TryGetValue(key, out var value))
		{
			return false;
		}
		bool flag = FPBFKNMHPJF.HJDOGMMOIGF.JMJGDAGECHD(NIHDAEAFJCK.DzExplorationVal) >= value;
		if (!flag && OBENGNMNCCP != 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(OBENGNMNCCP));
		}
		return flag;
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		EKJEONBNCLP(JCHFKGHKDAF);
		HHKMEIBAIPJ(JCHFKGHKDAF);
	}
}
