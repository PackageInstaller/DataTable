using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
[ExecuteInEditMode]
public class ProFlareBatch : MonoBehaviour
{
	public enum GMAJHKFOPPC
	{
		Standard,
		SingleCamera,
		VR
	}

	public bool debugMessages = true;

	public GMAJHKFOPPC mode;

	public ProFlareAtlas _atlas;

	public List<FlareData> FlaresList = new List<FlareData>();

	public List<ProFlareElement> FlareElements = new List<ProFlareElement>();

	public ProFlareElement[] FlareElementsArray;

	public Camera GameCamera;

	public Transform GameCameraTrans;

	public Camera FlareCamera;

	public Transform FlareCameraTrans;

	public MeshFilter meshFilter;

	public Transform thisTransform;

	public MeshRenderer meshRender;

	public float zPos;

	private Mesh KCEDKHGNABM;

	private Mesh LOCAMLFIHGK;

	private Mesh DAHHFPNKGOF;

	private bool GOEAIIHECDH;

	public Material mat;

	private Vector3[] JDEPPHKMMHG;

	private Vector2[] GOKNMDIDKNB;

	private Color32[] FCCBAOGFLFI;

	private int[] IGAIOFCCAMM;

	public FlareOcclusion[] FlareOcclusionData;

	public bool useBrightnessThreshold = true;

	public int BrightnessThreshold = 1;

	public bool overdrawDebug;

	public bool dirty;

	public bool useCulling = true;

	public int cullFlaresAfterTime = 5;

	public int cullFlaresAfterCount = 5;

	public bool culledFlaresNowVisiable;

	private float ACLCEHOMHBI;

	public float reshowCulledFlaresAfter = 0.3f;

	public Transform helperTransform;

	public bool showAllConnectedFlares;

	public bool VR_Mode;

	public float VR_Depth = 0.2f;

	public bool SingleCamera_Mode;

	private Vector3[] CAEJPILLHOL;

	private Vector2 OHCLPPIHFBE;

	private Color32 JANIHFBDKLH;

	private float PECAIHLECNB;

	private float LLOOMPEDFGK;

	private int JIDFHOOFCJA;

	public void BCGDAIPJGFA()
	{
		KCEDKHGNABM = (GOEAIIHECDH ? LOCAMLFIHGK : DAHHFPNKGOF);
		GOEAIIHECDH = !GOEAIIHECDH;
		ENENBDMNBKF();
		KCEDKHGNABM.vertices = JDEPPHKMMHG;
		KCEDKHGNABM.colors32 = FCCBAOGFLFI;
		meshFilter.sharedMesh = KCEDKHGNABM;
	}

	private void LateUpdate()
	{
		if (!(_atlas == null))
		{
			BCGDAIPJGFA();
		}
	}

	public void FFBODONHIOJ()
	{
		FlaresList.Clear();
		ProFlare[] array = UnityEngine.Object.FindObjectsOfType(typeof(ProFlare)) as ProFlare[];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i]._Atlas == _atlas)
			{
				HBJMLONBHLM(array[i]);
			}
		}
		dirty = true;
	}

	public void JEDMLNAMCIJ(Camera IMEKBGFGDMH)
	{
		GameCamera = IMEKBGFGDMH;
		GameCameraTrans = IMEKBGFGDMH.transform;
		FixedUpdate();
		for (int i = 0; i < FlaresList.Count; i++)
		{
			if (FlaresList.get_Item(i).occlusion != null && FlaresList.get_Item(i).occlusion.occluded)
			{
				FlaresList.get_Item(i).occlusion.occlusionScale = 0f;
			}
		}
	}

	private void FFJHNEAGPAK()
	{
		mat = new Material(Shader.Find("ProFlares/Textured Flare Shader"));
		meshRender.material = mat;
		if ((bool)_atlas && (bool)_atlas.texture)
		{
			mat.mainTexture = _atlas.texture;
		}
	}

	public void GOJNNIOAFAK(ProFlare HMDMJMAEEGL)
	{
		bool flag = false;
		FlareData item = null;
		for (int i = 0; i < FlaresList.Count; i++)
		{
			if (HMDMJMAEEGL == FlaresList.get_Item(i).flare)
			{
				item = FlaresList.get_Item(i);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			FlaresList.Remove(item);
		}
	}

	private void OOPEPJPMKBA()
	{
		FlareElements.Clear();
		int num = 0;
		bool flag = false;
		for (int i = 0; i < FlaresList.Count; i++)
		{
			if (FlaresList.get_Item(i).flare == null)
			{
				flag = true;
				break;
			}
			for (int j = 0; j < FlaresList.get_Item(i).flare.Elements.Count; j++)
			{
				if (FlaresList.get_Item(i).occlusion._CullingState == FlareOcclusion.JKCBFHEFOFP.CanCull)
				{
					FlaresList.get_Item(i).occlusion._CullingState = FlareOcclusion.JKCBFHEFOFP.Culled;
					FlaresList.get_Item(i).occlusion.cullFader = 0f;
				}
				if (FlaresList.get_Item(i).occlusion._CullingState != FlareOcclusion.JKCBFHEFOFP.Culled)
				{
					num++;
				}
			}
		}
		FlareElementsArray = new ProFlareElement[num];
		num = 0;
		if (!flag)
		{
			for (int k = 0; k < FlaresList.Count; k++)
			{
				for (int l = 0; l < FlaresList.get_Item(k).flare.Elements.Count; l++)
				{
					if (FlaresList.get_Item(k).occlusion._CullingState != FlareOcclusion.JKCBFHEFOFP.Culled)
					{
						FlareElementsArray[num] = FlaresList.get_Item(k).flare.Elements.get_Item(l);
						num++;
					}
				}
			}
		}
		if (flag)
		{
			FFBODONHIOJ();
			OOPEPJPMKBA();
			flag = false;
		}
		LOCAMLFIHGK = null;
		DAHHFPNKGOF = null;
		KCEDKHGNABM = null;
		FELMMEGMJAA();
		dirty = false;
	}

	private void Start()
	{
		if (Application.isPlaying)
		{
			overdrawDebug = false;
		}
		if (GameCamera == null)
		{
			GameObject gameObject = GameObject.FindWithTag("MainCamera");
			if ((bool)gameObject && (bool)gameObject.GetComponent<Camera>())
			{
				GameCamera = gameObject.GetComponent<Camera>();
			}
		}
		if ((bool)GameCamera)
		{
			GameCameraTrans = GameCamera.transform;
		}
		thisTransform = transform;
		FELMMEGMJAA();
	}

	private void Reset()
	{
		if (helperTransform == null)
		{
			JKPNALBHHLN();
		}
		mat = new Material(Shader.Find("ProFlares/Textured Flare Shader"));
		if (meshFilter == null)
		{
			meshFilter = GetComponent<MeshFilter>();
		}
		if (meshFilter == null)
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		meshRender = gameObject.GetComponent<MeshRenderer>();
		if (meshRender == null)
		{
			meshRender = gameObject.AddComponent<MeshRenderer>();
		}
		if (FlareCamera == null)
		{
			FlareCamera = transform.root.GetComponentInChildren<Camera>();
		}
		meshRender.material = mat;
		FELMMEGMJAA();
		dirty = true;
	}

	private void OnDestroy()
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(helperTransform.gameObject);
			UnityEngine.Object.Destroy(mat);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(helperTransform.gameObject);
			UnityEngine.Object.DestroyImmediate(mat);
		}
	}

	private void JKPNALBHHLN()
	{
		GameObject gameObject = new GameObject("_HelperTransform");
		helperTransform = gameObject.transform;
		helperTransform.parent = transform;
		helperTransform.localScale = Vector3.one;
		helperTransform.localPosition = Vector3.zero;
	}

	private void FELMMEGMJAA()
	{
		if (_atlas == null || FlareElementsArray == null)
		{
			return;
		}
		LOCAMLFIHGK = new Mesh();
		DAHHFPNKGOF = new Mesh();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < FlareElementsArray.Length; i++)
		{
			switch (FlareElementsArray[i].type)
			{
			case ProFlareElement.BPDAAGDIBPM.Single:
				num += 4;
				num2 += 4;
				num3 += 4;
				num4 += 6;
				break;
			case ProFlareElement.BPDAAGDIBPM.Multi:
			{
				int count = FlareElementsArray[i].subElements.Count;
				num += 4 * count;
				num2 += 4 * count;
				num3 += 4 * count;
				num4 += 6 * count;
				break;
			}
			}
		}
		JDEPPHKMMHG = new Vector3[num];
		GOKNMDIDKNB = new Vector2[num2];
		FCCBAOGFLFI = new Color32[num3];
		IGAIOFCCAMM = new int[num4];
		for (int j = 0; j < JDEPPHKMMHG.Length / 4; j++)
		{
			int num5 = j * 4;
			JDEPPHKMMHG[num5] = new Vector3(1f, 1f, 0f);
			JDEPPHKMMHG[1 + num5] = new Vector3(1f, -1f, 0f);
			JDEPPHKMMHG[2 + num5] = new Vector3(-1f, 1f, 0f);
			JDEPPHKMMHG[3 + num5] = new Vector3(-1f, -1f, 0f);
		}
		int num6 = 0;
		for (int k = 0; k < FlareElementsArray.Length; k++)
		{
			switch (FlareElementsArray[k].type)
			{
			case ProFlareElement.BPDAAGDIBPM.Single:
			{
				int num8 = num6 * 4;
				Rect uV2 = _atlas.elementsList.get_Item(FlareElementsArray[k].elementTextureID).UV;
				GOKNMDIDKNB[num8] = new Vector2(uV2.xMax, uV2.yMax);
				GOKNMDIDKNB[1 + num8] = new Vector2(uV2.xMax, uV2.yMin);
				GOKNMDIDKNB[2 + num8] = new Vector2(uV2.xMin, uV2.yMax);
				GOKNMDIDKNB[3 + num8] = new Vector2(uV2.xMin, uV2.yMin);
				num6++;
				break;
			}
			case ProFlareElement.BPDAAGDIBPM.Multi:
			{
				for (int l = 0; l < FlareElementsArray[k].subElements.Count; l++)
				{
					int num7 = (num6 + l) * 4;
					Rect uV = _atlas.elementsList.get_Item(FlareElementsArray[k].elementTextureID).UV;
					GOKNMDIDKNB[num7] = new Vector2(uV.xMax, uV.yMax);
					GOKNMDIDKNB[1 + num7] = new Vector2(uV.xMax, uV.yMin);
					GOKNMDIDKNB[2 + num7] = new Vector2(uV.xMin, uV.yMax);
					GOKNMDIDKNB[3 + num7] = new Vector2(uV.xMin, uV.yMin);
				}
				num6 += FlareElementsArray[k].subElements.Count;
				break;
			}
			}
		}
		Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		for (int m = 0; m < FCCBAOGFLFI.Length / 4; m++)
		{
			int num9 = m * 4;
			FCCBAOGFLFI[num9] = color;
			FCCBAOGFLFI[1 + num9] = color;
			FCCBAOGFLFI[2 + num9] = color;
			FCCBAOGFLFI[3 + num9] = color;
		}
		for (int n = 0; n < IGAIOFCCAMM.Length / 6; n++)
		{
			int num10 = n * 4;
			int num11 = n * 6;
			IGAIOFCCAMM[num11] = num10;
			IGAIOFCCAMM[1 + num11] = 1 + num10;
			IGAIOFCCAMM[2 + num11] = 2 + num10;
			IGAIOFCCAMM[3 + num11] = 2 + num10;
			IGAIOFCCAMM[4 + num11] = 1 + num10;
			IGAIOFCCAMM[5 + num11] = 3 + num10;
		}
		LOCAMLFIHGK.vertices = JDEPPHKMMHG;
		LOCAMLFIHGK.uv = GOKNMDIDKNB;
		LOCAMLFIHGK.triangles = IGAIOFCCAMM;
		LOCAMLFIHGK.colors32 = FCCBAOGFLFI;
		LOCAMLFIHGK.bounds = new Bounds(Vector3.zero, Vector3.one * 1000f);
		DAHHFPNKGOF.vertices = JDEPPHKMMHG;
		DAHHFPNKGOF.uv = GOKNMDIDKNB;
		DAHHFPNKGOF.triangles = IGAIOFCCAMM;
		DAHHFPNKGOF.colors32 = FCCBAOGFLFI;
		DAHHFPNKGOF.bounds = new Bounds(Vector3.zero, Vector3.one * 1000f);
	}

	private void Awake()
	{
		PECAIHLECNB = (float)Math.PI / 180f;
		LLOOMPEDFGK = 180f / (float)Math.PI;
		ProFlare[] array = UnityEngine.Object.FindObjectsOfType(typeof(ProFlare)) as ProFlare[];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i]._Atlas == _atlas)
			{
				HBJMLONBHLM(array[i]);
			}
		}
	}

	private void Update()
	{
		if ((bool)thisTransform)
		{
			thisTransform.localPosition = Vector3.forward * zPos;
		}
		if (helperTransform == null)
		{
			JKPNALBHHLN();
		}
		if ((bool)meshRender)
		{
			if (meshRender.sharedMaterial == null)
			{
				FFJHNEAGPAK();
			}
		}
		else
		{
			meshRender = gameObject.GetComponent<MeshRenderer>();
		}
		bool flag = false;
		if (LOCAMLFIHGK == null)
		{
			flag = true;
		}
		if (DAHHFPNKGOF == null)
		{
			flag = true;
		}
		if (flag && _atlas != null)
		{
			FELMMEGMJAA();
		}
		if (dirty)
		{
			OOPEPJPMKBA();
		}
	}

	private void ENENBDMNBKF()
	{
		if (GameCamera == null)
		{
			meshRender.enabled = false;
			return;
		}
		meshRender.enabled = true;
		JIDFHOOFCJA = 0;
		int num = 0;
		for (int i = 0; i < FlaresList.Count; i++)
		{
			ProFlare flare = FlaresList.get_Item(i).flare;
			FlareOcclusion occlusion = FlaresList.get_Item(i).occlusion;
			if (flare == null)
			{
				continue;
			}
			flare.LensPosition = GameCamera.WorldToViewportPoint(flare.thisTransform.position);
			Vector3 lensPosition = flare.LensPosition;
			bool flag = (flare.isVisible = lensPosition.z > 0f && lensPosition.x + flare.OffScreenFadeDist > 0f && lensPosition.x - flare.OffScreenFadeDist < 1f && lensPosition.y + flare.OffScreenFadeDist > 0f && lensPosition.y - flare.OffScreenFadeDist < 1f);
			float num2 = 1f;
			if (!(lensPosition.x > 0f) || !(lensPosition.x < 1f) || !(lensPosition.y > 0f) || !(lensPosition.y < 1f))
			{
				float num3 = 1f / flare.OffScreenFadeDist;
				float a = 0f;
				float b = 0f;
				if (!(lensPosition.x > 0f) || !(lensPosition.x < 1f))
				{
					a = ((lensPosition.x > 0.5f) ? (lensPosition.x - 1f) : Mathf.Abs(lensPosition.x));
				}
				if (!(lensPosition.y > 0f) || !(lensPosition.y < 1f))
				{
					b = ((lensPosition.y > 0.5f) ? (lensPosition.y - 1f) : Mathf.Abs(lensPosition.y));
				}
				num2 = Mathf.Clamp01(num2 - Mathf.Max(a, b) * num3);
			}
			float num4 = 0f;
			if (lensPosition.x > 0.5f - flare.DynamicCenterRange && lensPosition.x < 0.5f + flare.DynamicCenterRange && lensPosition.y > 0.5f - flare.DynamicCenterRange && lensPosition.y < 0.5f + flare.DynamicCenterRange && flare.DynamicCenterRange > 0f)
			{
				float num5 = 1f / flare.DynamicCenterRange;
				num4 = 1f - Mathf.Max(Mathf.Abs(lensPosition.x - 0.5f), Mathf.Abs(lensPosition.y - 0.5f)) * num5;
			}
			float time = 0f;
			bool num6 = lensPosition.x > 0f + flare.DynamicEdgeBias + flare.DynamicEdgeRange && lensPosition.x < 1f - flare.DynamicEdgeBias - flare.DynamicEdgeRange && lensPosition.y > 0f + flare.DynamicEdgeBias + flare.DynamicEdgeRange && lensPosition.y < 1f - flare.DynamicEdgeBias - flare.DynamicEdgeRange;
			bool flag2 = lensPosition.x + flare.DynamicEdgeRange > 0f + flare.DynamicEdgeBias && lensPosition.x - flare.DynamicEdgeRange < 1f - flare.DynamicEdgeBias && lensPosition.y + flare.DynamicEdgeRange > 0f + flare.DynamicEdgeBias && lensPosition.y - flare.DynamicEdgeRange < 1f - flare.DynamicEdgeBias;
			if (!num6 & flag2)
			{
				float num7 = 1f / flare.DynamicEdgeRange;
				float a2 = 0f;
				float b2 = 0f;
				bool num8 = lensPosition.x > 0f + flare.DynamicEdgeBias + flare.DynamicEdgeRange && lensPosition.x < 1f - flare.DynamicEdgeBias - flare.DynamicEdgeRange;
				bool flag3 = lensPosition.x + flare.DynamicEdgeRange > 0f + flare.DynamicEdgeBias && lensPosition.x - flare.DynamicEdgeRange < 1f - flare.DynamicEdgeBias;
				bool flag4 = lensPosition.y > 0f + flare.DynamicEdgeBias + flare.DynamicEdgeRange && lensPosition.y < 1f - flare.DynamicEdgeBias - flare.DynamicEdgeRange;
				bool flag5 = lensPosition.y + flare.DynamicEdgeRange > 0f + flare.DynamicEdgeBias && lensPosition.y - flare.DynamicEdgeRange < 1f - flare.DynamicEdgeBias;
				if (!num8 & flag3)
				{
					a2 = ((lensPosition.x > 0.5f) ? (lensPosition.x - 1f + flare.DynamicEdgeBias + flare.DynamicEdgeRange) : Mathf.Abs(lensPosition.x - flare.DynamicEdgeBias - flare.DynamicEdgeRange));
					a2 = a2 * num7 * 0.5f;
				}
				if (!flag4 & flag5)
				{
					b2 = ((lensPosition.y > 0.5f) ? (lensPosition.y - 1f + flare.DynamicEdgeBias + flare.DynamicEdgeRange) : Mathf.Abs(lensPosition.y - flare.DynamicEdgeBias - flare.DynamicEdgeRange));
					b2 = b2 * num7 * 0.5f;
				}
				time = Mathf.Max(a2, b2);
			}
			time = flare.DynamicEdgeCurve.Evaluate(time);
			float num9 = 1f;
			if (flare.UseAngleLimit)
			{
				Vector3 forward = flare.thisTransform.forward;
				Vector3 to = GameCameraTrans.position - flare.thisTransform.position;
				float value = Vector3.Angle(forward, to);
				value = Mathf.Abs(Mathf.Clamp(value, 0f - flare.maxAngle, flare.maxAngle));
				if (value > flare.maxAngle)
				{
					num9 = 0f;
				}
				else
				{
					num9 = 1f - value * (1f / (flare.maxAngle * 0.5f));
					if (flare.UseAngleCurve)
					{
						num9 = flare.AngleCurve.Evaluate(num9);
					}
				}
			}
			float num10 = 1f;
			if (flare.useMaxDistance)
			{
				float num11 = Vector3.Dot(flare.thisTransform.position - GameCameraTrans.position, GameCameraTrans.forward);
				float num12 = 1f - num11 / flare.GlobalMaxDistance;
				num10 = 1f * num12;
				if (num10 < 0.001f)
				{
					flare.isVisible = false;
				}
			}
			if (!dirty && occlusion != null)
			{
				if (occlusion.occluded)
				{
					occlusion.occlusionScale = Mathf.Lerp(occlusion.occlusionScale, 0f, Time.deltaTime * 16f);
				}
				else
				{
					occlusion.occlusionScale = Mathf.Lerp(occlusion.occlusionScale, 1f, Time.deltaTime * 16f);
				}
			}
			if (!flare.isVisible)
			{
				num2 = 0f;
			}
			float num13 = 1f;
			if ((bool)FlareCamera)
			{
				helperTransform.position = FlareCamera.ViewportToWorldPoint(lensPosition);
			}
			lensPosition = helperTransform.localPosition;
			if (!VR_Mode && !SingleCamera_Mode)
			{
				lensPosition.z = 0f;
			}
			for (int j = 0; j < flare.Elements.Count; j++)
			{
				ProFlareElement proFlareElement = flare.Elements.get_Item(j);
				Color tintColor = flare.TintColor;
				if (flag)
				{
					switch (proFlareElement.type)
					{
					case ProFlareElement.BPDAAGDIBPM.Single:
					{
						proFlareElement.ElementFinalColor.r = proFlareElement.ElementTint.r * tintColor.r;
						proFlareElement.ElementFinalColor.g = proFlareElement.ElementTint.g * tintColor.g;
						proFlareElement.ElementFinalColor.b = proFlareElement.ElementTint.b * tintColor.b;
						float num14 = proFlareElement.ElementTint.a * tintColor.a;
						if (flare.useDynamicEdgeBoost)
						{
							num14 = ((!proFlareElement.OverrideDynamicEdgeBrightness) ? (num14 + flare.DynamicEdgeBrightness * time) : (num14 + proFlareElement.DynamicEdgeBrightnessOverride * time));
						}
						if (flare.useDynamicCenterBoost)
						{
							num14 = ((!proFlareElement.OverrideDynamicCenterBrightness) ? (num14 + flare.DynamicCenterBrightness * num4) : (num14 + proFlareElement.DynamicCenterBrightnessOverride * num4));
						}
						if (flare.UseAngleBrightness)
						{
							num14 *= num9;
						}
						if (flare.useDistanceFade)
						{
							num14 *= num10;
						}
						num14 *= occlusion.occlusionScale;
						num14 *= occlusion.cullFader;
						num14 *= num2;
						proFlareElement.ElementFinalColor.a = num14;
						break;
					}
					case ProFlareElement.BPDAAGDIBPM.Multi:
					{
						for (int k = 0; k < proFlareElement.subElements.Count; k++)
						{
							SubElement subElement = proFlareElement.subElements.get_Item(k);
							subElement.colorFinal.r = subElement.color.r * tintColor.r;
							subElement.colorFinal.g = subElement.color.g * tintColor.g;
							subElement.colorFinal.b = subElement.color.b * tintColor.b;
							float num14 = subElement.color.a * tintColor.a;
							if (flare.useDynamicEdgeBoost)
							{
								num14 = ((!proFlareElement.OverrideDynamicEdgeBrightness) ? (num14 + flare.DynamicEdgeBrightness * time) : (num14 + proFlareElement.DynamicEdgeBrightnessOverride * time));
							}
							if (flare.useDynamicCenterBoost)
							{
								num14 = ((!proFlareElement.OverrideDynamicCenterBrightness) ? (num14 + flare.DynamicCenterBrightness * num4) : (num14 + proFlareElement.DynamicCenterBrightnessOverride * num4));
							}
							if (flare.UseAngleBrightness)
							{
								num14 *= num9;
							}
							if (flare.useDistanceFade)
							{
								num14 *= num10;
							}
							num14 *= occlusion.occlusionScale;
							num14 *= occlusion.cullFader;
							num14 *= num2;
							subElement.colorFinal.a = num14;
						}
						break;
					}
					}
				}
				else
				{
					switch (proFlareElement.type)
					{
					case ProFlareElement.BPDAAGDIBPM.Single:
						num13 = 0f;
						break;
					case ProFlareElement.BPDAAGDIBPM.Multi:
						num13 = 0f;
						break;
					}
				}
				float num15 = num13;
				if (flare.useDynamicEdgeBoost)
				{
					num15 = ((!proFlareElement.OverrideDynamicEdgeBoost) ? (num15 + time * flare.DynamicEdgeBoost) : (num15 + time * proFlareElement.DynamicEdgeBoostOverride));
				}
				if (flare.useDynamicCenterBoost)
				{
					num15 = ((!proFlareElement.OverrideDynamicCenterBoost) ? (num15 + flare.DynamicCenterBoost * num4) : (num15 + proFlareElement.DynamicCenterBoostOverride * num4));
				}
				if (num15 < 0f)
				{
					num15 = 0f;
				}
				if (flare.UseAngleScale)
				{
					num15 *= num9;
				}
				if (flare.useDistanceScale)
				{
					num15 *= num10;
				}
				num15 *= occlusion.occlusionScale;
				if (!proFlareElement.Visible)
				{
					num15 = 0f;
				}
				if (!flag)
				{
					num15 = 0f;
				}
				proFlareElement.ScaleFinal = num15;
				if (flag)
				{
					switch (proFlareElement.type)
					{
					case ProFlareElement.BPDAAGDIBPM.Single:
					{
						Vector3 vector2 = lensPosition * (0f - proFlareElement.position);
						float z2 = lensPosition.z;
						if (VR_Mode)
						{
							float num17 = proFlareElement.position * -1f - 1f;
							z2 = lensPosition.z * (num17 * VR_Depth + 1f);
						}
						Vector3 offsetPosition = new Vector3(Mathf.Lerp(vector2.x, lensPosition.x, proFlareElement.Anamorphic.x), Mathf.Lerp(vector2.y, lensPosition.y, proFlareElement.Anamorphic.y), z2);
						offsetPosition += proFlareElement.OffsetPostion;
						proFlareElement.OffsetPosition = offsetPosition;
						break;
					}
					case ProFlareElement.BPDAAGDIBPM.Multi:
					{
						for (int l = 0; l < proFlareElement.subElements.Count; l++)
						{
							SubElement subElement2 = proFlareElement.subElements.get_Item(l);
							if (proFlareElement.useRangeOffset)
							{
								Vector3 vector = lensPosition * (0f - subElement2.position);
								float z = lensPosition.z;
								if (VR_Mode)
								{
									float num16 = subElement2.position * -1f - 1f;
									z = lensPosition.z * (num16 * VR_Depth + 1f);
								}
								Vector3 offset = new Vector3(Mathf.Lerp(vector.x, lensPosition.x, proFlareElement.Anamorphic.x), Mathf.Lerp(vector.y, lensPosition.y, proFlareElement.Anamorphic.y), z);
								offset += proFlareElement.OffsetPostion;
								subElement2.offset = offset;
							}
							else
							{
								subElement2.offset = lensPosition * (0f - proFlareElement.position);
							}
						}
						break;
					}
					}
				}
				float num18 = 0f;
				if (proFlareElement.rotateToFlare)
				{
					num18 = LLOOMPEDFGK * Mathf.Atan2(lensPosition.y - 0f, lensPosition.x - 0f);
				}
				num18 += lensPosition.x * proFlareElement.rotationSpeed;
				num18 += lensPosition.y * proFlareElement.rotationSpeed;
				num18 += Time.time * proFlareElement.rotationOverTime;
				proFlareElement.FinalAngle = proFlareElement.angle + num18;
			}
			if (!flare.neverCull && useCulling)
			{
				FlareOcclusion.JKCBFHEFOFP jKCBFHEFOFP = occlusion._CullingState;
				if (flare.isVisible)
				{
					JIDFHOOFCJA++;
					if (occlusion.occluded)
					{
						if (jKCBFHEFOFP == FlareOcclusion.JKCBFHEFOFP.Visible)
						{
							occlusion.CullTimer = cullFlaresAfterTime;
							jKCBFHEFOFP = FlareOcclusion.JKCBFHEFOFP.CullCountDown;
						}
					}
					else
					{
						if (jKCBFHEFOFP == FlareOcclusion.JKCBFHEFOFP.Culled)
						{
							culledFlaresNowVisiable = true;
						}
						jKCBFHEFOFP = FlareOcclusion.JKCBFHEFOFP.Visible;
					}
				}
				else if (jKCBFHEFOFP == FlareOcclusion.JKCBFHEFOFP.Visible)
				{
					occlusion.CullTimer = cullFlaresAfterTime;
					jKCBFHEFOFP = FlareOcclusion.JKCBFHEFOFP.CullCountDown;
				}
				if (jKCBFHEFOFP != FlareOcclusion.JKCBFHEFOFP.Visible && jKCBFHEFOFP == FlareOcclusion.JKCBFHEFOFP.CullCountDown)
				{
					occlusion.CullTimer -= Time.deltaTime;
					if (occlusion.CullTimer < 0f)
					{
						jKCBFHEFOFP = FlareOcclusion.JKCBFHEFOFP.CanCull;
					}
				}
				if (jKCBFHEFOFP != FlareOcclusion.JKCBFHEFOFP.Culled)
				{
					occlusion.cullFader = Mathf.Clamp01(occlusion.cullFader + Time.deltaTime);
				}
				if (jKCBFHEFOFP == FlareOcclusion.JKCBFHEFOFP.CanCull)
				{
					num++;
				}
				occlusion._CullingState = jKCBFHEFOFP;
			}
			ACLCEHOMHBI += Time.deltaTime;
			if (ACLCEHOMHBI > reshowCulledFlaresAfter)
			{
				ACLCEHOMHBI = 0f;
				if (culledFlaresNowVisiable)
				{
					dirty = true;
					culledFlaresNowVisiable = false;
				}
			}
			if (!dirty && num >= cullFlaresAfterCount)
			{
				Debug.Log("Culling Flares");
				dirty = true;
			}
		}
		int num19 = 0;
		if (FlareElementsArray == null)
		{
			return;
		}
		for (int m = 0; m < FlareElementsArray.Length; m++)
		{
			float num20 = 1f;
			ProFlare flare2 = FlareElementsArray[m].flare;
			if (flare2.MultiplyScaleByTransformScale)
			{
				num20 = flare2.thisTransform.localScale.x;
			}
			switch (FlareElementsArray[m].type)
			{
			case ProFlareElement.BPDAAGDIBPM.Single:
			{
				int num24 = num19 * 4;
				if (FlareElementsArray[m].flare.DisabledPlayMode)
				{
					JDEPPHKMMHG[num24] = Vector3.zero;
					JDEPPHKMMHG[1 + num24] = Vector3.zero;
					JDEPPHKMMHG[2 + num24] = Vector3.zero;
					JDEPPHKMMHG[3 + num24] = Vector3.zero;
				}
				OHCLPPIHFBE = FlareElementsArray[m].size * FlareElementsArray[m].Scale * 0.01f * flare2.Scale * FlareElementsArray[m].ScaleFinal * num20;
				if (OHCLPPIHFBE.x < 0f || OHCLPPIHFBE.y < 0f)
				{
					OHCLPPIHFBE = Vector3.zero;
				}
				Vector3 offsetPosition2 = FlareElementsArray[m].OffsetPosition;
				float finalAngle2 = FlareElementsArray[m].FinalAngle;
				JANIHFBDKLH = FlareElementsArray[m].ElementFinalColor;
				if (useBrightnessThreshold)
				{
					if (JANIHFBDKLH.a < BrightnessThreshold)
					{
						OHCLPPIHFBE = Vector2.zero;
					}
					else if (JANIHFBDKLH.r + JANIHFBDKLH.g + JANIHFBDKLH.b < BrightnessThreshold)
					{
						OHCLPPIHFBE = Vector2.zero;
					}
				}
				if (overdrawDebug)
				{
					JANIHFBDKLH = new Color32(20, 20, 20, 100);
				}
				if (!FlareElementsArray[m].flare.DisabledPlayMode)
				{
					float f2 = finalAngle2 * PECAIHLECNB;
					float num25 = Mathf.Cos(f2);
					float num26 = Mathf.Sin(f2);
					JDEPPHKMMHG[num24] = new Vector3(num25 * (1f * OHCLPPIHFBE.x) - num26 * (1f * OHCLPPIHFBE.y), num26 * (1f * OHCLPPIHFBE.x) + num25 * (1f * OHCLPPIHFBE.y), 0f) + offsetPosition2;
					JDEPPHKMMHG[1 + num24] = new Vector3(num25 * (1f * OHCLPPIHFBE.x) - num26 * (-1f * OHCLPPIHFBE.y), num26 * (1f * OHCLPPIHFBE.x) + num25 * (-1f * OHCLPPIHFBE.y), 0f) + offsetPosition2;
					JDEPPHKMMHG[2 + num24] = new Vector3(num25 * (-1f * OHCLPPIHFBE.x) - num26 * (1f * OHCLPPIHFBE.y), num26 * (-1f * OHCLPPIHFBE.x) + num25 * (1f * OHCLPPIHFBE.y), 0f) + offsetPosition2;
					JDEPPHKMMHG[3 + num24] = new Vector3(num25 * (-1f * OHCLPPIHFBE.x) - num26 * (-1f * OHCLPPIHFBE.y), num26 * (-1f * OHCLPPIHFBE.x) + num25 * (-1f * OHCLPPIHFBE.y), 0f) + offsetPosition2;
				}
				Color32 jANIHFBDKLH2 = JANIHFBDKLH;
				FCCBAOGFLFI[num24] = jANIHFBDKLH2;
				FCCBAOGFLFI[1 + num24] = jANIHFBDKLH2;
				FCCBAOGFLFI[2 + num24] = jANIHFBDKLH2;
				FCCBAOGFLFI[3 + num24] = jANIHFBDKLH2;
				num19++;
				break;
			}
			case ProFlareElement.BPDAAGDIBPM.Multi:
			{
				for (int n = 0; n < FlareElementsArray[m].subElements.Count; n++)
				{
					int num21 = (num19 + n) * 4;
					if (FlareElementsArray[m].flare.DisabledPlayMode)
					{
						JDEPPHKMMHG[num21] = Vector3.zero;
						JDEPPHKMMHG[1 + num21] = Vector3.zero;
						JDEPPHKMMHG[2 + num21] = Vector3.zero;
						JDEPPHKMMHG[3 + num21] = Vector3.zero;
						continue;
					}
					OHCLPPIHFBE = FlareElementsArray[m].size * FlareElementsArray[m].Scale * 0.01f * FlareElementsArray[m].flare.Scale * FlareElementsArray[m].subElements.get_Item(n).scale * FlareElementsArray[m].ScaleFinal;
					OHCLPPIHFBE *= num20;
					if (OHCLPPIHFBE.x < 0f || OHCLPPIHFBE.y < 0f)
					{
						OHCLPPIHFBE = Vector3.zero;
					}
					Vector3 offset2 = FlareElementsArray[m].subElements.get_Item(n).offset;
					float finalAngle = FlareElementsArray[m].FinalAngle;
					finalAngle += FlareElementsArray[m].subElements.get_Item(n).angle;
					JANIHFBDKLH = FlareElementsArray[m].subElements.get_Item(n).colorFinal;
					if (useBrightnessThreshold)
					{
						if (JANIHFBDKLH.a < BrightnessThreshold)
						{
							OHCLPPIHFBE = Vector2.zero;
						}
						else if (JANIHFBDKLH.r + JANIHFBDKLH.g + JANIHFBDKLH.b < BrightnessThreshold)
						{
							OHCLPPIHFBE = Vector2.zero;
						}
					}
					if (overdrawDebug)
					{
						JANIHFBDKLH = new Color32(20, 20, 20, 100);
					}
					if (!FlareElementsArray[m].flare.DisabledPlayMode)
					{
						float f = finalAngle * PECAIHLECNB;
						float num22 = Mathf.Cos(f);
						float num23 = Mathf.Sin(f);
						JDEPPHKMMHG[num21] = new Vector3(num22 * (1f * OHCLPPIHFBE.x) - num23 * (1f * OHCLPPIHFBE.y), num23 * (1f * OHCLPPIHFBE.x) + num22 * (1f * OHCLPPIHFBE.y), 0f) + offset2;
						JDEPPHKMMHG[1 + num21] = new Vector3(num22 * (1f * OHCLPPIHFBE.x) - num23 * (-1f * OHCLPPIHFBE.y), num23 * (1f * OHCLPPIHFBE.x) + num22 * (-1f * OHCLPPIHFBE.y), 0f) + offset2;
						JDEPPHKMMHG[2 + num21] = new Vector3(num22 * (-1f * OHCLPPIHFBE.x) - num23 * (1f * OHCLPPIHFBE.y), num23 * (-1f * OHCLPPIHFBE.x) + num22 * (1f * OHCLPPIHFBE.y), 0f) + offset2;
						JDEPPHKMMHG[3 + num21] = new Vector3(num22 * (-1f * OHCLPPIHFBE.x) - num23 * (-1f * OHCLPPIHFBE.y), num23 * (-1f * OHCLPPIHFBE.x) + num22 * (-1f * OHCLPPIHFBE.y), 0f) + offset2;
					}
					Color32 jANIHFBDKLH = JANIHFBDKLH;
					FCCBAOGFLFI[num21] = jANIHFBDKLH;
					FCCBAOGFLFI[1 + num21] = jANIHFBDKLH;
					FCCBAOGFLFI[2 + num21] = jANIHFBDKLH;
					FCCBAOGFLFI[3 + num21] = jANIHFBDKLH;
				}
				num19 += FlareElementsArray[m].subElements.Count;
				break;
			}
			}
		}
	}

	private void FixedUpdate()
	{
		if (dirty)
		{
			return;
		}
		for (int i = 0; i < FlaresList.Count; i++)
		{
			if (FlaresList.get_Item(i).flare == null)
			{
				continue;
			}
			ProFlare flare = FlaresList.get_Item(i).flare;
			FlareOcclusion occlusion = FlaresList.get_Item(i).occlusion;
			if (!flare.RaycastPhysics)
			{
				continue;
			}
			Vector3 direction = GameCameraTrans.position - flare.thisTransform.position;
			float maxDistance = Vector3.Distance(GameCameraTrans.position, flare.thisTransform.position);
			occlusion.occluded = true;
			if (flare.isVisible)
			{
				if (Physics.Raycast(new Ray(flare.thisTransform.position, direction), out var _, maxDistance, flare.mask))
				{
					occlusion.occluded = true;
				}
				else
				{
					occlusion.occluded = false;
				}
			}
		}
	}

	public void HBJMLONBHLM(ProFlare HMDMJMAEEGL)
	{
		bool flag = false;
		for (int i = 0; i < FlaresList.Count; i++)
		{
			if (HMDMJMAEEGL == FlaresList.get_Item(i).flare)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			FlareData flareData = new FlareData();
			flareData.flare = HMDMJMAEEGL;
			FlareOcclusion flareOcclusion = new FlareOcclusion();
			if (HMDMJMAEEGL.neverCull)
			{
				flareOcclusion._CullingState = FlareOcclusion.JKCBFHEFOFP.NeverCull;
			}
			flareData.occlusion = flareOcclusion;
			FlaresList.Add(flareData);
			dirty = true;
		}
	}
}
