using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class IMHLGEGFGFM : IMHOCDOPHBO
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene DGOGKDLGEAM__BackingField;

	private int FKBMLHACCDD;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private GameObject HABHLEHIKIP;

	private Volume BIKMGPEBBDI;

	public Transform AGHMBEOFCDD;

	public Transform MFOLBDJJHLG;

	public Transform IDIFDAKBCOE;

	public Transform OGIAGNOJHAO;

	public PolygonCollider2D FCENGDMBEMG;

	public CinemachineVirtualCamera FOKGLOKJCJL;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public Scene BOKHHIDNPGM
	{
		[CompilerGenerated]
		get
		{
			return DGOGKDLGEAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DGOGKDLGEAM__BackingField = value;
		}
	}

	private void LKBIJJBKMIJ(bool KGLHBNLBMMA)
	{
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		FCHGPGONDMM(KGLHBNLBMMA: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootMainPanel);
	}

	protected override void LKOLLIOIEBI()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = /*Error near IL_0002: Stack underflow*/>> 3;
		/*Error near IL_0002: Invalid metadata token*/;
	}

	public Camera LCBHNOMFEFC()
	{
		/*Error: Read out of bounds.*/;
	}

	public new void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				SceneManager.SetActiveScene(BOKHHIDNPGM);
			}
			return;
		}
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(BOKHHIDNPGM);
		}
		GameObject[] rootGameObjects = BOKHHIDNPGM.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(KGLHBNLBMMA);
			}
		}
		if (KGLHBNLBMMA)
		{
			EAFKOLJEMLL();
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		LKBIJJBKMIJ(KGLHBNLBMMA);
	}

	public void BKLHEOFBNPP<T>(Volume NGIIIJKBPKB, out T AAKDAINNPBB, bool ECACABAAFDJ) where T : VolumeComponent
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Not a type handle*/;
	}

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		if (BIKMGPEBBDI != null)
		{
			TemporalAntiAliasing AAKDAINNPBB = null;
			BKLHEOFBNPP<TemporalAntiAliasing>(BIKMGPEBBDI, out AAKDAINNPBB, ECACABAAFDJ: false);
		}
	}

	public void MCLMNGHLJPE()
	{
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		Singleton<IAEHKHOJJGL>.Instance.GCOIBHGFMOC();
	}

	protected override void GDFIIIIBNKO()
	{
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		BOKHHIDNPGM = SceneManager.GetSceneByName(name);
		BOKHHIDNPGM.GetRootGameObjects(CPIOEAILMLD);
		SceneManager.SetActiveScene(BOKHHIDNPGM);
		foreach (GameObject item in CPIOEAILMLD)
		{
			switch (item.name)
			{
			case "_PostEffect":
				HABHLEHIKIP = item;
				BIKMGPEBBDI = HABHLEHIKIP.GetComponent<Volume>();
				break;
			case "SpawnPoint":
				AGHMBEOFCDD = item.transform;
				break;
			case "CM vcam1":
				MFOLBDJJHLG = item.transform;
				FOKGLOKJCJL = MFOLBDJJHLG.GetComponent<CinemachineVirtualCamera>();
				break;
			case "Camera":
				IDIFDAKBCOE = item.transform;
				break;
			case "CameraEdge":
				OGIAGNOJHAO = item.transform;
				FCENGDMBEMG = OGIAGNOJHAO.GetComponent<PolygonCollider2D>();
				break;
			}
		}
		NFPCBJLKFBL = true;
		FCHGPGONDMM(KGLHBNLBMMA: false);
	}

	private void DGOLABEHNAL()
	{
		Singleton<IAEHKHOJJGL>.Instance.MPCNKJNKGOL(this);
	}

	public override int CNPBKPOBKKB()
	{
		switch (FKBMLHACCDD)
		{
		case 0:
			DGOLABEHNAL();
			FKBMLHACCDD++;
			return 30;
		case 1:
			FKBMLHACCDD++;
			return 50;
		case 2:
			return 100;
		default:
			FKBMLHACCDD = 0;
			return base.CNPBKPOBKKB();
		}
	}
}
