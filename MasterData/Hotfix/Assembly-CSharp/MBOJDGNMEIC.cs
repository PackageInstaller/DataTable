using System.Runtime.CompilerServices;
using CommonFrameWork;

public class MBOJDGNMEIC
{
	[CompilerGenerated]
	private HGMCBKNLAEM JOEAHPKNLIK__BackingField;

	[CompilerGenerated]
	private AFNLIALJFKH BFNIDNHCPIM__BackingField;

	public HGMCBKNLAEM HGMCBKNLAEM
	{
		[CompilerGenerated]
		get
		{
			return JOEAHPKNLIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOEAHPKNLIK__BackingField = value;
		}
	}

	public AFNLIALJFKH HNJFJNPJPDO
	{
		[CompilerGenerated]
		get
		{
			return BFNIDNHCPIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BFNIDNHCPIM__BackingField = value;
		}
	}

	public string KDILHCGDOAC()
	{
		if (HNJFJNPJPDO == null)
		{
			return string.Empty;
		}
		if (HGMCBKNLAEM != null && HGMCBKNLAEM.BJBBGOFLBJE != 0)
		{
			return Singleton<JIHMNDGPNMF>.Instance.KDILHCGDOAC(HGMCBKNLAEM.ADKHNIMFJMC());
		}
		if (!string.IsNullOrEmpty(HNJFJNPJPDO.JOKHGFMKLHL))
		{
			return Singleton<JIHMNDGPNMF>.Instance.KDILHCGDOAC(HNJFJNPJPDO.JOKHGFMKLHL);
		}
		return NNNKLIAFDFN();
	}

	private string NNNKLIAFDFN()
	{
		if (HGMCBKNLAEM == null || HGMCBKNLAEM.HOHEFNPLCLH == 0)
		{
			return null;
		}
		if (HGMCBKNLAEM.FLIBLCGJDEE != 0)
		{
			EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(HGMCBKNLAEM.HOHEFNPLCLH, HGMCBKNLAEM.FLIBLCGJDEE);
			return Singleton<JIHMNDGPNMF>.Instance.NNPFJPOPOHG(eHFANEJCICO.IPFDFCDNOGE);
		}
		return Singleton<JIHMNDGPNMF>.Instance.KDILHCGDOAC(HGMCBKNLAEM.ADKHNIMFJMC());
	}

	public void IBCBOAOGLLO(HGMCBKNLAEM OHOBGIGFMNL)
	{
		HGMCBKNLAEM = OHOBGIGFMNL;
	}

	public MBOJDGNMEIC(uint MIBLONMKFDM)
	{
		HNJFJNPJPDO = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(MIBLONMKFDM, ignoreEmpty: true);
	}
}
