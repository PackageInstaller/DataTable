using System.Collections.Generic;
using System.Linq;
using AVG3DSystem;
using CommonFrameWork;
using DefaultNamespace;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class OCGMHJNOILF : IMHOCDOPHBO
{
	public bool NFPCBJLKFBL;

	private int FKBMLHACCDD;

	private Scene FJGALJMOGOD;

	public Scene GAIJCGKOOKH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private List<ParticleSystem> LLAOJNKCCMJ = new List<ParticleSystem>();

	private GameObject LKIBLGCHIHI;

	private GameObject IBMGCGGPFLL;

	private RotationConstraint IBCOPGINJLI;

	private Camera KPADMDOFCMJ;

	private SerializedLightProbes MEELODAOFLK;

	private GameObject MKNEBOECPAG;

	public void IMLHHDFHLJE()
	{
		AVG3DMainSystem.IMEHFOJFKKB.transform.localPosition = Vector3.zero;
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
		PHADFPEMOBP();
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DPause, HONNCAFJBKL);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DResume, BJCBOFLOHHM);
	}

	private void GNPHPEELAOF()
	{
		MEFPBKDAJMD.GNPHPEELAOF(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AGCBHDIAJLG);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (KPADMDOFCMJ != null)
		{
			KPADMDOFCMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LLAOJNKCCMJ.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DPause, HONNCAFJBKL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DResume, BJCBOFLOHHM);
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

	private void PHADFPEMOBP()
	{
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AGCBHDIAJLG);
		foreach (string item in dataById.LOIKIKCNOIP)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DBMFNBPIJNA(item);
			if (gameObject != null && IBMGCGGPFLL != null)
			{
				gameObject.transform.parent = IBMGCGGPFLL.transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
			}
		}
		foreach (string item2 in dataById.AMGKGHLMOOH)
		{
			GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.ECEIEJGCGOD(item2);
			if (gameObject2 != null && IBMGCGGPFLL != null)
			{
				gameObject2.transform.parent = IBMGCGGPFLL.transform;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localRotation = Quaternion.identity;
			}
		}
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
			IMLHHDFHLJE();
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			FJGALJMOGOD = SceneManager.GetActiveScene();
		}
	}

	public void BJCBOFLOHHM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		for (int i = 0; i < LLAOJNKCCMJ.Count; i++)
		{
			if (!LLAOJNKCCMJ.get_Item(i).isPlaying)
			{
				LLAOJNKCCMJ.get_Item(i).Play(withChildren: true);
			}
		}
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		ILLNADPLLMK();
		GNPHPEELAOF();
	}

	public void HONNCAFJBKL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		for (int i = 0; i < LLAOJNKCCMJ.Count; i++)
		{
			ParticleSystem particleSystem = LLAOJNKCCMJ.get_Item(i);
			if (particleSystem.isPlaying)
			{
				particleSystem.Pause(withChildren: true);
			}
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

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PHDPCLGKBEA == 2)
		{
			FAACJNEEKPB.EJEGKPANDLI(15f);
		}
	}
}
