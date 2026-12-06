using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class DMMONJDFCOJ : global::OPNHILNJIEI<LNBBBPENHKE>
{
	private int HCOJGPBLJKH;

	private float OOCJAGGINDA;

	private void NMFGBMANIHM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(611u, OGAHJJLDFAI);
		Singleton<MessageSystemEx>.Instance.SendMessage(101186u, OGAHJJLDFAI);
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(FCJDEAAHIDN(JOPHHGNACBO, OOCJAGGINDA, 0.5f, "commonskill_Transfer_01_Down"));
	}

	protected override void HEDCNIKFCDC()
	{
		COHCJJONAHE();
		NMFGBMANIHM();
	}

	private void COHCJJONAHE()
	{
		OOCJAGGINDA = 0f;
		HGDAPNHKOBM hGDAPNHKOBM = JOPHHGNACBO.CIENNEBFEHB;
		float num = (float)hGDAPNHKOBM.AJDNAGJKMMN / 60f;
		float num2 = (float)hGDAPNHKOBM.GCAPPLMMMCK / 60f;
		OOCJAGGINDA = num + num2;
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		if (OOCJAGGINDA > 0f)
		{
			OOCJAGGINDA -= Time.deltaTime * OGAHJJLDFAI.EELCGOKKNAE;
		}
		else
		{
			MHIOJJOMPLN();
		}
	}

	protected override void CPBMNOHGBKN()
	{
	}
}
