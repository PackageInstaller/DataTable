using CommonFrameWork;

public class NNGBDOIDJFE
{
	private LMAIIFAKIDH.GHEONPMNLGE AOANDLDDJKM;

	private AODFIJKINIM DMBAOHPAGHH;

	public LMAIIFAKIDH.GHEONPMNLGE IEFEGJGGKMH => AOANDLDDJKM;

	public AODFIJKINIM JDLGPEPNBAJ => DMBAOHPAGHH;

	public bool NJDMPAIDLJC()
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe2_staff_spot_{AOANDLDDJKM}") == 0;
	}

	public NNGBDOIDJFE(LMAIIFAKIDH.GHEONPMNLGE GHBFIPLHELO, AODFIJKINIM PMMCMICNNLI)
	{
		AOANDLDDJKM = GHBFIPLHELO;
		DMBAOHPAGHH = PMMCMICNNLI;
	}

	public void ALPMEPIIDAI()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe2_staff_spot_{AOANDLDDJKM}", 1);
	}
}
