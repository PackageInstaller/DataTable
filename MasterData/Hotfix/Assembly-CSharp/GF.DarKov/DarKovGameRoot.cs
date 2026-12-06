using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using DynamicWorld;
using GF.DarKov.Aoi;
using GF.DarKov.FogOfWar.SDF;
using UnityEngine;
using UnityEngine.Serialization;

namespace GF.DarKov;

public class DarKovGameRoot : GF2MonoBaseComp
{
	public static DarKovGameRoot Ins;

	[FormerlySerializedAs("CameraNode")]
	public GameObject CameraRoot;

	[FormerlySerializedAs("CoverNode")]
	public GameObject CoverRoot;

	private List<GameObject> OLKBLPIINNM = new List<GameObject>();

	public GameObject PlayerRoot;

	public GameObject MonsterRoot;

	public GameObject EffectRoot;

	public GameObject DecoRoot;

	public GameObject UnitRoot;

	public GameObject OtherRoot;

	public GameObject CutSceneRoot;

	public GameObject GuideRoot;

	public GameObject PhysicsRoot;

	public GameObject BulletRoot;

	public GameObject PoolRoot;

	private GameObject LPFJJOFEPLK;

	public GameObject PostEffectRoot;

	public GameObject DynamicLoadRoot;

	public GameObject CameraPointRoot;

	public GameObject GridControlRoot;

	public GameObject DzObstacleRoot;

	public GameObject[] DzObstacleNodeArr = new GameObject[5];

	public GameObject FogOfWarRoot;

	[CompilerGenerated]
	private VisionOcclusionSystem KKJJNDKHCDG__BackingField;

	public VisionOcclusionSystem BMMANCCCJNC
	{
		[CompilerGenerated]
		get
		{
			return KKJJNDKHCDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKJJNDKHCDG__BackingField = value;
		}
	}

	public static VisionOcclusionSystem BKDBFEPLCEA
	{
		get
		{
			if (!(Ins != null))
			{
				return null;
			}
			return Ins.BMMANCCCJNC;
		}
	}

	public static Transform JEOOEMICLIC
	{
		get
		{
			if (!(Ins != null) || !(Ins.GuideRoot != null))
			{
				return null;
			}
			return Ins.GuideRoot.transform;
		}
	}

	private void Update()
	{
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

	public void AFGIMAPGLEJ()
	{
		gameObject.name = "DK_GAME_ROOT";
		gameObject.transform.position = Vector3.zero;
		CameraRoot = NGNHMPOIACE("DK_CameraRoot");
		LPFJJOFEPLK = NGNHMPOIACE("DK_SceneRoot");
		PoolRoot = NGNHMPOIACE("DK_PoolRoot");
		CoverRoot = NGNHMPOIACE("DK_CoverRoot", LPFJJOFEPLK);
		PlayerRoot = NGNHMPOIACE("DK_PlayerRoot", LPFJJOFEPLK);
		MonsterRoot = NGNHMPOIACE("DK_MonsterRoot", LPFJJOFEPLK);
		CameraPointRoot = NGNHMPOIACE("DK_CameraPoint", LPFJJOFEPLK);
		EffectRoot = NGNHMPOIACE("DK_EffectRoot", LPFJJOFEPLK);
		DecoRoot = NGNHMPOIACE("DK_DecoRoot", LPFJJOFEPLK);
		UnitRoot = NGNHMPOIACE("DK_UnitRoot", LPFJJOFEPLK);
		OtherRoot = NGNHMPOIACE("DK_OtherRoot", LPFJJOFEPLK);
		CutSceneRoot = NGNHMPOIACE("DK_CutScene", LPFJJOFEPLK);
		GuideRoot = NGNHMPOIACE("DK_GuideRoot", LPFJJOFEPLK);
		PhysicsRoot = NGNHMPOIACE("DK_PhysicsRoot", LPFJJOFEPLK);
		BulletRoot = NGNHMPOIACE("DK_BulletRoot", LPFJJOFEPLK);
		PostEffectRoot = NGNHMPOIACE("DK_PostEffectRoot");
		DynamicLoadRoot = NGNHMPOIACE("DK_DynamicLoadRoot");
		DynamicLoadRoot.AddComponent<DzDynamicLoaderDebug>();
		DynamicLoadRoot.AddComponent<DarKovAoiRuntimeConfig>();
		GridControlRoot = NGNHMPOIACE("DK_GridControlRoot");
		FogOfWarRoot = NGNHMPOIACE("DK_FogOfWar");
		BMMANCCCJNC = FogOfWarRoot.AddComponent<VisionOcclusionSystem>();
		DzObstacleRoot = PGGMKLEHOGH();
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDzCollisionTest))
		{
			gameObject.AddComponent<DzDebugCollisionTool>();
		}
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

	public static void JDKMBMFHNON()
	{
		if (GJGPDDAFGEK.JKLDDACAEPH())
		{
			GEFOHDNPMNG.IIHLCBECANG();
		}
	}

	private void Awake()
	{
		Ins = this;
	}

	public static DarKovGameRoot HOEEPKCNHPM()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = GameRoot.Instance.transform;
		DarKovGameRoot darKovGameRoot = gameObject.AddComponent<DarKovGameRoot>();
		darKovGameRoot.AFGIMAPGLEJ();
		FLDBNINEKMI();
		return darKovGameRoot;
	}

	public static bool NCKFCHONFCG(out VisionOcclusionSystem HLIPHBIPNJE)
	{
		HLIPHBIPNJE = BKDBFEPLCEA;
		return HLIPHBIPNJE != null;
	}

	public static void FLDBNINEKMI()
	{
		if (!GJGPDDAFGEK.JKLDDACAEPH())
		{
			return;
		}
		foreach (Type item in (from type in Assembly.GetExecutingAssembly().GetTypes()
			where type.GetTypeInfo().IsSubclassOf(typeof(DarKovMonoDebugBase)) && !type.GetTypeInfo().IsAbstract
			select type).ToList())
		{
			GEFOHDNPMNG.LAEHBHBOEEK(item);
		}
	}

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
}
