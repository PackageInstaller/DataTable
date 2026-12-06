using System.Collections.Generic;
using CommonFrameWork;

public sealed class AANFKBAHCFF : DMGCIIOCOKF
{
	public void NHEKPBLPFAF(JMMDAPJDKHB PEEGOPNOPKC)
	{
		JMMDAPJDKHB.JFIHFKOCMFJ.OAOOMEEGBGG oAOOMEEGBGG = PEEGOPNOPKC.BLNBGEJJDFL;
		Singleton<EJNANJKMKOA>.Instance.MCKHHCCDILN(oAOOMEEGBGG.GCFHIBAFOEN, oAOOMEEGBGG.BHIIBCPEPKG);
		foreach (KeyValuePair<uint, uint> item in oAOOMEEGBGG.CDLGLPAMBLK)
		{
			Singleton<EJNANJKMKOA>.Instance.CCLFGJINMIA(item.Key, item.Value);
		}
		MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(PEEGOPNOPKC.BLNBGEJJDFL.NLCNMFGLMJJ);
		if (mIJGPIOECCC.OMDOIKFEDDI >= PEEGOPNOPKC.BLNBGEJJDFL.PAPOFKLLPFO)
		{
			mIJGPIOECCC.HHLCIDJMEBG(mIJGPIOECCC.OMDOIKFEDDI - PEEGOPNOPKC.BLNBGEJJDFL.PAPOFKLLPFO);
		}
		else
		{
			mIJGPIOECCC.HHLCIDJMEBG(0u);
			mIJGPIOECCC.PHMFILOOHDF(CBEPJGGIKFO: false);
		}
		if (oAOOMEEGBGG.PJNEKEEHNKE)
		{
			Singleton<EJNANJKMKOA>.Instance.FKNMCKGCBDP(PEEGOPNOPKC.BLNBGEJJDFL.JMMBCAFFMFE).PHMFILOOHDF(CBEPJGGIKFO: false);
		}
	}

	public NHBONKELLDN MFNGNLCPNOP(JMMDAPJDKHB PEEGOPNOPKC)
	{
		JMMDAPJDKHB.JFIHFKOCMFJ.OAOOMEEGBGG oAOOMEEGBGG = PEEGOPNOPKC.BLNBGEJJDFL;
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, uint> item in oAOOMEEGBGG.CDLGLPAMBLK)
		{
			for (int i = 0; i < item.Value; i++)
			{
				list.Add(item.Key);
			}
		}
		return new GOKEIEDGOLL
		{
			PIIFNEGIGBD = oAOOMEEGBGG.NLCNMFGLMJJ,
			AOOILNFMBNF = oAOOMEEGBGG.JMMBCAFFMFE,
			KHIEACLOKGJ = oAOOMEEGBGG.PJNEKEEHNKE,
			FAKLPCHKDAF = oAOOMEEGBGG.PAPOFKLLPFO,
			DBPBCKCJNBE = oAOOMEEGBGG.BHIIBCPEPKG,
			KBIICPOBAFD = list
		};
	}

	public AANFKBAHCFF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
