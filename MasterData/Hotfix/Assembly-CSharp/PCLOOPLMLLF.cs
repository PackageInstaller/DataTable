using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using UnityEngine;

public class PCLOOPLMLLF : IMHOCDOPHBO
{
	private PLDJEJPNAMB DBENFBOJNLA;

	private JMONJFCHFJH JMKCFNAADPL;

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		Singleton<KOOODOBOGBA>.Instance.KBAGILGNMEG(KGLHBNLBMMA);
		DBENFBOJNLA.FCHGPGONDMM(KGLHBNLBMMA, PLDJEJPNAMB.KEFDPJLHFCE.DarkZoneTeam);
		PLDJEJPNAMB dBENFBOJNLA = DBENFBOJNLA;
		if (dBENFBOJNLA == null)
		{
			return;
		}
		_ = dBENFBOJNLA.GAIJCGKOOKH;
		if (1 == 0)
		{
			return;
		}
		GameObject[] rootGameObjects = DBENFBOJNLA.GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name = gameObject.name;
			if (!(name == "_ArtNode"))
			{
				if (!(name == "_LightSetting"))
				{
					continue;
				}
				if (KGLHBNLBMMA)
				{
					Light[] componentsInChildren = gameObject.GetComponentsInChildren<Light>();
					foreach (Light light in componentsInChildren)
					{
						if (light.name == "main_light" && DarkZoneTeamCameraCtrl.IMEHFOJFKKB != null)
						{
							DarkZoneTeamCameraCtrl.IMEHFOJFKKB.KAIDPLLIMEO(light);
							break;
						}
					}
				}
				GameObject gameObject2 = gameObject.transform.Find("Rotate_Light/lgt_zhuangbeishi").gameObject;
				GameObject gameObject3 = gameObject.transform.Find("Rotate_Light/lgt_anquanbiandui_bunengshan").gameObject;
				gameObject2?.SetActive(!KGLHBNLBMMA);
				gameObject3?.SetActive(KGLHBNLBMMA);
			}
			else if (KGLHBNLBMMA)
			{
				SerializedLightProbes component = gameObject.GetComponent<SerializedLightProbes>();
				if (component != null)
				{
					component.BBEBLHDCPCN(IMHJBDDPHGM);
				}
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		DBENFBOJNLA = null;
		JMKCFNAADPL = null;
	}

	[CompilerGenerated]
	private void OOKLEAKDIKA(IMHOCDOPHBO NKLOIHCAJOG)
	{
		DBENFBOJNLA = NKLOIHCAJOG as PLDJEJPNAMB;
	}

	public PCLOOPLMLLF()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override int CNPBKPOBKKB()
	{
		if (DBENFBOJNLA != null)
		{
			return 100;
		}
		if (JMKCFNAADPL == null)
		{
			JMKCFNAADPL = Singleton<FBMILMFLJFI>.Instance.CEMCBGGMMJK((IMHOCDOPHBO NKLOIHCAJOG) =>
			{
				DBENFBOJNLA = NKLOIHCAJOG as PLDJEJPNAMB;
			});
			if (JMKCFNAADPL == null)
			{
				return 100;
			}
		}
		return 0;
	}
}
