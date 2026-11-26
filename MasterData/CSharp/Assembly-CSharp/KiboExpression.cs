using System.Collections.Generic;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
[ControlExecuteInEditor]
public class KiboExpression : MonoManualUpdate
{
	public enum ELayer
	{
		ENormal,
		EStory
	}

	public enum EEmoteLayer
	{
		Default,
		AnimatorLineDefault,
		Alert,
		AnimTimeline,
		High
	}

	private const float TEXTURE_TILE_SIZE = 0.25f;

	private const int GRID_SIZE = 4;

	public Renderer eyeRenderer;

	[SerializeField]
	private List<Renderer> eyeRendererList = new List<Renderer>();

	public EmoteIndexType EyeIndexNew = EmoteIndexType.Normal;

	private Setter<EmoteIndexType, EEmoteLayer> m_eyeIndexSetter;

	public int EyeIndex = 1;

	private int last_EyeIndex = -1;

	private List<int?> eyeMatIds;

	private Setter<bool, ELayer> m_eyeControl;

	public Renderer mouthRenderer;

	[SerializeField]
	private List<Renderer> mouthRendererList = new List<Renderer>();

	public EmoteIndexType MouthIndexNew = EmoteIndexType.Normal;

	private Setter<EmoteIndexType, EEmoteLayer> m_mouthIndexSetter;

	public int MouthIndex = 1;

	private int last_MouthIndex = -1;

	private List<int?> mouthMatIds;

	private Setter<bool, ELayer> m_mouthControl;

	private bool _lastEnableExpressionMaskColor;

	private float _lastExpressionMaskIntensity;

	public Renderer faceRenderer;

	public bool EnalbeExpressionMaskColor;

	public float ExpressionMaskIntensity;

	private BiologyAvatar m_biologyAvatar;

	private Setter<EmoteIndexType, EEmoteLayer> eyeIndexSetter
	{
		get
		{
			if (m_eyeIndexSetter == null)
			{
				m_eyeIndexSetter = SetterStorage.GetEnumSetter<EmoteIndexType, EEmoteLayer>((EmoteIndexType)0);
				m_eyeIndexSetter.TryApply(EyeIndexNew, EEmoteLayer.Default);
			}
			return m_eyeIndexSetter;
		}
	}

	private bool hadSetEye => m_eyeControl?.value ?? false;

	private Setter<EmoteIndexType, EEmoteLayer> mouthIndexSetter
	{
		get
		{
			if (m_mouthIndexSetter == null)
			{
				m_mouthIndexSetter = SetterStorage.GetEnumSetter<EmoteIndexType, EEmoteLayer>((EmoteIndexType)0);
				m_mouthIndexSetter.TryApply(MouthIndexNew, EEmoteLayer.Default);
			}
			return m_mouthIndexSetter;
		}
	}

	public bool hadSetMouth => m_mouthControl?.value ?? false;

	public bool LockExpression { get; set; }

	public override string ClassName => "KiboExpression";

	public override int UpdateInterval { get; set; } = 1;

	public int GetEyeIndex()
	{
		return EyeIndex;
	}

	public int GetMouthIndex()
	{
		return MouthIndex;
	}

	public void SetEyeAndMouth(int index, EEmoteLayer emoteLayer = EEmoteLayer.Default)
	{
		SetEye(index, emoteLayer);
		SetMouth(index, emoteLayer);
	}

	public void RemoveEyeAndMouthLayer(EEmoteLayer emoteLayer)
	{
		RemoveEyeLayer(emoteLayer);
		RemoveMouthLayer(emoteLayer);
	}

	public void SetEye(int index, EEmoteLayer emoteLayer = EEmoteLayer.Default)
	{
		eyeIndexSetter.TryApply((EmoteIndexType)index, emoteLayer);
		UpdateEyeIndex();
	}

	public void RemoveEyeLayer(EEmoteLayer emoteLayer)
	{
		eyeIndexSetter.Cancel(emoteLayer);
		UpdateEyeIndex();
	}

	private void UpdateEyeIndex()
	{
		EmoteIndexType value = eyeIndexSetter.value;
		if (value != EyeIndexNew && !LockExpression)
		{
			EyeIndexNew = value;
			UpdateEye();
		}
	}

	private void UpdateEye()
	{
		bool result = EyeIndexNew != EmoteIndexType.Normal;
		ApplyEyeControl(result, ELayer.ENormal);
		MarkDirty();
		RefreshOldPathIfNeeded();
	}

	public void SetMouth(int index, EEmoteLayer emoteLayer = EEmoteLayer.Default)
	{
		mouthIndexSetter.TryApply((EmoteIndexType)index, emoteLayer);
		UpdateMouthIndex();
	}

	public void RemoveMouthLayer(EEmoteLayer emoteLayer)
	{
		mouthIndexSetter.Cancel(emoteLayer);
		UpdateMouthIndex();
	}

	private void UpdateMouthIndex()
	{
		EmoteIndexType value = mouthIndexSetter.value;
		if (value != MouthIndexNew && !LockExpression)
		{
			MouthIndexNew = value;
			UpdateMouth();
		}
	}

	private void UpdateMouth()
	{
		MouthIndex = (int)MouthIndexNew;
		bool result = MouthIndexNew != EmoteIndexType.Normal;
		ApplyMouthControl(result, ELayer.ENormal);
		MarkDirty();
		RefreshOldPathIfNeeded();
	}

	public void SetControl(bool result, ELayer layer)
	{
		SetMouthControl(result, layer);
		SetEyeControl(result, layer);
		MarkDirty();
		RefreshOldPathIfNeeded();
	}

	public void CancelControl(ELayer layer)
	{
		CancelMouthControl(layer);
		CancelEyeControl(layer);
		MarkDirty();
		RefreshOldPathIfNeeded();
	}

	public void SetEyeControl(bool result, ELayer layer)
	{
		ApplyEyeControl(result, layer);
	}

	private void ApplyEyeControl(bool result, ELayer layer)
	{
		if (m_eyeControl == null)
		{
			m_eyeControl = SetterStorage.GetEnumSetter<bool, ELayer>(defVal: false);
		}
		m_eyeControl.TryApply(result, layer);
		MarkDirty();
	}

	public void CancelEyeControl(ELayer layer)
	{
		m_eyeControl?.Cancel(layer);
		MarkDirty();
	}

	public void SetMouthControl(bool result, ELayer layer)
	{
		ApplyMouthControl(result, layer);
	}

	private void ApplyMouthControl(bool result, ELayer layer)
	{
		if (m_mouthControl == null)
		{
			m_mouthControl = SetterStorage.GetEnumSetter<bool, ELayer>(defVal: false);
		}
		m_mouthControl.TryApply(result, layer);
		MarkDirty();
	}

	public void CancelMouthControl(ELayer layer)
	{
		m_mouthControl?.Cancel(layer);
		MarkDirty();
	}

	public void AutoFindRenderer()
	{
		eyeRendererList = new List<Renderer>();
		mouthRendererList = new List<Renderer>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.name == "mesh_bodytrans" || renderer.name.Contains("mesh_bodyeye"))
			{
				eyeRendererList.Add(renderer);
			}
			if (renderer.name == "mesh_bodytrans01" || renderer.name.Contains("mesh_bodymouth"))
			{
				mouthRendererList.Add(renderer);
			}
			if (renderer.name == "mesh_body09")
			{
				faceRenderer = renderer;
			}
		}
		eyeRenderer = ((eyeRendererList.Count > 0) ? eyeRendererList.get_Item(0) : null);
		mouthRenderer = ((mouthRendererList.Count > 0) ? mouthRendererList.get_Item(0) : null);
		MarkDirty();
	}

	protected override void OnEnable()
	{
		EnsureNativeFallbackDriver();
		InitRendererToList();
		RegisterAvatarPartUpdate();
		base.OnEnable();
	}

	private void InitRendererToList()
	{
		if (eyeRendererList != null && eyeRendererList.Count == 0 && eyeRenderer != null)
		{
			eyeRendererList.Add(eyeRenderer);
		}
		if (mouthRendererList != null && mouthRendererList.Count == 0 && mouthRenderer != null)
		{
			mouthRendererList.Add(mouthRenderer);
		}
	}

	private void OnDestroy()
	{
		UnregisterAvatarPartUpdate();
		SetterStorage.ReleaseSetter(m_eyeIndexSetter);
		SetterStorage.ReleaseSetter(m_mouthIndexSetter);
		SetterStorage.ReleaseSetter(m_eyeControl);
		SetterStorage.ReleaseSetter(m_mouthControl);
	}

	protected override void OnDisable()
	{
		UnregisterAvatarPartUpdate();
		if (!LockExpression)
		{
			EyeIndex = 0;
			last_EyeIndex = 0;
			MouthIndex = 0;
			last_MouthIndex = 0;
			if (eyeRendererList != null)
			{
				foreach (Renderer eyeRenderer in eyeRendererList)
				{
					if ((bool)eyeRenderer)
					{
						EffectUtility.SetBaseMapOffset(eyeRenderer, new Vector4(1f, 1f, 0f, 0f));
					}
				}
			}
			if (mouthRendererList != null)
			{
				foreach (Renderer mouthRenderer in mouthRendererList)
				{
					if ((bool)mouthRenderer)
					{
						EffectUtility.SetBaseMapOffset(mouthRenderer, new Vector4(1f, 1f, 0f, 0f));
					}
				}
			}
		}
		DisableExpressColorMask();
		base.OnDisable();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<KiboExpression, KiboExpressionFallbackDriver>(this);
	}

	private void RegisterAvatarPartUpdate()
	{
		m_biologyAvatar = GetComponentInParent<BiologyAvatar>();
		m_biologyAvatar?.AddPartUpdateListener(OnAvatarPartUpdated);
	}

	private void UnregisterAvatarPartUpdate()
	{
		BiologyAvatar biologyAvatar = m_biologyAvatar;
		m_biologyAvatar = null;
		if ((bool)biologyAvatar)
		{
			biologyAvatar.RemovePartUpdateListener(OnAvatarPartUpdated);
		}
	}

	private void OnAvatarPartUpdated(PartAsset.PartType partType, PartAsset.LodLv lodLv)
	{
		if ((partType & PartAsset.PartType.body) != 0)
		{
			MarkDirty();
		}
	}

	internal void MonoUpdate()
	{
		if (!this.IsDisableExecute() && !UseManualUpdatePath())
		{
			ExecuteUpdateTick();
		}
	}

	private void OnUpdate(float dt)
	{
		_ = Macro._OPEN_MANUALUPDATE;
	}

	private bool UseManualUpdatePath()
	{
		if (Macro._OPEN_MANUALUPDATE && Application.isPlaying)
		{
			return WorldProxy._isInGame;
		}
		return false;
	}

	private void RefreshOldPathIfNeeded()
	{
		if (!UseManualUpdatePath())
		{
			MonoUpdate();
		}
	}

	private void OnDidApplyAnimationProperties()
	{
		if (UseManualUpdatePath() && IsAnimationStateDirty())
		{
			ExecuteUpdateTick();
		}
	}

	private void ExecuteUpdateTick()
	{
		UpdateExpression();
		UpdateExpressColorMask();
		SyncMaskSnapshot();
	}

	private bool IsAnimationStateDirty()
	{
		if (GetEffectiveEyeIndex() == last_EyeIndex && GetEffectiveMouthIndex() == last_MouthIndex && _lastEnableExpressionMaskColor == EnalbeExpressionMaskColor)
		{
			return !Mathf.Approximately(_lastExpressionMaskIntensity, ExpressionMaskIntensity);
		}
		return true;
	}

	private void SyncMaskSnapshot()
	{
		_lastEnableExpressionMaskColor = EnalbeExpressionMaskColor;
		_lastExpressionMaskIntensity = ExpressionMaskIntensity;
	}

	protected override bool CheckDirty()
	{
		return false;
	}

	public override void ManualUpdate()
	{
		ExecuteUpdateTick();
	}

	private void UpdateExpression()
	{
		UpdateRendererList(eyeRendererList, GetEffectiveEyeIndex(), ref last_EyeIndex, ref eyeMatIds);
		UpdateRendererList(mouthRendererList, GetEffectiveMouthIndex(), ref last_MouthIndex, ref mouthMatIds);
	}

	private void UpdateRendererList(List<Renderer> renderers, int newIndex, ref int lastIndex, ref List<int?> materialIds)
	{
		if (renderers == null || renderers.Count == 0)
		{
			return;
		}
		if (materialIds == null)
		{
			materialIds = new List<int?>();
		}
		while (materialIds.Count < renderers.Count)
		{
			materialIds.Add(null);
		}
		bool flag = false;
		int num = lastIndex;
		for (int i = 0; i < renderers.Count; i++)
		{
			Renderer renderer = renderers.get_Item(i);
			int? materialId = materialIds.get_Item(i);
			int lastIndex2 = num;
			if (TryUpdateRenderer(renderer, newIndex, ref lastIndex2, ref materialId))
			{
				materialIds.set_Item(i, GetMaterialInstanceId(renderer));
				flag = true;
			}
			else
			{
				materialIds.set_Item(i, materialId);
			}
		}
		if (flag)
		{
			lastIndex = newIndex;
		}
	}

	private int GetEffectiveEyeIndex()
	{
		if (!hadSetEye)
		{
			return EyeIndex;
		}
		return (int)EyeIndexNew;
	}

	private int GetEffectiveMouthIndex()
	{
		if (!hadSetMouth)
		{
			return MouthIndex;
		}
		return (int)MouthIndexNew;
	}

	private bool TryUpdateRenderer(Renderer renderer, int newIndex, ref int lastIndex, ref int? materialId)
	{
		if (renderer == null || renderer.sharedMaterial == null)
		{
			return false;
		}
		if (newIndex == lastIndex && materialId == GetMaterialInstanceId(renderer))
		{
			return false;
		}
		int num = newIndex;
		if (num != -1)
		{
			num = Mathf.Clamp(num - 1, 0, 15);
		}
		float z = Mathf.Floor(num / 4) * 0.25f;
		float w = (float)(-(num % 4)) * 0.25f;
		EffectUtility.SetBaseMapOffset(renderer, new Vector4(1f, 1f, z, w));
		lastIndex = newIndex;
		return true;
	}

	private int? GetMaterialInstanceId(Renderer renderer)
	{
		if (!renderer)
		{
			return null;
		}
		Material sharedMaterial = renderer.sharedMaterial;
		if (!sharedMaterial)
		{
			return null;
		}
		return sharedMaterial.GetInstanceID();
	}

	private void UpdateExpressColorMask()
	{
		if ((bool)faceRenderer && EnalbeExpressionMaskColor)
		{
			EffectUtility.SetExpressColorMask(faceRenderer, ExpressionMaskIntensity);
		}
	}

	private void DisableExpressColorMask()
	{
		if ((bool)faceRenderer)
		{
			EffectUtility.DisableExpressColorMask(faceRenderer);
		}
	}
}
