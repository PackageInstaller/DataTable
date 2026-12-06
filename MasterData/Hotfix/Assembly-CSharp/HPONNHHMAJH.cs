using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class HPONNHHMAJH : PFBMJGNNMAN
{
	private const int HIDJKDHFINP = 4;

	private List<LOONMDDEMOG> AKPICBEFMKP = new List<LOONMDDEMOG>();

	private List<bool> PHLDBONJGIM = new List<bool>();

	private int KMMMNLNJENO;

	private void DBOOEGKHADJ(RepeatedField<LOONMDDEMOG> DGPMJJMAMLP, bool BOGLNCMNGGG)
	{
		bool flag = false;
		foreach (LOONMDDEMOG item in DGPMJJMAMLP)
		{
			uint num = item.GICFPAGICGE;
			if (!IIPJMALKOLH(num, out var JFDBEBMJNEE))
			{
				ICGIBJMKKJL.HCACLDKOOCC("没有查找到对应应该显示的index, stageId:{0}", num);
				continue;
			}
			bool flag2 = !BOGLNCMNGGG;
			if (!flag)
			{
				flag = flag2;
			}
			if (flag2)
			{
				KMMMNLNJENO = JFDBEBMJNEE;
			}
			PHLDBONJGIM.set_Item(JFDBEBMJNEE, flag2);
			AKPICBEFMKP.set_Item(JFDBEBMJNEE, item);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1000055u, flag);
	}

	public override void GHPCAEGMIMN()
	{
		for (int i = 0; i < 4; i++)
		{
			AKPICBEFMKP.Add(null);
			PHLDBONJGIM.Add(item: false);
		}
	}

	public bool ELKEDMLCLPC()
	{
		foreach (bool item in PHLDBONJGIM)
		{
			if (item)
			{
				return true;
			}
		}
		return false;
	}

	public override void FLEEKHBILKG()
	{
	}

	public void MOEEIJKEIHH()
	{
		CHCOKJOHHDB.PONMGHEPLAJ lCHDHKPOFMB = CHCOKJOHHDB.PONMGHEPLAJ.BEJMABKKFBJ(AKPICBEFMKP, KMMMNLNJENO, PHLDBONJGIM, DGBAALLFDDF);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementStatisticsDialog, lCHDHKPOFMB);
	}

	public override void NICOKPIEMHN()
	{
	}

	public void FHJKFPNBFGL(PDAPDIDGNIE DAMEDLBADOJ)
	{
		bool bOGLNCMNGGG = DAMEDLBADOJ.CEJCBFCNMKO == 1;
		DBOOEGKHADJ(DAMEDLBADOJ.DJEEHKLIEEM, bOGLNCMNGGG);
	}

	public void DGBAALLFDDF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= PHLDBONJGIM.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("数组越界, index:{0}", JFDBEBMJNEE);
		}
		else
		{
			PHLDBONJGIM.set_Item(JFDBEBMJNEE, false);
		}
	}

	private bool IIPJMALKOLH(uint PAPNJOHELJJ, out int JFDBEBMJNEE)
	{
		if (LKPKEOCIFAI.FNDKCHDODEH.AHGEDFMIHBN.Contains(PAPNJOHELJJ))
		{
			JFDBEBMJNEE = 0;
			return true;
		}
		if (LKPKEOCIFAI.FNDKCHDODEH.CBCPHLOOCEG.Contains(PAPNJOHELJJ))
		{
			JFDBEBMJNEE = 1;
			return true;
		}
		if (LKPKEOCIFAI.FNDKCHDODEH.CPFPDHLBMPE.Contains(PAPNJOHELJJ))
		{
			JFDBEBMJNEE = 2;
			return true;
		}
		if (LKPKEOCIFAI.FNDKCHDODEH.LHLHMJHINFK.Contains(PAPNJOHELJJ))
		{
			JFDBEBMJNEE = 3;
			return true;
		}
		JFDBEBMJNEE = -1;
		return false;
	}
}
