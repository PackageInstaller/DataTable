using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class DJOIAGLFNFF
{
	private Transform PPJGFEAOAKE;

	private GameObject LLJMDMEOLKJ;

	private Transform JPDIIMBCGAK;

	private CanvasGroup BBIOOMDFPIA;

	private bool KMAHFFNNFKK = true;

	public List<HFNBNPCDKFN> DMNKKNLONNK = new List<HFNBNPCDKFN>(4);

	private CMNMBFLLOEL AMFIOCPAHGP;

	public void CLOIAAOPNKE()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null)
		{
			long fDJILAAJAHE = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.GPNEDNDNELJ;
			OHPADIJIDLC(fDJILAAJAHE);
		}
		else
		{
			MELFHOINILI();
		}
	}

	public void GGHPLAAPBIF(HCMEGELGGDA MJCGECFOFLP)
	{
		HFNBNPCDKFN hFNBNPCDKFN = OOPHHGKOBBO();
		DMNKKNLONNK.Add(hFNBNPCDKFN);
		int jFDBEBMJNEE = DMNKKNLONNK.Count - 1;
		hFNBNPCDKFN.JDILFIPPPDL(MJCGECFOFLP, jFDBEBMJNEE, PKMOINEKCNC: true);
	}

	public void GFBJCNBKEMP()
	{
		KMAHFFNNFKK = false;
		KACOCCJNMIG();
	}

	public void OHPADIJIDLC(long FDJILAAJAHE)
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			item.OCJHPGDFPFE(item.GGCNAAFDMME == FDJILAAJAHE);
		}
	}

	[CompilerGenerated]
	private void LCLAHPFKBJD(object BPHHALPPCME)
	{
		AMFIOCPAHGP?.AKPGFBCHOBE();
	}

	public void AFJBEANGFHP(bool DOPNDNCHIAB)
	{
		BBIOOMDFPIA.alpha = (DOPNDNCHIAB ? 0.4f : 1f);
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			item.AFJBEANGFHP(DOPNDNCHIAB);
		}
	}

	private HFNBNPCDKFN OOPHHGKOBBO()
	{
		return new HFNBNPCDKFN(JPDIIMBCGAK);
	}

	public void DGGKOILCEBJ(bool GLHCPBIHJAF)
	{
		if (BBIOOMDFPIA != null)
		{
			BBIOOMDFPIA.alpha = (GLHCPBIHJAF ? 1f : 0.4f);
		}
	}

	public void PHOODFGOLMH(StageSide ECPLMNIMDGH)
	{
	}

	public void PIBOIHIFKEP(long FDJILAAJAHE, bool IKAGEMOMDKO = false)
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			if (item.GGCNAAFDMME == FDJILAAJAHE)
			{
				item.AMBANFAFCHA(IKAGEMOMDKO);
				break;
			}
		}
	}

	public void MELFHOINILI()
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			item.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
	}

	private HFNBNPCDKFN BHOCNECHEEM(int CONEILLICCH, int MKEMAJFGGCH)
	{
		int count = DMNKKNLONNK.Count;
		for (int i = 0; i < count; i++)
		{
			HFNBNPCDKFN hFNBNPCDKFN = DMNKKNLONNK.get_Item((CONEILLICCH + MKEMAJFGGCH * i + count) % count);
			if (hFNBNPCDKFN.FKNFMFGFEJJ.interactable && hFNBNPCDKFN.FKNFMFGFEJJ.enabled && hFNBNPCDKFN.FKNFMFGFEJJ.gameObject.activeInHierarchy)
			{
				return hFNBNPCDKFN;
			}
		}
		return null;
	}

	public void MHEEICBDOEE()
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			item.MHEEICBDOEE();
		}
		DMNKKNLONNK.Clear();
	}

	public void OIKLGHIBINI(long FDJILAAJAHE, AMOLJFDNBBA DMLAAAJAFLL)
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			if (item.GGCNAAFDMME == FDJILAAJAHE)
			{
				item.FJIADMJFFBN(DMLAAAJAFLL);
				break;
			}
		}
	}

	public void FPJKNGOCANF(long FDJILAAJAHE)
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			if (item.GGCNAAFDMME == FDJILAAJAHE)
			{
				item.LLKLHODCNGO();
				break;
			}
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		ECACABAAFDJ = false;
		if (AMFIOCPAHGP == null)
		{
			AMFIOCPAHGP = new CMNMBFLLOEL(LLJMDMEOLKJ, BNNFHJFCMOF: true);
		}
		if (ECACABAAFDJ)
		{
			for (int i = 0; i < DMNKKNLONNK.Count; i++)
			{
				DMNKKNLONNK.get_Item(i).FPNPPHIPMGF(FMDHHEJLPML: true);
			}
			AMFIOCPAHGP.FJCKNDEFDKB();
			CLOIAAOPNKE();
			PEEGOANOAEH();
			return;
		}
		for (int j = 0; j < DMNKKNLONNK.Count; j++)
		{
			DMNKKNLONNK.get_Item(j).FPNPPHIPMGF(FMDHHEJLPML: false);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object BPHHALPPCME) =>
		{
			AMFIOCPAHGP?.AKPGFBCHOBE();
		});
		MELFHOINILI();
		KACOCCJNMIG();
	}

	private void KACOCCJNMIG()
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			item.GFBJCNBKEMP();
		}
	}

	public void CPJBEGADIPP()
	{
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item.GGCNAAFDMME) != null)
			{
				item.AMBANFAFCHA();
			}
		}
	}

	public void GFJOFAGGKLH(KeyCode ENOPGNALLNL)
	{
		switch (ENOPGNALLNL)
		{
		case KeyCode.Tab:
			if (DMNKKNLONNK.Count > 0)
			{
				int num = PHHAKLAOGJB();
				BHOCNECHEEM((num >= 0) ? num : 0, 1)?.FKNFMFGFEJJ.onClick.Invoke();
			}
			break;
		case KeyCode.LeftShift:
			if (DMNKKNLONNK.Count > 0)
			{
				int num2 = PHHAKLAOGJB();
				BHOCNECHEEM((num2 < 0) ? (DMNKKNLONNK.Count - 1) : num2, -1)?.FKNFMFGFEJJ.onClick.Invoke();
			}
			break;
		case KeyCode.F1:
			if (DMNKKNLONNK.Count > 0)
			{
				IMACBEIAMOK.IIDGLGCMEHH.KIMMALGDLBN(DMNKKNLONNK.get_Item(0).FKNFMFGFEJJ);
			}
			break;
		case KeyCode.F2:
			if (DMNKKNLONNK.Count > 1)
			{
				IMACBEIAMOK.IIDGLGCMEHH.KIMMALGDLBN(DMNKKNLONNK.get_Item(1).FKNFMFGFEJJ);
			}
			break;
		case KeyCode.F3:
			if (DMNKKNLONNK.Count > 2)
			{
				IMACBEIAMOK.IIDGLGCMEHH.KIMMALGDLBN(DMNKKNLONNK.get_Item(2).FKNFMFGFEJJ);
			}
			break;
		case KeyCode.F4:
			if (DMNKKNLONNK.Count > 3)
			{
				IMACBEIAMOK.IIDGLGCMEHH.KIMMALGDLBN(DMNKKNLONNK.get_Item(3).FKNFMFGFEJJ);
			}
			break;
		}
	}

	private void PEEGOANOAEH()
	{
		if (!KMAHFFNNFKK)
		{
			return;
		}
		foreach (HFNBNPCDKFN item in DMNKKNLONNK)
		{
			item.IKEJHHGJEMI();
		}
	}

	public void IKEJHHGJEMI()
	{
		KMAHFFNNFKK = true;
		PEEGOANOAEH();
	}

	private int PHHAKLAOGJB()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null)
		{
			for (int i = 0; i < DMNKKNLONNK.Count; i++)
			{
				if (DMNKKNLONNK.get_Item(i).GGCNAAFDMME == Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.GPNEDNDNELJ)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public DJOIAGLFNFF(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PPJGFEAOAKE = component.GMBACJEEACH<Transform>("mGrpChrList");
		LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
		JPDIIMBCGAK = component.GMBACJEEACH<Transform>("mHeadListRoot");
		BBIOOMDFPIA = PPJGFEAOAKE.GetComponent<CanvasGroup>();
	}
}
