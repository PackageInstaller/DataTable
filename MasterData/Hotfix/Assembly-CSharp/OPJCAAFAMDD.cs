public static class OPJCAAFAMDD
{
	public const string KLNDDFIMAIB = "tutorial_first_combat";

	public const string BEMBFIIEKBI = "tutorial_cam_01";

	public const string DONFEBJAAJJ = "spawn_area";

	private const float GLKNGCFFGIH = 6f;

	private const float EEDKKLMLDCI = 1.5f;

	private const float DCLOCOMDBNI = 8f;

	private const float GLLPDPCKJGG = 1f;

	private const int IBGAFLLPFNC = 2003101;

	private const string DKMJBOEMDBK = "Guide/Album/tutorial_combat_01.png";

	private const string EPBPFBIBFGI = "Guide/Album/tutorial_combat_02.png";

	public static DIBNAMHNDIH BKLBHFCMHGG()
	{
		return DIBNAMHNDIH.CPHAJOBJLKL("tutorial_first_combat").LMMOFFFLKKG(PMMPJKFDOKF.Once).NEHMDLHLKEL("RegionEnter", GFNCPPLEDGG.IONIHECOKAH("spawn_area", 6f))
			.GMOBJJFDKBF("EntityStateChanged", GFNCPPLEDGG.BFNMHCFDELN(MECPMNFJJNA.Dead))
			.DNGKFEIIPPF("look_at_target")
			.AHHEGJHDLCE(OFPAGOCENBP.Cinematic)
			.LGLPCFINNMG(GDOMFAOOJPD: true)
			.LGCJKDGOOIP("CameraFocus", NKIJCLOBHBG.AANNHFDLJGA("tutorial_cam_01", 1.5f))
			.GAFMKEAFHLD("CameraArrived")
			.EGGNJHAPOBA(8f)
			.DNGKFEIIPPF("explain")
			.AHHEGJHDLCE(OFPAGOCENBP.Blocking)
			.ECHOFNDHKJL("Text", NKIJCLOBHBG.ODABMLGKIBL(2003101))
			.GAFMKEAFHLD("ScreenTap")
			.DNGKFEIIPPF("album")
			.AHHEGJHDLCE(OFPAGOCENBP.Blocking)
			.ECHOFNDHKJL("Album", NKIJCLOBHBG.CPHCCNCCEJL("Guide/Album/tutorial_combat_01.png", "Guide/Album/tutorial_combat_02.png"))
			.GAFMKEAFHLD("ScreenTap")
			.DNGKFEIIPPF("restore")
			.AHHEGJHDLCE(OFPAGOCENBP.Cinematic)
			.LGCJKDGOOIP("CameraRestore", NKIJCLOBHBG.BBHKDGHOMAO(1f))
			.GAFMKEAFHLD("CameraArrived")
			.LCDPGLOIAGK();
	}
}
