using System.Collections.Generic;
using GPUGrass;
using UnityEngine;

public class GrassRendererForSLG : MonoBehaviour
{
	[JDIMOFDFJIA]
	public float sphereRadius = 1.275f;

	private GrassInstanceRenderingSystemMono AHPGBNDCAEA;

	[Header("草地设置")]
	public List<GrassDistribution> grassDistributions;

	private bool ENLNAOCKCAL;

	private void Start()
	{
	}

	private void OnEnable()
	{
		JIGFEFMMCMJ.IMEHFOJFKKB.PIGEEBOOFGM = true;
	}

	private void Update()
	{
		if (!ENLNAOCKCAL && !(Camera.main == null) && grassDistributions != null)
		{
			BOMLEFDCPNC();
			InteractiveGrassCamera componentInChildren = GetComponentInChildren<InteractiveGrassCamera>();
			if (componentInChildren != null)
			{
				componentInChildren.NMBHDNFJGPC(DOPNDNCHIAB: true);
			}
			ENLNAOCKCAL = true;
		}
	}

	private void BOMLEFDCPNC()
	{
		if (AHPGBNDCAEA == null)
		{
			AHPGBNDCAEA = gameObject.AddComponent<GrassInstanceRenderingSystemMono>();
			int index = 0;
			if (grassDistributions.Count >= 2)
			{
				_ = grassDistributions.Count / 2;
				index = ((MBHDLHCPHHN.EOMACILKPHN() >= MBHDLHCPHHN.HMKGEBEPHCC.Low) ? 1 : 0);
			}
			AHPGBNDCAEA.grassDistribution = grassDistributions.get_Item(index);
			JIGFEFMMCMJ.IMEHFOJFKKB.ABHEFDADAMO = AHPGBNDCAEA.grassRenderMode;
			JIGFEFMMCMJ.IMEHFOJFKKB.PANICNLFIIM = AHPGBNDCAEA.grassDistribution;
			JIGFEFMMCMJ.IMEHFOJFKKB.GLFPGEIDAMP = AHPGBNDCAEA.lodDistanceBands;
			JIGFEFMMCMJ.IMEHFOJFKKB.APJJLPGFMAG = AHPGBNDCAEA.lodStrippingEnabled;
			JIGFEFMMCMJ.IMEHFOJFKKB.BPGFADAPGJD = AHPGBNDCAEA.debugEnabled;
			JIGFEFMMCMJ.IMEHFOJFKKB.CHAHDINNPII = AHPGBNDCAEA.debugMode;
			JIGFEFMMCMJ.IMEHFOJFKKB.NKNEIOMHCII(Camera.main);
		}
	}
}
