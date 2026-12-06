using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.AI;

internal sealed class CEONIIPFBDN
{
	private const int KGILAILOKEB = 30;

	private const float CEFHHDHPPID = 1f;

	private const float LDOOCMFFIJG = 12f;

	private readonly NCKPFMJOBJH KKNMGMLPEPH;

	private readonly EECGILIAIAN CDKFHHIKFJF;

	private readonly OKOEDPCFBPH BPDNCCHGFOD;

	private float HOHPNAHAGEE;

	private float LAJICELKPDL = -1f;

	private Vector3? MDHOGNMLGME;

	private Vector3 JMFBIBEHIJL;

	private float LKOEPAOFGAF;

	private bool PCJPBBJAADP;

	private float FKKKMBJCIIL;

	private uint KHAIDLFEOLF;

	public bool GKNMFLDLBMC
	{
		get
		{
			if (!MDHOGNMLGME.HasValue)
			{
				return BPDNCCHGFOD.MFFKCLHGHJH;
			}
			return true;
		}
	}

	public bool EAPJILCKAHO
	{
		get
		{
			NOIBENINIII nOIBENINIII = KKNMGMLPEPH?.IPDNKGEFHAN();
			if (nOIBENINIII != null && nOIBENINIII.KDNGOJBGBPC?.DCHECNHPBFK == true)
			{
				if (!BPDNCCHGFOD.MFFKCLHGHJH)
				{
					COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
					if (aAPDEIGHAPB == null || !aAPDEIGHAPB.PMKEJAGAGAG)
					{
						NGMLMJAJHOB mNBPAODDDJG = nOIBENINIII.MNBPAODDDJG;
						if (mNBPAODDDJG == null || !mNBPAODDDJG.GNNGNFPEMPB.IJPBNGKKNBN(GNAMGJEJLCM.UseStandRotate))
						{
							return ICIGHODDGIL(nOIBENINIII);
						}
					}
				}
				return true;
			}
			return false;
		}
	}

	private bool MLIDCLAGGKA(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		NOIBENINIII nOIBENINIII = OMLGGMPMBOH(AGFOOEIJDHF);
		if (nOIBENINIII == null || nOIBENINIII.JCFHJMFBIBO == null || !nOIBENINIII.JCFHJMFBIBO.JACDGIBKJBA())
		{
			return BMBEHFCHCBI(AGFOOEIJDHF, NJLELAOLJLP);
		}
		int jEDLOHICNPM = CDMNAEPPGED(AGFOOEIJDHF);
		Vector3 vector = AGFOOEIJDHF.LCJGEJKPIFD.OBJEIAIPFBJ(jEDLOHICNPM);
		Vector3 vector2 = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI + vector;
		EMKDCEAOPID.FMGGODHBDBA(AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI, out var DPPELIBFEDH);
		float num = AGFOOEIJDHF.LCJGEJKPIFD.KFNAIGFLEMK();
		bool flag = MGHHGNMJJOB(DPPELIBFEDH, vector2) > num;
		Vector3 AFEANGCIHIP = (flag ? vector2 : (nOIBENINIII.FLOFFJEJKGL.IHEHGNBKOMH() + vector));
		if (!LPJDJBKNADC(AFEANGCIHIP, out AFEANGCIHIP))
		{
			return false;
		}
		if (AGFOOEIJDHF.FLOFFJEJKGL.BPHAOHOPFBC())
		{
			if (!GKGIGKBHHLE(AGFOOEIJDHF, NJLELAOLJLP, AFEANGCIHIP))
			{
				return false;
			}
			if (GKNMFLDLBMC)
			{
				return true;
			}
		}
		if (flag)
		{
			if (LAJICELKPDL < 0f)
			{
				LAJICELKPDL = OMHIICNDGBA.FJGEBJEBPJG;
			}
			if (OMHIICNDGBA.FJGEBJEBPJG - LAJICELKPDL >= AGFOOEIJDHF.LCJGEJKPIFD.KEMGJHBBAKD())
			{
				NJLELAOLJLP?.LNKGGAMBIDN();
			}
		}
		else
		{
			LAJICELKPDL = -1f;
			NJLELAOLJLP?.PODPJLKEOIK();
		}
		return true;
	}

	private bool CCALMGDJHFI(Vector3 OCFPBMHKNFO, Vector3 OEKBDIEELED, float KKLLNAOJDIL, out Vector3 AFEANGCIHIP)
	{
		for (int i = 0; i < 30; i++)
		{
			if (PLBLAOPNPBB(FLPIDANNNNH(OEKBDIEELED, KKLLNAOJDIL), out AFEANGCIHIP) && NGBLPIKJGOC(OCFPBMHKNFO, AFEANGCIHIP, OEKBDIEELED, KKLLNAOJDIL, float.PositiveInfinity, HADBCAJIFNF: false))
			{
				return true;
			}
		}
		AFEANGCIHIP = Vector3.zero;
		return false;
	}

	private bool BMBEHFCHCBI(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		if (!AGFOOEIJDHF.FLOFFJEJKGL.BPHAOHOPFBC())
		{
			return true;
		}
		if (AGFOOEIJDHF.JCFHJMFBIBO == null || !AGFOOEIJDHF.JCFHJMFBIBO.PJIEKMIFKHM(out var MNGAKMELDDN))
		{
			return false;
		}
		NJLELAOLJLP?.PODPJLKEOIK();
		return GKGIGKBHHLE(AGFOOEIJDHF, NJLELAOLJLP, MNGAKMELDDN);
	}

	public void CMDIPCEEPHO()
	{
		BPDNCCHGFOD.CMDIPCEEPHO();
		if (PCJPBBJAADP)
		{
			NOIBENINIII nOIBENINIII = KKNMGMLPEPH?.IPDNKGEFHAN();
			nOIBENINIII?.AAPDEIGHAPB?.POAJOBJACIN();
			nOIBENINIII?.AAPDEIGHAPB?.NBDKKFDCFAP();
			nOIBENINIII?.OONPPDDLLNL?.CHBDNMMIKHP();
		}
		MDHOGNMLGME = null;
		PCJPBBJAADP = false;
		LKOEPAOFGAF = 0f;
	}

	private static NOIBENINIII OMLGGMPMBOH(NOIBENINIII AGFOOEIJDHF)
	{
		// ILSpy could not decompile this member: Error decompiling @06028DE0 CEONIIPFBDN.OMLGGMPMBOH: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @06028DE0 CEONIIPFBDN.OMLGGMPMBOH
		// in assembly "/home/rikka/Games/少钱追放/MasterData/Codes/Assembly-CSharp.dll"
		//  ---> System.IndexOutOfRangeException: Index was outside the bounds of the array.
		//    at Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException() in offset 5
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadBlock(ImportedBlock block, CancellationToken cancellationToken) in ILReader.cs:line 523
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadInstructions(CancellationToken cancellationToken) in ILReader.cs:line 506
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadIL(MethodDefinitionHandle method, MethodBodyBlock body, GenericContext genericContext, ILFunctionKind kind, CancellationToken cancellationToken) in ILReader.cs:line 726
		//    at ICSharpCode.Decompiler.CSharp.CSharpDecompiler.DecompileBody(IMethod method, EntityDeclaration entityDecl, DecompileRun decompileRun, ITypeResolveContext decompilationContext, ExtensionInfo extensionInfo) in CSharpDecompiler.cs:line 2433
		// -- continuing with outer exception (ICSharpCode.Decompiler.DecompilerException) --
		// 
	}

	private bool PLBLAOPNPBB(Vector3 AHDNMPCLDBC, out Vector3 AFEANGCIHIP)
	{
		AFEANGCIHIP = AHDNMPCLDBC;
		if (!LPJDJBKNADC(AHDNMPCLDBC, out var AFEANGCIHIP2) || !CDKFHHIKFJF.MBNKLIJFCGH(AFEANGCIHIP2.NMDAOPHMADH(), out var PLDNADKNAIA))
		{
			return false;
		}
		AFEANGCIHIP = new Vector3(fix64.KPIDMNAKHIJ(PLDNADKNAIA.x), fix64.KPIDMNAKHIJ(PLDNADKNAIA.y), fix64.KPIDMNAKHIJ(PLDNADKNAIA.z));
		return true;
	}

	private static Vector3 FLPIDANNNNH(Vector3 OEKBDIEELED, float KKLLNAOJDIL)
	{
		Vector2 vector = Random.insideUnitCircle * KKLLNAOJDIL;
		return new Vector3(OEKBDIEELED.x + vector.x, OEKBDIEELED.y, OEKBDIEELED.z + vector.y);
	}

	private static Vector3 EBDJNHJBHPF(Vector3 GLKNBFPMKDN, float HPPPPDLMLLA, Vector3 DDMBICEOHML)
	{
		Vector3 vector = DDMBICEOHML - GLKNBFPMKDN;
		vector.y = 0f;
		if (vector.sqrMagnitude <= 0.0001f)
		{
			vector = Vector3.forward;
		}
		return GLKNBFPMKDN + vector.normalized * HPPPPDLMLLA;
	}

	private static bool LPJDJBKNADC(Vector3 HIBJHKBGELE, out Vector3 AFEANGCIHIP)
	{
		if (NavMesh.SamplePosition(HIBJHKBGELE, out var hit, 1f, -1))
		{
			AFEANGCIHIP = hit.position;
			return true;
		}
		return EMKDCEAOPID.FMGGODHBDBA(HIBJHKBGELE, out AFEANGCIHIP);
	}

	private bool KCDJNCONPBH(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		if (!AGFOOEIJDHF.FLOFFJEJKGL.BPHAOHOPFBC())
		{
			return true;
		}
		NOIBENINIII nOIBENINIII = OMLGGMPMBOH(AGFOOEIJDHF);
		if (nOIBENINIII == null)
		{
			return DOLPCLNFOJO(AGFOOEIJDHF, NJLELAOLJLP);
		}
		Vector3 vector = nOIBENINIII.FLOFFJEJKGL.IHEHGNBKOMH();
		float num = Mathf.Max(0.1f, AGFOOEIJDHF.LCJGEJKPIFD.KMEJAPCHIMN());
		Vector3 oCFPBMHKNFO = AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
		if (!CCALMGDJHFI(oCFPBMHKNFO, vector, num, out var AFEANGCIHIP) && (!PLBLAOPNPBB(vector, out AFEANGCIHIP) || !NGBLPIKJGOC(oCFPBMHKNFO, AFEANGCIHIP, vector, num, float.PositiveInfinity, HADBCAJIFNF: false)))
		{
			return false;
		}
		NJLELAOLJLP?.PODPJLKEOIK();
		ONLHGOEEJGA kDNGOJBGBPC = AGFOOEIJDHF.KDNGOJBGBPC;
		if (kDNGOJBGBPC != null && kDNGOJBGBPC.DCHECNHPBFK)
		{
			return PBFLBLHHIGL(AGFOOEIJDHF, NJLELAOLJLP, AFEANGCIHIP, EPFGMBGFDMK: false);
		}
		return AGFOOEIJDHF.FLOFFJEJKGL.ACBFEMGOBOP(AFEANGCIHIP, HHDAJADNEMG: false, EPFGMBGFDMK: false);
	}

	private Vector3 CDPIAODMBGG(NOIBENINIII AGFOOEIJDHF, Vector3 AFEANGCIHIP, bool EPFGMBGFDMK = true)
	{
		Vector3 vector = AGFOOEIJDHF.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).NNIKPDKALCI;
		EEPFACLAADJ eEPFACLAADJ = AGFOOEIJDHF.DIMLPEDMIBI?.KCIBLBOIOAI;
		if (eEPFACLAADJ != null)
		{
			if (!eEPFACLAADJ.GMPHAFBHKDN(vector, AFEANGCIHIP, out var OBEPKIONOOC, EPFGMBGFDMK))
			{
				return Vector3.zero;
			}
			Vector3[] corners = OBEPKIONOOC.LPKNPCOLKDJ.corners;
			for (int i = 1; i < corners.Length; i++)
			{
				Vector3 result = corners[i] - vector;
				result.y = 0f;
				if (result.sqrMagnitude > 0.0001f)
				{
					return result;
				}
			}
			if (!OBEPKIONOOC.INEDNHBDCKD)
			{
				return Vector3.zero;
			}
			return OBEPKIONOOC.OLPEAFFFIKH.NNFJBNCIEJP - vector;
		}
		Vector3 result2 = AFEANGCIHIP - vector;
		result2.y = 0f;
		return result2;
	}

	private bool DNCNOOCCFOE()
	{
		NOIBENINIII nOIBENINIII = KKNMGMLPEPH?.IPDNKGEFHAN();
		if (nOIBENINIII == null || nOIBENINIII.FLOFFJEJKGL == null || nOIBENINIII.LCJGEJKPIFD == null)
		{
			CMDIPCEEPHO();
			return false;
		}
		LHDJMHJEDEC kOFHIBEDIJO = nOIBENINIII.KOFHIBEDIJO;
		LADHMJOIIMO lADHMJOIIMO = LADHMJOIIMO.CPHAJOBJLKL(nOIBENINIII);
		if (BPDNCCHGFOD.MFFKCLHGHJH)
		{
			return PLLMAMBIHIG(nOIBENINIII);
		}
		ONLHGOEEJGA kDNGOJBGBPC = nOIBENINIII.KDNGOJBGBPC;
		if (kDNGOJBGBPC != null && kDNGOJBGBPC.DCHECNHPBFK && ICIGHODDGIL(nOIBENINIII))
		{
			return PBFLBLHHIGL(nOIBENINIII, kOFHIBEDIJO, nOIBENINIII.FLOFFJEJKGL.IHEHGNBKOMH(), CDKFHHIKFJF.NNFNCNGPHEF().EINLFALFKEJ);
		}
		if (GKNMFLDLBMC)
		{
			if (lADHMJOIIMO.OCEJNCDKPJE == HMLLMILGLLE.Patrol)
			{
				return FMCINHDPIEA(nOIBENINIII);
			}
			CMDIPCEEPHO();
		}
		if (!lADHMJOIIMO.EFMIHHMCIJO || lADHMJOIIMO.FCCEHHCDPAI == OHKLPFNJIDJ.Leader)
		{
			if (lADHMJOIIMO.OCEJNCDKPJE != HMLLMILGLLE.Wander)
			{
				return BMBEHFCHCBI(nOIBENINIII, kOFHIBEDIJO);
			}
			return DOLPCLNFOJO(nOIBENINIII, kOFHIBEDIJO);
		}
		if (lADHMJOIIMO.OCEJNCDKPJE != HMLLMILGLLE.Wander)
		{
			return MLIDCLAGGKA(nOIBENINIII, kOFHIBEDIJO);
		}
		return KCDJNCONPBH(nOIBENINIII, kOFHIBEDIJO);
	}

	private bool FMCINHDPIEA(NOIBENINIII AGFOOEIJDHF)
	{
		COAILNHLMOA aAPDEIGHAPB = AGFOOEIJDHF.AAPDEIGHAPB;
		if (aAPDEIGHAPB != null && AGFOOEIJDHF.IICLBAHAHAP && (AGFOOEIJDHF.JOHAFKBDFPB == null || !AGFOOEIJDHF.JOHAFKBDFPB.MEOHLEBPPMC(MBKAAMJMAKE.Turn)) && OMHIICNDGBA.FJGEBJEBPJG < LKOEPAOFGAF)
		{
			if (!PCJPBBJAADP)
			{
				if (aAPDEIGHAPB.PMKEJAGAGAG || AGFOOEIJDHF.HPMHAMDGPII?.JMPFMEIHELG == null || !AGFOOEIJDHF.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB<IGBPNDDFDLM>())
				{
					return true;
				}
				aAPDEIGHAPB.NBDKKFDCFAP();
				PCJPBBJAADP = true;
				aAPDEIGHAPB.CMEHAGHHBEE(JMFBIBEHIJL);
			}
			if (aAPDEIGHAPB.PMKEJAGAGAG)
			{
				AGFOOEIJDHF.OONPPDDLLNL?.MPJNAMEADEC();
				return true;
			}
		}
		Vector3 value = MDHOGNMLGME.Value;
		CMDIPCEEPHO();
		return AGFOOEIJDHF.FLOFFJEJKGL.ACBFEMGOBOP(value);
	}

	private static bool HMLEEBMHHBN(Vector3 KBCLJFNLAAK, float APCNINLHFNG, Vector3 IMDGIEKDPPF, float LOCECMMOGLN)
	{
		return MGHHGNMJJOB(KBCLJFNLAAK, IMDGIEKDPPF) <= APCNINLHFNG + LOCECMMOGLN;
	}

	public bool OKLKJLAPMGP()
	{
		if (OMHIICNDGBA.FJGEBJEBPJG < FKKKMBJCIIL)
		{
			return false;
		}
		JCJMHEMIFHC jCJMHEMIFHC = CDKFHHIKFJF.NNFNCNGPHEF();
		if (jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Failed && jCJMHEMIFHC.JHOFKPPGHHH != KHAIDLFEOLF)
		{
			KHAIDLFEOLF = jCJMHEMIFHC.JHOFKPPGHHH;
			FKKKMBJCIIL = OMHIICNDGBA.FJGEBJEBPJG + 1f;
			CMDIPCEEPHO();
			return false;
		}
		bool flag = DNCNOOCCFOE();
		if (!flag)
		{
			FKKKMBJCIIL = OMHIICNDGBA.FJGEBJEBPJG + 1f;
		}
		return flag;
	}

	public CEONIIPFBDN(NCKPFMJOBJH HEPBDCAFMOL, EECGILIAIAN FBDAJJHBKAD)
	{
		KKNMGMLPEPH = HEPBDCAFMOL;
		CDKFHHIKFJF = FBDAJJHBKAD;
		BPDNCCHGFOD = new OKOEDPCFBPH(FBDAJJHBKAD);
	}

	private bool PBFLBLHHIGL(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP, Vector3 AFEANGCIHIP, bool EPFGMBGFDMK = true)
	{
		Vector3 vector = CDPIAODMBGG(AGFOOEIJDHF, AFEANGCIHIP, EPFGMBGFDMK);
		if (vector.sqrMagnitude <= 0.0001f)
		{
			AGFOOEIJDHF.FLOFFJEJKGL.FPPFIKLFEKN();
			return false;
		}
		NJLELAOLJLP?.PODPJLKEOIK();
		LAJICELKPDL = -1f;
		Vector3 pLBJLNMMDCI = AGFOOEIJDHF.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).NNIKPDKALCI + vector;
		BPDNCCHGFOD.DPKIFEBIKEK(AFEANGCIHIP.NMDAOPHMADH(), pLBJLNMMDCI.NMDAOPHMADH(), OMHIICNDGBA.FJGEBJEBPJG, EPFGMBGFDMK);
		return PLLMAMBIHIG(AGFOOEIJDHF);
	}

	private bool DOLPCLNFOJO(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		if (!AGFOOEIJDHF.FLOFFJEJKGL.BPHAOHOPFBC())
		{
			return true;
		}
		Vector3 gLKNBFPMKDN = ((AGFOOEIJDHF.JCFHJMFBIBO != null && AGFOOEIJDHF.JCFHJMFBIBO.JACDGIBKJBA()) ? AGFOOEIJDHF.JCFHJMFBIBO.HBIFFFMGIHI().get_Item(0) : (AGFOOEIJDHF.JCFHJMFBIBO?.NAEOPEMABGD() ?? AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI));
		if (!HGDAKMJBHPN(AGFOOEIJDHF, gLKNBFPMKDN, out var AFEANGCIHIP))
		{
			return false;
		}
		NJLELAOLJLP?.PODPJLKEOIK();
		ONLHGOEEJGA kDNGOJBGBPC = AGFOOEIJDHF.KDNGOJBGBPC;
		if (kDNGOJBGBPC != null && kDNGOJBGBPC.DCHECNHPBFK)
		{
			return PBFLBLHHIGL(AGFOOEIJDHF, NJLELAOLJLP, AFEANGCIHIP, EPFGMBGFDMK: false);
		}
		return AGFOOEIJDHF.FLOFFJEJKGL.ACBFEMGOBOP(AFEANGCIHIP, HHDAJADNEMG: false, EPFGMBGFDMK: false);
	}

	private static int CDMNAEPPGED(NOIBENINIII AGFOOEIJDHF)
	{
		List<uint> list = AGFOOEIJDHF.LCJGEJKPIFD?.KKCJFMMLGIL();
		if (list == null || list.Count == 0)
		{
			return -1;
		}
		uint num = AGFOOEIJDHF.LCJGEJKPIFD.GAGKJMPHHDF();
		int num2 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			uint num3 = list.get_Item(i);
			if (num3 != num)
			{
				if (num3 == AGFOOEIJDHF.DECAHODEMEC)
				{
					return num2;
				}
				num2++;
			}
		}
		return -1;
	}

	private bool PLLMAMBIHIG(NOIBENINIII AGFOOEIJDHF)
	{
		KJDPLLNIBGE kJDPLLNIBGE = BPDNCCHGFOD.OKLKJLAPMGP(OMHIICNDGBA.FJGEBJEBPJG);
		if (kJDPLLNIBGE == KJDPLLNIBGE.FAIL && OMHIICNDGBA.FJGEBJEBPJG >= HOHPNAHAGEE)
		{
			HOHPNAHAGEE = OMHIICNDGBA.FJGEBJEBPJG + 2f;
			Debug.LogWarning($"[RelaxMove] Move start rejected. enemyConfigId={AGFOOEIJDHF.LCJGEJKPIFD.GIBDKHGPEMH}, facingState={BPDNCCHGFOD.LHGGJCBBHBA}");
		}
		return kJDPLLNIBGE != KJDPLLNIBGE.FAIL;
	}

	private static bool NGBLPIKJGOC(Vector3 OCFPBMHKNFO, Vector3 PLBJLNMMDCI, Vector3 GLKNBFPMKDN, float HPPPPDLMLLA, float BMGFAKDNLOB, bool HADBCAJIFNF)
	{
		float num = MGHHGNMJJOB(OCFPBMHKNFO, PLBJLNMMDCI);
		if (num <= 0.1f)
		{
			return false;
		}
		float num2 = MGHHGNMJJOB(PLBJLNMMDCI, GLKNBFPMKDN);
		if (HADBCAJIFNF)
		{
			return num2 < MGHHGNMJJOB(OCFPBMHKNFO, GLKNBFPMKDN) - 0.05f;
		}
		if (num2 <= HPPPPDLMLLA + 0.05f)
		{
			return num <= BMGFAKDNLOB + 0.05f;
		}
		return false;
	}

	private bool HGDAKMJBHPN(NOIBENINIII AGFOOEIJDHF, Vector3 GLKNBFPMKDN, out Vector3 AFEANGCIHIP)
	{
		Vector3 vector = AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
		float num = Mathf.Max(0.1f, AGFOOEIJDHF.LCJGEJKPIFD.OFPEJFIGEKI());
		float num2 = Mathf.Max(0.1f, AGFOOEIJDHF.LCJGEJKPIFD.NMEMGLMKBEP());
		if (!HMLEEBMHHBN(GLKNBFPMKDN, num, vector, num2))
		{
			Vector3 aHDNMPCLDBC = EBDJNHJBHPF(GLKNBFPMKDN, num, vector);
			if (PLBLAOPNPBB(aHDNMPCLDBC, out AFEANGCIHIP))
			{
				return NGBLPIKJGOC(vector, AFEANGCIHIP, GLKNBFPMKDN, num, num2, HADBCAJIFNF: true);
			}
			return false;
		}
		Vector3 oEKBDIEELED = ((num <= num2) ? GLKNBFPMKDN : vector);
		float kKLLNAOJDIL = Mathf.Min(num, num2);
		for (int i = 0; i < 30; i++)
		{
			Vector3 vector2 = FLPIDANNNNH(oEKBDIEELED, kKLLNAOJDIL);
			if (!(MGHHGNMJJOB(vector2, GLKNBFPMKDN) > num) && !(MGHHGNMJJOB(vector2, vector) > num2) && PLBLAOPNPBB(vector2, out AFEANGCIHIP) && NGBLPIKJGOC(vector, AFEANGCIHIP, GLKNBFPMKDN, num, num2, HADBCAJIFNF: false))
			{
				return true;
			}
		}
		AFEANGCIHIP = Vector3.zero;
		return false;
	}

	private static bool ICIGHODDGIL(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF.FLOFFJEJKGL != null && !AGFOOEIJDHF.FLOFFJEJKGL.BPHAOHOPFBC() && !AGFOOEIJDHF.FLOFFJEJKGL.GJOIEEPLCJK && !AGFOOEIJDHF.COAJIAIFHLN.FJNNLOIDOAN)
		{
			NGMLMJAJHOB mNBPAODDDJG = AGFOOEIJDHF.MNBPAODDDJG;
			if (mNBPAODDDJG == null || !mNBPAODDDJG.LFFLNGGDAKH(GEGICPNHHCL.ActionTranslation))
			{
				Vector3 to = AGFOOEIJDHF.COAJIAIFHLN.NMKKOHAHIJE;
				to.y = 0f;
				Vector3 vector = AGFOOEIJDHF.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
				vector.y = 0f;
				if (to.sqrMagnitude > 0.0001f)
				{
					return Vector3.Angle(vector, to) > 10f;
				}
				return false;
			}
		}
		return false;
	}

	private bool GKGIGKBHHLE(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP, Vector3 AFEANGCIHIP)
	{
		ONLHGOEEJGA kDNGOJBGBPC = AGFOOEIJDHF.KDNGOJBGBPC;
		if (kDNGOJBGBPC != null && kDNGOJBGBPC.DCHECNHPBFK)
		{
			return PBFLBLHHIGL(AGFOOEIJDHF, NJLELAOLJLP, AFEANGCIHIP);
		}
		GEGBEOJGOOD gEGBEOJGOOD = AGFOOEIJDHF.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 vector = CDPIAODMBGG(AGFOOEIJDHF, AFEANGCIHIP);
		Vector3 vector2 = gEGBEOJGOOD.KJHBGFCCFCE;
		vector2.y = 0f;
		if (vector.sqrMagnitude <= 0.0001f || Vector3.Angle(vector2, vector) <= 90f || AGFOOEIJDHF.AAPDEIGHAPB == null || !AGFOOEIJDHF.IICLBAHAHAP || (AGFOOEIJDHF.JOHAFKBDFPB != null && AGFOOEIJDHF.JOHAFKBDFPB.MEOHLEBPPMC(MBKAAMJMAKE.Turn)))
		{
			return AGFOOEIJDHF.FLOFFJEJKGL.ACBFEMGOBOP(AFEANGCIHIP);
		}
		NJLELAOLJLP?.PODPJLKEOIK();
		LAJICELKPDL = -1f;
		MDHOGNMLGME = AFEANGCIHIP;
		JMFBIBEHIJL = gEGBEOJGOOD.NNIKPDKALCI + vector;
		LKOEPAOFGAF = OMHIICNDGBA.FJGEBJEBPJG + 12f;
		return FMCINHDPIEA(AGFOOEIJDHF);
	}

	private static float MGHHGNMJJOB(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}
}
