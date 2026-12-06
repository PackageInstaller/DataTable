using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class IFEJGIIFAOD
{
	public class MFEEJFLBBJJ
	{
		private GameObject BKGEDMJNKBB;

		private Text EFAOABPGIJN;

		public GameObject MEEDMDMIPFM => BKGEDMJNKBB;

		public Text ODABMLGKIBL => EFAOABPGIJN;

		public static MFEEJFLBBJJ CPHAJOBJLKL(Transform IIHMKDNGOAA)
		{
			if (IIHMKDNGOAA == null)
			{
				return null;
			}
			MFEEJFLBBJJ mFEEJFLBBJJ = new MFEEJFLBBJJ();
			mFEEJFLBBJJ.BKGEDMJNKBB = IIHMKDNGOAA.gameObject;
			mFEEJFLBBJJ.BKGEDMJNKBB.SetActive(value: true);
			mFEEJFLBBJJ.EFAOABPGIJN = IIHMKDNGOAA.transform.Find("GrpName/Text_Name").GetComponent<Text>();
			return mFEEJFLBBJJ;
		}

		private MFEEJFLBBJJ()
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

	[CompilerGenerated]
	private sealed class JJKEABGNHAD
	{
		public EDIICGIBCKP item;

		public IFEJGIIFAOD _003C_003E4__this;

		public JJKEABGNHAD()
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

		internal void OBBKIDOAEFM()
		{
			_003C_003E4__this.DHAGLDKKDNP(item);
		}
	}

	private Dictionary<uint, MFEEJFLBBJJ> NMHJDEGGDDH = new Dictionary<uint, MFEEJFLBBJJ>();

	private Dictionary<uint, List<EDIICGIBCKP>> DCOANDOFFJL = new Dictionary<uint, List<EDIICGIBCKP>>();

	private OOKFJGMHLJB ALAOMJGKDBI;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild DCNNMCOLDIC;

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<uint, List<EDIICGIBCKP>> item in DCOANDOFFJL)
		{
			foreach (EDIICGIBCKP item2 in item.Value)
			{
				item2.MHEEICBDOEE();
			}
		}
		DCOANDOFFJL.Clear();
		FAALMOIFKAC.PNIJEOPHBEE();
		DCNNMCOLDIC.PNIJEOPHBEE();
	}

	private void DHAGLDKKDNP(EDIICGIBCKP OIAPNLFMIFI)
	{
		OIAPNLFMIFI.FABIHALAFFP();
	}

	public void JFGDMKINGFK(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, List<EDIICGIBCKP>> item in DCOANDOFFJL)
		{
			foreach (EDIICGIBCKP item2 in item.Value)
			{
				if (item2.MDOEPDEILIN.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					EGEBICHCFIF dataById = LKPKEOCIFAI.BLPJNIFDJOE.GetDataById(item2.MDOEPDEILIN.IHCHOJFOAAJ);
					if (dataById != null)
					{
						item2.MDOEPDEILIN.IMBDBDFDNLH = MOLJFGOOGKM.GBEKPNAIODO(dataById);
						item2.JFGDMKINGFK();
					}
				}
			}
		}
	}

	public List<EDIICGIBCKP> CDEBLAOOOCP(uint DONIJOKCEHD)
	{
		DCOANDOFFJL.TryGetValue(DONIJOKCEHD, out var value);
		return value;
	}

	public MFEEJFLBBJJ OPNCAMDOEJO(uint DONIJOKCEHD)
	{
		if (NMHJDEGGDDH.TryGetValue(DONIJOKCEHD, out var value))
		{
			return value;
		}
		return null;
	}

	public IFEJGIIFAOD(OOKFJGMHLJB DOOKDDOEPED, ScrollListChild FCMKJABEDAA, ScrollListChild FGEANDDHBBM)
	{
		ALAOMJGKDBI = DOOKDDOEPED;
		FAALMOIFKAC = FCMKJABEDAA;
		DCNNMCOLDIC = FGEANDDHBBM;
	}

	private MFEEJFLBBJJ KGMLDMFGPGF()
	{
		if (DCNNMCOLDIC == null)
		{
			return null;
		}
		return MFEEJFLBBJJ.CPHAJOBJLKL(DCNNMCOLDIC.AGKMMNILDEP());
	}

	public void FMMHKGMPNAH(uint DLLNHEHNJLO)
	{
		List<CAGGKNLIGLH.BCFELOELILP> list = CAGGKNLIGLH.FOLNLNJKBCA(DLLNHEHNJLO);
		for (int i = 0; i < list.Count; i++)
		{
			CAGGKNLIGLH.BCFELOELILP bCFELOELILP = list.get_Item(i);
			MFEEJFLBBJJ mFEEJFLBBJJ = KGMLDMFGPGF();
			List<EDIICGIBCKP> list2 = null;
			if (mFEEJFLBBJJ != null)
			{
				mFEEJFLBBJJ.ODABMLGKIBL.text = bCFELOELILP.GOLAOIABNFD;
				NMHJDEGGDDH.Add(bCFELOELILP.NIGNAOPNOIE, mFEEJFLBBJJ);
				list2 = new List<EDIICGIBCKP>();
				DCOANDOFFJL.Add(bCFELOELILP.NIGNAOPNOIE, list2);
			}
			for (int j = 0; j < bCFELOELILP.EGIMHLPJPGG.Count; j++)
			{
				JJKEABGNHAD CS_0024_003C_003E8__locals7 = new JJKEABGNHAD();
				CS_0024_003C_003E8__locals7._003C_003E4__this = this;
				EGEBICHCFIF dMLAAAJAFLL = bCFELOELILP.EGIMHLPJPGG.get_Item(j);
				CS_0024_003C_003E8__locals7.item = new EDIICGIBCKP();
				CS_0024_003C_003E8__locals7.item.BIPHEMFGAFD(FAALMOIFKAC.transform, () =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.DHAGLDKKDNP(CS_0024_003C_003E8__locals7.item);
				}, CFMLCFCLMDO: false);
				MIPGMOJKKFA.GJLHJGOCJNJ dMLAAAJAFLL2 = CAGGKNLIGLH.NDEHLOFMOHG(dMLAAAJAFLL);
				CS_0024_003C_003E8__locals7.item.PKBKGFGNFBL(dMLAAAJAFLL2, ALAOMJGKDBI);
				list2?.Add(CS_0024_003C_003E8__locals7.item);
			}
		}
	}
}
