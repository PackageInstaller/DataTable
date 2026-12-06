using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HEPNKCKNDMA
{
	private readonly List<DNLEPKMAOBE> OHGGHJELCBK = new List<DNLEPKMAOBE>();

	private readonly List<HMEGNPLCKGA> EDJBHPLMOEO = new List<HMEGNPLCKGA>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text INJEJNMHHOC;

	private Text MODJAFKLEKM;

	private Text NDPBHLDMBKM;

	private RectTransform CCKMPGMDDLF;

	private RectTransform DBKFPFINHMK;

	private ScrollListChild JCJGCGBFADA;

	private ScrollListChild ENFMMJJCFKA;

	private ScrollListChild JKOCPBCBLKK;

	private ScrollRect BDLHJANOJLM;

	private ScrollRect MMBJLMNJACJ;

	public void MHEEICBDOEE()
	{
		MLKIBCBDGID();
		DDKJCPIOLLE();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HEPNKCKNDMA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void CEIDPIABHMF(IReadOnlyList<GHCJGELIJML> FAACIKBFKFI, uint PAPNJOHELJJ)
	{
		MLKIBCBDGID();
		bool flag = false;
		bool flag2 = false;
		int num = FAACIKBFKFI?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			IReadOnlyList<BAFGDOHJGHK> readOnlyList = FAACIKBFKFI.get_Item(i)?.EHOMLJOEPPB();
			int num2 = readOnlyList?.Count ?? 0;
			for (int j = 0; j < num2; j++)
			{
				BAFGDOHJGHK bAFGDOHJGHK = readOnlyList.get_Item(j);
				if (bAFGDOHJGHK.KMHBDPOLGBA == 0 || bAFGDOHJGHK.KMHBDPOLGBA == PAPNJOHELJJ)
				{
					Transform transform = (bAFGDOHJGHK.CHBHOPHEGHL ? ENFMMJJCFKA : JCJGCGBFADA)?.DADLGCOOECC();
					if (!(transform == null))
					{
						DNLEPKMAOBE dNLEPKMAOBE = new DNLEPKMAOBE(transform);
						dNLEPKMAOBE.PKBKGFGNFBL(bAFGDOHJGHK);
						OHGGHJELCBK.Add(dNLEPKMAOBE);
						flag2 |= bAFGDOHJGHK.CHBHOPHEGHL;
						flag |= !bAFGDOHJGHK.CHBHOPHEGHL;
					}
				}
			}
		}
		CCKMPGMDDLF.KJKHOEOBEPE(flag);
		DBKFPFINHMK.KJKHOEOBEPE(flag2);
		if (BDLHJANOJLM != null)
		{
			BDLHJANOJLM.verticalNormalizedPosition = 1f;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		INJEJNMHHOC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActionName");
		MODJAFKLEKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RequiredWorldLevel");
		NDPBHLDMBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProtocolScore");
		CCKMPGMDDLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnfinishedTargets");
		DBKFPFINHMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FinishedTargets");
		JCJGCGBFADA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_UnfinishedTargets");
		ENFMMJJCFKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FinishedTargets");
		JKOCPBCBLKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Protocols");
		BDLHJANOJLM = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Targets");
		MMBJLMNJACJ = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Protocols");
	}

	private void MLKIBCBDGID()
	{
		for (int i = 0; i < OHGGHJELCBK.Count; i++)
		{
			OHGGHJELCBK.get_Item(i).MHEEICBDOEE();
		}
		OHGGHJELCBK.Clear();
		JCJGCGBFADA?.PNIJEOPHBEE();
		ENFMMJJCFKA?.PNIJEOPHBEE();
	}

	private void DDKJCPIOLLE()
	{
		for (int i = 0; i < EDJBHPLMOEO.Count; i++)
		{
			EDJBHPLMOEO.get_Item(i).MHEEICBDOEE();
		}
		EDJBHPLMOEO.Clear();
		JKOCPBCBLKK?.PNIJEOPHBEE();
	}

	public void HLNOIIHDLFJ(IReadOnlyList<uint> HMCKGIABEOB)
	{
		DDKJCPIOLLE();
		if (HMCKGIABEOB != null)
		{
			for (int i = 0; i < HMCKGIABEOB.Count; i++)
			{
				MKGFCAGOKMA mKGFCAGOKMA = Singleton<MHJIIPMGNOD>.Instance.KPBMLNLBHOJ(HMCKGIABEOB.get_Item(i));
				NLMBNNKCAJH nLMBNNKCAJH = ((mKGFCAGOKMA == null) ? null : Singleton<MHJIIPMGNOD>.Instance.NMMGNCPCNAG(mKGFCAGOKMA.IMEGLDFKOOA));
				if (mKGFCAGOKMA != null && nLMBNNKCAJH != null)
				{
					Transform transform = JKOCPBCBLKK?.DADLGCOOECC();
					if (!(transform == null))
					{
						HMEGNPLCKGA hMEGNPLCKGA = new HMEGNPLCKGA(transform);
						hMEGNPLCKGA.PKBKGFGNFBL(nLMBNNKCAJH, mKGFCAGOKMA);
						EDJBHPLMOEO.Add(hMEGNPLCKGA);
					}
				}
			}
		}
		if (MMBJLMNJACJ != null)
		{
			MMBJLMNJACJ.verticalNormalizedPosition = 1f;
		}
	}

	public void PKBKGFGNFBL(FPICFBDDLLD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL?.BHHGAOODPKH == null)
		{
			NIJCKENBIHJ();
			return;
		}
		HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(DMLAAAJAFLL.BHHGAOODPKH.BJJDGJBHGNC);
		INJEJNMHHOC.text = dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty;
		MODJAFKLEKM.text = DMLAAAJAFLL.BHHGAOODPKH.NENHDKGDBID.ToString();
		NDPBHLDMBKM.text = Singleton<MHJIIPMGNOD>.Instance.OAPODAMGPEK(DMLAAAJAFLL.FLIDBOPDCLF).ToString();
		HLNOIIHDLFJ(DMLAAAJAFLL.FLIDBOPDCLF);
	}

	public void NIJCKENBIHJ()
	{
		INJEJNMHHOC.text = string.Empty;
		MODJAFKLEKM.text = string.Empty;
		NDPBHLDMBKM.text = "0";
		MLKIBCBDGID();
		DDKJCPIOLLE();
		CCKMPGMDDLF.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBKFPFINHMK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
