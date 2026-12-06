using System.Runtime.CompilerServices;
using UnityEngine;

public class NCCLPIIAMKC
{
	private float PEPODAPELDF;

	private float OLNBJOGJCPO;

	[CompilerGenerated]
	private bool JAGFMONINCN__BackingField;

	public float JNMBCMFDCOD => PEPODAPELDF;

	public bool PKDGPAJBEAC
	{
		[CompilerGenerated]
		get
		{
			return JAGFMONINCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAGFMONINCN__BackingField = value;
		}
	}

	public void OKLKJLAPMGP(float FFABEPFMOEI = 1f)
	{
		if (PKDGPAJBEAC)
		{
			PEPODAPELDF += Time.deltaTime * FFABEPFMOEI;
		}
	}

	public void OFCHJEBIIKP()
	{
		PKDGPAJBEAC = false;
	}

	public NCCLPIIAMKC(float INPHPHODBMF)
	{
		OLNBJOGJCPO = INPHPHODBMF;
	}

	public void NFKMBHPMAGL()
	{
		PEPODAPELDF = 0f;
		PKDGPAJBEAC = true;
	}

	public bool ECOLHPDDCMJ()
	{
		return PEPODAPELDF > OLNBJOGJCPO;
	}
}
