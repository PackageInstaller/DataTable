using DG.Tweening;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class PhantomParticle : MonoBehaviour
{
	public MeshRenderer m_meshRenderer;

	public MeshFilter m_meshFilter;

	private float mfCurrentFade;

	private Sequence mSequence;

	public float FadeTime { get; set; }

	public float FadeStartTime { get; set; }

	private void Awake()
	{
		FadeStartTime = 0.005f;
	}

	public void SetData(Mesh p1, Material p2, float p3)
	{
		m_meshFilter.mesh = p1;
		m_meshRenderer.material = p2;
		FadeTime = p3;
		Play();
	}

	public void Play()
	{
		mfCurrentFade = 0f;
		Color color = m_meshRenderer.material.color;
		float a = color.a;
		m_meshRenderer.material.color = new Color(color.r, color.g, color.b, 0f);
		if (mSequence != null)
		{
			mSequence.Kill();
		}
		mSequence = DOTween.Sequence();
		mSequence.Append(m_meshRenderer.material.DOFade(a, FadeStartTime).SetEase(Ease.OutCubic)).Append(m_meshRenderer.material.DOFade(0f, FadeTime).SetEase(Ease.InCubic)).OnComplete(DestroyParticle);
	}

	private void DestroyParticle()
	{
		m_meshFilter.mesh = null;
		EZ_PoolManager.Despawn(transform);
	}
}
