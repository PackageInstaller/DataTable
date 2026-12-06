using System.Collections.Generic;
using System.Linq;
using AVG3DSystem;
using Cinemachine;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class HEPEOCAANDF : IMHOCDOPHBO
{
	public bool NFPCBJLKFBL;

	private bool LPEPPICDCPB;

	private int FKBMLHACCDD;

	private Scene FJGALJMOGOD;

	public Scene GAIJCGKOOKH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private List<ParticleSystem> LLAOJNKCCMJ = new List<ParticleSystem>();

	private GameObject LKIBLGCHIHI;

	private RotationConstraint IBCOPGINJLI;

	private Camera KPADMDOFCMJ;

	private CinemachineBrain MEBGAFPFDFM;

	public Camera IDIFDAKBCOE => KPADMDOFCMJ;

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		foreach (GameObject item in CPIOEAILMLD)
		{
			item.SetActive(JLDANEKNAAH);
		}
	}

	private void EKHJAGBDGON()
	{
		LoggerHelper.Info("mylog: ClearProbes");
		LightmapSettings.lightProbes = null;
	}

	protected override void GDFIIIIBNKO()
	{
		LPEPPICDCPB = false;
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
			string name2 = item.name;
			if (!(name2 == "_LightSetting"))
			{
				if (name2 == "Camera")
				{
					KPADMDOFCMJ = item.GetComponent<Camera>();
					if (KPADMDOFCMJ != null)
					{
						KPADMDOFCMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					MEBGAFPFDFM = item.GetComponent<CinemachineBrain>();
					if (MEBGAFPFDFM != null)
					{
						MEBGAFPFDFM.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
						MEBGAFPFDFM.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
			}
			else
			{
				LKIBLGCHIHI = item;
				GameObject gameObject = item.transform.Find("main_light_fillface")?.gameObject;
				if (gameObject != null)
				{
					IBCOPGINJLI = gameObject.GGIKAPJFCNL<RotationConstraint>();
					IBCOPGINJLI.constraintActive = false;
				}
			}
		}
	}

	private void ILLNADPLLMK()
	{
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

	public void IMLHHDFHLJE()
	{
		AVG3DMainSystem.IMEHFOJFKKB.transform.localPosition = Vector3.zero;
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		ILLNADPLLMK();
		if (KPADMDOFCMJ != null)
		{
			KPADMDOFCMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (KPADMDOFCMJ != null)
		{
			KPADMDOFCMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LLAOJNKCCMJ.Clear();
		if (LPEPPICDCPB)
		{
			LightProbes.tetrahedralizationCompleted -= EKHJAGBDGON;
		}
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			if (!LPEPPICDCPB)
			{
				LightProbes.tetrahedralizationCompleted += EKHJAGBDGON;
				LPEPPICDCPB = true;
			}
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		else
		{
			IMLHHDFHLJE();
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			FJGALJMOGOD = SceneManager.GetActiveScene();
		}
	}
}
