using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[RequireComponent(typeof(SkeletonGraphic))]
public sealed class TaiWuXiShuaiCricketSpine : MonoBehaviour
{
	private static readonly int m_targetColor = Shader.PropertyToID("_TargetColor");

	[SerializeField]
	private SkeletonGraphic m_skeletonGraphic;

	private Material m_originMaterial;

	private Material m_runtimeMaterial;

	private float m_animationSpeed = 1f;

	public bool SetData(TaiWuXiShuaiCricketInfo p1, bool p2 = false)
	{
		if (p1 == null)
		{
			return false;
		}
		return SetData(p1.CricketType, p1.ColorId, p1.PartId, p1.SpecialId, p2);
	}

	public bool SetData(TaiWuXiShuaiBattleCricketSnapshot p1, bool p2 = false)
	{
		if (p1 == null)
		{
			return false;
		}
		return SetData(p1.CricketType, p1.ColorId, p1.PartId, p1.SpecialId, p2);
	}

	public bool SetData(TaiWuXiShuaiCricketType p1, int p2, int p3, int p4, bool p5 = false)
	{
		if (!EnsureInitialized())
		{
			return false;
		}
		if (!TaiWuXiShuaiCricketSpineUtility.TrySetDisplay(m_skeletonGraphic, p1, p2, p3, p4, p5, out var p6))
		{
			return false;
		}
		SetDisplayColor(p6);
		return true;
	}

	public float PlayAnimation(string p1, bool p2 = false)
	{
		if (!EnsureInitialized() || string.IsNullOrEmpty(p1))
		{
			return 0f;
		}
		TrackEntry trackEntry = m_skeletonGraphic.AnimationState.SetAnimation(0, p1, p2);
		if (trackEntry == null)
		{
			return 0f;
		}
		trackEntry.TimeScale = m_animationSpeed;
		if (trackEntry.Animation != null)
		{
			return trackEntry.Animation.Duration;
		}
		return 0f;
	}

	public void PlayIdle()
	{
		PlayAnimation("idle", p2: true);
	}

	public void SetAnimationSpeed(float p1)
	{
		m_animationSpeed = Mathf.Max(0.01f, p1);
		if (EnsureInitialized())
		{
			TrackEntry current = m_skeletonGraphic.AnimationState.GetCurrent(0);
			if (current != null)
			{
				current.TimeScale = m_animationSpeed;
			}
		}
	}

	public void SetAlpha(float p1)
	{
		if (EnsureInitialized())
		{
			Color color = m_skeletonGraphic.color;
			color.a = Mathf.Clamp01(p1);
			m_skeletonGraphic.color = color;
		}
	}

	public void SetSpineColor(Color p1)
	{
		try
		{
			m_skeletonGraphic.color = p1;
		}
		catch
		{
		}
	}

	private bool EnsureInitialized()
	{
		if (m_skeletonGraphic == null)
		{
			m_skeletonGraphic = GetComponent<SkeletonGraphic>();
		}
		if (m_skeletonGraphic == null)
		{
			return false;
		}
		if (m_runtimeMaterial != null)
		{
			return true;
		}
		Material material = m_skeletonGraphic.material;
		if (material == null || !material.HasProperty(m_targetColor))
		{
			return false;
		}
		m_originMaterial = material;
		m_runtimeMaterial = new Material(material);
		m_runtimeMaterial.name = material.name + "_TaiWuXiShuai_Runtime";
		m_skeletonGraphic.material = m_runtimeMaterial;
		return true;
	}

	private void SetDisplayColor(Color p1)
	{
		Color color = m_skeletonGraphic.color;
		color.r = 1f;
		color.g = 1f;
		color.b = 1f;
		color.a = 1f;
		m_skeletonGraphic.color = color;
		m_runtimeMaterial.SetColor(m_targetColor, p1);
		m_skeletonGraphic.SetMaterialDirty();
	}

	private void OnDestroy()
	{
		if (!(m_runtimeMaterial == null))
		{
			if (m_skeletonGraphic != null && m_skeletonGraphic.material == m_runtimeMaterial)
			{
				m_skeletonGraphic.material = m_originMaterial;
			}
			Object.Destroy(m_runtimeMaterial);
			m_runtimeMaterial = null;
		}
	}
}
