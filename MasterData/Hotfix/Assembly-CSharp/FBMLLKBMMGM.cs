using UnityEngine;

internal sealed class FBMLLKBMMGM
{
	private readonly NCKPFMJOBJH KKNMGMLPEPH;

	private float EKAHMFCNKKA = -1f;

	private float CFOFABAIKPG;

	private float JPIOOIAPLCK;

	private static float FHFBNANMILN(NOIBENINIII AGFOOEIJDHF)
	{
		Vector2 vector = AGFOOEIJDHF.LCJGEJKPIFD.PCEDCFKOCOF();
		float min = Mathf.Min(vector.x, vector.y);
		float max = Mathf.Max(vector.x, vector.y);
		return Random.Range(min, max);
	}

	private void PFAGPANJFLF()
	{
		EKAHMFCNKKA = -1f;
		CFOFABAIKPG = 0f;
	}

	private bool CENFEDNKANE(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		NOIBENINIII nOIBENINIII = OMLGGMPMBOH(AGFOOEIJDHF);
		if (nOIBENINIII == null || nOIBENINIII.JCFHJMFBIBO == null || !nOIBENINIII.JCFHJMFBIBO.JACDGIBKJBA())
		{
			return AFMHAKDHFMC(AGFOOEIJDHF, NJLELAOLJLP, PMLHJOLHMKC(AGFOOEIJDHF));
		}
		if (DCFFLMCLDJC.PIGCDDBPIIE(nOIBENINIII.DECAHODEMEC, out var _, out var PNPKGJGDIMB))
		{
			return PNPKGJGDIMB;
		}
		if (nOIBENINIII.FLOFFJEJKGL != null)
		{
			return nOIBENINIII.FLOFFJEJKGL.BPHAOHOPFBC();
		}
		return false;
	}

	private void BKKHNGMMBNC(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		float num = Mathf.Max(0.1f, AGFOOEIJDHF.LCJGEJKPIFD.PDFIKIHEHME());
		if (!(OMHIICNDGBA.FJGEBJEBPJG < JPIOOIAPLCK))
		{
			JPIOOIAPLCK = OMHIICNDGBA.FJGEBJEBPJG + num;
			if (Random.insideUnitCircle.normalized.sqrMagnitude <= 0.0001f)
			{
				Vector2 up = Vector2.up;
			}
		}
	}

	public bool KLLIPFBBNOM()
	{
		NOIBENINIII nOIBENINIII = KKNMGMLPEPH?.IPDNKGEFHAN();
		if (nOIBENINIII == null || nOIBENINIII.FLOFFJEJKGL == null || nOIBENINIII.LCJGEJKPIFD == null)
		{
			return false;
		}
		LHDJMHJEDEC kOFHIBEDIJO = nOIBENINIII.KOFHIBEDIJO;
		LADHMJOIIMO lBAGFFMFJLC = LADHMJOIIMO.CPHAJOBJLKL(nOIBENINIII);
		bool flag = KLLIPFBBNOM(nOIBENINIII, kOFHIBEDIJO, lBAGFFMFJLC);
		if (flag)
		{
			BKKHNGMMBNC(nOIBENINIII, kOFHIBEDIJO);
		}
		return !flag;
	}

	private bool KLLIPFBBNOM(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP, LADHMJOIIMO LBAGFFMFJLC)
	{
		if (LBAGFFMFJLC.EFMIHHMCIJO && LBAGFFMFJLC.FCCEHHCDPAI == OHKLPFNJIDJ.Member && LBAGFFMFJLC.OCEJNCDKPJE == HMLLMILGLLE.Patrol)
		{
			return CENFEDNKANE(AGFOOEIJDHF, NJLELAOLJLP);
		}
		if (LBAGFFMFJLC.OCEJNCDKPJE != HMLLMILGLLE.Wander)
		{
			return AFMHAKDHFMC(AGFOOEIJDHF, NJLELAOLJLP, PMLHJOLHMKC(AGFOOEIJDHF));
		}
		return AFMHAKDHFMC(AGFOOEIJDHF, NJLELAOLJLP, FHFBNANMILN(AGFOOEIJDHF));
	}

	private bool AFMHAKDHFMC(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP, float ACPAIGINLHC)
	{
		if (!AGFOOEIJDHF.FLOFFJEJKGL.BPHAOHOPFBC())
		{
			PFAGPANJFLF();
			DCFFLMCLDJC.GAKLGGPEFNO(AGFOOEIJDHF.DECAHODEMEC, NFNPHJMKDHO: false, PNPKGJGDIMB: false);
			return false;
		}
		if (EKAHMFCNKKA < 0f)
		{
			EKAHMFCNKKA = OMHIICNDGBA.FJGEBJEBPJG;
			CFOFABAIKPG = ACPAIGINLHC;
		}
		bool flag = OMHIICNDGBA.FJGEBJEBPJG - EKAHMFCNKKA >= CFOFABAIKPG;
		DCFFLMCLDJC.GAKLGGPEFNO(AGFOOEIJDHF.DECAHODEMEC, !flag, flag);
		if (!flag)
		{
			BKKHNGMMBNC(AGFOOEIJDHF, NJLELAOLJLP);
			return true;
		}
		PFAGPANJFLF();
		return false;
	}

	private static float PMLHJOLHMKC(NOIBENINIII AGFOOEIJDHF)
	{
		return Mathf.Max(0f, AGFOOEIJDHF.LCJGEJKPIFD.OKPOMOJEMMG());
	}

	private static NOIBENINIII OMLGGMPMBOH(NOIBENINIII AGFOOEIJDHF)
	{
		// ILSpy could not decompile this member: Error decompiling @06021050 FBMLLKBMMGM.OMLGGMPMBOH: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @06021050 FBMLLKBMMGM.OMLGGMPMBOH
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

	public FBMLLKBMMGM(NCKPFMJOBJH HEPBDCAFMOL)
	{
		KKNMGMLPEPH = HEPBDCAFMOL;
	}
}
