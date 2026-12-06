using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;

public class RuntimeCharacterTimelineTestOriginGizmo : MonoBehaviour
{
	private const string DODMFKKEDMF = "Friend";

	public const float MinScale = 0.18f;

	public const float MaxScale = 3f;

	private const float KHLPKIENHNB = 0.09f;

	private const float LLNKKFCEMCA = 0.02f;

	private MeshFilter EPMKIKHOFED;

	private MeshRenderer MFKFOFGANOO;

	private Mesh GFODHDLNLKL;

	private Material JFHODMIFPNM;

	private int DFLMGNDCGMC = -1;

	private float OHCLPPIHFBE = 1f;

	public float GEGIMODDGBI => 0.62f * OHCLPPIHFBE;

	public void FPJAMOLLBHO(int AINAKKLMPEA)
	{
		if (DFLMGNDCGMC != AINAKKLMPEA)
		{
			DFLMGNDCGMC = AINAKKLMPEA;
			FDCHEKJPFDJ();
		}
	}

	private void FDCHEKJPFDJ()
	{
		if (!(EPMKIKHOFED == null) && !(JFHODMIFPNM == null))
		{
			EEPECMOFBOG();
			GFODHDLNLKL = EIOCMKCIHCD.LCDPGLOIAGK(DFLMGNDCGMC);
			EPMKIKHOFED.sharedMesh = GFODHDLNLKL;
		}
	}

	private void EEPECMOFBOG()
	{
		if (EPMKIKHOFED != null)
		{
			EPMKIKHOFED.sharedMesh = null;
		}
		if (GFODHDLNLKL != null)
		{
			Object.Destroy(GFODHDLNLKL);
			GFODHDLNLKL = null;
		}
	}

	private void OnDestroy()
	{
		EEPECMOFBOG();
		if (JFHODMIFPNM != null)
		{
			Object.Destroy(JFHODMIFPNM);
			JFHODMIFPNM = null;
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (MFKFOFGANOO != null)
		{
			MFKFOFGANOO.enabled = KGLHBNLBMMA;
		}
	}

	public void BIJDNGKHKAP(Vector3 BFJLIJLCNDM, float OGMJCCHPFJE)
	{
		NMJBENFMHEF(OGMJCCHPFJE * 0.09f);
		transform.position = BFJLIJLCNDM + Vector3.up * (0.02f * OHCLPPIHFBE);
		transform.rotation = Quaternion.identity;
	}

	private void LPGHBBNLIFA()
	{
		EPMKIKHOFED = gameObject.AddComponent<MeshFilter>();
		MFKFOFGANOO = gameObject.AddComponent<MeshRenderer>();
		MFKFOFGANOO.shadowCastingMode = ShadowCastingMode.Off;
		MFKFOFGANOO.receiveShadows = false;
		MFKFOFGANOO.lightProbeUsage = LightProbeUsage.Off;
		MFKFOFGANOO.reflectionProbeUsage = ReflectionProbeUsage.Off;
		JFHODMIFPNM = LKNELOGNMDI();
		if (JFHODMIFPNM == null)
		{
			LoggerHelper.Error("[OriginGizmo] 找不到可用的 unlit shader，锚点不渲染");
			return;
		}
		MFKFOFGANOO.sharedMaterial = JFHODMIFPNM;
		FDCHEKJPFDJ();
	}

	private void NMJBENFMHEF(float NLEPJEHDPIN)
	{
		NLEPJEHDPIN = Mathf.Clamp(NLEPJEHDPIN, 0.18f, 3f);
		if (!Mathf.Approximately(NLEPJEHDPIN, OHCLPPIHFBE))
		{
			OHCLPPIHFBE = NLEPJEHDPIN;
			transform.localScale = Vector3.one * OHCLPPIHFBE;
		}
	}

	private static Material LKNELOGNMDI()
	{
		Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("Legacy Shaders/Particles/Alpha Blended") ?? Shader.Find("Hidden/Internal-Colored");
		if (shader == null)
		{
			return null;
		}
		Material material = new Material(shader);
		material.name = "CharacterTestOriginGizmo";
		material.hideFlags = HideFlags.DontSave;
		material.color = Color.white;
		material.renderQueue = 3000;
		material.SetInt("_ZWrite", 0);
		material.SetInt("_Cull", 0);
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 10);
		return material;
	}

	public static RuntimeCharacterTimelineTestOriginGizmo CPHAJOBJLKL(Transform NMMILDIJDLE, string IDCDGIOHPGO)
	{
		GameObject gameObject = new GameObject(IDCDGIOHPGO);
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		int num = LayerMask.NameToLayer("Friend");
		if (num >= 0)
		{
			gameObject.layer = num;
		}
		else
		{
			LoggerHelper.Error("[OriginGizmo] 找不到 Friend 层，锚点可能不在相机 cullingMask 里");
		}
		RuntimeCharacterTimelineTestOriginGizmo runtimeCharacterTimelineTestOriginGizmo = gameObject.AddComponent<RuntimeCharacterTimelineTestOriginGizmo>();
		runtimeCharacterTimelineTestOriginGizmo.LPGHBBNLIFA();
		return runtimeCharacterTimelineTestOriginGizmo;
	}
}
