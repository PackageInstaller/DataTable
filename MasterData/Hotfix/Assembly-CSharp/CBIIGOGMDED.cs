using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class CBIIGOGMDED : DAOMBDEIFKC
{
	private NAAGPBHAIKK EACBFKKONJM;

	private static int GABJMAIPIKI;

	private AJKNCHEJGEA FJAIAAPDINA;

	private readonly Queue<OKFDNLAHEJO> LBKNHDDOFAK = new Queue<OKFDNLAHEJO>();

	public readonly float GBOHLPCGNHA = 15f;

	[CompilerGenerated]
	private int LOMABFGKOPH__BackingField;

	private GPIKGFFKJMB OJFGECLOBAF;

	private EHNJPJKLDBN FOCAFEEPDHK;

	private float CGPPDCGIANL;

	private Action<CBIIGOGMDED> BCPBGHEBBDM;

	public EHNJPJKLDBN GKJGOAPAIOC => FOCAFEEPDHK;

	public uint BOEJKPDMCBH => EACBFKKONJM.BOEJKPDMCBH;

	public int PLGCKIBKJHK
	{
		[CompilerGenerated]
		get
		{
			return LOMABFGKOPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOMABFGKOPH__BackingField = value;
		}
	}

	public void NALMLFBHNBK()
	{
		OJFGECLOBAF?.GCOIBHGFMOC();
		Singleton<MessageSystemEx>.Instance.SendMessage(2000059u, this);
		DMAIBPDOCDD.DABDNJPPGPF.EPMHCKALLEN(this);
		FOCAFEEPDHK = EHNJPJKLDBN.Recycle;
	}

	public void FANBMNGPLKC()
	{
		FOCAFEEPDHK = EHNJPJKLDBN.Stop;
		OJFGECLOBAF?.FANBMNGPLKC();
	}

	public bool PADJHECFOCO(NIBLELJNBMD DMLAAAJAFLL, List<OKFDNLAHEJO> JPNKHDOIHPA = null, Action<CBIIGOGMDED> LBMGENDDBAI = null)
	{
		if (LAPPACPKNMG())
		{
			_ = CGPPDCGIANL;
			_ = 0f;
			return false;
		}
		ENKAGGFFHGM(JPNKHDOIHPA);
		FOCAFEEPDHK = EHNJPJKLDBN.Playing;
		CGPPDCGIANL = EACBFKKONJM.HONAECCEADI;
		OJFGECLOBAF = PLPFJHHHODC.CEDLMLFFGAI(DMLAAAJAFLL, LBKNHDDOFAK);
		BCPBGHEBBDM = LBMGENDDBAI;
		OJFGECLOBAF?.PADJHECFOCO(KNMJJPNLPHD);
		Singleton<MessageSystemEx>.Instance.SendMessage(2000058u, this);
		return true;
	}

	public void EKELMLFAEFL()
	{
		FOCAFEEPDHK = EHNJPJKLDBN.Playing;
		OJFGECLOBAF?.EKELMLFAEFL();
	}

	private bool BFPHOGKOHAE()
	{
		return true;
	}

	public void HABHCMHFGCM(NAAGPBHAIKK DMLAAAJAFLL)
	{
		PLGCKIBKJHK = GABJMAIPIKI++;
		FOCAFEEPDHK = EHNJPJKLDBN.Ready;
		EACBFKKONJM = DMLAAAJAFLL;
		CGPPDCGIANL = 0f;
	}

	private void KNMJJPNLPHD(BDKLKCMACPC LFNLGJMPDLO)
	{
		FOCAFEEPDHK = EHNJPJKLDBN.Recycle;
		BCPBGHEBBDM?.Invoke(this);
		NALMLFBHNBK();
	}

	public void DEOLKPJOOIJ()
	{
		FOCAFEEPDHK = EHNJPJKLDBN.Stop;
		OJFGECLOBAF?.DEOLKPJOOIJ();
	}

	private bool LAPPACPKNMG()
	{
		if (CGPPDCGIANL < 0f)
		{
			return BFPHOGKOHAE();
		}
		return false;
	}

	private void ENKAGGFFHGM(List<OKFDNLAHEJO> JPNKHDOIHPA)
	{
		LBKNHDDOFAK.Clear();
		if (JPNKHDOIHPA == null)
		{
			return;
		}
		foreach (OKFDNLAHEJO item in JPNKHDOIHPA)
		{
			LBKNHDDOFAK.Enqueue(item);
		}
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (FOCAFEEPDHK == EHNJPJKLDBN.Playing)
		{
			CGPPDCGIANL -= PHLIBECGKMO;
			OJFGECLOBAF?.Update(PHLIBECGKMO);
		}
	}
}
