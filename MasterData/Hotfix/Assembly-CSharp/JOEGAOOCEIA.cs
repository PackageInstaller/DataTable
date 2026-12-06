using System.Collections.Generic;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

public class JOEGAOOCEIA : JMKLFMHKNJN, JGJBDCBPIIK
{
	public FDNAAIBDMFK DHKKLFBCCFJ;

	private string JJHPAKODFKD;

	private float PIFPNBKCDND = 5f;

	private float CJEOELGHNOP = 0.4f;

	private float GKHFCDOGLLP;

	private bool IIEJAEMHNIA;

	private List<Vector3> NFNKJKNKAFF = new List<Vector3>();

	private List<Vector3> KGMKPMJLHDC = new List<Vector3>();

	private OCGAJBLMNAC BLAIFJBIIAP;

	private int EGJJDOFKFHA = 10;

	private float CHHBIPCHBOH = 0.02f;

	private float JOFIONJEHPJ;

	private bool EPNFDICDCON;

	private int LPOJNMCPFPG;

	public override JNJPLOALDLK AFBJKPILLPH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override string MLKAKGIKFBM => JJHPAKODFKD;

	private void IELEPFCKFBP()
	{
		KGMKPMJLHDC.Clear();
		for (int i = 0; i < EGJJDOFKFHA; i++)
		{
			Vector3 a = Vector3.Lerp(NFNKJKNKAFF.get_Item(0), NFNKJKNKAFF.get_Item(1), (float)i / (float)EGJJDOFKFHA);
			Vector3 b = Vector3.Lerp(NFNKJKNKAFF.get_Item(1), NFNKJKNKAFF.get_Item(2), (float)i / (float)EGJJDOFKFHA);
			Vector3 item = Vector3.Lerp(a, b, (float)i / (float)EGJJDOFKFHA);
			KGMKPMJLHDC.Add(item);
		}
	}

	public void KGKGFNELBNG(OCGAJBLMNAC HLENOEFFOKD)
	{
		if (!IIEJAEMHNIA && !EPNFDICDCON && !LNNLPNAHFGH)
		{
			NFCDIAONBPG(CONEILLICCH: true, HLENOEFFOKD);
		}
	}

	private void FDEGHEBEOJO()
	{
		NFNKJKNKAFF.Add(NPOBPNMFFBB.position);
		Vector3 item = new Vector3(NPOBPNMFFBB.position.x + Random.Range(-0.5f, 0.5f), NPOBPNMFFBB.position.y + Random.Range(-0.5f, 0.5f), 0f);
		NFNKJKNKAFF.Add(item);
		NFNKJKNKAFF.Add(BLAIFJBIIAP.NPOBPNMFFBB.position);
		IELEPFCKFBP();
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		if (IIEJAEMHNIA)
		{
			GKHFCDOGLLP += PBJNMIALFIJ;
			if (GKHFCDOGLLP >= CJEOELGHNOP)
			{
				OKDHCEDJFPC(CONEILLICCH: false);
			}
			else if ((double)GKHFCDOGLLP <= (double)CJEOELGHNOP * 0.5)
			{
				NPOBPNMFFBB.Translate(Vector3.up * PBJNMIALFIJ * PIFPNBKCDND);
			}
			else
			{
				NPOBPNMFFBB.Translate(Vector3.down * PBJNMIALFIJ * PIFPNBKCDND);
			}
		}
		if (!EPNFDICDCON)
		{
			return;
		}
		JOFIONJEHPJ += PBJNMIALFIJ;
		if (JOFIONJEHPJ >= CHHBIPCHBOH)
		{
			JOFIONJEHPJ = 0f;
			LPOJNMCPFPG++;
			if (LPOJNMCPFPG >= KGMKPMJLHDC.Count - 1)
			{
				NPOBPNMFFBB.localPosition = BLAIFJBIIAP.NPOBPNMFFBB.position;
				NFCDIAONBPG(CONEILLICCH: false, BLAIFJBIIAP);
			}
			else
			{
				NPOBPNMFFBB.localPosition = KGMKPMJLHDC.get_Item(LPOJNMCPFPG);
			}
		}
		else
		{
			NPOBPNMFFBB.localPosition = Vector3.Lerp(KGMKPMJLHDC.get_Item(LPOJNMCPFPG), KGMKPMJLHDC.get_Item(LPOJNMCPFPG + 1), JOFIONJEHPJ / CHHBIPCHBOH);
		}
	}

	public void OKDHCEDJFPC(bool CONEILLICCH)
	{
		GKHFCDOGLLP = 0f;
		IIEJAEMHNIA = CONEILLICCH;
		if (CONEILLICCH)
		{
			TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
		}
		else
		{
			TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		}
	}

	public override void MPCNKJNKGOL(uint IHCHOJFOAAJ)
	{
		DHKKLFBCCFJ = LKPKEOCIFAI.FELJHGPEMLL.GetDataById(IHCHOJFOAAJ);
	}

	public override void GGMBBFPLMHH()
	{
		base.GGMBBFPLMHH();
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		DHKKLFBCCFJ = null;
		GKHFCDOGLLP = 0f;
		IIEJAEMHNIA = false;
		NFNKJKNKAFF.Clear();
		KGMKPMJLHDC.Clear();
		BLAIFJBIIAP = null;
		JOFIONJEHPJ = 0f;
		EPNFDICDCON = false;
		LPOJNMCPFPG = 0;
	}

	private void NFCDIAONBPG(bool CONEILLICCH, OCGAJBLMNAC HLENOEFFOKD)
	{
		EPNFDICDCON = CONEILLICCH;
		LPOJNMCPFPG = 0;
		BLAIFJBIIAP = HLENOEFFOKD;
		JOFIONJEHPJ = 0f;
		if (CONEILLICCH)
		{
			FDEGHEBEOJO();
			TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
			return;
		}
		Dictionary<uint, int> kDMHANFCLJC = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.KDMHANFCLJC;
		kDMHANFCLJC.TryGetValue(DHKKLFBCCFJ.BJHIGAPDGBP, out var value);
		kDMHANFCLJC.set_Item(DHKKLFBCCFJ.IHCHOJFOAAJ, value + 1);
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.GetDrop, Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA(), this);
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		HLOFELBABKB.GBHCAAMBPON(this);
		LNNLPNAHFGH = true;
		Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().DBLGDPELFAF.FJJOIOLJNPE(this);
	}
}
