using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KNCPGHPHDDK
{
	private class HHMBOLEMAMN : KBKGELOJBNL
	{
		private IMIPKEGHHMP LLDHLCCEAOP;

		protected override bool NMKBGMFLAPG()
		{
			return LLDHLCCEAOP.ECJOAFDJGDC();
		}

		public HHMBOLEMAMN(KNCPGHPHDDK BCLHOEEIHEF, IMIPKEGHHMP FEDDJPKOJIM)
			: base(BCLHOEEIHEF, FEDDJPKOJIM)
		{
			LLDHLCCEAOP = FEDDJPKOJIM;
		}
	}

	private class CPDEDAJCKLF : KBKGELOJBNL
	{
		private MJDGGFCLNLM BNLFCLGELKK;

		public CPDEDAJCKLF(KNCPGHPHDDK BCLHOEEIHEF, MJDGGFCLNLM KGOAIELLKCJ)
			: base(BCLHOEEIHEF, KGOAIELLKCJ)
		{
			BNLFCLGELKK = KGOAIELLKCJ;
		}

		protected override bool NMKBGMFLAPG()
		{
			return BNLFCLGELKK.ECJOAFDJGDC();
		}
	}

	private class JGPFLKEAJDJ : KBKGELOJBNL
	{
		private BALGKLDJEIK MJFLNIHGMDH;

		public JGPFLKEAJDJ(KNCPGHPHDDK BCLHOEEIHEF, BALGKLDJEIK AKPAGLOPLFL)
			: base(BCLHOEEIHEF, AKPAGLOPLFL)
		{
			MJFLNIHGMDH = AKPAGLOPLFL;
		}

		protected override bool NMKBGMFLAPG()
		{
			return MJFLNIHGMDH.ECJOAFDJGDC();
		}
	}

	private class GKDHIKIDPMN : KBKGELOJBNL
	{
		private JLHMKBPLDGB EDBMOLBKIHM;

		protected override bool NMKBGMFLAPG()
		{
			return EDBMOLBKIHM.ECJOAFDJGDC();
		}

		public GKDHIKIDPMN(KNCPGHPHDDK BCLHOEEIHEF, JLHMKBPLDGB KOGLKMKNMPB)
			: base(BCLHOEEIHEF, KOGLKMKNMPB)
		{
			EDBMOLBKIHM = KOGLKMKNMPB;
		}
	}

	private class FLIAPCJONBF : KBKGELOJBNL
	{
		private OAPGPFCGHPA DDHFIGNIHCN;

		public FLIAPCJONBF(KNCPGHPHDDK BCLHOEEIHEF, OAPGPFCGHPA BNNFONMDHPI)
			: base(BCLHOEEIHEF, BNNFONMDHPI)
		{
			DDHFIGNIHCN = BNNFONMDHPI;
		}

		protected override bool NMKBGMFLAPG()
		{
			return DDHFIGNIHCN.MJKGBIBNEHC.ECJOAFDJGDC();
		}
	}

	public abstract class KBKGELOJBNL
	{
		private KMCFPLPHIFL DFEFACDLALL;

		protected KNCPGHPHDDK FPKLPEEMKJP;

		private Transform MGGDGMLGDCK;

		protected LODCustomGroup OLHNKMAEGFH;

		private bool ADPMEDCJGAG;

		private Type CFALLAICBHB;

		private bool FFMENHCFCPP;

		protected bool KBHLHIIIBGH;

		private float GCPCHFNIDFC;

		protected float BDMCNPAJKBG;

		private bool DFPNPGMJFAD;

		protected abstract bool NMKBGMFLAPG();

		protected KBKGELOJBNL(KNCPGHPHDDK BCLHOEEIHEF, KMCFPLPHIFL AJCECMHHPDG)
		{
			DFEFACDLALL = AJCECMHHPDG;
			FPKLPEEMKJP = BCLHOEEIHEF;
			if (AJCECMHHPDG.AEMIODFJKKJ.JLJJLHALGAD is GameObject gameObject)
			{
				MGGDGMLGDCK = gameObject.transform;
				OLHNKMAEGFH = gameObject.GetComponentInChildren<LODCustomGroup>();
			}
			ADPMEDCJGAG = OLHNKMAEGFH != null;
			FFMENHCFCPP = DFEFACDLALL != null && DFEFACDLALL.AEMIODFJKKJ != null && DFEFACDLALL.AEMIODFJKKJ.KLFLCLAAAAC == KLFLCLAAAAC.eGun;
		}

		public virtual void FOILKELLMPC(int JJDBINEHHEK, bool NFLBBPIPLCH = false)
		{
			if (ADPMEDCJGAG)
			{
				DFPNPGMJFAD = NFLBBPIPLCH;
				bool flag = NMKBGMFLAPG();
				if (KBHLHIIIBGH | flag)
				{
					JJDBINEHHEK = 1;
				}
				OLHNKMAEGFH.FOILKELLMPC(JJDBINEHHEK);
				if (flag)
				{
					OLHNKMAEGFH.KILMMKHFDNC(OLNJLCGMCGL: true);
				}
			}
		}

		protected int OJLPKPGJHGC()
		{
			if (!ADPMEDCJGAG)
			{
				return 0;
			}
			return OLHNKMAEGFH.OJLPKPGJHGC(BDMCNPAJKBG);
		}

		public virtual void KNHJDEGCKBD(global::LKIEDBJHDOG<HGIFCJABNKJ> KPAHLAEINCG)
		{
			if (KPAHLAEINCG == null)
			{
				return;
			}
			if (!(KPAHLAEINCG is JLMEKGFLIMM))
			{
				if (!(KPAHLAEINCG is BPDEOFPCFBP))
				{
					if (KPAHLAEINCG is LDLBOADIPLF)
					{
						CFALLAICBHB = typeof(LDLBOADIPLF);
					}
				}
				else
				{
					CFALLAICBHB = typeof(BPDEOFPCFBP);
				}
			}
			else
			{
				CFALLAICBHB = typeof(JLMEKGFLIMM);
			}
		}

		protected virtual void AMPFNGINGHH(float MEEPBPJJGMN)
		{
		}

		public int NKPAJAACELJ()
		{
			if (!(OLHNKMAEGFH == null))
			{
				return OLHNKMAEGFH.FMCPIGLPNFB();
			}
			return 0;
		}

		public void Update()
		{
			if (!(MGGDGMLGDCK == null) && !DFPNPGMJFAD)
			{
				BDMCNPAJKBG = Vector3.Distance(MGGDGMLGDCK.position, FPKLPEEMKJP.IMAJDJNLJKC.position);
				if ((double)Mathf.Abs(GCPCHFNIDFC - BDMCNPAJKBG) > 0.1)
				{
					AMPFNGINGHH(BDMCNPAJKBG);
					GCPCHFNIDFC = BDMCNPAJKBG;
				}
				FOILKELLMPC(GMNGJFFGCPH());
			}
		}

		public virtual void GCOIBHGFMOC()
		{
			DFEFACDLALL = null;
		}

		protected virtual int GMNGJFFGCPH()
		{
			return OJLPKPGJHGC();
		}
	}

	private Dictionary<KMCFPLPHIFL, KBKGELOJBNL> PICPKPECFLP = new Dictionary<KMCFPLPHIFL, KBKGELOJBNL>();

	private float JODIDIHIOCC;

	private const float FIPLFDAOBOJ = 0.5f;

	private Transform IMAJDJNLJKC;

	private GEDOJPFMCMG OMEMAPJFANK;

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(622u, KNHJDEGCKBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(510u, IHHGMIADGEN);
		foreach (KeyValuePair<KMCFPLPHIFL, KBKGELOJBNL> item in PICPKPECFLP)
		{
			item.Value.GCOIBHGFMOC();
		}
		PICPKPECFLP.Clear();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(622u, KNHJDEGCKBD);
		Singleton<MessageSystemEx>.Instance.AddListener(510u, IHHGMIADGEN);
	}

	private void IHHGMIADGEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OMEMAPJFANK = (GEDOJPFMCMG)DKMPBDOFJNA.PGLIFEADPLM;
	}

	public KBKGELOJBNL FIGJFNGFKKN(KMCFPLPHIFL AJCECMHHPDG)
	{
		KBKGELOJBNL kBKGELOJBNL = null;
		if (AJCECMHHPDG is IMIPKEGHHMP iMIPKEGHHMP)
		{
			kBKGELOJBNL = new HHMBOLEMAMN(this, iMIPKEGHHMP);
			PICPKPECFLP.Add(iMIPKEGHHMP, kBKGELOJBNL);
		}
		else if (AJCECMHHPDG is MJDGGFCLNLM mJDGGFCLNLM)
		{
			kBKGELOJBNL = new CPDEDAJCKLF(this, mJDGGFCLNLM);
			PICPKPECFLP.Add(mJDGGFCLNLM, kBKGELOJBNL);
		}
		else if (AJCECMHHPDG is BALGKLDJEIK bALGKLDJEIK)
		{
			kBKGELOJBNL = new JGPFLKEAJDJ(this, bALGKLDJEIK);
			PICPKPECFLP.Add(bALGKLDJEIK, kBKGELOJBNL);
		}
		else if (AJCECMHHPDG is JLHMKBPLDGB jLHMKBPLDGB)
		{
			kBKGELOJBNL = new GKDHIKIDPMN(this, jLHMKBPLDGB);
			PICPKPECFLP.Add(jLHMKBPLDGB, kBKGELOJBNL);
			foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
			{
				kBKGELOJBNL = new FLIAPCJONBF(this, (OAPGPFCGHPA)item);
				PICPKPECFLP.Add((OAPGPFCGHPA)item, kBKGELOJBNL);
			}
		}
		return kBKGELOJBNL;
	}

	public void Update()
	{
		IMAJDJNLJKC = NKKIJGDCLGA.NKAPEHMHMDB.transform;
		foreach (KeyValuePair<KMCFPLPHIFL, KBKGELOJBNL> item in PICPKPECFLP)
		{
			item.Value.Update();
		}
	}

	private void KNHJDEGCKBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<KMCFPLPHIFL, KBKGELOJBNL> item in PICPKPECFLP)
		{
			item.Value.KNHJDEGCKBD((global::LKIEDBJHDOG<HGIFCJABNKJ>)DKMPBDOFJNA.PGLIFEADPLM);
		}
	}

	public void MIAICPAECAA(KMCFPLPHIFL AJCECMHHPDG)
	{
		if (PICPKPECFLP.ContainsKey(AJCECMHHPDG))
		{
			PICPKPECFLP.get_Item(AJCECMHHPDG).GCOIBHGFMOC();
			PICPKPECFLP.Remove(AJCECMHHPDG);
		}
	}

	public bool FCGMKGJHEKC(KMCFPLPHIFL AJCECMHHPDG)
	{
		if (OMEMAPJFANK != null)
		{
			return AJCECMHHPDG.GPNEDNDNELJ == OMEMAPJFANK.GPNEDNDNELJ;
		}
		return false;
	}
}
