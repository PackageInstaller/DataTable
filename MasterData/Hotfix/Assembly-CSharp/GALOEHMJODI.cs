using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class GALOEHMJODI
{
	private MHNNAHPAAHD BPNEIOEJLPG;

	private Dictionary<AOGLOPIJFAP, MHNNAHPAAHD> BDPKIMFODDH = new Dictionary<AOGLOPIJFAP, MHNNAHPAAHD>();

	private GBKHJPLILON DACLNGKEHOF;

	private bool AIBJMAIKNOF;

	private float GAIBAGPAMCJ;

	private bool EHHKGJGHKEB = true;

	private double IDOJPGDIIOK;

	private double FPOBBFLILPK;

	private float HDHHHELAMLI;

	private double LPNHBDEEKIN;

	private AOGLOPIJFAP DHJGIHILJLH;

	private bool FHBKBFNEEMO;

	private float MJNIPPJKKKH;

	private float AOBJFDKEJHB = 6f;

	public AOGLOPIJFAP AAJHBPCNGIC => DHJGIHILJLH;

	public bool ANBMOBLONIN => EHHKGJGHKEB;

	public bool AFCLHACNHFB => FHBKBFNEEMO;

	public bool KMIHMIFDECD => AIBJMAIKNOF;

	public float HONAECCEADI => (float)FPOBBFLILPK;

	public float IGMMPPBFCEK => HDHHHELAMLI;

	public float CHHFKJLOFHK => (float)LPNHBDEEKIN;

	public void OBOONDNMPED(AOGLOPIJFAP PDGBJONMAKH)
	{
		if (DACLNGKEHOF.LNNLPNAHFGH)
		{
			return;
		}
		if (BPNEIOEJLPG != null)
		{
			if (BPNEIOEJLPG.PJMPMBBFBDA == PDGBJONMAKH || BPNEIOEJLPG.PJMPMBBFBDA == AOGLOPIJFAP.Die)
			{
				return;
			}
			BPNEIOEJLPG.EBOAIFHGNCL();
		}
		BPNEIOEJLPG = NAMKJOPHMLN(PDGBJONMAKH);
		BPNEIOEJLPG.OALDFGABMCP();
	}

	public AOGLOPIJFAP NAMKJOPHMLN()
	{
		if (BPNEIOEJLPG == null)
		{
			return AOGLOPIJFAP.Wait;
		}
		return BPNEIOEJLPG.PJMPMBBFBDA;
	}

	public void KIJDOIBGLBN(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		BPNEIOEJLPG?.Update(PBJNMIALFIJ, AOBPMBEANDC);
		if (BPNEIOEJLPG == null)
		{
			OBOONDNMPED(AOGLOPIJFAP.Move);
		}
		if (BPNEIOEJLPG == null)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().BHDHKLLLAFE(DACLNGKEHOF, JIKPIJPINNL: true, KOIOGLNOFPH: true);
			return;
		}
		if (BPNEIOEJLPG.PJMPMBBFBDA != AOGLOPIJFAP.Charge)
		{
			Transform transform = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().NPOBPNMFFBB;
			Transform transform2 = DACLNGKEHOF.NPOBPNMFFBB;
			bool flag = (transform.position - transform2.position).x < 0f;
			transform2.localScale = new Vector3((float)((!flag) ? 1 : (-1)) * Mathf.Abs(transform2.localScale.x), transform2.localScale.y, transform2.localScale.z);
		}
		if (AIBJMAIKNOF)
		{
			if (EHHKGJGHKEB)
			{
				GAIBAGPAMCJ += PBJNMIALFIJ;
				if ((double)GAIBAGPAMCJ >= IDOJPGDIIOK)
				{
					EHHKGJGHKEB = false;
					GAIBAGPAMCJ = 0f;
				}
			}
			if (!EHHKGJGHKEB)
			{
				HDHHHELAMLI += PBJNMIALFIJ;
				if ((double)HDHHHELAMLI >= FPOBBFLILPK && (double)MDENFCIECBJ() <= LPNHBDEEKIN)
				{
					OBOONDNMPED(DHJGIHILJLH);
					AIBJMAIKNOF = false;
				}
			}
		}
		if (FHBKBFNEEMO)
		{
			MJNIPPJKKKH += PBJNMIALFIJ;
			if (MJNIPPJKKKH >= AOBJFDKEJHB)
			{
				POADHODGPFC(HMGDPNIFNOI: false, KJGLHFNLAGN: true);
				MJNIPPJKKKH = 0f;
			}
		}
	}

	public void POADHODGPFC(bool HMGDPNIFNOI, bool KJGLHFNLAGN)
	{
		if (HMGDPNIFNOI)
		{
			MJNIPPJKKKH = 0f;
			DACLNGKEHOF.FAPNIPODGDB.isKinematic = true;
			if (KJGLHFNLAGN)
			{
				FHBKBFNEEMO = true;
				OBOONDNMPED(AOGLOPIJFAP.Wait);
			}
		}
		else
		{
			DACLNGKEHOF.FAPNIPODGDB.isKinematic = false;
			if (KJGLHFNLAGN)
			{
				FHBKBFNEEMO = false;
				OBOONDNMPED(AOGLOPIJFAP.Move);
			}
		}
	}

	public GALOEHMJODI(GBKHJPLILON HLENOEFFOKD)
	{
		DACLNGKEHOF = HLENOEFFOKD;
		int num = HLENOEFFOKD.DHBLNIGEOCI.GPCLGILBBBI;
		if (num > 0)
		{
			AIBJMAIKNOF = true;
			PJICBOBHMCJ dataById = LKPKEOCIFAI.KFJCNBPKANN.GetDataById(num);
			IDOJPGDIIOK = dataById.OCPPFJLEHEP;
			FPOBBFLILPK = dataById.CEHCLFNIAGB;
			HDHHHELAMLI = (float)FPOBBFLILPK;
			LPNHBDEEKIN = dataById.AAHAIKPCJNC * dataById.AAHAIKPCJNC;
			DHJGIHILJLH = (AOGLOPIJFAP)dataById.FJAPHOMJOIN;
		}
	}

	private MHNNAHPAAHD NAMKJOPHMLN(AOGLOPIJFAP CLCANPJGFPL)
	{
		if (!BDPKIMFODDH.TryGetValue(CLCANPJGFPL, out var value))
		{
			value = ANOKFKGDJHO(CLCANPJGFPL);
			value.CJKBFKGFLNA(DACLNGKEHOF);
			BDPKIMFODDH.Add(CLCANPJGFPL, value);
		}
		return value;
	}

	public void CFLAGKCJIOP()
	{
		HDHHHELAMLI = 0f;
		AIBJMAIKNOF = true;
	}

	private MHNNAHPAAHD ANOKFKGDJHO(AOGLOPIJFAP CLCANPJGFPL)
	{
		switch (CLCANPJGFPL)
		{
		case AOGLOPIJFAP.Wait:
			return new EDBLNNOLOHG();
		case AOGLOPIJFAP.Move:
			return new CDCFKHNHJJN();
		case AOGLOPIJFAP.SendBullet:
			return new BNKILGPENAG();
		case AOGLOPIJFAP.Charge:
			return new IPBHDBPLDNI();
		case AOGLOPIJFAP.Die:
			return new NDOCPKHFDJE();
		default:
			LoggerHelper.Error("没有对应的类型！！！");
			return null;
		}
	}

	private float MDENFCIECBJ()
	{
		Vector3 vector = DACLNGKEHOF.NPOBPNMFFBB.localPosition - Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().NPOBPNMFFBB.localPosition;
		return vector.x * vector.x + vector.y * vector.y;
	}
}
