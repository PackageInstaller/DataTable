using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKCLIKPDIOO
{
	private Action LJNPMIJKJDJ;

	private RepeatedField<uint> LOPNGIEPAGO;

	private int GBFDGLCHEBG;

	private List<HPOFNKAFJCN> OKALBIKLNGI = new List<HPOFNKAFJCN>();

	private List<LHPGKJFHIMH> BHOLIODOPLL = new List<LHPGKJFHIMH>();

	private MOBANADFIHE FMEOJJIEJOA;

	private bool OBKKJJPOIJH;

	private ScrollRect PCHIJDPGCKE;

	private float MNNNNJJFNPF = 0.003f;

	private AJKNCHEJGEA AIAOOELKGNM;

	private uint EBGHHMIKNKK;

	private int FEJENCPIKKP;

	private bool CDHJBJDJIPL;

	private float FBBANIHAAHN;

	private float BGGJBFAIGOD = 0.2f;

	private bool DLFADKCLCAM;

	private float KMDDDAEILII;

	private float JBMOLCLEKNC = 1.5f;

	private AJKNCHEJGEA GGJJNEENBKN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform BKIDOOJCIDP;

	private Text FJMEFBAEIMG;

	private ScrollListChild FEKEKCFPABF;

	private RectTransform KICPNNKPMAC;

	private GFButton ILIBFHIBLDJ;

	private RectTransform GFNMOKGLMDG;

	private Text ODBKPPCJABF;

	private Image JLAOPHIJGLJ;

	private GFButton HCABFINJLFN;

	private RectTransform IKDEILJCFBG;

	private RectTransform MNPFLMBDKEK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void GGAEGPEEEMP()
	{
		PCHIJDPGCKE.vertical = true;
		AIAOOELKGNM?.OFCHJEBIIKP();
		OBKKJJPOIJH = true;
		IKDEILJCFBG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		KICPNNKPMAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		BKIDOOJCIDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		FMEOJJIEJOA.BECDIDEDCHO(0);
		FMEOJJIEJOA.DMEPBEJOLED();
		PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.AssemblyCombination);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
	}

	public void LKOLLIOIEBI()
	{
		AABEEGCNKAI();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BKIDOOJCIDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Use");
		FJMEFBAEIMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Question");
		FEKEKCFPABF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Action");
		KICPNNKPMAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MakeUp");
		ILIBFHIBLDJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MakeUp");
		GFNMOKGLMDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Convert");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HCABFINJLFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skip");
		IKDEILJCFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reply");
		MNPFLMBDKEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpList");
	}

	private uint MJCAIAOBAPA(HBALIMANELB JHJKGIIFDKB, int PBBPDEBELOK)
	{
		uint result = 0u;
		switch (PBBPDEBELOK)
		{
		case 0:
			result = JHJKGIIFDKB.PGFMPPOGEBK;
			break;
		case 1:
			result = JHJKGIIFDKB.IDOEPDIDGID;
			break;
		case 2:
			result = JHJKGIIFDKB.LJJFGLDOJBP;
			break;
		}
		return result;
	}

	[CompilerGenerated]
	private void ACDFLKFIFAE(object BPNAMLNEDMJ)
	{
		PCHIJDPGCKE.vertical = true;
	}

	private void FCALPCEMAEC(GameObject PJIBLJBPEAO)
	{
		if (!OBKKJJPOIJH)
		{
			OKALBIKLNGI.get_Item(GBFDGLCHEBG - 1).LOGBAKNKMNM();
			for (int i = GBFDGLCHEBG; i < LOPNGIEPAGO.Count + 1; i++)
			{
				NEHKHILLFKK(FFHPOKLJPGE: true);
			}
			GGAEGPEEEMP();
			PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Question, 1);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
		}
		else
		{
			CDHJBJDJIPL = false;
			DLFADKCLCAM = false;
			GGJJNEENBKN?.OFCHJEBIIKP();
			NFFMCHGJFPC();
			PMDGGCIDHGD content2 = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.CombinationTime, 1);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content2);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void HDAFGNAPIFH(int PBBPDEBELOK)
	{
		int index = GBFDGLCHEBG - 1;
		HBALIMANELB dataById = LKPKEOCIFAI.CGGLJNDGCJE.GetDataById(LOPNGIEPAGO[index]);
		uint num = MJCAIAOBAPA(dataById, PBBPDEBELOK);
		if (dataById.LOGOKIGNFCI == 0 || dataById.LOGOKIGNFCI == PBBPDEBELOK + 1)
		{
			if (num != 0)
			{
				FMEOJJIEJOA.NNBNPKDCAIN(num, EPEGCPNKDOB);
			}
			else
			{
				EPEGCPNKDOB();
			}
			PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Answener, -1, (int)LOPNGIEPAGO[index], 1);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
		}
		else
		{
			if (num != 0)
			{
				FMEOJJIEJOA.NNBNPKDCAIN(num, KLIMINLGHCA);
			}
			else
			{
				KLIMINLGHCA();
			}
			PMDGGCIDHGD content2 = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Answener, -1, (int)LOPNGIEPAGO[index], 2);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content2);
		}
	}

	private void NFFMCHGJFPC()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		LJNPMIJKJDJ?.Invoke();
	}

	private void MANOOFEBNEE()
	{
		GGJJNEENBKN?.OFCHJEBIIKP();
		Transform transform = FAALMOIFKAC.transform;
		if (FEJENCPIKKP == 0)
		{
			OKALBIKLNGI.get_Item(FEJENCPIKKP).KMGPAGAPKCB(CONEILLICCH: true);
			CDHJBJDJIPL = true;
			FAALMOIFKAC.transform.localPosition = new Vector3(transform.localPosition.x, 0f, 0f);
			return;
		}
		RectTransform component = FAALMOIFKAC.GetComponent<RectTransform>();
		HPOFNKAFJCN hPOFNKAFJCN = OKALBIKLNGI.get_Item(FEJENCPIKKP - 1);
		Transform transform2 = hPOFNKAFJCN.IIOABMACGMK.transform;
		RectTransform component2 = hPOFNKAFJCN.IIOABMACGMK.GetComponent<RectTransform>();
		float num = Mathf.Abs(transform2.localPosition.y) + component2.sizeDelta.y + 12f;
		if (num > component.sizeDelta.y)
		{
			num = component.sizeDelta.y;
		}
		float num2 = MNNNNJJFNPF * Mathf.Abs(FAALMOIFKAC.transform.localPosition.y - num);
		FAALMOIFKAC.transform.DOLocalMoveY(num, num2);
		GGJJNEENBKN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2, (object BPNAMLNEDMJ) =>
		{
			OKALBIKLNGI.get_Item(FEJENCPIKKP - 1).KMGPAGAPKCB(CONEILLICCH: true);
			CDHJBJDJIPL = true;
		});
	}

	private void NEHKHILLFKK(bool FFHPOKLJPGE)
	{
		if (GBFDGLCHEBG >= LOPNGIEPAGO.Count)
		{
			GGAEGPEEEMP();
			return;
		}
		HPOFNKAFJCN hPOFNKAFJCN;
		if (GBFDGLCHEBG >= OKALBIKLNGI.Count)
		{
			hPOFNKAFJCN = new HPOFNKAFJCN(FAALMOIFKAC.GHHMGPGKEBD());
			OKALBIKLNGI.Add(hPOFNKAFJCN);
		}
		else
		{
			hPOFNKAFJCN = OKALBIKLNGI.get_Item(GBFDGLCHEBG);
		}
		hPOFNKAFJCN.PKBKGFGNFBL(LOPNGIEPAGO[GBFDGLCHEBG]);
		if (FFHPOKLJPGE)
		{
			IKDEILJCFBG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			hPOFNKAFJCN.LOGBAKNKMNM();
		}
		else
		{
			IKDEILJCFBG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HBALIMANELB dataById = LKPKEOCIFAI.CGGLJNDGCJE.GetDataById(LOPNGIEPAGO[GBFDGLCHEBG]);
			FJMEFBAEIMG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(510008), GBFDGLCHEBG + 1, LOPNGIEPAGO.Count, dataById.PKFGBNOAHKC);
			for (int i = 0; i < BHOLIODOPLL.Count; i++)
			{
				BHOLIODOPLL.get_Item(i).PKBKGFGNFBL(LOPNGIEPAGO[GBFDGLCHEBG], i, HDAFGNAPIFH);
			}
			PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Question, -1, (int)LOPNGIEPAGO[GBFDGLCHEBG]);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
		}
		NIAHHKEGNEL();
		GBFDGLCHEBG++;
	}

	public EKCLIKPDIOO(Transform IIHMKDNGOAA, MOBANADFIHE NINCHDCKCNM, uint PAPNJOHELJJ)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EBGHHMIKNKK = PAPNJOHELJJ;
		FMEOJJIEJOA = NINCHDCKCNM;
		MHCKECCEIAH.DCCGIKDBLPO(HCABFINJLFN).onClick = FCALPCEMAEC;
		MHCKECCEIAH.DCCGIKDBLPO(ILIBFHIBLDJ).onClick = BFCIEEKHGOE;
		PCHIJDPGCKE = MNPFLMBDKEK.GetComponent<ScrollRect>();
	}

	public void PKBKGFGNFBL(uint CPFNEGHFOME, Action OIEJDBDDNII)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		KICPNNKPMAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BKIDOOJCIDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LJNPMIJKJDJ = OIEJDBDDNII;
		LOPNGIEPAGO = LKPKEOCIFAI.IAPDJFAOHEG.GetDataById(CPFNEGHFOME)?.BJHIGAPDGBP;
		if (LOPNGIEPAGO == null)
		{
			NFFMCHGJFPC();
			return;
		}
		if (BHOLIODOPLL.Count <= 0)
		{
			for (int i = 0; i < 3; i++)
			{
				LHPGKJFHIMH item = new LHPGKJFHIMH(FEKEKCFPABF.GHHMGPGKEBD());
				BHOLIODOPLL.Add(item);
			}
		}
		GBFDGLCHEBG = 0;
		NEHKHILLFKK(FFHPOKLJPGE: false);
	}

	private void AABEEGCNKAI()
	{
		if (CDHJBJDJIPL)
		{
			if (Time.deltaTime + FBBANIHAAHN >= BGGJBFAIGOD)
			{
				FBBANIHAAHN = 0f;
				CDHJBJDJIPL = false;
				OKALBIKLNGI.get_Item(FEJENCPIKKP - 1).KMGPAGAPKCB(CONEILLICCH: false);
				DLFADKCLCAM = true;
			}
			else
			{
				FBBANIHAAHN += Time.deltaTime;
			}
		}
		if (DLFADKCLCAM)
		{
			if (Time.deltaTime + KMDDDAEILII >= JBMOLCLEKNC)
			{
				KMDDDAEILII = 0f;
				DLFADKCLCAM = false;
				FJKGJPCABPP();
			}
			else
			{
				KMDDDAEILII += Time.deltaTime;
			}
		}
	}

	public void KLIMINLGHCA()
	{
		OKALBIKLNGI.get_Item(GBFDGLCHEBG - 1).OBIJJOCKJLN(NECKPKCEBJM: true);
	}

	private void NIAHHKEGNEL()
	{
		AIAOOELKGNM?.OFCHJEBIIKP();
		RectTransform component = FAALMOIFKAC.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component);
		RectTransform component2 = MNPFLMBDKEK.GetComponent<RectTransform>();
		Transform transform = FAALMOIFKAC.transform;
		if (component.rect.height <= component2.rect.height || GBFDGLCHEBG == 0)
		{
			PCHIJDPGCKE.vertical = true;
			FAALMOIFKAC.transform.localPosition = new Vector3(transform.localPosition.x, 0f, 0f);
			return;
		}
		PCHIJDPGCKE.vertical = false;
		float num = MNNNNJJFNPF * component.sizeDelta.y;
		FAALMOIFKAC.transform.DOLocalMoveY(component.sizeDelta.y, num);
		AIAOOELKGNM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPNAMLNEDMJ) =>
		{
			PCHIJDPGCKE.vertical = true;
		});
	}

	private void KMGPAGAPKCB()
	{
		PCHIJDPGCKE.vertical = false;
		FEJENCPIKKP = 0;
		FJKGJPCABPP();
	}

	private void FJKGJPCABPP()
	{
		if (FEJENCPIKKP >= LOPNGIEPAGO.Count)
		{
			NFFMCHGJFPC();
		}
		else if (FEJENCPIKKP < OKALBIKLNGI.Count)
		{
			MANOOFEBNEE();
			FEJENCPIKKP++;
		}
	}

	private void EPEGCPNKDOB()
	{
		OKALBIKLNGI.get_Item(GBFDGLCHEBG - 1).LOGBAKNKMNM();
		NEHKHILLFKK(FFHPOKLJPGE: false);
	}

	private void BFCIEEKHGOE(GameObject PJIBLJBPEAO)
	{
		BKIDOOJCIDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FMEOJJIEJOA.BECDIDEDCHO(1);
		KMGPAGAPKCB();
		PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.ClickCombination);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
	}

	[CompilerGenerated]
	private void JFMNCGCBGLK(object BPNAMLNEDMJ)
	{
		OKALBIKLNGI.get_Item(FEJENCPIKKP - 1).KMGPAGAPKCB(CONEILLICCH: true);
		CDHJBJDJIPL = true;
	}
}
