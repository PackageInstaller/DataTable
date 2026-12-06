using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FogOfWarRenderer;

public class FOWRenderer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class IDEMDMGNFPL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FOWRenderer _003C_003E4__this;

		public bool fadeIn;

		public float time;

		private float _003Cprogress_003E5__2;

		private Color _003Cfrom_003E5__3;

		private Color _003Cto_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public IDEMDMGNFPL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			FOWRenderer fOWRenderer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				fOWRenderer.IPEDBJIMKKN = true;
				fOWRenderer.renderSceneFogOfWar = true;
				_003Cprogress_003E5__2 = 0f;
				_003Cfrom_003E5__3 = fOWRenderer.fogColor;
				_003Cto_003E5__4 = (fadeIn ? fOWRenderer.FLAAGGBDHNJ : new Color(fOWRenderer.fogColor.r, fOWRenderer.fogColor.g, fOWRenderer.fogColor.b, 0f));
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Cprogress_003E5__2 < 1f)
			{
				_003Cprogress_003E5__2 += Time.deltaTime * time;
				fOWRenderer.fogColor = Color.Lerp(_003Cfrom_003E5__3, _003Cto_003E5__4, _003Cprogress_003E5__2);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			fOWRenderer.renderSceneFogOfWar = fadeIn;
			fOWRenderer.IPEDBJIMKKN = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public Color fogColor = new Color(0f, 0f, 0f, 1f);

	[Range(0f, 1f)]
	public float exploredFogFactor = 0.3f;

	public float fowFadeSpeed = 3f;

	public float blurOffset = 0.005f;

	public int blurIteration = 3;

	public float fovUpdateInterval = 0.05f;

	public Vector2 terrainSize;

	public float unitsPerPoint = 0.9f;

	public Vector2 terrainOriginPos;

	public Vector2Int maskTexSize;

	public Vector2Int miniMapTexSize;

	public Vector2Int fullMapTexSize;

	public bool debug;

	public IHIKHOLPFDI debugMode;

	public float fadeInOutTime = 0.5f;

	[CompilerGenerated]
	private FOWMap BDDBGKOGFFH__BackingField;

	private RenderTexture IKEOJNNNGJL;

	private RenderTexture JBLCBOKHONG;

	[CompilerGenerated]
	private Camera OLKLKEBMEJN__BackingField;

	[CompilerGenerated]
	private Transform OAIPDBAKBFB__BackingField;

	private bool BFEAGPDMMKD = true;

	public bool renderSceneFogOfWar = true;

	public bool renderMiniMapFogOfWar = true;

	private float BFABCMNBDJD;

	private float LFBGOJOALKE;

	private Dictionary<FOVType, List<FieldOfViewData>> AONEAMLOCIL;

	private bool MAABBJMJDID;

	private float BNGPHHGOINB;

	private static FOWRenderer HIBKCGELMJI;

	private bool APIGPEMABDD;

	private VolumeProfile NCJNOLFDIEC;

	private Color FLAAGGBDHNJ;

	private Coroutine ENPCELIPCDE;

	private bool IPEDBJIMKKN;

	public FOWMap LENBBONGEKA
	{
		[CompilerGenerated]
		get
		{
			return BDDBGKOGFFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDDBGKOGFFH__BackingField = value;
		}
	}

	public RenderTexture AKAKMHMPAKI
	{
		get
		{
			if (!renderMiniMapFogOfWar)
			{
				return null;
			}
			if (IKEOJNNNGJL == null)
			{
				IKEOJNNNGJL = new RenderTexture(miniMapTexSize.x, miniMapTexSize.y, 0);
			}
			return IKEOJNNNGJL;
		}
		private set
		{
			IKEOJNNNGJL = value;
		}
	}

	public RenderTexture HKFPAFLJIHH
	{
		get
		{
			if (!renderMiniMapFogOfWar)
			{
				return null;
			}
			if (JBLCBOKHONG == null)
			{
				JBLCBOKHONG = new RenderTexture(fullMapTexSize.x, fullMapTexSize.y, 0);
			}
			return JBLCBOKHONG;
		}
		private set
		{
			JBLCBOKHONG = value;
		}
	}

	public Camera ENEHKBKJPOB
	{
		[CompilerGenerated]
		get
		{
			return OLKLKEBMEJN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OLKLKEBMEJN__BackingField = value;
		}
	}

	public Transform GFNPAGLLMBF
	{
		[CompilerGenerated]
		get
		{
			return OAIPDBAKBFB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OAIPDBAKBFB__BackingField = value;
		}
	}

	public bool GKAAKCPLECA
	{
		get
		{
			return BFEAGPDMMKD;
		}
		set
		{
			BFEAGPDMMKD = value;
			OIEGKCNALMB(BFEAGPDMMKD);
		}
	}

	public static FOWRenderer IMEHFOJFKKB => HIBKCGELMJI;

	public bool ACPFBKHJHAK => IPEDBJIMKKN;

	private void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
		else
		{
			UnityEngine.Debug.LogError("Repeat Singleton: " + typeof(FOWRenderer));
		}
	}

	public void MGPCNNNNLOE(FieldOfViewData OEEKILEJKGF, FOVType JLFLHGIKDEF)
	{
		if (APIGPEMABDD && LENBBONGEKA != null && AONEAMLOCIL.TryGetValue(JLFLHGIKDEF, out var value))
		{
			value.Remove(OEEKILEJKGF);
		}
	}

	public void ABGJELFGFCO(FieldOfViewData OEEKILEJKGF, FOVType JLFLHGIKDEF)
	{
		if (APIGPEMABDD && LENBBONGEKA != null && AONEAMLOCIL.TryGetValue(JLFLHGIKDEF, out var value))
		{
			if (!value.Contains(OEEKILEJKGF))
			{
				value.Add(OEEKILEJKGF);
			}
			if (!MAABBJMJDID)
			{
				LENBBONGEKA.CalculateFOV(AONEAMLOCIL);
				MAABBJMJDID = true;
			}
		}
	}

	public Vector2 KNHAIHFKBLF(Vector3 MJKKFAGFKPA)
	{
		return new Vector2((MJKKFAGFKPA.x - LENBBONGEKA.terrainOriginPos.x) / terrainSize.x, (MJKKFAGFKPA.z - LENBBONGEKA.terrainOriginPos.y) / terrainSize.y);
	}

	[IteratorStateMachine(typeof(IDEMDMGNFPL))]
	private IEnumerator NCEAODIMBJB(bool MCHCBNJDIDL, float LMPKNNDBFFF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IDEMDMGNFPL(0)
		{
			_003C_003E4__this = this,
			fadeIn = MCHCBNJDIDL,
			time = LMPKNNDBFFF
		};
	}

	private void FLNPOJOIJMF()
	{
		FOWMapData mapData = LENBBONGEKA.mapData;
		Gizmos.color = Color.green;
		for (int i = 0; i < mapData.width; i++)
		{
			for (int j = 0; j < mapData.height; j++)
			{
				if (LENBBONGEKA.IsVisible(i, j))
				{
					EIAOPIJGNGO(i, j);
				}
			}
		}
	}

	private void EIAOPIJGNGO()
	{
		FOWMapData mapData = LENBBONGEKA.mapData;
		Gizmos.color = Color.white;
		for (int i = 0; i < mapData.width; i++)
		{
			for (int j = 0; j < mapData.height; j++)
			{
				EIAOPIJGNGO(i, j);
			}
		}
	}

	private void OnEnable()
	{
		FPNPPHIPMGF(IMBDBDFDNLH: true);
	}

	public void OIEGKCNALMB(bool MCHCBNJDIDL)
	{
		if (!gameObject || gameObject.activeSelf)
		{
			if (ENPCELIPCDE != null)
			{
				StopCoroutine(ENPCELIPCDE);
			}
			ENPCELIPCDE = StartCoroutine(NCEAODIMBJB(MCHCBNJDIDL, fadeInOutTime));
		}
	}

	private void OnDrawGizmos()
	{
		if (debug && LENBBONGEKA != null)
		{
			EIAOPIJGNGO();
			switch (debugMode)
			{
			case IHIKHOLPFDI.All:
				MGGPKBPMCJJ(BLHIKNPOLNN: true);
				break;
			case IHIKHOLPFDI.GridTypes:
				MGGPKBPMCJJ(BLHIKNPOLNN: false);
				break;
			case IHIKHOLPFDI.FOV:
				FLNPOJOIJMF();
				break;
			}
		}
	}

	public Vector2Int AMBANCFHFHN(Vector3 MJKKFAGFKPA)
	{
		return LENBBONGEKA.GetMapPointByWorldPos(MJKKFAGFKPA);
	}

	public Vector2 CCDADDFNPKE(Vector3 MJKKFAGFKPA)
	{
		Vector2 vector = new Vector2((float)maskTexSize.x / (float)miniMapTexSize.x, (float)maskTexSize.y / (float)miniMapTexSize.y);
		Vector2 vector2 = new Vector2(miniMapTexSize.x - maskTexSize.x, miniMapTexSize.y - maskTexSize.y) / miniMapTexSize / 2f;
		return new Vector2((MJKKFAGFKPA.x - LENBBONGEKA.terrainOriginPos.x - (float)LENBBONGEKA.maskTexture.originPoint.x * LENBBONGEKA.unitsPerPoint) / ((float)maskTexSize.x * LENBBONGEKA.unitsPerPoint), (MJKKFAGFKPA.z - LENBBONGEKA.terrainOriginPos.y - (float)LENBBONGEKA.maskTexture.originPoint.y * LENBBONGEKA.unitsPerPoint) / ((float)maskTexSize.y * LENBBONGEKA.unitsPerPoint)) * vector + vector2;
	}

	private void Start()
	{
		FLAAGGBDHNJ = fogColor;
		ENEHKBKJPOB = Camera.main;
		AONEAMLOCIL = new Dictionary<FOVType, List<FieldOfViewData>>();
		for (int i = 0; i < 3; i++)
		{
			AONEAMLOCIL.Add((FOVType)i, new List<FieldOfViewData>());
		}
		FPNPPHIPMGF(IMBDBDFDNLH: true);
	}

	public void PGIDNOOALED(Vector2 KBAGFBEEOLP, Vector2 PKGPKIHABDN, FOWMapData KGKDMPAAENL)
	{
		terrainSize = KBAGFBEEOLP;
		terrainOriginPos = PKGPKIHABDN;
		LENBBONGEKA = new FOWMap(KBAGFBEEOLP, unitsPerPoint, terrainOriginPos, maskTexSize, KGKDMPAAENL);
	}

	private void OnDestroy()
	{
		HIBKCGELMJI = null;
		LENBBONGEKA?.Release();
		if (AKAKMHMPAKI != null)
		{
			UnityEngine.Object.Destroy(AKAKMHMPAKI);
		}
		AKAKMHMPAKI = null;
		if (HKFPAFLJIHH != null)
		{
			UnityEngine.Object.Destroy(HKFPAFLJIHH);
		}
		HKFPAFLJIHH = null;
		AONEAMLOCIL = null;
		if (ENPCELIPCDE != null)
		{
			StopCoroutine(ENPCELIPCDE);
		}
	}

	private void EIAOPIJGNGO(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		Gizmos.DrawWireCube(new Vector3(LENBBONGEKA.unitsPerPoint * ((float)MDLJCPCEJCM + 0.5f) + LENBBONGEKA.terrainOriginPos.x, 30f, LENBBONGEKA.unitsPerPoint * ((float)JNMGEKPDOCF + 0.5f) + LENBBONGEKA.terrainOriginPos.y), new Vector3(LENBBONGEKA.unitsPerPoint, 0.5f, LENBBONGEKA.unitsPerPoint));
	}

	private void MGGPKBPMCJJ(bool BLHIKNPOLNN)
	{
		FOWMapData mapData = LENBBONGEKA.mapData;
		for (int i = 0; i < mapData.width; i++)
		{
			for (int j = 0; j < mapData.height; j++)
			{
				bool flag = false;
				if (BLHIKNPOLNN && LENBBONGEKA.IsVisible(i, j))
				{
					Gizmos.color = Color.green;
					flag = true;
				}
				else
				{
					FOWMapGridType gridType = mapData.GetGridType(i, j);
					FOWMapGrid fOWMapGrid = mapData.Grids[i, j];
					if (gridType == FOWMapGridType.Normal && fOWMapGrid.height >= mapData.minOcclusionHeight)
					{
						Gizmos.color = Color.red;
						flag = true;
					}
				}
				if (flag)
				{
					EIAOPIJGNGO(i, j);
				}
			}
		}
	}

	public void EBDAENPMCOC(int LKDPMPIPCFI, int KDENDJELJLP, float EAIIGNHOHDC, List<Vector2Int> CFNFMNJPNCJ)
	{
		LENBBONGEKA.GetFOWGridsByBigGridPoint(LKDPMPIPCFI, KDENDJELJLP, EAIIGNHOHDC, CFNFMNJPNCJ);
	}

	private bool HGHDIKGINMG()
	{
		if (GFNPAGLLMBF != null)
		{
			int num = maskTexSize.x / 2;
			int num2 = maskTexSize.y / 2;
			int num3 = maskTexSize.x / 3;
			int num4 = maskTexSize.y / 3;
			Vector3 position = GFNPAGLLMBF.position;
			Vector2Int vector2Int = AMBANCFHFHN(position);
			Vector2Int originPoint = LENBBONGEKA.maskTexture.originPoint;
			Vector2Int vector2Int2 = new Vector2Int(originPoint.x + num3, originPoint.y + num4);
			Vector2Int vector2Int3 = new Vector2Int(originPoint.x + num3 * 2, originPoint.y + num4 * 2);
			if (vector2Int.x < vector2Int2.x || vector2Int.x > vector2Int3.x || vector2Int.y < vector2Int2.y || vector2Int.y > vector2Int3.y)
			{
				Vector2Int originPoint2 = new Vector2Int(Mathf.Clamp(vector2Int.x - num, 0, LENBBONGEKA.width), Mathf.Clamp(vector2Int.y - num2, 0, LENBBONGEKA.height));
				if (originPoint2.x == originPoint.x && originPoint2.y == originPoint.y)
				{
					return false;
				}
				LENBBONGEKA.maskTexture.originPoint = originPoint2;
				return true;
			}
		}
		return false;
	}

	public bool EGMBBIIFKJE(Vector3 MJKKFAGFKPA)
	{
		Vector2Int vector2Int = AMBANCFHFHN(MJKKFAGFKPA);
		return LENBBONGEKA.IsVisible(vector2Int.x, vector2Int.y);
	}

	public void FPNPPHIPMGF(bool IMBDBDFDNLH)
	{
		APIGPEMABDD = IMBDBDFDNLH;
		VolumeManager.instance.stack.GetComponent<FogOfWar>().active = IMBDBDFDNLH;
	}

	private void OnDisable()
	{
		FPNPPHIPMGF(IMBDBDFDNLH: false);
	}

	private void Update()
	{
		if (APIGPEMABDD && LENBBONGEKA != null)
		{
			if (ENEHKBKJPOB == null)
			{
				ENEHKBKJPOB = Camera.main;
			}
			if (GFNPAGLLMBF == null && ENEHKBKJPOB != null)
			{
				GFNPAGLLMBF = ENEHKBKJPOB.transform;
			}
			LENBBONGEKA.PushMaskTexture(Time.deltaTime * fowFadeSpeed, HGHDIKGINMG(), 0f);
			BNGPHHGOINB += Time.deltaTime;
			if (BNGPHHGOINB > fovUpdateInterval)
			{
				BNGPHHGOINB = 0f;
				MAABBJMJDID = false;
			}
			if (LENBBONGEKA.maskTexture.texture != null)
			{
				FogOfWar component = VolumeManager.instance.stack.GetComponent<FogOfWar>();
				component.active = true;
				component.fogColor = fogColor;
				component.exploredFogFactor = exploredFogFactor;
				component.blurIteration = blurIteration;
				component.blurOffset = blurOffset;
				component.fowMaskTexture = LENBBONGEKA.maskTexture.texture;
				component.fowFullMaskTexture = LENBBONGEKA.fullMapMaskTexture;
				component.mapParams = new Vector4(LENBBONGEKA.pointsPerUnit / (float)LENBBONGEKA.maskTexture.width, LENBBONGEKA.pointsPerUnit / (float)LENBBONGEKA.maskTexture.height, LENBBONGEKA.unitsPerPoint * (float)LENBBONGEKA.maskTexture.originPoint.x + terrainOriginPos.x, LENBBONGEKA.unitsPerPoint * (float)LENBBONGEKA.maskTexture.originPoint.y + terrainOriginPos.y);
				component.miniMapRTId = AKAKMHMPAKI;
				component.fullMapRTId = HKFPAFLJIHH;
				component.renderSceneFogOfWar = renderSceneFogOfWar;
				component.renderMiniMapFogOfWar = renderMiniMapFogOfWar;
				component.miniMapMaskTextureSize = miniMapTexSize;
			}
		}
	}

	public void BLGCBGDKODJ()
	{
		if (APIGPEMABDD && renderMiniMapFogOfWar && LENBBONGEKA != null)
		{
			FogOfWar component = VolumeManager.instance.stack.GetComponent<FogOfWar>();
			if (component != null)
			{
				component.needRenderFullMap = true;
				LENBBONGEKA.PushFullMapMaskTexture(fogColor.a);
			}
			else
			{
				LoggerHelper.Error("Can not find FogOfWar volume component!");
			}
		}
	}
}
