using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class CMHNPCFOBNH : KODADNOCELN
{
	public override void PJGMCHGLMAD()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(41029, FCPGFIFHLFO);
	}

	public override void ELGNHCHIAOF(PPKBLAEHNAG NIAMFFAOBJJ)
	{
		NIAMFFAOBJJ.FNHOIPPPNIL(DIMDDAKHCEB.FLMLDFCNICE(FCPGFIFHLFO));
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE);
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (KODADNOCELN.DDJOICBAOMO(repeatedField[i]))
			{
				list.Add(repeatedField[i]);
			}
		}
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		LNMAFCEEAKK jGLDNCBICLO = ((Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(DIMDDAKHCEB.FLMLDFCNICE(FCPGFIFHLFO)) > 0) ? LNMAFCEEAKK.NewRedPoint : LNMAFCEEAKK.None);
		List<JJMMCMGCCEC> list2 = new List<JJMMCMGCCEC>();
		for (int j = 0; j < list.Count; j++)
		{
			string gKLHMFMBJBG = "";
			AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(list.get_Item(j));
			if (dataById != null)
			{
				gKLHMFMBJBG = JPKBLHJDOAI.MEKONCAOKFG(dataById.NCOPNCBIPHH);
			}
			JJMMCMGCCEC item = new JJMMCMGCCEC(this, PJGMCHGLMAD, 613u, gKLHMFMBJBG, jGLDNCBICLO);
			list2.Add(item);
		}
		return list2;
	}

	public CMHNPCFOBNH()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
