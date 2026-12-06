using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CommonFrameWork;
using DynamicWorld;
using UnityEngine;
using UnityEngine.Serialization;

namespace DarkSpace;

public class DarkGameRoot : GF2MonoBaseComp
{
	[SerializeField]
	private bool OpenDebugQuadTreeView;

	[SerializeField]
	private bool OpenDebugUnitGizmo;

	[SerializeField]
	private bool OpenDzGizmo;

	public static DarkGameRoot Ins;

	[FormerlySerializedAs("CameraNode")]
	public GameObject CameraRoot;

	[FormerlySerializedAs("CoverNode")]
	public GameObject CoverRoot;

	private List<GameObject> OLKBLPIINNM = new List<GameObject>();

	public GameObject PlayerRoot;

	public GameObject MonsterRoot;

	public GameObject DzCarRoot;

	public GameObject EffectRoot;

	public GameObject DecoRoot;

	public GameObject UnitRoot;

	public GameObject OtherRoot;

	public GameObject PhysicsRoot;

	public GameObject DebugGridRoot;

	private GameObject DINDAOHBCBO;

	private GameObject LPFJJOFEPLK;

	public GameObject PostEffectRoot;

	public GameObject DynamicLoadRoot;

	public GameObject CameraPointRoot;

	public GameObject GridControlRoot;

	public GameObject DzObstacleRoot;

	public GameObject[] DzObstacleNodeArr = new GameObject[5];

	private GameObject ALEEFIBCEJB(string LJOKKHADJFE, GameObject NMMILDIJDLE = null)
	{
		if (null == NMMILDIJDLE)
		{
			NMMILDIJDLE = base.gameObject;
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.NHOMFONNAHN(LJOKKHADJFE);
		gameObject.SetActive(value: true);
		OLKBLPIINNM.Add(gameObject);
		gameObject.transform.parent = NMMILDIJDLE.transform;
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	public unsafe void MJIPANABHIM()
	{
		//IL_0003: Expected F8, but got Obj
		try
		{
			/*Error: Unknown opcode: 0xEF*/;
		}
		catch (Exception ex)
		{
			*(double*)(nint)/*Error near IL_0003: Stack underflow*/ = (double)ex;
			/*Error near IL_0003: Not a type handle*/;
		}
	}

	private unsafe GameObject NGNHMPOIACE(string LOFOELMBDBM, GameObject NMMILDIJDLE = null)
	{
		//IL_0009: Invalid comparison between Unknown and F8
		//IL_000c: Invalid comparison between Unknown and I
		if (!((double)/*Error near IL_000b: Stack underflow*/ > 1.8181262828287891E-09))
		{
			if ((nint)/*Error near IL_000e: Stack underflow*/ < (nint)((IntPtr[])/*Error near IL_000c: Stack underflow*/)[/*Error near IL_000c: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xFD*/;
		}
		*(_003F*)(nint)/*Error near IL_0024: Stack underflow*/ = /*Error near IL_0024: Stack underflow*/;
		if (/*Error near IL_0029: Stack underflow*/ != /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void AFGIMAPGLEJ()
	{
		gameObject.name = "DARK_GAME_ROOT";
		gameObject.transform.position = Vector3.zero;
		if (GJGPDDAFGEK.JKLDDACAEPH())
		{
			foreach (Type item in (from type in Assembly.GetExecutingAssembly().GetTypes()
				where type.GetTypeInfo().IsSubclassOf(typeof(DzMonoDebugBase)) && !type.GetTypeInfo().IsAbstract
				select type).ToList())
			{
				GEFOHDNPMNG.LAEHBHBOEEK(item);
			}
		}
		CameraRoot = NGNHMPOIACE("DZ_CameraRoot");
		LPFJJOFEPLK = NGNHMPOIACE("DZ_SceneRoot");
		DINDAOHBCBO = NGNHMPOIACE("DZ_PoolRoot");
		CoverRoot = NGNHMPOIACE("DZ_CoverRoot", LPFJJOFEPLK);
		PlayerRoot = NGNHMPOIACE("DZ_PlayerRoot", LPFJJOFEPLK);
		MonsterRoot = NGNHMPOIACE("DZ_MonsterRoot", LPFJJOFEPLK);
		CameraPointRoot = NGNHMPOIACE("DZ_CameraPoint", LPFJJOFEPLK);
		DzCarRoot = NGNHMPOIACE("DZ_CarRoot", LPFJJOFEPLK);
		EffectRoot = NGNHMPOIACE("DZ_EffectRoot", LPFJJOFEPLK);
		DecoRoot = NGNHMPOIACE("DZ_DecoRoot", LPFJJOFEPLK);
		UnitRoot = NGNHMPOIACE("DZ_UnitRoot", LPFJJOFEPLK);
		OtherRoot = NGNHMPOIACE("DZ_OtherRoot", LPFJJOFEPLK);
		PhysicsRoot = NGNHMPOIACE("DZ_PhysicsRoot", LPFJJOFEPLK);
		DebugGridRoot = NGNHMPOIACE("DZ_DebugGridRoot", LPFJJOFEPLK);
		PostEffectRoot = NGNHMPOIACE("DZ_PostEffectRoot");
		DynamicLoadRoot = NGNHMPOIACE("DZ_DynamicLoadRoot");
		DynamicLoadRoot.AddComponent<DzDynamicLoaderDebug>();
		GridControlRoot = NGNHMPOIACE("DZ_GridControlRoot");
		DzObstacleRoot = PGGMKLEHOGH();
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDzCollisionTest))
		{
			gameObject.AddComponent<DzDebugCollisionTool>();
		}
	}

	public void DGOEOCCBPME()
	{
		if (OLKBLPIINNM != null)
		{
			for (int num = OLKBLPIINNM.Count - 1; num >= 0; num--)
			{
				GameObject bJNGHCLFJAL = OLKBLPIINNM.get_Item(num);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
			}
			OLKBLPIINNM.Clear();
		}
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
	}

	public static DarkGameRoot AKCFOOCEAOC()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = GameRoot.Instance.transform;
		DarkGameRoot darkGameRoot = gameObject.AddComponent<DarkGameRoot>();
		darkGameRoot.AFGIMAPGLEJ();
		return darkGameRoot;
	}

	private void Awake()
	{
		Ins = this;
	}

	public GameObject PGGMKLEHOGH()
	{
		GameObject gameObject = NGNHMPOIACE("ObstacleNode");
		gameObject.layer = 0;
		for (int i = 0; i < DzObstacleNodeArr.Length; i++)
		{
			DzObstacleNodeArr[i] = NGNHMPOIACE($"ObstacleNodeLayer{i}", gameObject);
			DzObstacleNodeArr[i].layer = i + 1;
		}
		return gameObject;
	}
}
