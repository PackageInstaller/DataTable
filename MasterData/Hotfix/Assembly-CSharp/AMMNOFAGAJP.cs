using System.Collections.Generic;
using System.Linq;
using AVG3DSystem;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class AMMNOFAGAJP : IMHOCDOPHBO
{
	public bool NFPCBJLKFBL;

	private Scene FJGALJMOGOD;

	public Scene GAIJCGKOOKH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private List<ParticleSystem> LLAOJNKCCMJ = new List<ParticleSystem>();

	private GameObject LKIBLGCHIHI;

	private GameObject IBMGCGGPFLL;

	private RotationConstraint IBCOPGINJLI;

	private Camera KPADMDOFCMJ;

	private GameObject MKNEBOECPAG;

	private SerializedLightProbes MEELODAOFLK;

	public Camera IDIFDAKBCOE => KPADMDOFCMJ;

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		if (KPADMDOFCMJ != null && IBCOPGINJLI != null)
		{
			for (int i = 0; i < IBCOPGINJLI.sourceCount; i++)
			{
				IBCOPGINJLI.RemoveSource(0);
			}
			IBCOPGINJLI.AddSource(new ConstraintSource
			{
				sourceTransform = KPADMDOFCMJ.transform,
				weight = 1f
			});
			IBCOPGINJLI.rotationOffset = IBCOPGINJLI.rotationAtRest;
			IBCOPGINJLI.constraintActive = true;
			IBCOPGINJLI.rotationAxis = Axis.Y;
		}
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		foreach (GameObject item in CPIOEAILMLD)
		{
			item.SetActive(JLDANEKNAAH);
		}
		AVG3DMainSystem.IMEHFOJFKKB.KJKHOEOBEPE(JLDANEKNAAH);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		else
		{
			AVG3DMainSystem.IMEHFOJFKKB.transform.localPosition = Vector3.zero;
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			FJGALJMOGOD = SceneManager.GetActiveScene();
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (KPADMDOFCMJ != null)
		{
			KPADMDOFCMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		foreach (GameObject item in CPIOEAILMLD)
		{
			List<ParticleSystem> list = new List<ParticleSystem>();
			item.GetComponentsInChildren(list);
			LLAOJNKCCMJ.AddRange(list);
			switch (item.name)
			{
			case "_LightSetting":
			{
				LKIBLGCHIHI = item;
				GameObject gameObject = item.transform.Find("main_light_fillface")?.gameObject;
				if (gameObject != null)
				{
					IBCOPGINJLI = gameObject.GGIKAPJFCNL<RotationConstraint>();
					IBCOPGINJLI.constraintActive = false;
				}
				break;
			}
			case "Camera":
				KPADMDOFCMJ = item.GetComponent<Camera>();
				break;
			case "EnvironmentEffect":
				IBMGCGGPFLL = item;
				break;
			case "_ArtNode":
				MKNEBOECPAG = item;
				MEELODAOFLK = MKNEBOECPAG.GetComponent<SerializedLightProbes>();
				if (MEELODAOFLK != null)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			}
		}
	}

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		FAACJNEEKPB.EJEGKPANDLI(6f);
	}
}
