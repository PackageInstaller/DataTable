using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using GF2.FixedMath;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class NBMHLPPGPAM : KJHCBGLKHPJ, IAOOPEPOJDO, GBFJEBDJMMP
{
	public sealed class LNIPJBKNPOM : AbsDarkSyncMono
	{
		[CompilerGenerated]
		private bool PFGJFAMGNLL__BackingField;

		public readonly global::OCKAAAOJGID<LNIPJBKNPOM> TriggerEnter = new global::OCKAAAOJGID<LNIPJBKNPOM>();

		public readonly global::OCKAAAOJGID<LNIPJBKNPOM> TriggerLeave = new global::OCKAAAOJGID<LNIPJBKNPOM>();

		[CompilerGenerated]
		private List<Collider> CIKJNMKGFCM__BackingField = new List<Collider>();

		[CompilerGenerated]
		private List<Collider> AADNFMGBNMM__BackingField = new List<Collider>();

		private LDDPMEJCKEG MEEDAPJEEJI;

		private LDDPMEJCKEG HGNMADBBNEL;

		private NBMHLPPGPAM NMMILDIJDLE;

		[CompilerGenerated]
		private string LCLOJNKIFIJ__BackingField;

		[CompilerGenerated]
		private DMKIJJNKNLA BIKDMBFJLLK__BackingField;

		public bool JHPBPHNNDNB
		{
			[CompilerGenerated]
			get
			{
				return PFGJFAMGNLL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PFGJFAMGNLL__BackingField = value;
			}
		}

		public List<Collider> IEHKKBJELHK
		{
			[CompilerGenerated]
			get
			{
				return CIKJNMKGFCM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				CIKJNMKGFCM__BackingField = value;
			}
		}

		public List<Collider> DMFODEFHOFF
		{
			[CompilerGenerated]
			get
			{
				return AADNFMGBNMM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AADNFMGBNMM__BackingField = value;
			}
		}

		public string DODMFKKEDMF
		{
			[CompilerGenerated]
			get
			{
				return LCLOJNKIFIJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LCLOJNKIFIJ__BackingField = value;
			}
		}

		public DMKIJJNKNLA NKPNGKHPMMM
		{
			[CompilerGenerated]
			get
			{
				return BIKDMBFJLLK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BIKDMBFJLLK__BackingField = value;
			}
		}

		private void OnTriggerExit(Collider FAGMGGJEEDO)
		{
			LNIPJBKNPOM component = FAGMGGJEEDO.gameObject.GetComponent<LNIPJBKNPOM>();
			if (component == null && FAGMGGJEEDO.attachedRigidbody != null)
			{
				component = FAGMGGJEEDO.attachedRigidbody.transform.GetComponent<LNIPJBKNPOM>();
			}
			if (!(component == null) && (HGNMADBBNEL & component.MEEDAPJEEJI) != 0)
			{
				AOOHBMCEHHE(component);
			}
		}

		public BDMBBEEBBJP LINFLJAIAGP()
		{
			return NMMILDIJDLE.DIMLPEDMIBI.MAOHHLJACDI;
		}

		public void JJGNIENPIMF(bool NMBFAHLNFFF)
		{
			foreach (Collider item in IEHKKBJELHK)
			{
				item.enabled = NMBFAHLNFFF;
			}
		}

		public void HMKDENIOBHL(bool NMBFAHLNFFF)
		{
			if (DMFODEFHOFF == null)
			{
				return;
			}
			foreach (Collider item in DMFODEFHOFF)
			{
				item.enabled = NMBFAHLNFFF;
			}
		}

		protected override void FHCEJPHMDIK()
		{
			//IL_0003: Invalid comparison between Unknown and F8
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}

		public void HKLLJOIGKEG(Vector3 MKEMAJFGGCH)
		{
			if (DMFODEFHOFF == null)
			{
				return;
			}
			MKEMAJFGGCH.y = 0f;
			foreach (Collider item in DMFODEFHOFF)
			{
				item.transform.localPosition = MKEMAJFGGCH;
			}
		}

		public static bool JAKIDGJEENN(LDDPMEJCKEG MDANKFBCFDK, LDDPMEJCKEG KOKKONFAHHP)
		{
			return (MDANKFBCFDK & KOKKONFAHHP) != 0;
		}

		private void JGPGPKLIIIJ(LNIPJBKNPOM PLBJLNMMDCI)
		{
			TriggerEnter.KPOBJBNKLJP(PLBJLNMMDCI);
			NMMILDIJDLE.JGPGPKLIIIJ(NKPNGKHPMMM, PLBJLNMMDCI.NMMILDIJDLE.DIMLPEDMIBI.MAOHHLJACDI);
		}

		public bool JAKIDGJEENN(LDDPMEJCKEG FAGMGGJEEDO)
		{
			return JAKIDGJEENN(MEEDAPJEEJI, FAGMGGJEEDO);
		}

		private void AOOHBMCEHHE(LNIPJBKNPOM PLBJLNMMDCI)
		{
			TriggerLeave.KPOBJBNKLJP(PLBJLNMMDCI);
			NMMILDIJDLE.AOOHBMCEHHE(NKPNGKHPMMM, PLBJLNMMDCI.NMMILDIJDLE.DIMLPEDMIBI.MAOHHLJACDI);
		}

		public LNIPJBKNPOM PMCNPDAOAMM(APGHGGBJOIO DHLEKEHIMMN, NBMHLPPGPAM NPOONBKCEDO)
		{
			MEEDAPJEEJI = DHLEKEHIMMN.AOOKDDNLFPK;
			HGNMADBBNEL = DHLEKEHIMMN.GLAPMCNCKAJ;
			IEHKKBJELHK.Clear();
			DODMFKKEDMF = gameObject.name;
			Collider collider = DHLEKEHIMMN.NJBJIMOLKLK.NKCJNFGJHHH(gameObject);
			if (null != collider)
			{
				IEHKKBJELHK.Add(collider);
			}
			List<PLAEFLMKLHH> pNKPNDMNNLG = DHLEKEHIMMN.PNKPNDMNNLG;
			if (pNKPNDMNNLG != null && pNKPNDMNNLG.Count > 0)
			{
				foreach (PLAEFLMKLHH item in pNKPNDMNNLG)
				{
					Collider collider2 = item.NKCJNFGJHHH(gameObject);
					if (null != collider2)
					{
						IEHKKBJELHK.Add(collider2);
					}
				}
			}
			DMFODEFHOFF.Clear();
			Collider collider3 = DHLEKEHIMMN.ACHEPEFANEH.NKCJNFGJHHH(gameObject);
			if (null != collider3)
			{
				DMFODEFHOFF.Add(collider3);
			}
			List<PLAEFLMKLHH> hEGGKPFGPCJ = DHLEKEHIMMN.HEGGKPFGPCJ;
			if (hEGGKPFGPCJ != null && hEGGKPFGPCJ.Count > 0)
			{
				foreach (PLAEFLMKLHH item2 in hEGGKPFGPCJ)
				{
					Collider collider4 = item2.NKCJNFGJHHH(gameObject);
					if (null != collider4)
					{
						DMFODEFHOFF.Add(collider4);
					}
				}
			}
			DHLEKEHIMMN.PNGGLMLFDAD.KDMFNIJAOCD(gameObject);
			NKPNGKHPMMM = DHLEKEHIMMN.GAJNOFAPLLB;
			NMMILDIJDLE = NPOONBKCEDO;
			return this;
		}

		protected void OnTriggerEnter(Collider FAGMGGJEEDO)
		{
			LNIPJBKNPOM component = FAGMGGJEEDO.gameObject.GetComponent<LNIPJBKNPOM>();
			if (component == null && FAGMGGJEEDO.attachedRigidbody != null)
			{
				component = FAGMGGJEEDO.attachedRigidbody.transform.GetComponent<LNIPJBKNPOM>();
			}
			if (!(component == null) && JAKIDGJEENN(HGNMADBBNEL, component.MEEDAPJEEJI))
			{
				JGPGPKLIIIJ(component);
			}
		}

		public void FCHGPGONDMM(bool KGLHBNLBMMA)
		{
			gameObject.SetActive(KGLHBNLBMMA);
		}

		public void LPGHBBNLIFA()
		{
		}
	}

	public readonly global::CPFGEBAMIBM<DMKIJJNKNLA, BDMBBEEBBJP> NPPJGALPAFF = new global::CPFGEBAMIBM<DMKIJJNKNLA, BDMBBEEBBJP>();

	public readonly global::CPFGEBAMIBM<DMKIJJNKNLA, BDMBBEEBBJP> IPELBJHNMMI = new global::CPFGEBAMIBM<DMKIJJNKNLA, BDMBBEEBBJP>();

	private CharacterController KFHGEEPMDJF;

	private GameObject AHFIMHGGCEI;

	private List<LNIPJBKNPOM> MGGAMAAKFEI = new List<LNIPJBKNPOM>();

	private JGKOIJNHLMG JJLAGLCMONC => LPKECGBIBPP.GMBACJEEACH<JGKOIJNHLMG>(PHLIOKDGPGM.DzData_Physic);

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.PhysicActive:
			AHFIMHGGCEI?.SetActive(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			MGGAMAAKFEI.POGMEHPDBOA((LNIPJBKNPOM point, bool visible) =>
			{
				point?.FCHGPGONDMM(visible);
			}, KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.PhyBlockColliderEnable:
			MGGAMAAKFEI.POGMEHPDBOA((LNIPJBKNPOM point, bool isEnable) =>
			{
				point?.JJGNIENPIMF(isEnable);
			}, KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.PhyTriggerColliderEnable:
			MGGAMAAKFEI.POGMEHPDBOA((LNIPJBKNPOM point, bool isEnable) =>
			{
				point?.HMKDENIOBHL(isEnable);
			}, KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.UnitDie:
			AHFIMHGGCEI?.SetActive(value: false);
			MGGAMAAKFEI.POGMEHPDBOA((LNIPJBKNPOM point, bool isEnable) =>
			{
				point?.FCHGPGONDMM(isEnable);
				point?.JJGNIENPIMF(isEnable);
				point?.HMKDENIOBHL(isEnable);
			}, EEFOLGDBFGN: false);
			break;
		case GNGCBBDALLC.ChildPosSet:
		{
			Vector3 eEFOLGDBFGN = fixV3.NHLIFFEIEPA(IPGDKGJKDNO.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB).DABFGEAIMIC();
			MGGAMAAKFEI.POGMEHPDBOA((LNIPJBKNPOM point, Vector3 offset) =>
			{
				point?.HKLLJOIGKEG(offset);
			}, eEFOLGDBFGN);
			break;
		}
		}
	}

	public Vector3 HIJNLAHMBNG(Vector3 ONJABLODIBF, float KLCPEBDGJAM)
	{
		if (!AHFIMHGGCEI)
		{
			return DIMLPEDMIBI.EKJFIIHOJHE();
		}
		KFHGEEPMDJF.Move(ONJABLODIBF);
		Vector3 position = AHFIMHGGCEI.transform.position;
		Vector3 vector = new Vector3(position.x, KLCPEBDGJAM, position.z);
		return AHFIMHGGCEI.transform.position = vector;
	}

	public override void Init()
	{
		LPKECGBIBPP.FEFCMDCNIAL(13, JGKOIJNHLMG.MKLJLDGIPIB.OOKJMLAOABK(DIMLPEDMIBI.MAOHHLJACDI));
		BBFDDONONDH();
	}

	private bool GCCNOGIOPPC(GameObject LLJMDMEOLKJ)
	{
		List<IFLBEHOCBEE> bHAKPHMOECC = JJLAGLCMONC.BHAKPHMOECC;
		if (bHAKPHMOECC == null)
		{
			return false;
		}
		for (int i = 0; i < bHAKPHMOECC.Count; i++)
		{
			IFLBEHOCBEE iFLBEHOCBEE = bHAKPHMOECC.get_Item(i);
			if (iFLBEHOCBEE.AFFJPPPMDLD())
			{
				iFLBEHOCBEE.OHCJEIBOILH(LLJMDMEOLKJ.transform);
			}
		}
		return true;
	}

	public bool PAPODDHCLEB(GameObject BPNAMLNEDMJ)
	{
		if (null == AHFIMHGGCEI)
		{
			return false;
		}
		return AHFIMHGGCEI == BPNAMLNEDMJ;
	}

	public override void Destroy()
	{
		foreach (LNIPJBKNPOM item in MGGAMAAKFEI)
		{
			item.Destroy();
		}
		Object.Destroy(AHFIMHGGCEI);
	}

	private void PCAOGANCGPC(in APGHGGBJOIO DMLAAAJAFLL, GameObject BHCHJOEPFEH = null)
	{
		if (null == AHFIMHGGCEI)
		{
			ICGIBJMKKJL.HCACLDKOOCC("DzPhysicsCtrl AddLayer phyNode is null");
			return;
		}
		int count = MGGAMAAKFEI.Count;
		if (!BHCHJOEPFEH)
		{
			BHCHJOEPFEH = new GameObject();
			BHCHJOEPFEH.transform.parent = AHFIMHGGCEI.transform;
			BHCHJOEPFEH.transform.localPosition = Vector3.zero;
			BHCHJOEPFEH.transform.localScale = Vector3.one;
			BHCHJOEPFEH.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			BHCHJOEPFEH.name = DMLAAAJAFLL.KENIDDLAEBK ?? $"{DMLAAAJAFLL.GAJNOFAPLLB}_No.{count}";
		}
		LNIPJBKNPOM lNIPJBKNPOM = BHCHJOEPFEH.GGIKAPJFCNL<LNIPJBKNPOM>();
		lNIPJBKNPOM.PMCNPDAOAMM(DMLAAAJAFLL, this);
		BHCHJOEPFEH.layer = LayerMask.NameToLayer("DarkItem");
		MGGAMAAKFEI.Add(lNIPJBKNPOM);
	}

	public void EKAFGBMMABM(string IDCDGIOHPGO, bool JLDANEKNAAH)
	{
		MGGAMAAKFEI.POGMEHPDBOA((LNIPJBKNPOM point, string name, bool isEnable) =>
		{
			if (!(point.DODMFKKEDMF != name))
			{
				point?.JJGNIENPIMF(isEnable);
			}
		}, IDCDGIOHPGO, JLDANEKNAAH);
	}

	public void JBHAPCOILLO(Vector3 ONJABLODIBF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xF6*/;
	}

	private void JGPGPKLIIIJ(DMKIJJNKNLA MOOIAKONNFG, BDMBBEEBBJP LHNLBNABPBD)
	{
		NPPJGALPAFF.KPOBJBNKLJP(MOOIAKONNFG, LHNLBNABPBD);
		DIMLPEDMIBI.MAOHHLJACDI.GCKMBLNNGPO.DJGIEFHKCNL((JFFCBHPKHEL element, DMKIJJNKNLA _layer, BDMBBEEBBJP _unit) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xF3*/;
		}, MOOIAKONNFG, LHNLBNABPBD);
		DIMLPEDMIBI.GCKMBLNNGPO.DJGIEFHKCNL((JFFCBHPKHEL element, DMKIJJNKNLA _layer, BDMBBEEBBJP _unit) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xF3*/;
		}, MOOIAKONNFG, LHNLBNABPBD);
	}

	private void AOOHBMCEHHE(DMKIJJNKNLA MOOIAKONNFG, BDMBBEEBBJP LHNLBNABPBD)
	{
		IPELBJHNMMI.KPOBJBNKLJP(MOOIAKONNFG, LHNLBNABPBD);
		DIMLPEDMIBI.MAOHHLJACDI.GCKMBLNNGPO.DJGIEFHKCNL((JFFCBHPKHEL element, DMKIJJNKNLA _layer, BDMBBEEBBJP _unit) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xF2*/;
		}, MOOIAKONNFG, LHNLBNABPBD);
		DIMLPEDMIBI.GCKMBLNNGPO.DJGIEFHKCNL((JFFCBHPKHEL element, DMKIJJNKNLA _layer, BDMBBEEBBJP _unit) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xF2*/;
		}, MOOIAKONNFG, LHNLBNABPBD);
	}

	public void BBFDDONONDH()
	{
		AHFIMHGGCEI = new GameObject();
		if (JJLAGLCMONC.KHHCMHJMMKP.AFFJPPPMDLD())
		{
			KFHGEEPMDJF = AHFIMHGGCEI.GGIKAPJFCNL<CharacterController>();
			JJLAGLCMONC.KHHCMHJMMKP.LAHNGHFCINH(KFHGEEPMDJF);
		}
		AHFIMHGGCEI.layer = LayerMask.NameToLayer("DarkItem");
		AHFIMHGGCEI.transform.position = DIMLPEDMIBI.MAOHHLJACDI.COAJIAIFHLN.NNIKPDKALCI;
		AHFIMHGGCEI.transform.localRotation = Quaternion.Euler(0f, DIMLPEDMIBI.MAOHHLJACDI.COAJIAIFHLN.DHGMFPJDFNG, 0f);
		AHFIMHGGCEI.transform.parent = DarkGameRoot.Ins.PhysicsRoot.transform;
		AHFIMHGGCEI.name = $"Type:{DIMLPEDMIBI.MAOHHLJACDI.JOHAFKBDFPB.GDMIFPMBKHP} Name:{DIMLPEDMIBI.MAOHHLJACDI.JOHAFKBDFPB.HEDPEIBJEEE} UID:{DIMLPEDMIBI.MAOHHLJACDI.EJNJEKKMDMC} ClientID:{DIMLPEDMIBI.MAOHHLJACDI.JIKEGFMPGMP}";
		if (JJLAGLCMONC.KKHIHGAKHLH != null)
		{
			for (int i = 0; i < JJLAGLCMONC.KKHIHGAKHLH.Count; i++)
			{
				PCAOGANCGPC(JJLAGLCMONC.KKHIHGAKHLH.get_Item(i));
			}
		}
	}

	public bool LFHDPPJKIBN(DMKIJJNKNLA FAADKNFJIBD, out LNIPJBKNPOM BPNAMLNEDMJ)
	{
		if (MGGAMAAKFEI == null)
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		foreach (LNIPJBKNPOM item in MGGAMAAKFEI)
		{
			if (item.NKPNGKHPMMM == FAADKNFJIBD)
			{
				BPNAMLNEDMJ = item;
				return true;
			}
		}
		BPNAMLNEDMJ = null;
		return false;
	}

	public void EFDKEBDPDIO(Vector3 HIBJHKBGELE)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xF6*/;
	}
}
