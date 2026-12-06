using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEDGMAMHLDG
{
	private uint JDELLKJPCJH;

	private uint HHIGMHJBDFC;

	private uint FBAMDJLBGKJ;

	private List<MJHJCPICCOD> JOLOILFHHAD = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> LOKMILHFGBN = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private ScrollListChild HEKFFJKGABP;

	private ScrollListChild LICHJHLCCHK;

	public void PKBKGFGNFBL(uint BBADBPKMNDA, uint IHCHOJFOAAJ)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		JDELLKJPCJH = BBADBPKMNDA;
		BPICCFGLBGJ dataById = LKPKEOCIFAI.NKGGICGFDKD.GetDataById(HHIGMHJBDFC);
		FBAMDJLBGKJ = dataById.KJCIKGFCDEP;
		GAPBBEOBNKF.text = ((FBAMDJLBGKJ < 10) ? $"0{FBAMDJLBGKJ}" : FBAMDJLBGKJ.ToString());
		uint num = Singleton<DKLFMKBIOFE>.Instance.ONBILKACIJN(JDELLKJPCJH, HHIGMHJBDFC, 0u);
		uint num2 = Singleton<DKLFMKBIOFE>.Instance.ONBILKACIJN(JDELLKJPCJH, HHIGMHJBDFC, 1u);
		string[] array = dataById.JPJPPFNNBDB.Split(',');
		for (int i = 0; i < JOLOILFHHAD.Count; i++)
		{
			JOLOILFHHAD.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int j = 0; j < array.Length; j++)
		{
			string[] array2 = array[j].Split(':');
			MJHJCPICCOD mJHJCPICCOD;
			if (j < JOLOILFHHAD.Count)
			{
				mJHJCPICCOD = JOLOILFHHAD.get_Item(j);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(HEKFFJKGABP.transform, OCGOGGDCOFE: true);
				JOLOILFHHAD.Add(mJHJCPICCOD);
			}
			uint iHCHOJFOAAJ = uint.Parse(array2[0]);
			int iNBEPFFJIJG = int.Parse(array2[1]);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, iNBEPFFJIJG, 0L);
			if (num == 1)
			{
				mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD PJOEPJLIBJB) =>
				{
					Singleton<DKLFMKBIOFE>.Instance.EFGFADOIDAM(HHIGMHJBDFC, (int CLPIBAHMDDP) =>
					{
						if (CLPIBAHMDDP == -1000001)
						{
							PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
							});
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
						}
					});
				});
			}
			mJHJCPICCOD.NEKENOLFAJM(num == 0);
			mJHJCPICCOD.MMGENNMKPJJ();
			mJHJCPICCOD.LIECKMJFODD(num == 1);
			mJHJCPICCOD.OEHACFHOMIH(num == 2);
		}
		string[] array3 = dataById.BPFFEKOCCMD.Split(',');
		for (int num3 = 0; num3 < LOKMILHFGBN.Count; num3++)
		{
			LOKMILHFGBN.get_Item(num3).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int num4 = 0; num4 < array3.Length; num4++)
		{
			string[] array4 = array3[num4].Split(':');
			MJHJCPICCOD mJHJCPICCOD2;
			if (num4 < LOKMILHFGBN.Count)
			{
				mJHJCPICCOD2 = LOKMILHFGBN.get_Item(num4);
				mJHJCPICCOD2.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				mJHJCPICCOD2 = new MJHJCPICCOD(LICHJHLCCHK.transform, OCGOGGDCOFE: true);
				LOKMILHFGBN.Add(mJHJCPICCOD2);
			}
			uint iHCHOJFOAAJ2 = uint.Parse(array4[0]);
			int iNBEPFFJIJG2 = int.Parse(array4[1]);
			mJHJCPICCOD2.OEFDOBHINHI(iHCHOJFOAAJ2, iNBEPFFJIJG2, 0L);
			if (num2 == 1)
			{
				mJHJCPICCOD2.PPCLPDHBEPJ((MJHJCPICCOD PJOEPJLIBJB) =>
				{
					Singleton<DKLFMKBIOFE>.Instance.EFGFADOIDAM(HHIGMHJBDFC, (int CLPIBAHMDDP) =>
					{
						if (CLPIBAHMDDP == -1000001)
						{
							PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
							});
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
						}
					});
				});
			}
			mJHJCPICCOD2.NEKENOLFAJM(num2 == 0);
			mJHJCPICCOD2.MMGENNMKPJJ();
			mJHJCPICCOD2.LIECKMJFODD(num2 == 1);
			mJHJCPICCOD2.OEHACFHOMIH(num2 == 2);
		}
	}

	private void BLNADMDHGNK(uint FEJNILNCPEL, uint BHPNAHLMIHE)
	{
		uint num = Singleton<DKLFMKBIOFE>.Instance.ONBILKACIJN(JDELLKJPCJH, HHIGMHJBDFC, 0u);
		uint num2 = Singleton<DKLFMKBIOFE>.Instance.ONBILKACIJN(JDELLKJPCJH, HHIGMHJBDFC, 1u);
		if (num == 1 && FBAMDJLBGKJ > FEJNILNCPEL && FBAMDJLBGKJ <= BHPNAHLMIHE)
		{
			for (int i = 0; i < JOLOILFHHAD.Count; i++)
			{
				JOLOILFHHAD.get_Item(i).KJHJBEKMLPC();
			}
		}
		if (num2 == 1 && FBAMDJLBGKJ > FEJNILNCPEL && FBAMDJLBGKJ <= BHPNAHLMIHE)
		{
			for (int j = 0; j < LOKMILHFGBN.Count; j++)
			{
				LOKMILHFGBN.get_Item(j).KJHJBEKMLPC();
			}
		}
	}

	[CompilerGenerated]
	private void HGOHDNDAGLG(MJHJCPICCOD PJOEPJLIBJB)
	{
		Singleton<DKLFMKBIOFE>.Instance.EFGFADOIDAM(HHIGMHJBDFC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void DLNDCDFJLIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JMILEDEKDOA jMILEDEKDOA = (JMILEDEKDOA)DKMPBDOFJNA.NGKDJOAJPGD;
		if (jMILEDEKDOA.FOBDKPAKOBG)
		{
			NFLBBPIBEGJ();
		}
		else
		{
			BLNADMDHGNK(jMILEDEKDOA.JIGEFNHJBBE, jMILEDEKDOA.KHCFIGIJBHG);
		}
	}

	[CompilerGenerated]
	private void CCEIMBPJLEI(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void NFLBBPIBEGJ()
	{
		if (Singleton<DKLFMKBIOFE>.Instance.ONBILKACIJN(JDELLKJPCJH, HHIGMHJBDFC, 1u) == 1)
		{
			for (int i = 0; i < LOKMILHFGBN.Count; i++)
			{
				LOKMILHFGBN.get_Item(i).KJHJBEKMLPC();
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		HEKFFJKGABP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Com");
		LICHJHLCCHK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Better");
	}

	[CompilerGenerated]
	private void EDPCEBPJGEO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
	}

	public KEDGMAMHLDG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(1507u, DLNDCDFJLIM);
	}

	[CompilerGenerated]
	private void JEOEGODOOEO(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public void MHEEICBDOEE()
	{
		for (int num = JOLOILFHHAD.Count - 1; num >= 0; num--)
		{
			JOLOILFHHAD.get_Item(num).MHEEICBDOEE();
		}
		JOLOILFHHAD.Clear();
		for (int num2 = LOKMILHFGBN.Count - 1; num2 >= 0; num2--)
		{
			LOKMILHFGBN.get_Item(num2).MHEEICBDOEE();
		}
		LOKMILHFGBN.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1507u, DLNDCDFJLIM);
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void AAAFBLPCLKH(MJHJCPICCOD PJOEPJLIBJB)
	{
		Singleton<DKLFMKBIOFE>.Instance.EFGFADOIDAM(HHIGMHJBDFC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	[CompilerGenerated]
	private void JHJMPGMABJC()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
	}
}
