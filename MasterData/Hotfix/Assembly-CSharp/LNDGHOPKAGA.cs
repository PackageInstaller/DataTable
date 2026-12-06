using UnityEngine;

public class LNDGHOPKAGA : BOKNLBMHDEO, MLOCLDHOPAO, JCMIIHNGEBA
{
	private ParticleSystem[] BGHEIEEEKJM;

	private bool HCEEIGJOIBL;

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		BGHEIEEEKJM = DNCPDCJEAIG.PECNJHLPLBO.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		HCEEIGJOIBL = false;
		if (BGHEIEEEKJM != null && BGHEIEEEKJM.Length != 0)
		{
			ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
			foreach (ParticleSystem obj in bGHEIEEEKJM)
			{
				obj.Clear();
				obj.Play();
			}
		}
	}

	public void HIIHJLINEFP()
	{
		LAJIBDAFMOA();
		JOOOCPLEODA();
	}

	private void JOOOCPLEODA()
	{
		if (BGHEIEEEKJM == null)
		{
			return;
		}
		bool flag = ANONFFFAHIH.EJCBMNDMHIE;
		if (flag == HCEEIGJOIBL)
		{
			return;
		}
		ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
		foreach (ParticleSystem particleSystem in bGHEIEEEKJM)
		{
			if (!(particleSystem == null))
			{
				if (flag)
				{
					particleSystem.Pause(withChildren: false);
				}
				else
				{
					particleSystem.Play(withChildren: false);
				}
			}
		}
		HCEEIGJOIBL = flag;
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		BGHEIEEEKJM = null;
		HCEEIGJOIBL = false;
		DNCPDCJEAIG.PECNJHLPLBO.transform.position = DNCPDCJEAIG.MAOHHLJACDI.PMMGBBELDGD.PKILCFJLIDB;
		DNCPDCJEAIG.PECNJHLPLBO.transform.rotation = DNCPDCJEAIG.MAOHHLJACDI.PMMGBBELDGD.MBBACMGANGM;
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public void LAJIBDAFMOA()
	{
		DNCPDCJEAIG.PECNJHLPLBO.transform.position = DNCPDCJEAIG.MAOHHLJACDI.PMMGBBELDGD.BMPKMJAHGJB;
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		BGHEIEEEKJM = null;
		HCEEIGJOIBL = false;
	}
}
