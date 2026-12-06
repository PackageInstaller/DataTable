using System;
using System.Text;

public sealed class HEONCPCPCJH : PFOHOGPEOAD
{
	private readonly int AJDEBCCELBB;

	private readonly int PIDCLACMPAI;

	private long ANCHGEFEPPF;

	private int GGLDJLMFHMN;

	private bool DGGEKACJLAN;

	private bool PBDIAOMKMCK
	{
		get
		{
			if (AJDEBCCELBB == 0)
			{
				return PIDCLACMPAI != 0;
			}
			return true;
		}
	}

	private static int NBPECDIDHHF(ENDHLKKDEPG JDNMKPCKAOB, int KKLIKBGPKBD, int IOILGAOMCHE)
	{
		if (IOILGAOMCHE <= KKLIKBGPKBD)
		{
			return KKLIKBGPKBD;
		}
		long num = (long)IOILGAOMCHE - (long)KKLIKBGPKBD + 1;
		if (num <= int.MaxValue)
		{
			return KKLIKBGPKBD + NAKOOBCKMCN.CPHGOOAIHBC(JDNMKPCKAOB, (int)num);
		}
		return (int)Math.Round((double)KKLIKBGPKBD + ((double)IOILGAOMCHE - (double)KKLIKBGPKBD) * (double)NAKOOBCKMCN.CPHGOOAIHBC(JDNMKPCKAOB, 1001) / 1000.0);
	}

	public override void PGOBNPCMNHA()
	{
		base.PGOBNPCMNHA();
		IGNGFEDBBPJ();
	}

	private void BKFAEPPHDKF(out int KKLIKBGPKBD, out int IOILGAOMCHE)
	{
		if (PBDIAOMKMCK)
		{
			KKLIKBGPKBD = AJDEBCCELBB;
			IOILGAOMCHE = PIDCLACMPAI;
			return;
		}
		uint num = OJMGDPAPKNL.FLCFDOHLMAL();
		NJEJKCJLGKA dataById = LKPKEOCIFAI.BBOECKPEKNI.GetDataById(num);
		if (dataById != null && dataById.MMOHAPEIIKD.Count > 1)
		{
			KKLIKBGPKBD = (int)dataById.MMOHAPEIIKD[0];
			IOILGAOMCHE = (int)dataById.MMOHAPEIIKD[1];
		}
		else
		{
			KKLIKBGPKBD = (IOILGAOMCHE = 0);
		}
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		NLPHAFMBOPM.Append(" | waiting=").Append(DGGEKACJLAN).Append(" durationMs=")
			.Append(GGLDJLMFHMN)
			.Append(" source=")
			.Append(PBDIAOMKMCK ? "node" : "attribute")
			.Append(" deadline=")
			.Append(ANCHGEFEPPF);
	}

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB?.KFFDPKCLPJH == null || (!PBDIAOMKMCK && OJMGDPAPKNL == null))
		{
			IGNGFEDBBPJ();
			return KJDPLLNIBGE.FAIL;
		}
		long num = JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ();
		if (!DGGEKACJLAN)
		{
			BKFAEPPHDKF(out var KKLIKBGPKBD, out var IOILGAOMCHE);
			int kKLIKBGPKBD = Math.Max(0, Math.Min(KKLIKBGPKBD, IOILGAOMCHE));
			int iOILGAOMCHE = Math.Max(0, Math.Max(KKLIKBGPKBD, IOILGAOMCHE));
			GGLDJLMFHMN = NBPECDIDHHF(JDNMKPCKAOB, kKLIKBGPKBD, iOILGAOMCHE);
			if (GGLDJLMFHMN <= 0)
			{
				GKPCFEMKLNH();
				return KJDPLLNIBGE.SUCC;
			}
			ANCHGEFEPPF = num + GGLDJLMFHMN * JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM() / 1000;
			DGGEKACJLAN = true;
			return KJDPLLNIBGE.RUNNING;
		}
		if (num < ANCHGEFEPPF)
		{
			return KJDPLLNIBGE.RUNNING;
		}
		GKPCFEMKLNH();
		return KJDPLLNIBGE.SUCC;
	}

	private void IGNGFEDBBPJ()
	{
		ANCHGEFEPPF = 0L;
		GGLDJLMFHMN = 0;
		DGGEKACJLAN = false;
	}

	private void GKPCFEMKLNH()
	{
		DGGEKACJLAN = false;
	}

	public HEONCPCPCJH(EECGILIAIAN FBDAJJHBKAD, int OMOJBAHCGGC = 0, int IAHPKDBFOHH = 0)
		: base(FBDAJJHBKAD)
	{
		AJDEBCCELBB = OMOJBAHCGGC;
		PIDCLACMPAI = IAHPKDBFOHH;
	}
}
