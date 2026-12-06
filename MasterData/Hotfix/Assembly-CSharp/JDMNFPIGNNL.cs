using UnityEngine;

public class JDMNFPIGNNL : MJLPOGDIEBD
{
	private Quaternion GPPBLDHINHC;

	private readonly NOIBENINIII DNCPDCJEAIG;

	public JDMNFPIGNNL(NOIBENINIII AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
	}

	public void GCOIBHGFMOC()
	{
		GPPBLDHINHC = Quaternion.identity;
	}

	public void DBDNEPDHODI(float PHLIBECGKMO)
	{
		if (DNCPDCJEAIG.MNBPAODDDJG.LFFLNGGDAKH(GEGICPNHHCL.Rotation))
		{
			GPPBLDHINHC = DNCPDCJEAIG.DIMLPEDMIBI.KEKHHLLMHOM?.EJODCFMEPPN() ?? Quaternion.identity;
		}
		else
		{
			GPPBLDHINHC = Quaternion.identity;
		}
		if (AICEOEIEJAE())
		{
			GDEDGEKFCLJ();
		}
	}

	private bool AICEOEIEJAE()
	{
		return GPPBLDHINHC != Quaternion.identity;
	}

	private bool GDEDGEKFCLJ()
	{
		Transform transform = DNCPDCJEAIG.DIMLPEDMIBI.FMFKPIGFEJD;
		transform.rotation = GPPBLDHINHC * transform.rotation;
		float y = transform.rotation.eulerAngles.y;
		DNCPDCJEAIG.COAJIAIFHLN.JANPNHLNOEB(y, IDPCGPNFNAE.Client);
		return true;
	}
}
