using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCFIPKOINPJ
{
	private ALMDPHINCBM ECNCGICGDGO;

	private int JFDBEBMJNEE;

	private bool LBPHALIGJNP;

	private Action<NCFIPKOINPJ> AKGEKNHBLAG;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform JAHCBLOBGKD;

	private RectTransform HDNOCBKKKCH;

	private RectTransform ELIPCFMFOKK;

	private Animator EOBHELMIIEL;

	private Text ALECGJNLLNK;

	private GFButton BHMBNPHKLKN;

	public ALMDPHINCBM JHLALPEHAJA => ECNCGICGDGO;

	public int JGHOMMNALCB => JFDBEBMJNEE;

	private void MAIFJPCNBGP()
	{
		HDNOCBKKKCH.gameObject.KLCJCELOAKB(!LBPHALIGJNP);
		EOBHELMIIEL.SetBool("Read", !ECNCGICGDGO.LCHOCBLOBMK() && LBPHALIGJNP);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CNOJEBGJKCK(ALMDPHINCBM ECNCGICGDGO)
	{
		this.ECNCGICGDGO = ECNCGICGDGO;
	}

	private string IKGGLHFGFJJ()
	{
		int num = UnityEngine.Random.Range(100, 999);
		int num2 = UnityEngine.Random.Range(100, 999);
		return $"{num}/{num2}";
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JAHCBLOBGKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNor");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ELIPCFMFOKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("ObjRedPoint");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, ALMDPHINCBM ECNCGICGDGO, Action<NCFIPKOINPJ> FAPMMFAGJFE)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.ECNCGICGDGO = ECNCGICGDGO;
		DCLHIBHKHKB.text = ECNCGICGDGO.FGEANDDHBBM;
		ALECGJNLLNK.text = IKGGLHFGFJJ();
		AKGEKNHBLAG = FAPMMFAGJFE;
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = FDLJOFLLPCM;
		if (ECNCGICGDGO.NOPGNEDPOFJ)
		{
			if (JFAOCELMFEF())
			{
				LBPHALIGJNP = ECNCGICGDGO.DGHKDPIENPC == 1;
			}
			else
			{
				LBPHALIGJNP = ECNCGICGDGO.JAOENJACNJC > 0;
			}
		}
		else
		{
			LBPHALIGJNP = ECNCGICGDGO.DGHKDPIENPC == 1;
		}
		MAIFJPCNBGP();
	}

	public void IMLCGPFBBMJ(bool LBPHALIGJNP)
	{
		_ = this.LBPHALIGJNP;
		if (ECNCGICGDGO.NOPGNEDPOFJ)
		{
			if (JFAOCELMFEF())
			{
				this.LBPHALIGJNP = LBPHALIGJNP;
			}
			else
			{
				this.LBPHALIGJNP = ECNCGICGDGO.JAOENJACNJC > 0;
			}
		}
		else
		{
			this.LBPHALIGJNP = LBPHALIGJNP;
		}
		MAIFJPCNBGP();
	}

	public bool FBBDKLOMGJA()
	{
		if (!(IIOABMACGMK == null))
		{
			return IIOABMACGMK.gameObject == null;
		}
		return true;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	private bool JFAOCELMFEF()
	{
		if (ECNCGICGDGO == null)
		{
			return true;
		}
		List<MPCAEBJJGFD> list = ECNCGICGDGO.KGJBGDBKDCO();
		if (list == null)
		{
			return true;
		}
		uint num = ECNCGICGDGO.IADFMFAGADN;
		int num2 = 0;
		foreach (MPCAEBJJGFD item in list)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.IMJMMNPMIEH);
			if (oIJFLKHENML != null)
			{
				long num3 = oIJFLKHENML.MIBCGNGAJNJ;
				if (num3 > 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > num3)
				{
					num2++;
				}
			}
		}
		return num2 == num;
	}

	public void MHEEICBDOEE()
	{
	}

	public NCFIPKOINPJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FDLJOFLLPCM(GameObject BPNAMLNEDMJ)
	{
		AKGEKNHBLAG(this);
	}
}
