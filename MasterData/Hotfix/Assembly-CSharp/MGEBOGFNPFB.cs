using CommonFrameWork;

public class MGEBOGFNPFB
{
	private uint FLONLLDHKHJ;

	private BCEIKPOGAMP GHIABODCFHK;

	private OIJFLKHENML ENHOMOECCKA;

	private bool KOFMJLBAEPO;

	public uint HFECNFHCGGM => FLONLLDHKHJ;

	public BCEIKPOGAMP IOEKNJMJJPD => GHIABODCFHK;

	public OIJFLKHENML JDINFHELIPJ => ENHOMOECCKA;

	public bool IGDJIDFKLLN => KOFMJLBAEPO;

	public string NKNPPPJIJLH()
	{
		if (ENHOMOECCKA == null)
		{
			return "";
		}
		return ENHOMOECCKA.GPCAEFFCAME;
	}

	public MGEBOGFNPFB(uint KOKKEMABOMA)
	{
		FLONLLDHKHJ = KOKKEMABOMA;
		KOFMJLBAEPO = false;
		if (FLONLLDHKHJ == 0)
		{
			GHIABODCFHK = null;
		}
		else
		{
			GHIABODCFHK = LKPKEOCIFAI.OODJAOEOPJE.GetDataById(FLONLLDHKHJ);
		}
		if (FLONLLDHKHJ == 0)
		{
			ENHOMOECCKA = null;
		}
		else
		{
			ENHOMOECCKA = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FLONLLDHKHJ);
		}
	}

	public void PPGPGKPDDNJ(bool EELENKHFHHC)
	{
		KOFMJLBAEPO = EELENKHFHHC;
	}

	public void ALPMEPIIDAI()
	{
		if (!NMKCJCGBIFN())
		{
			GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe_item_{FLONLLDHKHJ}", 1);
		}
	}

	public bool NJDMPAIDLJC()
	{
		if (NMKCJCGBIFN())
		{
			return false;
		}
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe_item_{FLONLLDHKHJ}") == 0;
	}

	public bool NMKCJCGBIFN()
	{
		return FLONLLDHKHJ == 0;
	}
}
