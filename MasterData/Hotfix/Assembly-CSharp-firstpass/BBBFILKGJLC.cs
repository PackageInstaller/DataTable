using System;
using System.Runtime.InteropServices;

public static class BBBFILKGJLC
{
	private const string IIPMADFLIGL = "RecastNative";

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetDebugMeshCounts")]
	public static extern int DGMINBGBFBL(IntPtr FCNGLBJAKCO, out int JKKEFHKJEFL, out int FCBBIAPGIMF);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnSetRandomSeed")]
	public static extern void PMLANOABIOJ(IntPtr BCGBGNEEECD, uint GIHANCHNOKE);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnDestroyNavQuery")]
	public static extern void CFMPINFOKNL(IntPtr BCGBGNEEECD);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnNavMeshRemoveTile")]
	public static extern int DAPMALJCAJL(IntPtr FCNGLBJAKCO, int FEGOCKJALNN, int PEMJGELLAAL);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnFindRandomPointAroundCircle")]
	public static extern int PAPGPGBIKED(IntPtr BCGBGNEEECD, float[] OEKBDIEELED, float KKLLNAOJDIL, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] CMMLMFBDICC);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCrowdRemoveAgent")]
	public static extern int MKDKKBMBKKB(IntPtr MDFJBMGPLAM, int IPBDKDHIFPD);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetVersion")]
	public static extern int HAJNNNJADIK();

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCrowdAddAgent")]
	public static extern int GFIFBBJKEJK(IntPtr MDFJBMGPLAM, float[] HIBJHKBGELE, ref MBGJDFPMMBM JPIJNGIIFJG);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnDestroyCrowd")]
	public static extern void ACLHCOMLMLI(IntPtr MDFJBMGPLAM);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetDebugMesh")]
	public static extern int OFCHLDFKBDD(IntPtr FCNGLBJAKCO, [Out] float[] FHMBOLGPFHJ, [Out] int[] FLNBPCBHBAI, [Out] byte[] PDPMKBIGFCI);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetGroundPosition")]
	public static extern int CDFJMDLICBH(IntPtr BCGBGNEEECD, float[] HIBJHKBGELE, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] NMMPMGAODAH);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCreateCrowd")]
	public static extern IntPtr ICLALLGGJLF(IntPtr FCNGLBJAKCO, int CMADAPPDGEN, float PLOGBBKFLLN);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnBuildSoloNavMesh")]
	public static extern int ACCIBPEAPBL(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ushort[] AABLEMALODN, float[] GHLENCODNMJ, int[] PDKNOKKMCFB, float[] BPIKHPBOBOM, float[] LKNNECAHDMG, byte[] FAPOMMAOBOP, int JHAGBOGACHG, float[] EOBLCENEFKM, float[] MCPJIHKHOJE, byte[] HGAKELMHDGP, byte[] GONGKPMBKMD, ushort[] BBNJMFGKENB, uint[] GNHGMJNKHBB, int IGPENHDPDBK, ref GBFHDIMPEIK KJLDMPIDMEC, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnRaycast")]
	public static extern int PEKIHDBAOLF(IntPtr BCGBGNEEECD, float[] IELCECJECBE, float[] LLMIPOFIFOC, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] OCOJEJNGIBA);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnFindNearestPoint")]
	public static extern int GCHHGILBJJG(IntPtr BCGBGNEEECD, float[] OEKBDIEELED, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] CMMLMFBDICC, out ulong FKNNAHBOIOI);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnDebugVoxelize")]
	public static extern int OFJGFAPMCIC(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ref GBFHDIMPEIK KJLDMPIDMEC, float[] NFCJMAPJKKL, float[] DEDHJCECOHI, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCrowdUpdate")]
	public static extern int GPENEFECLAL(IntPtr MDFJBMGPLAM, float PBJNMIALFIJ);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnNavMeshAddTile")]
	public static extern int NJJKFGALMJA(IntPtr FCNGLBJAKCO, byte[] DMLAAAJAFLL, int MICLJJNHJEA);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetDefaultAgentParams")]
	public static extern void CMACKAFEEKM(out MBGJDFPMMBM CKBCJNENJDH);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnDistanceToWall")]
	public static extern int NFMCAFKFJGO(IntPtr BCGBGNEEECD, float[] OEKBDIEELED, float HPAOEKPHOJO, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, out float COIIDJMPNPC, [Out] float[] OCOJEJNGIBA, [Out] float[] PHFBHOKGDLP);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnDestroyNavMesh")]
	public static extern void IHCGOPAJKBG(IntPtr FCNGLBJAKCO);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnLoadNavMesh")]
	public static extern IntPtr GOFCLNOECOC(byte[] DMLAAAJAFLL, int MICLJJNHJEA);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetDefaultBuildConfig")]
	public static extern void FFFLMHGFIJJ(out GBFHDIMPEIK EONKEAMHIAL);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCrowdUpdateAgentParams")]
	public static extern int MJMNHAAAFFF(IntPtr MDFJBMGPLAM, int IPBDKDHIFPD, ref MBGJDFPMMBM JPIJNGIIFJG);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnFindRandomPoint")]
	public static extern int MLLDHEAIAEC(IntPtr BCGBGNEEECD, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] CMMLMFBDICC, out ulong FKNNAHBOIOI);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnGetPolyCount")]
	public static extern int GAHMKDFFAGD(IntPtr FCNGLBJAKCO);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCreateTiledNavMesh")]
	public static extern IntPtr ENMDMMABOKM(float[] FPCBBCBABEO, float KGINOMHGFJL, int IEGGACIEJBK, int OLBEKMFNNKI);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnMoveAlongSurface")]
	public static extern int HIHLOFADJMA(IntPtr BCGBGNEEECD, float[] IELCECJECBE, float[] LLMIPOFIFOC, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] KEAGBBCBGEM);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCrowdGetAgentState")]
	public static extern int HNLMPFHFFEN(IntPtr MDFJBMGPLAM, int IPBDKDHIFPD, [Out] float[] OBNJGDLOMLJ, [Out] float[] INOIDMFDMKP, out int LKCBDJCPCCG);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCreateNavQuery")]
	public static extern IntPtr BDBECMLKHOA(IntPtr FCNGLBJAKCO, int JHMEFJJEDFB);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnSaveNavMesh")]
	public static extern int HEHELDGBBNL(IntPtr FCNGLBJAKCO, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnFreeBuffer")]
	public static extern void GBFHFAGFAII(IntPtr DMLAAAJAFLL);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnBuildTileData")]
	public static extern int AFCMGDOFNHI(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ushort[] AABLEMALODN, float[] GHLENCODNMJ, int[] PDKNOKKMCFB, float[] BPIKHPBOBOM, float[] LKNNECAHDMG, byte[] FAPOMMAOBOP, int JHAGBOGACHG, float[] EOBLCENEFKM, float[] MCPJIHKHOJE, byte[] HGAKELMHDGP, byte[] GONGKPMBKMD, ushort[] BBNJMFGKENB, uint[] GNHGMJNKHBB, int IGPENHDPDBK, ref GBFHDIMPEIK KJLDMPIDMEC, float[] NFCJMAPJKKL, float[] DEDHJCECOHI, int PCJNBGOFBEK, int FEGOCKJALNN, int PEMJGELLAAL, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnSetAreaCost")]
	public static extern int JCBMKANFFKM(IntPtr BCGBGNEEECD, int FHPEIBHNCNJ, float HJIEKEMOAPE);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnCrowdSetMoveTarget")]
	public static extern int NNGDFOMJLPD(IntPtr MDFJBMGPLAM, int IPBDKDHIFPD, float[] HIBJHKBGELE, float[] DKGMOEBPAEL);

	[DllImport("RecastNative", CallingConvention = CallingConvention.Cdecl, EntryPoint = "rcnFindStraightPath")]
	public static extern int ANGKOJLNMGG(IntPtr BCGBGNEEECD, float[] IELCECJECBE, float[] LLMIPOFIFOC, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, [Out] float[] PPLHDGJPDJK, int PHCNBEIHNIE, out int MCKAAEJLBNA);
}
