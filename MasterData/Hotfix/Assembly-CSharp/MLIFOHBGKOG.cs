using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLIFOHBGKOG
{
	public class AADFFOICPJL
	{
		private Transform PEEDAPMEIKH;

		private Transform EMKDDFMJKEF;

		private Image IMIKNJCIOLI;

		private Transform BIEGNPCNDPM;

		private GameObject OCJJGAOBAFC;

		private GFButton FHAMHJLOFPI;

		private CanvasGroup BBIOOMDFPIA;

		private uint DDCGPCDNMEO;

		private Action<uint> PMMLMLDAFPC;

		private Text AGJPLNGDACD;

		private bool DLDOFAFOKGD;

		private Animator EOBHELMIIEL;

		public const string CLDOFOIGOBJ = "FadeOut";

		public const string OBJJDJNGMNF = "FadeIn";

		private AJKNCHEJGEA EACLBHHMCKJ;

		private Image CNDAMIMDAMF;

		public uint FENKHJDMABL => DDCGPCDNMEO;

		public bool AOJLKMGGJCD => DLDOFAFOKGD;

		private void ANIOPEGGAKH(bool LHAKAMMMCHM)
		{
			DHIAAJDBJLA();
			if (LHAKAMMMCHM)
			{
				EOBHELMIIEL.ResetTrigger("FadeOut");
				EOBHELMIIEL.SetTrigger("FadeIn");
				EMKDDFMJKEF.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				EOBHELMIIEL.ResetTrigger("FadeIn");
				EOBHELMIIEL.SetTrigger("FadeOut");
				EACLBHHMCKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, IGBJEECECJE);
			}
		}

		private void DHIAAJDBJLA()
		{
			if (EACLBHHMCKJ != null)
			{
				EACLBHHMCKJ.OFCHJEBIIKP();
				EACLBHHMCKJ.CMDIPCEEPHO();
				EACLBHHMCKJ = null;
			}
		}

		public void GMGNFCELKJP(bool IPNCIHOKDCA)
		{
			FHAMHJLOFPI.interactable = IPNCIHOKDCA;
		}

		public void LBNHIABCMLI(bool LHAKAMMMCHM)
		{
			BBIOOMDFPIA.blocksRaycasts = LHAKAMMMCHM;
		}

		private void LFOBCGNGCPB()
		{
			PMMLMLDAFPC?.Invoke(DDCGPCDNMEO);
		}

		public void BPHNMIDMFKM()
		{
			DLDOFAFOKGD = false;
			if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(DDCGPCDNMEO, out var value))
			{
				DLDOFAFOKGD = value.PHKAKDMIJGB();
			}
			ANIOPEGGAKH(DLDOFAFOKGD);
			if (DLDOFAFOKGD)
			{
				CNDAMIMDAMF.color = FOPLKIKKCGG.KIDEBJAEFNN((int)DDCGPCDNMEO);
			}
		}

		public AADFFOICPJL(Transform KMJIHGABOMM, uint KKGHFGOJGPJ, Action<uint> JFNACJHNNGB)
		{
			LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
			FHAMHJLOFPI = KMJIHGABOMM.GetComponent<GFButton>();
			OCJJGAOBAFC = KMJIHGABOMM.gameObject;
			PEEDAPMEIKH = component.GMBACJEEACH<Transform>("mGrpMain");
			EMKDDFMJKEF = component.GMBACJEEACH<Transform>("mGrpSubStageIcon");
			EOBHELMIIEL = EMKDDFMJKEF.GetComponent<Animator>();
			IMIKNJCIOLI = component.GMBACJEEACH<Image>("mIconSubStage");
			BIEGNPCNDPM = component.GMBACJEEACH<Transform>("mGrpSubStage");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			CNDAMIMDAMF = component.GMBACJEEACH<Image>("mImgRing");
			PEEDAPMEIKH.KJKHOEOBEPE(KKGHFGOJGPJ == 0);
			EMKDDFMJKEF.KJKHOEOBEPE(JLDANEKNAAH: false);
			BIEGNPCNDPM.KJKHOEOBEPE(KKGHFGOJGPJ != 0);
			AGJPLNGDACD.KJKHOEOBEPE(KKGHFGOJGPJ != 0);
			AGJPLNGDACD.text = KKGHFGOJGPJ.ToString();
			FHAMHJLOFPI.OFGHPEHAJFA(LFOBCGNGCPB);
			BBIOOMDFPIA = FHAMHJLOFPI.GetComponent<CanvasGroup>();
			DDCGPCDNMEO = KKGHFGOJGPJ;
			PMMLMLDAFPC = JFNACJHNNGB;
		}

		private void IGBJEECECJE(object BPNAMLNEDMJ)
		{
			EMKDDFMJKEF.KJKHOEOBEPE(JLDANEKNAAH: false);
			DHIAAJDBJLA();
		}

		public void GCOIBHGFMOC()
		{
			DHIAAJDBJLA();
			UnityEngine.Object.Destroy(OCJJGAOBAFC);
		}
	}

	public class IICBMNDCJOB
	{
		public enum LAPDOKPKKMJ
		{
			Normal,
			InSkill
		}

		private GameObject EANLGNOHIBE;

		private GFButton FHAMHJLOFPI;

		private GFButton BEGCHCJOIGC;

		private GFButton JLPKPOHGPBK;

		private Animator EOBHELMIIEL;

		private AJKNCHEJGEA DAGKPPGNNBD;

		private static float EMKAHBGLMBE = 2f;

		public const string CLDOFOIGOBJ = "FadeOut";

		public const string OBJJDJNGMNF = "FadeIn";

		private LAPDOKPKKMJ EBMGAPCONCB;

		private bool GJLJBDNAJKL = true;

		public LAPDOKPKKMJ LPDEIAGBOJB => EBMGAPCONCB;

		public void GCOIBHGFMOC()
		{
			if (EANLGNOHIBE != null)
			{
				UnityEngine.Object.Destroy(EANLGNOHIBE);
			}
			Singleton<MessageSystemEx>.Instance.RemoveListener(101224u, DEPNLJHGMKA);
			if (DAGKPPGNNBD != null)
			{
				DAGKPPGNNBD.OFCHJEBIIKP();
				DAGKPPGNNBD.CMDIPCEEPHO();
				DAGKPPGNNBD = null;
			}
		}

		public void KOAFGCLEKBA(LAPDOKPKKMJ GDOKHMHOCKH)
		{
			EBMGAPCONCB = GDOKHMHOCKH;
			PBBLMHKOKBC();
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH)
		{
			if (DAGKPPGNNBD != null && !DAGKPPGNNBD.LLLONELJNAG)
			{
				DAGKPPGNNBD.OFCHJEBIIKP();
				DAGKPPGNNBD.CMDIPCEEPHO();
				DAGKPPGNNBD = null;
			}
			if (JLDANEKNAAH)
			{
				EOBHELMIIEL.ResetTrigger("FadeOut");
				EOBHELMIIEL.SetTrigger("FadeIn");
				GameObject eANLGNOHIBE = EANLGNOHIBE;
				if ((object)eANLGNOHIBE != null)
				{
					eANLGNOHIBE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
			else
			{
				EOBHELMIIEL.ResetTrigger("FadeIn");
				EOBHELMIIEL.SetTrigger("FadeOut");
				DAGKPPGNNBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EMKAHBGLMBE, IGBJEECECJE);
			}
		}

		private void BPBGFDGFLBM()
		{
			int num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.OEOKGIFEJKG;
			num++;
			if (EBMGAPCONCB == LAPDOKPKKMJ.InSkill)
			{
				if (num > Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count)
				{
					num = 0;
				}
			}
			else if (num > Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count)
			{
				num = 1;
			}
			KIJBDHMFDJG(num);
		}

		public void DIIOGKACFHN(bool JLDANEKNAAH)
		{
			FHAMHJLOFPI.KJKHOEOBEPE((GJLJBDNAJKL & JLDANEKNAAH) && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG > 0);
		}

		private void FJNHIPFPBME()
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.PKNFHEFCEIC();
			FPNPPHIPMGF(JLDANEKNAAH: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(101217u, false);
		}

		public void PBBLMHKOKBC()
		{
			bool flag = Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG > 0 && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count > 1;
			bool jLDANEKNAAH = (EBMGAPCONCB == LAPDOKPKKMJ.InSkill) | flag;
			bool jLDANEKNAAH2 = (EBMGAPCONCB == LAPDOKPKKMJ.InSkill) | flag;
			BEGCHCJOIGC.KJKHOEOBEPE(jLDANEKNAAH);
			JLPKPOHGPBK.KJKHOEOBEPE(jLDANEKNAAH2);
		}

		public IICBMNDCJOB(GameObject LLJMDMEOLKJ)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(101224u, DEPNLJHGMKA);
			LuaBindingNew component = LLJMDMEOLKJ.GetComponent<LuaBindingNew>();
			FHAMHJLOFPI = component.GMBACJEEACH<GFButton>("mBtnReturn");
			EANLGNOHIBE = LLJMDMEOLKJ;
			FHAMHJLOFPI.OFGHPEHAJFA(FJNHIPFPBME);
			LuaBindingNew component2 = component.GMBACJEEACH<Transform>("mGrpViewSwitch").GetComponent<UICommonContainer>().HFMJBAMEBMN()
				.GetComponent<LuaBindingNew>();
			BEGCHCJOIGC = component2.GMBACJEEACH<GFButton>("mBtn_PreGun");
			JLPKPOHGPBK = component2.GMBACJEEACH<GFButton>("mBtn_NextGun");
			PBBLMHKOKBC();
			BEGCHCJOIGC.OFGHPEHAJFA(DFIPIEGHAHG);
			JLPKPOHGPBK.OFGHPEHAJFA(BPBGFDGFLBM);
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			EBMGAPCONCB = LAPDOKPKKMJ.Normal;
		}

		private void DEPNLJHGMKA(DNJBEJGCEKM IHIJNGMLPPK)
		{
			DIIOGKACFHN(GJLJBDNAJKL = (bool)IHIJNGMLPPK.PGLIFEADPLM);
		}

		private void DFIPIEGHAHG()
		{
			int num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.OEOKGIFEJKG;
			num--;
			if (EBMGAPCONCB == LAPDOKPKKMJ.InSkill)
			{
				if (num < 0)
				{
					num = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count;
				}
			}
			else if (num < 1)
			{
				num = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count;
			}
			KIJBDHMFDJG(num);
		}

		private void IGBJEECECJE(object BPNAMLNEDMJ)
		{
			GameObject eANLGNOHIBE = EANLGNOHIBE;
			if ((object)eANLGNOHIBE != null)
			{
				eANLGNOHIBE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			DAGKPPGNNBD = null;
		}

		private void KIJBDHMFDJG(int EJHJBKCKHMH)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101217u, EJHJBKCKHMH != 0);
			if (EJHJBKCKHMH == 0)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.PKNFHEFCEIC();
			}
			else if (EJHJBKCKHMH > 0)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CBGIOMPMLIF(EJHJBKCKHMH - 1);
			}
		}
	}

	private Transform IJEOHIDGNGE;

	private ScrollListChild IIKEGKODBEF;

	private List<AADFFOICPJL> KJGDNDBFACD;

	private GameObject IAKGMOKMJDN;

	private IICBMNDCJOB PMJFLCCCJDP;

	private void MMGGEOAMMOO(uint KKGHFGOJGPJ)
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE is BFECGACOIKI) && !(Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE is DICHJMGCDNK))
		{
			PMJFLCCCJDP.FPNPPHIPMGF(KKGHFGOJGPJ != 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(101217u, KKGHFGOJGPJ != 0);
			if (KKGHFGOJGPJ == 0)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.PKNFHEFCEIC();
			}
			else
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CBGIOMPMLIF((int)(KKGHFGOJGPJ - 1));
			}
		}
	}

	private void BIKDKHHKPOP()
	{
		GameObject gameObject = MKHPGFJLPCB();
		KJGDNDBFACD.Add(new AADFFOICPJL(gameObject.transform, 0u, MMGGEOAMMOO));
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		for (uint num = 0u; num < hNOIJIAPLAD.FEFGJIJLBMB.Count; num++)
		{
			GameObject gameObject2 = MKHPGFJLPCB();
			KJGDNDBFACD.Add(new AADFFOICPJL(gameObject2.transform, num + 1, MMGGEOAMMOO));
		}
		IPGLKCLMMEA();
		PMJFLCCCJDP.FPNPPHIPMGF(Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG != 0);
		PMJFLCCCJDP.DIIOGKACFHN(JLDANEKNAAH: true);
	}

	public void BPHNMIDMFKM()
	{
		foreach (AADFFOICPJL item in KJGDNDBFACD)
		{
			item.BPHNMIDMFKM();
		}
	}

	public void GCOIBHGFMOC()
	{
		if (IAKGMOKMJDN != null)
		{
			UnityEngine.Object.Destroy(IAKGMOKMJDN);
			IAKGMOKMJDN = null;
		}
		if (KJGDNDBFACD != null)
		{
			foreach (AADFFOICPJL item in KJGDNDBFACD)
			{
				item.GCOIBHGFMOC();
			}
			KJGDNDBFACD.Clear();
			KJGDNDBFACD = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(101218u, IKCLNADNMDN);
	}

	private void IKCLNADNMDN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PMJFLCCCJDP.DIIOGKACFHN(JLDANEKNAAH: true);
		IPGLKCLMMEA();
	}

	public MLIFOHBGKOG(Transform KMJIHGABOMM, IICBMNDCJOB DPMFLEAOMBC)
	{
		bool flag = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count > 0;
		KMJIHGABOMM.KJKHOEOBEPE(flag);
		if (flag)
		{
			KJGDNDBFACD = new List<AADFFOICPJL>();
			IIKEGKODBEF = KMJIHGABOMM.GetComponent<ScrollListChild>();
			IAKGMOKMJDN = IIKEGKODBEF.GHHMGPGKEBD(IIKEGKODBEF.transform).gameObject;
			PMJFLCCCJDP = DPMFLEAOMBC;
			BIKDKHHKPOP();
			Singleton<MessageSystemEx>.Instance.AddListener(101218u, IKCLNADNMDN);
		}
	}

	public void KMLIDKFDKMI(bool LHAKAMMMCHM)
	{
		PMJFLCCCJDP?.FPNPPHIPMGF((Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG != 0 || PMJFLCCCJDP.LPDEIAGBOJB == IICBMNDCJOB.LAPDOKPKKMJ.InSkill) & LHAKAMMMCHM);
	}

	private GameObject MKHPGFJLPCB()
	{
		ScrollListChild component = IAKGMOKMJDN.GetComponent<ScrollListChild>();
		return component.GHHMGPGKEBD(component.transform).gameObject;
	}

	private void IPGLKCLMMEA()
	{
		KNNBKLJMOCC kNNBKLJMOCC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP;
		foreach (AADFFOICPJL item in KJGDNDBFACD)
		{
			item.GMGNFCELKJP(item.FENKHJDMABL != kNNBKLJMOCC.OEOKGIFEJKG);
		}
		PMJFLCCCJDP.PBBLMHKOKBC();
	}

	public void PFOBNMKOENH(bool LHAKAMMMCHM)
	{
		foreach (AADFFOICPJL item in KJGDNDBFACD)
		{
			item.LBNHIABCMLI(LHAKAMMMCHM);
		}
	}
}
