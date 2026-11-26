using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class GhostEffect : SubEffectBase
{
	public class GhostData
	{
		public GameObject root;

		public Matrix4x4 hipsRootMatrix4X4;

		public MeshFilter filter;

		public Renderer renderer;

		public float effectTimer;

		public float poolTime;

		public Gradient mainColor;

		public Gradient secondColor;

		public CombineInstance[] combine;
	}

	[Header("Renderer")]
	public GameObject characterRoot;

	private readonly List<SkinnedMeshRenderer> smrBuffer = new List<SkinnedMeshRenderer>(16);

	[Header("Ghost Effect")]
	public Material material;

	public bool trigger;

	public float interval = 0.1f;

	public float effectDuration = 0.3f;

	public AnimationCurve curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	[SerializeField]
	private Texture m_Texture;

	public float maskMapScale = 200f;

	[Header("Single Ghost Effect")]
	public float duration = 1f;

	[GradientUsage(true, ColorSpace.Linear)]
	public Gradient mainColor = new Gradient();

	public float fresnelPower;

	public float fresnelScale = 1f;

	[ColorUsage(true, true)]
	public Color fresnelColor;

	public FresnelMode fresnelMode;

	public Vector4 offset = new Vector4(0f, 0f, 1f, 0f);

	[Header("Gradient Mode Data")]
	public float gradientThreshold;

	public float gradientPower = 5f;

	[GradientUsage(true, ColorSpace.Linear)]
	public Gradient secondColor = new Gradient();

	public float fresnelGradientThreshold;

	public float fresnelGradientPower = 5f;

	[ColorUsage(true, true)]
	public Color fresnelSecondColor;

	public GradientDir gradientDir = GradientDir.Y;

	private float timer;

	private float durationTimer;

	private List<GhostData> ghosts = new List<GhostData>();

	private List<GhostData> ghostsPool = new List<GhostData>();

	private MaterialPropertyBlock props;

	private IModel m_model;

	private Transform hipObject;

	private static readonly int EffectAlpha = Shader.PropertyToID("_EffectAlpha");

	public Texture mask
	{
		get
		{
			return m_Texture;
		}
		set
		{
			if (!(m_Texture == value))
			{
				m_Texture = value;
			}
		}
	}

	private void RefreshSmrs()
	{
		smrBuffer.Clear();
		if (null != characterRoot)
		{
			characterRoot.GetComponentsInChildren(includeInactive: false, smrBuffer);
		}
		else
		{
			transform.GetComponentsInChildren(includeInactive: false, smrBuffer);
		}
		int hiddenLayer = Macro.hiddenLayer;
		for (int num = smrBuffer.Count - 1; num >= 0; num--)
		{
			if (smrBuffer.get_Item(num).gameObject.layer == hiddenLayer)
			{
				smrBuffer.RemoveAt(num);
			}
		}
	}

	protected override void OnEnable()
	{
		timer = interval;
		durationTimer = 0f;
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		if (null == characterRoot)
		{
			characterRoot = gameObject;
		}
		RefreshSmrs();
		AzurRendererData azurRendererData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
		Shader shader = ((!(azurRendererData != null) || !(azurRendererData.shaders.effectghost != null)) ? Shader.Find("Lens Render Pipeline/Effect/Ghost") : azurRendererData.shaders.effectghost);
		if (null == material)
		{
			material = new Material(shader);
		}
		BiologyAvatar componentInChildren = characterRoot.transform.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren != null)
		{
			hipObject = componentInChildren.GetBoneByIndex(2);
		}
		trigger = true;
	}

	private void OnDisable()
	{
		Reset();
	}

	private void OnDestroy()
	{
		Reset();
	}

	private void Reset()
	{
		for (int num = ghosts.Count - 1; num >= 0; num--)
		{
			DestroyGhost(ghosts.get_Item(num));
			ghosts.RemoveAt(num);
		}
		ghosts.Clear();
		smrBuffer.Clear();
		timer = 0f;
		durationTimer = 0f;
		props = null;
		trigger = false;
	}

	private void LateUpdate()
	{
		if (characterRoot == null)
		{
			if (ghosts.Count > 0)
			{
				Reset();
				GhostEffectManager.ReportDiagnostics("CharacterRootLost");
			}
			return;
		}
		if (trigger && characterRoot.activeSelf)
		{
			if (timer >= interval)
			{
				CreateGhost();
				timer = 0f;
			}
			if (Application.isPlaying)
			{
				if (Singleton<EntityManager>.isInstanced && EntityManager.ControllingEntity != null)
				{
					timer += EntityManager.ControllingEntity.entity.deltaTime;
					durationTimer += EntityManager.ControllingEntity.entity.deltaTime;
				}
				else
				{
					timer += Time.deltaTime;
					durationTimer += Time.deltaTime;
				}
			}
			else
			{
				timer += Time.deltaTime;
				durationTimer += Time.deltaTime;
			}
			if (durationTimer > effectDuration)
			{
				trigger = false;
			}
		}
		else
		{
			timer = interval;
			durationTimer = 0f;
		}
		UpdateGhost();
	}

	private void DestroyGhost(GhostData data)
	{
		GhostEffectManager.usingCount--;
		if (Singleton<GhostEffectManager>.isInstanced)
		{
			GhostEffectManager.Free(data);
			return;
		}
		_RealDestroyGhost(data);
		GhostEffectManager.ReportDiagnostics("DirectDestroyNoManager");
	}

	public static void _RealDestroyGhostCombineInstance(CombineInstance[] combine)
	{
		if (combine == null)
		{
			return;
		}
		for (int i = 0; i < combine.Length; i++)
		{
			CombineInstance combineInstance = combine[i];
			if (combineInstance.mesh != null)
			{
				AssetManager.Instance.DestroyNewAsset(combine[i].mesh);
				combine[i].mesh = null;
			}
		}
	}

	public static void _RealDestroyGhost(GhostData data)
	{
		if (data == null)
		{
			return;
		}
		_RealDestroyGhostCombineInstance(data.combine);
		if (data.filter != null && data.filter.sharedMesh != null)
		{
			AssetManager.Instance.DestroyNewAsset(data.filter.sharedMesh);
			data.filter.sharedMesh = null;
		}
		Renderer renderer = data.renderer;
		if (renderer != null)
		{
			Material sharedMaterial = renderer.sharedMaterial;
			if (sharedMaterial != null)
			{
				CoreUtils.Destroy(sharedMaterial);
				renderer.sharedMaterial = null;
			}
		}
		if (data.root != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(data.root);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(data.root);
			}
		}
	}

	private GhostData GetOrCreateGhost()
	{
		GhostData ghostData = null;
		bool flag = true;
		if (Singleton<GhostEffectManager>.isInstanced)
		{
			if (!GhostEffectManager.acceptingGhosts)
			{
				return null;
			}
			ghostData = GhostEffectManager.Get();
			flag = ghostData != null || GhostEffectManager.CheckCountLimit();
		}
		if ((ghostData == null) & flag)
		{
			ghostData = new GhostData();
			try
			{
				ghostData.root = new GameObject("Ghost");
				ghostData.filter = ghostData.root.AddComponent<MeshFilter>();
				ghostData.renderer = ghostData.root.AddComponent<MeshRenderer>();
				ghostData.renderer.sharedMaterial = new Material(material);
				ghostData.filter.sharedMesh = AssetManager.Instance.NewMesh("GhostEffect Ghost");
				ghostData.renderer.sortingOrder = 100;
				ghostData.mainColor = new Gradient();
				ghostData.secondColor = new Gradient();
				ghostData.hipsRootMatrix4X4 = Matrix4x4.zero;
			}
			catch (Exception)
			{
				_RealDestroyGhost(ghostData);
				_ = GhostEffectManager.diagnosticLoggingEnabled;
				throw;
			}
		}
		if (ghostData != null)
		{
			ghostData.effectTimer = 0f;
			ghostData.root.SetActive(value: true);
			GhostEffectManager.usingCount++;
		}
		return ghostData;
	}

	private void CreateGhost()
	{
		CreateGhost_Cycle();
	}

	private void CreateGhost_Cycle()
	{
		if (material == null)
		{
			return;
		}
		RefreshSmrs();
		if (smrBuffer.Count == 0)
		{
			return;
		}
		GhostData orCreateGhost = GetOrCreateGhost();
		if (orCreateGhost == null)
		{
			return;
		}
		try
		{
			if (orCreateGhost.combine == null || orCreateGhost.combine.Length != smrBuffer.Count)
			{
				_RealDestroyGhostCombineInstance(orCreateGhost.combine);
				orCreateGhost.combine = new CombineInstance[smrBuffer.Count];
			}
			for (int i = 0; i < smrBuffer.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = smrBuffer.get_Item(i);
				if (orCreateGhost.combine[i].mesh == null)
				{
					orCreateGhost.combine[i].mesh = AssetManager.Instance.NewMesh("GhostEffect Combine");
				}
				orCreateGhost.combine[i].mesh.indexFormat = ((skinnedMeshRenderer.sharedMesh.vertexCount > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
				skinnedMeshRenderer.BakeMesh(orCreateGhost.combine[i].mesh);
				orCreateGhost.combine[i].transform = skinnedMeshRenderer.transform.localToWorldMatrix;
			}
			MeshFilter filter = orCreateGhost.filter;
			int num = 0;
			for (int j = 0; j < orCreateGhost.combine.Length; j++)
			{
				num += orCreateGhost.combine[j].mesh.vertexCount;
			}
			filter.sharedMesh.indexFormat = ((num > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
			filter.sharedMesh.CombineMeshes(orCreateGhost.combine);
			orCreateGhost.root.transform.SetParent(characterRoot.transform);
			orCreateGhost.root.transform.localPosition -= new Vector3(offset.x, offset.y, offset.z).normalized * offset.w;
			orCreateGhost.root.transform.SetParent(null);
			if (hipObject != null)
			{
				orCreateGhost.hipsRootMatrix4X4 = hipObject.transform.localToWorldMatrix.inverse;
			}
			Gradient gradient = orCreateGhost.mainColor;
			GradientAlphaKey[] alphaKeys = mainColor.alphaKeys;
			if (alphaKeys.Length != 0)
			{
				alphaKeys[0].alpha = alphaKeys[0].alpha * curve.Evaluate(Mathf.Clamp01(durationTimer / effectDuration));
			}
			gradient.SetKeys(mainColor.colorKeys, alphaKeys);
			Gradient gradient2 = orCreateGhost.secondColor;
			GradientAlphaKey[] alphaKeys2 = secondColor.alphaKeys;
			if (alphaKeys2.Length != 0)
			{
				alphaKeys2[0].alpha = alphaKeys2[0].alpha * curve.Evaluate(Mathf.Clamp01(durationTimer / effectDuration));
			}
			gradient2.SetKeys(secondColor.colorKeys, alphaKeys2);
			orCreateGhost.effectTimer = 0f;
			ghosts.Add(orCreateGhost);
		}
		catch (Exception)
		{
			GhostEffectManager.usingCount--;
			_RealDestroyGhost(orCreateGhost);
			if (GhostEffectManager.diagnosticLoggingEnabled)
			{
				GhostEffectManager.ReportDiagnostics("CreateRollback");
			}
			throw;
		}
	}

	private void UpdateGhost()
	{
		for (int num = ghosts.Count - 1; num >= 0; num--)
		{
			if (ghosts.get_Item(num).effectTimer >= duration)
			{
				DestroyGhost(ghosts.get_Item(num));
				ghosts.RemoveAt(num);
			}
		}
		if (ghosts.Count != 0)
		{
			float num2 = fresnelPower;
			float num3 = fresnelScale;
			Color color = fresnelColor;
			Color color2 = fresnelSecondColor;
			float num4 = fresnelGradientThreshold;
			float num5 = fresnelGradientPower;
			float num6 = gradientThreshold;
			float num7 = gradientPower;
			Texture maskMap = mask;
			float maskScale = maskMapScale;
			float num8 = 0f;
			num8 = fresnelMode switch
			{
				FresnelMode.Normal => 0f, 
				FresnelMode.Additive => 1f, 
				FresnelMode.Soild => 2f, 
				FresnelMode.Mask => 3f, 
				FresnelMode.Gradient => 4f, 
				_ => 0f, 
			};
			float num9 = 0f;
			num9 = gradientDir switch
			{
				GradientDir.X => 0f, 
				GradientDir.Y => 1f, 
				GradientDir.Z => 2f, 
				_ => 0f, 
			};
			float deltaTime = Time.deltaTime;
			if (Application.isPlaying && Singleton<EntityManager>.isInstanced && EntityManager.ControllingEntity != null)
			{
				deltaTime = EntityManager.ControllingEntity.entity.deltaTime;
			}
			for (int i = 0; i < ghosts.Count; i++)
			{
				GhostData ghostData = ghosts.get_Item(i);
				float time = ghostData.effectTimer / duration;
				Color color3 = ghostData.mainColor.Evaluate(time);
				Color color4 = ghostData.secondColor.Evaluate(time);
				Matrix4x4 hipsRootMatrix4X = ghostData.hipsRootMatrix4X4;
				ghostData.renderer.AZGetPropertyBlock("GhostEffect", props);
				EffectUtility.SetGhostFrame(props, new EffectUtility.GhostFrameArgs
				{
					color = color3,
					secondColor = color4,
					hipsMatrix = hipsRootMatrix4X,
					common = new EffectUtility.GhostCommonArgs
					{
						gradientThreshold = num6,
						gradientPower = num7,
						maskMap = maskMap,
						maskScale = maskScale,
						fresnelPower = num2,
						fresnelScale = num3,
						fresnelColor = color,
						fresnelSecondColor = color2,
						fresnelGradientThreshold = num4,
						fresnelGradientPower = num5,
						fresnelMode = num8,
						gradientDir = num9
					}
				});
				ghostData.renderer.AZSetPropertyBlock("GhostEffect", props);
				ghostData.effectTimer += deltaTime;
			}
		}
	}

	protected override void Bind(IModel model)
	{
		characterRoot = model.gameObject;
		RefreshSmrs();
	}

	protected override void UnBind()
	{
	}
}
