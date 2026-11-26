using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.HUD2;
using Lens.Gameplay.Modules.BigWorld;
using Runtime;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

[Serializable]
public sealed class PlayerHUDComponent : PlayerUnitComponent, IHUDContainer, IHUDVisibilityMixin, IHUDMixin, IHUDAttachmentMixin
{
	[Serializable]
	public sealed class SpecialMonsterAlertControl : AnimationClipControl
	{
		public HUDAnchorInfo kAnchorData = new HUDAnchorInfo
		{
			boneName = "Head",
			offset = Vector2.up * 0.1f
		};

		public override bool IgnoreLayout(out HUDAnchorInfo anchorData)
		{
			anchorData = kAnchorData;
			return true;
		}
	}

	[SerializeField]
	[Readonly]
	private HUDContainerRuntimeAdapter m_Adapter;

	private const string kEmotionPrefab = "Program/HUD2/hud_emotion.prefab";

	private const string kSpecialMonsterAlertPrefab = "Program/HudMsg/pre_hudMsgRoot_playerAlert.prefab";

	public uint m_ContainerId { get; set; }

	public HUDDispatchContext m_HUDContext { get; set; }

	public Transform transform => m_Adapter.Transform;

	[field: SerializeField]
	public List<HUDAttachmentElement> m_Attachments { get; set; } = new List<HUDAttachmentElement>();

	[field: SerializeField]
	[field: Readonly]
	public CanvasGroup m_AttachmentRoot { get; set; }

	[field: SerializeField]
	[field: Readonly]
	public float m_Visibility { get; set; } = 1f;

	protected override void OnCreate()
	{
		this.Register();
	}

	protected override void OnDispose()
	{
		this.Unregister();
		m_Adapter.Clear();
	}

	public void OnHUDTick(float _deltaTime)
	{
		AliveEntity instance = ResolveHUDTarget();
		m_Adapter.Tick(instance);
	}

	private AliveEntity ResolveHUDTarget()
	{
		AliveEntity aliveEntity = (m_Unit?.playerData?.playerEntity?.GetEntity<PlayerEntity>())?.data?.controllingEntity?.GetEntity<AliveEntity>();
		if (!(aliveEntity is MountEntity { data: var data }))
		{
			return aliveEntity;
		}
		return data?.rider?.GetEntity<AliveEntity>() ?? aliveEntity;
	}

	public Transform GetBone(string _boneName)
	{
		return m_Adapter.GetBone(_boneName);
	}

	public bool TryGetAnchorInfo(out HUDAnchorInfo anchorInfo)
	{
		return m_Adapter.TryGetAnchorInfo(out anchorInfo);
	}

	public float EvaluateVisibility(float3 cameraPosition)
	{
		return m_Adapter.EvaluateVisibility(cameraPosition);
	}

	[InspectorButton(false, "")]
	public bool PlayEmotion(string iconPath = "UI/Atlas/EmotionIcon/tex_icon_photo_hero_expression_3.png")
	{
		this.RecycleAttachment("Program/HUD2/hud_emotion.prefab");
		return this.AddAttachment("Program/HUD2/hud_emotion.prefab", (AnimationClipControl control) =>
		{
			if (!string.IsNullOrEmpty(iconPath))
			{
				LImage lImage = control.Instance?.transform.Find("bg/icon")?.GetComponentInChildren<LImage>(includeInactive: true);
				if (lImage == null)
				{
					Debug.LogError(string.Format("[{0}] PlayEmotion failed: missing icon image. Path:{1} Container:{2}", "PlayerHUDComponent", "Program/HUD2/hud_emotion.prefab", this));
				}
				else
				{
					lImage.LoadSprite(iconPath);
				}
			}
		}) != null;
	}

	[InspectorButton(false, "")]
	public void ShowSpecialMonsterAlert()
	{
		this.GetOrAddAttachment<SpecialMonsterAlertControl>("Program/HudMsg/pre_hudMsgRoot_playerAlert.prefab")?.Refresh();
	}

	public override string ToString()
	{
		if (m_Unit?.playerData == null)
		{
			return "PlayerHUDComponent(disposed)";
		}
		return $"{m_Unit.GetType().Name}({m_Unit.playerData.playerId})";
	}
}
