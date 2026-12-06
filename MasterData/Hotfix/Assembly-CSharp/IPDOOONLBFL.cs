using GF2.FixedMath;

public static class IPDOOONLBFL
{
	public const string CIFJDCKHHBL = "DarkItem";

	public const string HNKDKHHKINE = "Friend";

	public const string MALLAEMBLLM = "Enemy";

	public const string ENFHDPMPLHK = "DynamicEnvironment";

	public const string OHIACEMOJFF = "Cover";

	public const LDDPMEJCKEG HLFNFBIGKIC = LDDPMEJCKEG.Cat1;

	public const LDDPMEJCKEG DFKLAOGKCIL = LDDPMEJCKEG.Cat2 | LDDPMEJCKEG.Cat3;

	public const LDDPMEJCKEG FCOFDNCMBEA = LDDPMEJCKEG.Cat2 | LDDPMEJCKEG.Cat3;

	public const LDDPMEJCKEG FDNFBFJOLLB = LDDPMEJCKEG.Cat2;

	public const LDDPMEJCKEG CNCHBDCJLLB = LDDPMEJCKEG.Cat3;

	public const LDDPMEJCKEG MKINGPOKAGL = LDDPMEJCKEG.Cat7;

	public const LDDPMEJCKEG CKOCEGALEIF = LDDPMEJCKEG.Cat8;

	public static readonly fix64 PLPKEGNMGJD = fix64.MEKONCAOKFG(100);

	public static readonly fix64 MHPACOAEGAP = fix64.MEKONCAOKFG(1.8);

	public static readonly fix64 GHNHNLIAPHB = fix64.MEKONCAOKFG(0.3);

	public static readonly fix64 FLKNDFPEGNA = fix64.MEKONCAOKFG(180);

	public static readonly fix64 HHFMPOOCNNB = fix64.MEKONCAOKFG(100);

	public static readonly int CHKHMIDPCPO = 6;

	public static readonly int IHPANGGFKEG = 3;

	public static readonly fix64 KPBEKNIJNAA = fix64.MEKONCAOKFG(150);

	public static readonly fix64 HLHCKIHEDBK = fix64.MEKONCAOKFG(300);

	public static char CCDLBLNFJLK = '-';

	public const string NBNOKANBNEJ = "BtnDarkzone/Icon_Darkzone_Minigame";

	public const string GKKIHDCHHGA = "BlockCollider";

	public const string PAPBBICGBNP = "InteractCollider";

	public const string GAGILBOHGBG = "BeAimCollider";

	public static EFGBCNGCECE.DOPEEDDNIJF.OPLFOLNPIOG PLDLEFNGPEB(fixV3 MNGLFGNKIJK)
	{
		return new EFGBCNGCECE.DOPEEDDNIJF.OPLFOLNPIOG
		{
			BDFDDDMNJBL = fix64.NHLIFFEIEPA(fix64.NHLIFFEIEPA(MNGLFGNKIJK.x, HHFMPOOCNNB), GHNHNLIAPHB).MOKLNBFLMFP(),
			BOMFNOBHNJA = 0,
			AOHJHBNOAIM = fix64.NHLIFFEIEPA(fix64.NHLIFFEIEPA(MNGLFGNKIJK.z, HHFMPOOCNNB), GHNHNLIAPHB).MOKLNBFLMFP()
		};
	}

	public static fixV3 IILDIJMPOJF(fixV3 MNGLFGNKIJK)
	{
		fixV3 result = default;
		result.x = fix64.MEKONCAOKFG(fix64.NHLIFFEIEPA(fix64.NHLIFFEIEPA(MNGLFGNKIJK.x, HHFMPOOCNNB), GHNHNLIAPHB).MOKLNBFLMFP());
		result.y = fix64.MEKONCAOKFG(0);
		result.z = fix64.MEKONCAOKFG(fix64.NHLIFFEIEPA(fix64.NHLIFFEIEPA(MNGLFGNKIJK.z, HHFMPOOCNNB), GHNHNLIAPHB).MOKLNBFLMFP());
		return result;
	}

	public static fixV3 BDPMNLHCBOI(fix64 PLMGEHDBGHL, fix64 BIHMLNMMIFD)
	{
		fixV3 result = default;
		result.x = fix64.MEKONCAOKFG(fix64.NHLIFFEIEPA(fix64.NHLIFFEIEPA(PLMGEHDBGHL, HHFMPOOCNNB), MHPACOAEGAP).MOKLNBFLMFP());
		result.y = fix64.MEKONCAOKFG(0);
		result.z = fix64.MEKONCAOKFG(fix64.NHLIFFEIEPA(fix64.NHLIFFEIEPA(BIHMLNMMIFD, HHFMPOOCNNB), MHPACOAEGAP).MOKLNBFLMFP());
		return result;
	}

	public static fixV3 BDPMNLHCBOI(fixV3 HIBJHKBGELE)
	{
		return BDPMNLHCBOI(HIBJHKBGELE.x, HIBJHKBGELE.z);
	}
}
