using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class JALPLGNPMME : IMHOCDOPHBO
{
	private int FKBMLHACCDD;

	private Scene FJGALJMOGOD;

	public Scene GAIJCGKOOKH;

	private Volume MJOAENIOJFG;

	private DepthOfField NMDLEDMEEMD;

	public DepthOfField CNJOFLLGABE
	{
		get
		{
			if (NMDLEDMEEMD == null)
			{
				if (MJOAENIOJFG == null)
				{
					GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
					foreach (GameObject gameObject in rootGameObjects)
					{
						if (gameObject.name == "_LightSetting")
						{
							MJOAENIOJFG = gameObject.transform.Find("_PostEffect").GetComponent<Volume>();
							break;
						}
					}
				}
				VolumeProfile profile = MJOAENIOJFG.profile;
				if (!profile.TryGet<DepthOfField>(out NMDLEDMEEMD))
				{
					NMDLEDMEEMD = profile.Add<DepthOfField>();
				}
			}
			return NMDLEDMEEMD;
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		GNHCHMBLKJA();
	}

	private void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xF7*/;
	}

	public JALPLGNPMME()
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

	private void GNHCHMBLKJA()
	{
		if (CNJOFLLGABE != null)
		{
			CNJOFLLGABE.active = true;
			CNJOFLLGABE.mode.value = DepthOfFieldMode.Bokeh;
			CNJOFLLGABE.focusDistance.value = 1.1f;
			CNJOFLLGABE.focalLength.value = 110f;
			CNJOFLLGABE.aperture.value = 32f;
		}
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			rootGameObjects[i].KJKHOEOBEPE(KGLHBNLBMMA);
		}
	}
}
