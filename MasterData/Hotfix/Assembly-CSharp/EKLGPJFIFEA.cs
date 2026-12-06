using CommonFrameWork;

public class EKLGPJFIFEA
{
	private LMAIIFAKIDH.HCOCHLLPMMM FAIOPCBLMNN;

	private MGEBOGFNPFB FJIEJNICEPH;

	public LMAIIFAKIDH.HCOCHLLPMMM KKEFEPPEDPG => FAIOPCBLMNN;

	public MGEBOGFNPFB KLKCBNIDKIC => FJIEJNICEPH;

	public EKLGPJFIFEA(LMAIIFAKIDH.HCOCHLLPMMM FMJBCNOJFHM)
	{
		FAIOPCBLMNN = FMJBCNOJFHM;
		int num = GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe_item_spot_{(uint)FAIOPCBLMNN}");
		if (num == 0)
		{
			FJIEJNICEPH = new MGEBOGFNPFB(0u);
		}
		else
		{
			FJIEJNICEPH = new MGEBOGFNPFB((uint)num);
		}
	}

	public void IDAGOFHHMCK(uint KOKKEMABOMA)
	{
		FJIEJNICEPH = new MGEBOGFNPFB(KOKKEMABOMA);
	}

	public void FJHNFOBCJCG()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe_item_spot_{(int)FAIOPCBLMNN}", (int)FJIEJNICEPH.HFECNFHCGGM);
	}
}
