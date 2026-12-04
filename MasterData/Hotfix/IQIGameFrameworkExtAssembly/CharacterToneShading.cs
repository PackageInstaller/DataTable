using System;
using System.Collections.Generic;
using IQIGame.Extension;
using IQIGame.Extension.Transfer;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.GamePlay;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;

[ExecuteAlways]
[IQIGameSign("角色表情包", GameRender.PropertyType.None, 4, null)]
public class CharacterToneShading : MonoBehaviour, ICompnentParams, ITransferPropertyTarget, IDeferredTransferPropertyTarget, IMaterialSourceProvider
{
	[Tooltip("重要角色仅在全局 PlanarShadow 开关开启时更新平面阴影参数；普通 NPC 不受该开关限制。")]
	public bool IsImportantCharacter;

	[Tooltip("对所有角色生效，通过 _WorldRootCenter.w 关闭当前角色的平面阴影。")]
	public bool ClosePlanarShadow;

	[Space(5f)]
	public bool ApplyEmoji;

	public SkinnedMeshRenderer emojiSkinned;

	public Material emojiMaterial;

	[Range(0f, 16f)]
	[IQIGameSign("眼睛索引", GameRender.PropertyType.Int, 1, null)]
	public int EyeIndex;

	[Range(0f, 16f)]
	[IQIGameSign("嘴巴索引", GameRender.PropertyType.Int, 1, null)]
	public int MouthIndex;

	[Space(10f)]
	[Tooltip("显式配置本角色的 Renderer，组件不会自动查找自身或子节点。")]
	public Renderer[] meshRenderers;

	private OperableCharacter operableCharacter;

	private BehaviorFeatureComp timelineComp;

	private List<Material> mats = new List<Material>();

	private Action materialInstancedCall;

	private Dictionary<int, int> _materialSourceIds;

	private bool _materialStateApplied;

	private float _lastWorldRootHeight;

	private bool _lastClosePlanarShadow;

	private int lastEyeIndex = -1;

	private int lastMouthIndex = -1;

	private bool _hasEyeIndex;

	private bool _hasMouthIndex;

	private readonly List<Material> _emojiRuntimeMaterials = new List<Material>();

	private Mesh emojiMesh;

	private bool _emojiInitialized;

	private int eyeBlendShapeIndex = -1;

	private int mouthBlendShapeIndex = -1;

	private bool ValidCharacter
	{
		get
		{
			if (enabled && MeshRendererCount > 0)
			{
				return MaterialCount > 0;
			}
			return false;
		}
	}

	private int MeshRendererCount
	{
		get
		{
			if (meshRenderers != null)
			{
				return meshRenderers.Length;
			}
			return 0;
		}
	}

	private int MaterialCount => mats.Count;

	private void Awake()
	{
		PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
		if (component != null)
		{
			component.playOnAwake = false;
		}
		operableCharacter = GetComponent<OperableCharacter>();
		timelineComp = GetComponent<BehaviorFeatureComp>();
	}

	private void OnEnable()
	{
		CharacterToneManager.Instance.Register(this);
	}

	private void OnDisable()
	{
		CharacterToneManager.Instance.Unregister(this);
	}

	private void OnDestroy()
	{
		materialInstancedCall?.Invoke();
		materialInstancedCall = null;
		mats?.Clear();
		_materialSourceIds?.Clear();
	}

	internal void UpdatePlanarShadows()
	{
		if (IsImportantCharacter && !GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.PlanarShadow))
		{
			_materialStateApplied = false;
		}
		else
		{
			if (!ValidCharacter)
			{
				return;
			}
			try
			{
				Vector3 position = transform.position;
				bool closePlanarShadow = ClosePlanarShadow;
				bool num = !_materialStateApplied || _lastWorldRootHeight != position.y;
				bool flag = !_materialStateApplied || _lastClosePlanarShadow != closePlanarShadow;
				if (!num && !flag)
				{
					return;
				}
				Vector4 value = new Vector4(position.x, position.y, position.z, closePlanarShadow ? 1f : 0f);
				for (int i = 0; i < mats.Count; i++)
				{
					Material material = mats.get_Item(i);
					if (material.HasProperty(CharacterToneManager.WorldRootCenterId))
					{
						material.SetVector(CharacterToneManager.WorldRootCenterId, value);
					}
				}
				_lastWorldRootHeight = value.y;
				_lastClosePlanarShadow = closePlanarShadow;
				_materialStateApplied = true;
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
			}
		}
	}

	internal void InitializeEmoji()
	{
		_emojiInitialized = true;
		emojiMesh = ((ApplyEmoji && emojiSkinned != null) ? emojiSkinned.sharedMesh : null);
		eyeBlendShapeIndex = ((emojiMesh != null) ? emojiMesh.GetBlendShapeIndex("eye_1") : (-1));
		mouthBlendShapeIndex = ((emojiMesh != null) ? emojiMesh.GetBlendShapeIndex("mouth_1") : (-1));
		_hasEyeIndex = emojiMaterial != null && emojiMaterial.HasProperty(CharacterToneManager.EyeIndexId);
		_hasMouthIndex = emojiMaterial != null && emojiMaterial.HasProperty(CharacterToneManager.MouthIndexId);
		_emojiRuntimeMaterials.Clear();
		if (!(emojiMesh != null) || !(emojiMaterial != null) || (!_hasEyeIndex && !_hasMouthIndex))
		{
			return;
		}
		if (mats.Count == 0)
		{
			RefreshMaterials();
		}
		int sourceMaterialId = ((IMaterialSourceProvider)this).GetSourceMaterialId(emojiMaterial.GetInstanceID());
		Material[] sharedMaterials = emojiSkinned.sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			if (material != null && mats.Contains(material) && ((IMaterialSourceProvider)this).GetSourceMaterialId(material.GetInstanceID()) == sourceMaterialId && !_emojiRuntimeMaterials.Contains(material))
			{
				_emojiRuntimeMaterials.Add(material);
			}
		}
		if (_emojiRuntimeMaterials.Count == 0)
		{
			LogGame.LogError("Emoji runtime material missing: " + name + "，请确认表情 Renderer 已配置到 meshRenderers，且材质匹配。");
		}
	}

	internal void SetEmoji()
	{
		if (!ApplyEmoji || emojiSkinned == null || emojiMesh == null)
		{
			return;
		}
		if (emojiMaterial != null && (_hasEyeIndex || _hasMouthIndex))
		{
			foreach (Material emojiRuntimeMaterial in _emojiRuntimeMaterials)
			{
				if (_hasEyeIndex && emojiRuntimeMaterial.GetInt(CharacterToneManager.EyeIndexId) != EyeIndex)
				{
					emojiRuntimeMaterial.SetInt(CharacterToneManager.EyeIndexId, EyeIndex);
				}
				if (_hasMouthIndex && emojiRuntimeMaterial.GetInt(CharacterToneManager.MouthIndexId) != MouthIndex)
				{
					emojiRuntimeMaterial.SetInt(CharacterToneManager.MouthIndexId, MouthIndex);
				}
			}
		}
		else if (emojiMaterial == null && (EyeIndex != lastEyeIndex || MouthIndex != lastMouthIndex))
		{
			LogGame.LogError($"Emoji Material Error : {emojiMaterial}");
		}
		lastEyeIndex = EyeIndex;
		lastMouthIndex = MouthIndex;
		float num = ((EyeIndex > 0) ? 100f : 0f);
		if (eyeBlendShapeIndex >= 0 && emojiSkinned.GetBlendShapeWeight(eyeBlendShapeIndex) != num)
		{
			emojiSkinned.SetBlendShapeWeight(eyeBlendShapeIndex, num);
		}
		if (mouthBlendShapeIndex >= 0 && emojiSkinned.GetBlendShapeWeight(mouthBlendShapeIndex) != num)
		{
			emojiSkinned.SetBlendShapeWeight(mouthBlendShapeIndex, num);
		}
	}

	public bool HasTransferProperty(TransferMixKey key)
	{
		if (key.valueType != GameRender.PropertyType.Int)
		{
			return false;
		}
		if (!(key.propertyKey == "EyeIndex"))
		{
			return key.propertyKey == "MouthIndex";
		}
		return true;
	}

	public TransferMixValue GetTransferProperty(TransferMixKey key)
	{
		if (!HasTransferProperty(key))
		{
			return default;
		}
		return new TransferMixValue
		{
			iValue = ((key.propertyKey == "EyeIndex") ? EyeIndex : MouthIndex)
		};
	}

	public void SetTransferProperty(TransferMixKey key, TransferMixValue value)
	{
		if (SetTransferPropertyValue(key, value))
		{
			if (!_emojiInitialized)
			{
				InitializeEmoji();
			}
			SetEmoji();
		}
	}

	public void SetDeferredTransferProperty(TransferMixKey key, TransferMixValue value)
	{
		if (SetTransferPropertyValue(key, value) && (!Application.isPlaying || !isActiveAndEnabled))
		{
			if (!_emojiInitialized)
			{
				InitializeEmoji();
			}
			SetEmoji();
		}
	}

	private bool SetTransferPropertyValue(TransferMixKey key, TransferMixValue value)
	{
		if (!HasTransferProperty(key))
		{
			return false;
		}
		int num = Mathf.Clamp(value.iValue, 0, 16);
		if (key.propertyKey == "EyeIndex")
		{
			EyeIndex = num;
		}
		else
		{
			MouthIndex = num;
		}
		return true;
	}

	public void SetParams(string param)
	{
		if (float.TryParse(param, out var result) && result > 0f)
		{
			if (operableCharacter == null)
			{
				operableCharacter = gameObject.GetOrAddComponent<OperableCharacter>();
			}
			operableCharacter.RadiusGrass = result;
		}
	}

	int IMaterialSourceProvider.GetSourceMaterialId(int materialId)
	{
		if (_materialSourceIds == null || !_materialSourceIds.TryGetValue(materialId, out var value))
		{
			return materialId;
		}
		return value;
	}

	void IMaterialSourceProvider.RecordMaterialSource(int materialId, int sourceMaterialId)
	{
		if (_materialSourceIds == null)
		{
			_materialSourceIds = new Dictionary<int, int>();
		}
		_materialSourceIds.set_Item(materialId, sourceMaterialId);
	}

	internal void RefreshMaterials(bool rebuild = false)
	{
		if (rebuild)
		{
			materialInstancedCall?.Invoke();
			materialInstancedCall = null;
			mats.Clear();
		}
		if (materialInstancedCall == null)
		{
			materialInstancedCall = GameRender.TryFindMaterialsByRenderer(meshRenderers, mats, null, this);
		}
		_materialStateApplied = false;
	}
}
