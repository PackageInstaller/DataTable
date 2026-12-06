using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class EOJEKHJPJFC : global::OPNHILNJIEI<HMCFPAJPJCB>
{
	[CompilerGenerated]
	private sealed class LDBMEAILIPK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EOJEKHJPJFC _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE4*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE4*/;
			}
		}

		[DebuggerHidden]
		public LDBMEAILIPK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			EOJEKHJPJFC eOJEKHJPJFC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.3f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				eOJEKHJPJFC.MNCENHJJOHA();
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class OIFLFMOJBHJ
	{
		public MJDGGFCLNLM boss;

		public JPIBEPHOMCD objManager;

		public EOJEKHJPJFC _003C_003E4__this;

		public OIFLFMOJBHJ()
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
	private sealed class DEPADHCNIMP
	{
		public List<HCMEGELGGDA> roles;

		public bool enabled;

		public OIFLFMOJBHJ CS_0024_003C_003E8__locals1;

		public DEPADHCNIMP()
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

		internal void LILGEMLNJNC(bool isSkip)
		{
			CS_0024_003C_003E8__locals1.objManager.HGINJPHMCPM = enabled;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (roles != null)
			{
				foreach (HCMEGELGGDA item in roles)
				{
					if (item.JEMOHMDKCNI != null)
					{
						item.JEMOHMDKCNI.OGBAHCALEMB = false;
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(roles);
			}
			CS_0024_003C_003E8__locals1.boss.JEMOHMDKCNI.FOILKELLMPC(0);
			Singleton<MessageSystemEx>.Instance.SendMessage(614u, CS_0024_003C_003E8__locals1._003C_003E4__this.OGAHJJLDFAI);
			CS_0024_003C_003E8__locals1._003C_003E4__this.MNCENHJJOHA();
			CS_0024_003C_003E8__locals1._003C_003E4__this.MHIOJJOMPLN();
		}

		internal void KIEAMCOCJNF(PlayableDirector director)
		{
			CS_0024_003C_003E8__locals1.boss.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals1.boss.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			CS_0024_003C_003E8__locals1.objManager.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			CS_0024_003C_003E8__locals1.objManager.DBGMCFJCLMG(roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = roles.get_Item(num);
				if (hCMEGELGGDA != CS_0024_003C_003E8__locals1.boss && hCMEGELGGDA.JEMOHMDKCNI != null)
				{
					hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
				}
				else
				{
					roles.RemoveAt(num);
				}
			}
		}
	}

	private const string GKPLBABGPNF = "BossDeath";

	[IteratorStateMachine(typeof(LDBMEAILIPK))]
	private IEnumerator LJJOCOGLCNO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LDBMEAILIPK(0)
		{
			_003C_003E4__this = this
		};
	}

	private void OHGHNLHDOPO(NCNLJOAEJGK DCMKMAKLBDF, HBNAENDIDKG.KBFDHNPGHAB JOCMFFIKNIF)
	{
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		LAPHFPGPNCG.KCKGMGEBCLM(GFKBKBMMPCO.NLFNBAOCONH, list, OGAHJJLDFAI.BHHDFGNPJGE, 1f);
		for (int i = 0; i < list.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = list.get_Item(i);
			if (nCNLJOAEJGK.GPNEDNDNELJ != DCMKMAKLBDF.GPNEDNDNELJ && nCNLJOAEJGK.GPNEDNDNELJ != OGAHJJLDFAI.BHHDFGNPJGE.GPNEDNDNELJ && !GFKBKBMMPCO.NAGCHEHLIDE.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ) && OGAHJJLDFAI.BHHDFGNPJGE.HIIPEIBDAAI(nCNLJOAEJGK))
			{
				Vector3 aCCPPFCJFKG = nCNLJOAEJGK.DNDDFBCEICN - OGAHJJLDFAI.BHHDFGNPJGE.DNDDFBCEICN;
				AAANCMEBDNI(aCCPPFCJFKG, JOCMFFIKNIF);
				break;
			}
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
	}

	private void KJOOCCCCEND()
	{
		if (!(JOPHHGNACBO is JEMOHMDKCNI jEMOHMDKCNI))
		{
			return;
		}
		foreach (OMHLKPAOINB item in jEMOHMDKCNI.JKJKJEOGMCO)
		{
			item.PPLFOJFOEFD.CIAEDPEJOJI("Die");
		}
	}

	private void BOOHPKHBANC()
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(GFKBKBMMPCO.IDCPBBDGDEK))
		{
			LFPPIPOANDF.CIAEDPEJOJI(GFKBKBMMPCO.IDCPBBDGDEK);
			return;
		}
		KIHEDADEILK kIHEDADEILK = GFKBKBMMPCO.NMPDLPHEMLK;
		if (kIHEDADEILK == KIHEDADEILK.Type_Cri)
		{
			LFPPIPOANDF.CIAEDPEJOJI("DieCritical");
		}
		else
		{
			LFPPIPOANDF.CIAEDPEJOJI("Die");
		}
	}

	protected override void HEDCNIKFCDC()
	{
		LFPPIPOANDF.HOFNHGOGACB("IsDead", IMBDBDFDNLH: true);
		if (OGAHJJLDFAI.NBPJGNPJDCK)
		{
			MHIOJJOMPLN();
		}
		else if (OGAHJJLDFAI.OMPGGEAPCHA == ANGFNEBMJNJ.kBoss)
		{
			BMOBGIPELFD();
			KJOOCCCCEND();
			LBBMOIPKLLL();
		}
		else if (GFKBKBMMPCO.EECMOPGICFK)
		{
			KEKOOBMMCOI();
		}
		else
		{
			BOOHPKHBANC();
			FMAOJMPJJPH();
			KJOOCCCCEND();
			MHIOJJOMPLN();
			LBBMOIPKLLL();
		}
	}

	private void KEKOOBMMCOI()
	{
		if (JOPHHGNACBO != null)
		{
			((JEMOHMDKCNI)JOPHHGNACBO).FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
		if (OGAHJJLDFAI is MJDGGFCLNLM mJDGGFCLNLM)
		{
			int num = mJDGGFCLNLM.LCJGEJKPIFD.JMOPMCAMKIM;
			string text = null;
			switch (num)
			{
			case 1:
			case 3:
				text = "Skill/EaglettaSSR01/10810101_hit_die1";
				break;
			case 2:
				text = "Skill/EaglettaSSR01/10810101_hit_die2";
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				FOLIEOFGDCF eJLEOJLLAEN = ((BAEJBOKLMCG)GFKBKBMMPCO.GHLHMEDANLJ).EJLEOJLLAEN;
				long fDNLLFPJDHD = eJLEOJLLAEN?.GPNEDNDNELJ ?? OGAHJJLDFAI.GPNEDNDNELJ;
				EFHAFGNGNDK eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(text);
				eFHAFGNGNDK.PADJHECFOCO();
				eFHAFGNGNDK.HIFKOJDPFJH(fDNLLFPJDHD);
				eFHAFGNGNDK.FHPIIEHCGHG(ABIFNFEAIOP: false);
				eFHAFGNGNDK.IKFEKJOELCN(OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB);
				if (eJLEOJLLAEN != null)
				{
					Vector3 forward = OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB - eJLEOJLLAEN.JILALONNJLE.BMPKMJAHGJB;
					forward.y = 0f;
					if (forward.sqrMagnitude > 0.001f)
					{
						eFHAFGNGNDK.LDDAGPILMGO(Quaternion.LookRotation(forward));
					}
				}
			}
		}
		KJOOCCCCEND();
		MHIOJJOMPLN();
	}

	protected override void CPBMNOHGBKN()
	{
		OGAHJJLDFAI.NBPJGNPJDCK = true;
	}

	private void BMOBGIPELFD()
	{
		OIFLFMOJBHJ oIFLFMOJBHJ = new OIFLFMOJBHJ();
		oIFLFMOJBHJ._003C_003E4__this = this;
		LFPPIPOANDF.CIAEDPEJOJI("Die");
		oIFLFMOJBHJ.objManager = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		if ((oIFLFMOJBHJ.boss = OGAHJJLDFAI as MJDGGFCLNLM) == null)
		{
			return;
		}
		DEPADHCNIMP CS_0024_003C_003E8__locals24 = new DEPADHCNIMP();
		CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1 = oIFLFMOJBHJ;
		CS_0024_003C_003E8__locals24.roles = null;
		CS_0024_003C_003E8__locals24.enabled = CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.objManager.HGINJPHMCPM;
		JJIHCAPFEHO.DPKCMOCMNLC(OGAHJJLDFAI.JILALONNJLE.JLJJLHALGAD as GameObject, "BossDeath", CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.boss.LCJGEJKPIFD, (PlayableDirector director) =>
		{
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.boss.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.boss.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.objManager.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			CS_0024_003C_003E8__locals24.roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.objManager.DBGMCFJCLMG(CS_0024_003C_003E8__locals24.roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = CS_0024_003C_003E8__locals24.roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = CS_0024_003C_003E8__locals24.roles.get_Item(num);
				if (hCMEGELGGDA != CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.boss && hCMEGELGGDA.JEMOHMDKCNI != null)
				{
					hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
				}
				else
				{
					CS_0024_003C_003E8__locals24.roles.RemoveAt(num);
				}
			}
		}, (bool isSkip) =>
		{
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.objManager.HGINJPHMCPM = CS_0024_003C_003E8__locals24.enabled;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (CS_0024_003C_003E8__locals24.roles != null)
			{
				foreach (HCMEGELGGDA item in CS_0024_003C_003E8__locals24.roles)
				{
					if (item.JEMOHMDKCNI != null)
					{
						item.JEMOHMDKCNI.OGBAHCALEMB = false;
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(CS_0024_003C_003E8__locals24.roles);
			}
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.boss.JEMOHMDKCNI.FOILKELLMPC(0);
			Singleton<MessageSystemEx>.Instance.SendMessage(614u, CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.OGAHJJLDFAI);
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.MNCENHJJOHA();
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.MHIOJJOMPLN();
		});
		Singleton<MessageSystemEx>.Instance.SendMessage(613u, OGAHJJLDFAI);
	}

	private void MNCENHJJOHA()
	{
		if (JOPHHGNACBO == null)
		{
			return;
		}
		HGDAPNHKOBM hGDAPNHKOBM = JOPHHGNACBO.CIENNEBFEHB;
		float pMJIBKBEBAJ = (float)hGDAPNHKOBM.AJDNAGJKMMN / 60f;
		float kJBKEAAHJBO = (float)hGDAPNHKOBM.GCAPPLMMMCK / 60f;
		MNCENHJJOHA(pMJIBKBEBAJ, kJBKEAAHJBO);
		if (OGAHJJLDFAI is JLHMKBPLDGB jLHMKBPLDGB)
		{
			List<ENCNFDNCNNN> list = new List<ENCNFDNCNNN>();
			foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
			{
				list.Add(item.KANGBKKPBOB());
			}
			GCMMGFJEGEL(list, pMJIBKBEBAJ, kJBKEAAHJBO);
		}
		else
		{
			if (!(JOPHHGNACBO is HCHPLKAFICM hCHPLKAFICM))
			{
				return;
			}
			List<ENCNFDNCNNN> list2 = new List<ENCNFDNCNNN>();
			foreach (KIEPBCEDBIC item2 in hCHPLKAFICM.OGOPPAIMJID)
			{
				list2.Add(item2);
			}
			GCMMGFJEGEL(list2, pMJIBKBEBAJ, kJBKEAAHJBO);
		}
	}

	private void LBBMOIPKLLL()
	{
		JEMOHMDKCNI jEMOHMDKCNI = (JEMOHMDKCNI)JOPHHGNACBO;
		jEMOHMDKCNI.KGKLBBJNEKO?.FELIHKPDNBG(DOPNDNCHIAB: false);
		jEMOHMDKCNI.BCCBHNNPKFG(OACCKOMKNNB: false);
		if (jEMOHMDKCNI is EDAIMMMNBCO eDAIMMMNBCO)
		{
			eDAIMMMNBCO.LNALFBKLEBA(DOPNDNCHIAB: false);
		}
		if (OGAHJJLDFAI is JLHMKBPLDGB jLHMKBPLDGB)
		{
			{
				foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
				{
					item.KANGBKKPBOB().KGKLBBJNEKO?.FELIHKPDNBG(DOPNDNCHIAB: false);
					((BOJFGPGNBNC)item.KANGBKKPBOB()).BCCBHNNPKFG(OACCKOMKNNB: false);
				}
				return;
			}
		}
		if (!(JOPHHGNACBO is HCHPLKAFICM hCHPLKAFICM))
		{
			return;
		}
		foreach (KIEPBCEDBIC item2 in hCHPLKAFICM.OGOPPAIMJID)
		{
			item2.KGKLBBJNEKO?.FELIHKPDNBG(DOPNDNCHIAB: false);
			item2.BCCBHNNPKFG(OACCKOMKNNB: false);
		}
	}

	private void FMAOJMPJJPH()
	{
		if (OGAHJJLDFAI.BGNKCEJAIIK != 0)
		{
			JOPHHGNACBO.PFCMPBFODBB(0f, 0f, 0u, OGAHJJLDFAI.BGNKCEJAIIK, IEKENHGJGHD: true);
		}
		HBNAENDIDKG.KBFDHNPGHAB kBFDHNPGHAB = JOPHHGNACBO.CIENNEBFEHB.FGOGBPGBEAM;
		Vector3 vector = HNEDAOOFMOH(kBFDHNPGHAB);
		bool flag = LAPHFPGPNCG.IJBCFCJEOHP(GFKBKBMMPCO.NLFNBAOCONH, OGAHJJLDFAI.BHHDFGNPJGE);
		NCNLJOAEJGK nCNLJOAEJGK = OGAHJJLDFAI.BHHDFGNPJGE;
		NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HENIFNGPLIL(nCNLJOAEJGK.DNDDFBCEICN + vector * OEOECJDKKGM.IBODMENCKFG.AEGDKGKFIEC());
		if (Vector3.Dot(nCNLJOAEJGK2.DNDDFBCEICN - OGAHJJLDFAI.BHHDFGNPJGE.DNDDFBCEICN, vector) > 0f)
		{
			if (flag)
			{
				if (!OGAHJJLDFAI.BHHDFGNPJGE.HIIPEIBDAAI(nCNLJOAEJGK2) || GFKBKBMMPCO.NAGCHEHLIDE.IELDPCDONIK(nCNLJOAEJGK2.GPNEDNDNELJ))
				{
					OHGHNLHDOPO(nCNLJOAEJGK2, kBFDHNPGHAB);
				}
			}
			else if (GFKBKBMMPCO.NAGCHEHLIDE.IELDPCDONIK(nCNLJOAEJGK2.GPNEDNDNELJ))
			{
				OHGHNLHDOPO(nCNLJOAEJGK2, kBFDHNPGHAB);
			}
		}
		else
		{
			OHGHNLHDOPO(nCNLJOAEJGK2, kBFDHNPGHAB);
		}
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(LJJOCOGLCNO());
	}

	private void AAANCMEBDNI(Vector3 ACCPPFCJFKG, HBNAENDIDKG.KBFDHNPGHAB EJOKONBKFLP)
	{
		switch (EJOKONBKFLP)
		{
		case HBNAENDIDKG.KBFDHNPGHAB.eForward:
			OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF = ACCPPFCJFKG;
			break;
		case HBNAENDIDKG.KBFDHNPGHAB.eBack:
			OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF = -ACCPPFCJFKG;
			break;
		case HBNAENDIDKG.KBFDHNPGHAB.eLeft:
			throw new NotImplementedException("左边没实现");
		case HBNAENDIDKG.KBFDHNPGHAB.eRight:
			throw new NotImplementedException("右边没实现");
		}
	}

	private Vector3 HNEDAOOFMOH(HBNAENDIDKG.KBFDHNPGHAB EJOKONBKFLP)
	{
		return EJOKONBKFLP switch
		{
			HBNAENDIDKG.KBFDHNPGHAB.eForward => OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF, 
			HBNAENDIDKG.KBFDHNPGHAB.eBack => -OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF, 
			HBNAENDIDKG.KBFDHNPGHAB.eLeft => throw new NotImplementedException("左边没实现"), 
			HBNAENDIDKG.KBFDHNPGHAB.eRight => throw new NotImplementedException("右边没实现"), 
			_ => -OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF, 
		};
	}
}
