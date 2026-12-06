using UnityEngine;

namespace GF.DarKov.StoryRange;

internal sealed class DarKovStoryRangeWatchdog : MonoBehaviour
{
	private static DarKovStoryRangeWatchdog HIBKCGELMJI;

	private readonly GPOEIGMBKID JGLCHGFPNHL = new GPOEIGMBKID();

	private float GEKOFJOCLAK;

	private float EBJMMOAKPMA;

	public static void NGHCOKBEAEJ()
	{
		if (!(HIBKCGELMJI != null))
		{
			GameObject gameObject = new GameObject("DarKovStoryRangeWatchdog");
			Object.DontDestroyOnLoad(gameObject);
			HIBKCGELMJI = gameObject.AddComponent<DarKovStoryRangeWatchdog>();
		}
	}

	private void OnDestroy()
	{
		if (HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
		MFEEOGCJDIG.DKLPJMNLBPA.KGMHJINBNED();
	}

	private void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		OIAIBIKPDDB oIAIBIKPDDB = MFEEOGCJDIG.DKLPJMNLBPA;
		JPDHHAOFAON jPDHHAOFAON = JPDHHAOFAON.IMEHFOJFKKB;
		EBJMMOAKPMA += unscaledDeltaTime;
		if (EBJMMOAKPMA >= 0.5f)
		{
			EBJMMOAKPMA = 0f;
			MFEEOGCJDIG.MEEDOPHFFIA();
		}
		oIAIBIKPDDB.OKLKJLAPMGP(unscaledDeltaTime);
		if (oIAIBIKPDDB.CPHCKPEJOIO)
		{
			if (JGLCHGFPNHL.EHGMILFHLOA(unscaledDeltaTime, 0f) != IBGFNPCIFKD.None)
			{
				JGLCHGFPNHL.GGMBBFPLMHH();
				ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] escape hatch fired");
				jPDHHAOFAON.CMDIPCEEPHO("escape", NHKNMOJMJPP: true);
			}
		}
		else
		{
			JGLCHGFPNHL.GGMBBFPLMHH();
		}
		if (jPDHHAOFAON.BFNMHCFDELN == GJMNFNGJOEL.Suspended)
		{
			GEKOFJOCLAK += unscaledDeltaTime;
			if (GEKOFJOCLAK > 20f)
			{
				GEKOFJOCLAK = 0f;
				jPDHHAOFAON.CMDIPCEEPHO("suspend_timeout", NHKNMOJMJPP: true);
			}
		}
		else
		{
			GEKOFJOCLAK = 0f;
			if (oIAIBIKPDDB.CPHCKPEJOIO && oIAIBIKPDDB.IIIFKOINCEF > jPDHHAOFAON.PNIIECCGHEC)
			{
				jPDHHAOFAON.CMDIPCEEPHO("hard_timeout", NHKNMOJMJPP: true);
			}
		}
		oIAIBIKPDDB.DOCBLJPFFLF();
	}
}
