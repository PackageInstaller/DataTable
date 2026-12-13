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

	public bool SetData(TaiWuXiShuaiCricketInfo _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return false;
		}
		return SetData(_1.CricketType, _1.ColorId, _1.PartId, _1.SpecialId, _1);
	}

	public bool SetData(TaiWuXiShuaiBattleCricketSnapshot _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return false;
		}
		return SetData(_1.CricketType, _1.ColorId, _1.PartId, _1.SpecialId, _1);
	}

	public bool SetData(TaiWuXiShuaiCricketType _1, int _1, int _1, int _1, bool _1 = false)
	{
		if (!EnsureInitialized())
		{
			return false;
		}
		if (!TaiWuXiShuaiCricketSpineUtility.TrySetDisplay(m_skeletonGraphic, _1, _1, _1, _1, _1, out var _2))
		{
			return false;
		}
		SetDisplayColor(_2);
		return true;
	}

	public float PlayAnimation(string _1, bool _1 = false)
	{
		if (!EnsureInitialized() || string.IsNullOrEmpty(_1))
		{
			return 0f;
		}
		TrackEntry trackEntry = m_skeletonGraphic.AnimationState.SetAnimation(0, _1, _1);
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
		PlayAnimation("idle", _1: true);
	}

	public void SetAnimationSpeed(float _1)
	{
		m_animationSpeed = Mathf.Max(0.01f, _1);
		if (EnsureInitialized())
		{
			TrackEntry current = m_skeletonGraphic.AnimationState.GetCurrent(0);
			if (current != null)
			{
				current.TimeScale = m_animationSpeed;
			}
		}
	}

	public void SetAlpha(float _1)
	{
		if (EnsureInitialized())
		{
			Color color = m_skeletonGraphic.color;
			color.a = Mathf.Clamp01(_1);
			m_skeletonGraphic.color = color;
		}
	}

	public void SetSpineColor(Color _1)
	{
		try
		{
			m_skeletonGraphic.color = _1;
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

	private void SetDisplayColor(Color _1)
	{
		Color color = m_skeletonGraphic.color;
		color.r = 1f;
		color.g = 1f;
		color.b = 1f;
		color.a = 1f;
		m_skeletonGraphic.color = color;
		m_runtimeMaterial.SetColor(m_targetColor, _1);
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
