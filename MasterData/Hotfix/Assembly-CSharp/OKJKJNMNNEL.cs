using System;

public class OKJKJNMNNEL : BPDMJCEPANF
{
	private Action JDPFJKNCLHB;

	private Action<bool> BDMFKEHMCJK;

	protected sealed override void GMCLLBHDDGA(bool DMABCFMOFHP)
	{
		BDMFKEHMCJK?.Invoke(DMABCFMOFHP);
	}

	protected sealed override void HPEMFOAJBLD()
	{
		JDPFJKNCLHB?.Invoke();
		HOBJOPKIAIN(DMABCFMOFHP: true);
	}

	public OKJKJNMNNEL(Action OAAPCNOIPCO = null, Action<bool> LBAIOLLNDDK = null)
	{
		JDPFJKNCLHB = OAAPCNOIPCO;
		BDMFKEHMCJK = LBAIOLLNDDK;
	}
}
