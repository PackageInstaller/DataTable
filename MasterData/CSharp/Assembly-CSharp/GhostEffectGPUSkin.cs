using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using GPUSkinInstancing;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class GhostEffectGPUSkin : SubEffectBase
{
	public struct AnimBufferData
	{
		public Color mainColor;

		public Color secondColor;

		public Matrix4x4 objectMatrix;

		public Matrix4x4 hipsRootMatrix;

		public Vector4 animData;
	}

	public class GhostData
	{
		public Transform transform;

		public Gradient mainColor;

		public Gradient secondColor;

		public AnimBufferData animBufferData;

		public float effectTimer;

		public GameObject root;

		public Matrix4x4 hipsRootMatrix4X4;

		public MeshFilter filter;

		public Renderer renderer;

		public float poolTime;

		public CombineInstance[] combine;
	}

	[Header("Renderer")]
	public GameObject characterRoot;

	private readonly List<SkinnedMeshRenderer> smrBuffer = new List<SkinnedMeshRenderer>(16);

	[Header("Ghost Effect")]
	public GPUSkinAnimInfoGroup animInfoGroup;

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

	public GhostFresnelMode fresnelMode;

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

	public GhosGradientDir gradientDir = GhosGradientDir.Y;

	private Dictionary<string, int> runTimeStateToId;

	private float timer;

	private float durationTimer;

	private List<GhostData> ghosts = new List<GhostData>();

	private int maxGhostCount = 10;

	private List<AnimBufferData> animBufferDataList = new List<AnimBufferData>();

	private ComputeBuffer gpuSkinBuffer;

	private static readonly int gpuSkinBufferId = Shader.PropertyToID("_InstancedData");

	private MaterialPropertyBlock props;

	private IModel m_model;

	private Transform hipObject;

	private PlayableAnimator animator;

	private static readonly int skinTexture = Shader.PropertyToID("_GPUSkinAnimTexture");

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
		if (!Application.isPlaying)
		{
			return;
		}
		timer = interval;
		durationTimer = 0f;
		trigger = true;
		if (runTimeStateToId == null && animInfoGroup != null)
		{
			runTimeStateToId = new Dictionary<string, int>();
			for (int i = 0; i < animInfoGroup.animInfoList.Count; i++)
			{
				runTimeStateToId.Add(animInfoGroup.animInfoList.get_Item(i).animName, i);
			}
		}
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		if (animBufferDataList.Capacity < maxGhostCount)
		{
			animBufferDataList.Capacity = maxGhostCount;
		}
		durationTimer = 0f;
		if (null == characterRoot)
		{
			characterRoot = gameObject;
		}
		BiologyAvatar componentInChildren = characterRoot.transform.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren != null)
		{
			hipObject = componentInChildren.GetBoneByIndex(2);
			animator = componentInChildren.animator;
		}
		int stride = 176;
		gpuSkinBuffer = new ComputeBuffer(maxGhostCount, stride);
		GC.SuppressFinalize(gpuSkinBuffer);
	}

	private void OnDisable()
	{
		Reset();
	}

	private void OnDestroy()
	{
		Reset();
	}

	public void Reset()
	{
		for (int num = ghosts.Count - 1; num >= 0; num--)
		{
			_ = Application.isPlaying;
			ghosts.RemoveAt(num);
		}
		ghosts.Clear();
		props = null;
		timer = 0f;
		durationTimer = 0f;
		gpuSkinBuffer?.Dispose();
		gpuSkinBuffer = null;
	}

	private void CreateGhost()
	{
		if (animator == null || runTimeStateToId == null)
		{
			return;
		}
		PlayableAnimator.PlayableCurrentInfo currentPlayInfo = animator.GetCurrentPlayInfo();
		if (!runTimeStateToId.TryGetValue(currentPlayInfo.curState, out var value))
		{
			return;
		}
		float currentFrame = (float)(animInfoGroup.animInfoList.get_Item(value).frameRange.y - animInfoGroup.animInfoList.get_Item(value).frameRange.x) * (float)currentPlayInfo.curNormalizedTime + (float)animInfoGroup.animInfoList.get_Item(value).frameRange.x;
		float nextFrame = 0f;
		if (currentPlayInfo.isBlending)
		{
			if (!runTimeStateToId.TryGetValue(currentPlayInfo.preState, out var value2))
			{
				return;
			}
			nextFrame = (float)(animInfoGroup.animInfoList.get_Item(value2).frameRange.y - animInfoGroup.animInfoList.get_Item(value2).frameRange.x) * (float)currentPlayInfo.preNormalizedTime + (float)animInfoGroup.animInfoList.get_Item(value2).frameRange.x;
		}
		CreateGhostData(currentFrame, nextFrame, currentPlayInfo.curWeight, currentPlayInfo.isBlending ? 1 : 0);
	}

	private void CreateEffectGhostEditor()
	{
		CreateGhost_Cycle();
	}

	private void CreateGhostData(float currentFrame, float nextFrame, float weight, float isLerp)
	{
		GhostData ghostData = null;
		if (ghostData == null && ghosts.Count < maxGhostCount)
		{
			Gradient gradient = new Gradient();
			Gradient gradient2 = new Gradient();
			Matrix4x4 zero = Matrix4x4.zero;
			GhostData ghostData2 = new GhostData();
			ghostData2.mainColor = gradient;
			ghostData2.secondColor = gradient2;
			GradientAlphaKey[] alphaKeys = mainColor.alphaKeys;
			if (alphaKeys.Length != 0)
			{
				alphaKeys[0].alpha = alphaKeys[0].alpha * curve.Evaluate(Mathf.Clamp01(durationTimer / effectDuration));
			}
			ghostData2.mainColor.SetKeys(mainColor.colorKeys, alphaKeys);
			GradientAlphaKey[] alphaKeys2 = secondColor.alphaKeys;
			if (alphaKeys2.Length != 0)
			{
				alphaKeys2[0].alpha = alphaKeys2[0].alpha * curve.Evaluate(Mathf.Clamp01(durationTimer / effectDuration));
			}
			ghostData2.secondColor.SetKeys(secondColor.colorKeys, alphaKeys2);
			ghostData2.transform = characterRoot.transform;
			Vector3 normalized = new Vector3(offset.x, offset.y, offset.z).normalized;
			float w = offset.w;
			Vector3 vector = characterRoot.transform.TransformDirection(normalized) * w;
			ghostData2.transform.position = characterRoot.transform.position - vector;
			ghostData2.animBufferData.hipsRootMatrix = zero;
			if (hipObject != null)
			{
				ghostData2.animBufferData.hipsRootMatrix = hipObject.transform.localToWorldMatrix.inverse;
			}
			ghostData2.animBufferData.objectMatrix = characterRoot.transform.localToWorldMatrix;
			ghostData2.animBufferData.animData = new Vector4(currentFrame, nextFrame, weight, isLerp);
			ghostData2.animBufferData.mainColor = Color.white;
			ghostData2.animBufferData.secondColor = Color.white;
			ghostData = ghostData2;
		}
		if (ghostData != null)
		{
			ghostData.effectTimer = 0f;
			ghosts.Add(ghostData);
		}
	}

	private GhostData GetOrCreateGhost()
	{
		GhostData ghostData = null;
		bool flag = true;
		if (Singleton<GhostEffectManager>.isInstanced)
		{
			flag = GhostEffectManager.CheckCountLimit();
		}
		if ((ghostData == null) & flag)
		{
			GameObject gameObject = new GameObject("Ghost");
			Material sharedMaterial = new Material(material);
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			meshFilter.sharedMesh = AssetManager.Instance.NewMesh("GhostEffect Ghost");
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = sharedMaterial;
			meshRenderer.sortingOrder = 100;
			Gradient gradient = new Gradient();
			Gradient gradient2 = new Gradient();
			Matrix4x4 zero = Matrix4x4.zero;
			ghostData = new GhostData
			{
				root = gameObject,
				filter = meshFilter,
				renderer = meshRenderer,
				mainColor = gradient,
				secondColor = gradient2,
				hipsRootMatrix4X4 = zero
			};
		}
		if (ghostData != null)
		{
			ghostData.effectTimer = 0f;
			ghostData.root.SetActive(value: true);
			GhostEffectManager.usingCount++;
		}
		return ghostData;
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
			skinnedMeshRenderer.BakeMesh(orCreateGhost.combine[i].mesh);
			orCreateGhost.combine[i].transform = skinnedMeshRenderer.transform.localToWorldMatrix;
		}
		orCreateGhost.filter.sharedMesh.CombineMeshes(orCreateGhost.combine);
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

	private bool Check()
	{
		if (ghosts == null || ghosts.Count == 0)
		{
			return false;
		}
		if (!animGroupCheck())
		{
			return false;
		}
		return true;
	}

	private bool animGroupCheck()
	{
		if (animInfoGroup == null)
		{
			return false;
		}
		if (animInfoGroup.animInfoList == null || animInfoGroup.animInfoList.Count == 0)
		{
			return false;
		}
		if (animInfoGroup.meshGroup == null || animInfoGroup.meshGroup.Count == 0)
		{
			return false;
		}
		if (animInfoGroup.meshGroup.get_Item(0).mesh == null)
		{
			return false;
		}
		if (animInfoGroup.meshGroup.get_Item(0).materials == null)
		{
			return false;
		}
		if (animInfoGroup.meshGroup.get_Item(0).materials[0] == null)
		{
			return false;
		}
		return true;
	}

	private void DestroyGhost(GhostData data)
	{
		GhostEffectManager.usingCount--;
		if (Singleton<GhostEffectManager>.isInstanced)
		{
			return;
		}
		if (Application.isPlaying)
		{
			_RealDestroyGhost(data);
			return;
		}
		MeshRenderer component = data.root.GetComponent<MeshRenderer>();
		if (component != null)
		{
			Material sharedMaterial = component.sharedMaterial;
			if (sharedMaterial != null)
			{
				CoreUtils.Destroy(sharedMaterial);
				component.sharedMaterial = null;
			}
		}
		UnityEngine.Object.DestroyImmediate(data.root);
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
		_RealDestroyGhostCombineInstance(data.combine);
		if (data.filter != null && data.filter.sharedMesh != null)
		{
			AssetManager.Instance.DestroyNewAsset(data.filter.sharedMesh);
			data.filter.sharedMesh = null;
		}
		MeshRenderer component = data.root.GetComponent<MeshRenderer>();
		if (component != null)
		{
			Material sharedMaterial = component.sharedMaterial;
			if (sharedMaterial != null)
			{
				CoreUtils.Destroy(sharedMaterial);
				component.sharedMaterial = null;
			}
		}
		UnityEngine.Object.Destroy(data.root);
	}

	private void LateUpdate()
	{
		if (characterRoot == null)
		{
			return;
		}
		if (trigger && characterRoot.activeSelf)
		{
			if (timer >= interval)
			{
				if (Application.isPlaying)
				{
					CreateGhost();
				}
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
		if (Application.isPlaying)
		{
			UpdateGhost();
		}
	}

	private void UpdateGhost()
	{
		for (int num = ghosts.Count - 1; num >= 0; num--)
		{
			if (ghosts.get_Item(num).effectTimer >= duration)
			{
				ghosts.RemoveAt(num);
			}
		}
		if (Check())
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
			Texture animationTexture = animInfoGroup.animationTexture;
			float maskScale = maskMapScale;
			float num8 = 0f;
			num8 = fresnelMode switch
			{
				GhostFresnelMode.Normal => 0f, 
				GhostFresnelMode.Additive => 1f, 
				GhostFresnelMode.Soild => 2f, 
				GhostFresnelMode.Mask => 3f, 
				GhostFresnelMode.Gradient => 4f, 
				_ => 0f, 
			};
			float num9 = 0f;
			num9 = gradientDir switch
			{
				GhosGradientDir.X => 0f, 
				GhosGradientDir.Y => 1f, 
				GhosGradientDir.Z => 2f, 
				_ => 0f, 
			};
			animBufferDataList.Clear();
			float deltaTime = Time.deltaTime;
			if (Application.isPlaying && Singleton<EntityManager>.isInstanced && EntityManager.ControllingEntity != null)
			{
				deltaTime = EntityManager.ControllingEntity.entity.deltaTime;
			}
			for (int i = 0; i < ghosts.Count; i++)
			{
				GhostData ghostData = ghosts.get_Item(i);
				float time = ghostData.effectTimer / duration;
				ghostData.animBufferData.mainColor = ghostData.mainColor.Evaluate(time);
				ghostData.animBufferData.secondColor = ghostData.secondColor.Evaluate(time);
				animBufferDataList.Add(ghostData.animBufferData);
				ghostData.effectTimer += deltaTime;
			}
			gpuSkinBuffer.SetData(animBufferDataList);
			EffectUtility.SetGhostCommon(props, new EffectUtility.GhostCommonArgs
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
			});
			if (animationTexture != null)
			{
				props.SetTexture(skinTexture, animationTexture);
			}
			props.SetBuffer(gpuSkinBufferId, gpuSkinBuffer);
			Bounds bounds = new Bounds(characterRoot.transform.position, characterRoot.transform.lossyScale * 5f);
			if (gameObject.layer != 13)
			{
				Graphics.DrawMeshInstancedProcedural(animInfoGroup.meshGroup.get_Item(0).mesh, 0, animInfoGroup.meshGroup.get_Item(0).materials[0], bounds, ghosts.Count, props);
			}
		}
	}

	private void UpdateGhostEffect()
	{
		for (int num = ghosts.Count - 1; num >= 0; num--)
		{
			if (ghosts.get_Item(num).effectTimer >= duration)
			{
				DestroyGhost(ghosts.get_Item(num));
				ghosts.RemoveAt(num);
			}
		}
		for (int i = 0; i < ghosts.Count; i++)
		{
			float time = ghosts.get_Item(i).effectTimer / duration;
			Color color = ghosts.get_Item(i).mainColor.Evaluate(time);
			Color color2 = ghosts.get_Item(i).secondColor.Evaluate(time);
			float num2 = fresnelPower;
			float num3 = fresnelScale;
			Color color3 = fresnelColor;
			Color color4 = fresnelSecondColor;
			float num4 = fresnelGradientThreshold;
			float num5 = fresnelGradientPower;
			float num6 = gradientThreshold;
			float num7 = gradientPower;
			Texture maskMap = mask;
			float maskScale = maskMapScale;
			float num8 = 0f;
			num8 = fresnelMode switch
			{
				GhostFresnelMode.Normal => 0f, 
				GhostFresnelMode.Additive => 1f, 
				GhostFresnelMode.Soild => 2f, 
				GhostFresnelMode.Mask => 3f, 
				GhostFresnelMode.Gradient => 4f, 
				_ => 0f, 
			};
			float num9 = 0f;
			num9 = gradientDir switch
			{
				GhosGradientDir.X => 0f, 
				GhosGradientDir.Y => 1f, 
				GhosGradientDir.Z => 2f, 
				_ => 0f, 
			};
			Matrix4x4 hipsRootMatrix4X = ghosts.get_Item(i).hipsRootMatrix4X4;
			ghosts.get_Item(i).renderer.AZGetPropertyBlock("GhostEffect", props);
			EffectUtility.SetGhostFrame(props, new EffectUtility.GhostFrameArgs
			{
				color = color,
				secondColor = color2,
				hipsMatrix = hipsRootMatrix4X,
				common = new EffectUtility.GhostCommonArgs
				{
					gradientThreshold = num6,
					gradientPower = num7,
					maskMap = maskMap,
					maskScale = maskScale,
					fresnelPower = num2,
					fresnelScale = num3,
					fresnelColor = color3,
					fresnelSecondColor = color4,
					fresnelGradientThreshold = num4,
					fresnelGradientPower = num5,
					fresnelMode = num8,
					gradientDir = num9
				}
			});
			ghosts.get_Item(i).renderer.AZSetPropertyBlock("GhostEffect", props);
			if (Application.isPlaying)
			{
				if (Singleton<EntityManager>.isInstanced && EntityManager.ControllingEntity != null)
				{
					ghosts.get_Item(i).effectTimer += EntityManager.ControllingEntity.entity.deltaTime;
				}
				else
				{
					ghosts.get_Item(i).effectTimer += Time.deltaTime;
				}
			}
			else
			{
				ghosts.get_Item(i).effectTimer += Time.deltaTime;
			}
		}
	}

	protected override void Bind(IModel model)
	{
		characterRoot = model.gameObject;
		BiologyAvatar componentInChildren = characterRoot.transform.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren != null)
		{
			hipObject = componentInChildren.GetBoneByIndex(2);
			animator = componentInChildren.animator;
		}
	}

	protected override void UnBind()
	{
	}
}
