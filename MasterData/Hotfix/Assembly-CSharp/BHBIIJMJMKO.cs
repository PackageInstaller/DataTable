using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using GF2.Message;
using UnityEngine;

public class BHBIIJMJMKO : JGJBDCBPIIK
{
	[CompilerGenerated]
	private BOGLKHOKKJO DBNJLCHBGGM__BackingField;

	[CompilerGenerated]
	private FDIJBEEJBBL KHPFMFPLIKG__BackingField;

	[CompilerGenerated]
	private MHCJLMHCAPB JODJCHJNPPA__BackingField;

	[CompilerGenerated]
	private IKNOOOPANME IFFPKKKAPPA__BackingField;

	private GHIFIACLPNJ CGKMMABFJNP;

	private PGGPCMNGCNA DEOEFIPKLBI;

	private HBAMGKLDMEB PMNCGIOFBHM;

	private DILDPKDBBIP MEAGDMFNLOK;

	private OBECEFGNAAG PHIEJHLHOLO;

	public BOGLKHOKKJO FDMGGOHBIHH
	{
		[CompilerGenerated]
		get
		{
			return DBNJLCHBGGM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBNJLCHBGGM__BackingField = value;
		}
	}

	public FDIJBEEJBBL DBLGDPELFAF
	{
		[CompilerGenerated]
		get
		{
			return KHPFMFPLIKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHPFMFPLIKG__BackingField = value;
		}
	}

	public MHCJLMHCAPB BFJKDNOCHND
	{
		[CompilerGenerated]
		get
		{
			return JODJCHJNPPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JODJCHJNPPA__BackingField = value;
		}
	}

	public IKNOOOPANME LPDJFDAAJIK
	{
		[CompilerGenerated]
		get
		{
			return IFFPKKKAPPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IFFPKKKAPPA__BackingField = value;
		}
	}

	public void GFAGHFPIIGC()
	{
		Camera camera = DBLGDPELFAF.INFLLHBPEHE();
		if (!(camera == null))
		{
			EffectFade[] componentsInChildren = camera.GetComponentsInChildren<EffectFade>();
			foreach (EffectFade effectFade in componentsInChildren)
			{
				effectFade.FHODCLEFDJP();
				effectFade.PCIKKIOHMNI();
				Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().HKFGPOFGBAB(effectFade.LPKNPCOLKDJ, effectFade.transform);
			}
		}
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		BFJKDNOCHND.GGDJEOBPHDH += PBJNMIALFIJ;
		HLCJMECBIEB(PBJNMIALFIJ, AOBPMBEANDC);
		if (CGKMMABFJNP == GHIFIACLPNJ.Pause)
		{
			GGEDAFGGFOG(NECKPKCEBJM: true);
		}
		else if (CGKMMABFJNP == GHIFIACLPNJ.Fighting)
		{
			GGEDAFGGFOG(NECKPKCEBJM: false);
			DBLGDPELFAF.FFEPMHOEBGL(DEOEFIPKLBI, PBJNMIALFIJ, AOBPMBEANDC);
			BFJKDNOCHND.JGHCNOIJIKK += PBJNMIALFIJ;
		}
	}

	private void MOFHNOAIBKG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DBLGDPELFAF == null)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
			{
				DBLGDPELFAF?.CKBKCCEGKFB();
				DBLGDPELFAF?.AEDMMKOEPPN(EDNEFFPMJNJ.StartGame);
			});
		}
		else
		{
			DBLGDPELFAF.CKBKCCEGKFB();
			DBLGDPELFAF.AEDMMKOEPPN(EDNEFFPMJNJ.StartGame);
		}
	}

	public void KKPKBINFMMI()
	{
		PHIEJHLHOLO = DBLGDPELFAF.GENNOAFBBIF();
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(PHIEJHLHOLO);
	}

	public void LPGHBBNLIFA(HBAMGKLDMEB FJFBLIEHHMJ)
	{
		LPDJFDAAJIK = new IKNOOOPANME();
		CGKMMABFJNP = GHIFIACLPNJ.None;
		PMNCGIOFBHM = FJFBLIEHHMJ;
		FDMGGOHBIHH = new BOGLKHOKKJO();
		FDMGGOHBIHH.LPGHBBNLIFA();
		DBLGDPELFAF = new FDIJBEEJBBL();
		DBLGDPELFAF.LPGHBBNLIFA(PMNCGIOFBHM);
		CGKMMABFJNP = GHIFIACLPNJ.Fighting;
		BFJKDNOCHND = new MHCJLMHCAPB();
		KKPKBINFMMI();
		TickManager.IMEHFOJFKKB.GGEDAFGGFOG(HMGDPNIFNOI: false);
	}

	private void GGEDAFGGFOG(bool NECKPKCEBJM)
	{
		TickManager.IMEHFOJFKKB.GGEDAFGGFOG(NECKPKCEBJM);
	}

	public BHBIIJMJMKO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, MOFHNOAIBKG);
	}

	private void HLCJMECBIEB(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		if (FDMGGOHBIHH.MKBACBHADCP)
		{
			DEOEFIPKLBI = FDMGGOHBIHH.EFPNBPBHJCG();
			if (FDMGGOHBIHH.PJINJLBBEKI())
			{
				CGKMMABFJNP = GHIFIACLPNJ.Pause;
			}
			else
			{
				CGKMMABFJNP = GHIFIACLPNJ.Fighting;
			}
			FDMGGOHBIHH.HPFGJLEAEAP();
		}
	}

	public void ABDOKEBKDLK(DILDPKDBBIP MFDJDMGHNPB, PIEGPGMPLMB KGLNMNDOJAM)
	{
		MEAGDMFNLOK = MFDJDMGHNPB;
		DBLGDPELFAF.ABDOKEBKDLK(MFDJDMGHNPB, KGLNMNDOJAM);
	}

	public Camera INFLLHBPEHE()
	{
		return DBLGDPELFAF.INFLLHBPEHE();
	}

	public void GCOIBHGFMOC()
	{
		FDMGGOHBIHH = null;
		if (DBLGDPELFAF != null)
		{
			DBLGDPELFAF.GCOIBHGFMOC();
		}
		DBLGDPELFAF = null;
		LPDJFDAAJIK = null;
		BFJKDNOCHND = null;
		PHIEJHLHOLO = null;
		Singleton<KDKFCFONNNI>.Instance.HAMEMBJNMJB();
		TickManager.IMEHFOJFKKB.BGGDJCCDEON();
		Singleton<FOIODEOPAEC>.Instance.KGMHJINBNED();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, MOFHNOAIBKG);
	}

	public void HBGHGKJEBNF()
	{
		FDMGGOHBIHH.LPGHBBNLIFA();
		BFJKDNOCHND.GGMBBFPLMHH();
		LPDJFDAAJIK.GGMBBFPLMHH();
		TickManager.IMEHFOJFKKB.BGGDJCCDEON();
		DBLGDPELFAF.HBGHGKJEBNF();
		PHIEJHLHOLO.ELOIOHGEOKB(DBLGDPELFAF.FLAEIHHNCPF.NPOBPNMFFBB);
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(PHIEJHLHOLO);
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this, ICICHNFCOBD: true);
		GFAGHFPIIGC();
	}

	public PGGPCMNGCNA EFPNBPBHJCG()
	{
		return DEOEFIPKLBI;
	}

	[CompilerGenerated]
	private void AMKGNHAAALF(object BPNAMLNEDMJ)
	{
		DBLGDPELFAF?.CKBKCCEGKFB();
		DBLGDPELFAF?.AEDMMKOEPPN(EDNEFFPMJNJ.StartGame);
	}
}
