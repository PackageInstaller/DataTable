using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class TestSupportTeam : MonoBehaviour
{
	public GameObject EffectPrefab;

	public GameObject RawImageGo;

	private RenderTexture DBPNHBODPND;

	private GameObject OLEFABFLEMC;

	public TestSupportTeam()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
	}

	private void Start()
	{
	}

	public void FKIHBPCMGCH()
	{
		if (EffectPrefab == null)
		{
			LoggerHelper.Error("Effect Prefab不能为空!!!!");
			return;
		}
		if (OLEFABFLEMC != null)
		{
			Object.DestroyImmediate(OLEFABFLEMC);
		}
		OLEFABFLEMC = Object.Instantiate(EffectPrefab);
		Camera componentInChildren = OLEFABFLEMC.GetComponentInChildren<Camera>();
		if (componentInChildren == null)
		{
			return;
		}
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (camera == null)
		{
			LoggerHelper.Error("场景中缺少主相机!!!!");
			return;
		}
		Transform transform = camera.transform;
		OLEFABFLEMC.transform.position = transform.position + transform.up * 2000f;
		if (DBPNHBODPND != null)
		{
			DBPNHBODPND.Release();
			DBPNHBODPND = null;
		}
		float num = Singleton<MBHDLHCPHHN>.Instance.COIDGLLAMHB();
		Vector2Int vector2Int = new Vector2Int((int)((float)camera.pixelWidth * num), (int)((float)camera.pixelHeight * num));
		DBPNHBODPND = new RenderTexture(vector2Int.x, vector2Int.y, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
		componentInChildren.targetTexture = DBPNHBODPND;
		if (RawImageGo == null)
		{
			LoggerHelper.Error("缺少RawImage组件!!!!");
			return;
		}
		RawImage rawImage = RawImageGo.GetComponentInChildren<RawImage>();
		if (rawImage == null)
		{
			rawImage = RawImageGo.AddComponent<RawImage>();
		}
		rawImage.texture = DBPNHBODPND;
	}
}
