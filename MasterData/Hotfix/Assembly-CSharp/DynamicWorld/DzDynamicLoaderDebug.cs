using DarkSpace;
using UnityEngine;

namespace DynamicWorld;

public class DzDynamicLoaderDebug : GF2MonoBaseComp
{
	public DONDJJNFADF debugMode;

	private FOJMJHEBEHE FMCEJHBLNFB;

	public uint debugLevel;

	public uint structId;

	public string[] testSubSceneDataPathArr;

	public Vector3[] testSubSceneDataStartPosArr;

	public Vector2Int[] testSubSceneDataStartGridIdArr;

	public bool useCameraRaycastPosition;

	[HideInInspector]
	public bool needResSysUpdate;

	[HideInInspector]
	public bool testLoading;

	public static DzDynamicLoaderDebug _ins;

	public bool overrideCullingDistance;

	public float cullingDistance = 30f;

	public bool overrideSceneObjectLoadingDistance;

	public float fov = 40f;

	public float error = 1.1f;

	public bool overrideSceneObjectCacheTime;

	public float sceneObjectCacheTime;

	public GameObject battleFieldGround;

	public float battleFieldMinObjectSize = 6f;

	public Vector3 forceMovePoint;

	public HHGIGFIEDNI GJABKNBJEJK
	{
		get
		{
			if (!testLoading)
			{
				return DMAIBPDOCDD.BCGHGKINAJC;
			}
			return FMCEJHBLNFB;
		}
	}

	private void Awake()
	{
		_ins = this;
	}

	private void OnDrawGizmos()
	{
		DONDJJNFADF dONDJJNFADF = debugMode;
		if (dONDJJNFADF == DONDJJNFADF.Chunk)
		{
			GJABKNBJEJK?.LIAKFMBLCDK();
		}
	}

	private void OnDestroy()
	{
		_ins = null;
	}

	public void OOLBIAABHLE()
	{
	}

	private void Update()
	{
	}

	public void KCPJIFKFMGE()
	{
		GJABKNBJEJK?.KCPJIFKFMGE();
	}

	public void MJJOFPBCMKJ()
	{
		GJABKNBJEJK?.EMCOJAIEDJE(forceMovePoint);
	}

	public void JMFMDKAKCKL(DZDynamicSceneProfilerData FODKCGBBLKG)
	{
	}

	private void Start()
	{
	}

	public void ILIFGLNPOJF(int KIMNLOAJIHN, int KEJMEPJOBPI, int ABFOOPEPHEK, int CADFJPPOGDI, float NDMLCAEHJAE, float EHLLOCEEEDA, string FKJAIBBLNCA, DzDynamicProfilerMapData KGKDMPAAENL, bool PKJDJGOFAAD = false)
	{
	}

	public void JGHIKIBDKHL()
	{
	}

	public void PEFFIGJFCOC()
	{
	}

	private void OnDisable()
	{
	}
}
