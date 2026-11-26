using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class BurstRenderEffect : IClass
{
	private struct BurstInfo
	{
		public float remainingTime;

		public float burstDuration;

		public float burstFrePow;

		public float burstHardness;

		public MyVector4 burstFreColor;

		public Vector3 point;
	}

	public struct BurstParama
	{
		public PreciseCollisionType collisionType;

		public MyVector3 hitPoint;

		public int burstId;

		public float flashRate;
	}

	private static readonly int s_BurstFrePow = Shader.PropertyToID("_BurstFrePow");

	private static readonly int s_BurstFreColor = Shader.PropertyToID("_BurstFreColor");

	private static readonly int s_BurstHardness = Shader.PropertyToID("_BurstHardness");

	private static readonly int s_BurstRadius = Shader.PropertyToID("_BurstRadius");

	private static readonly int s_BurstPoint = Shader.PropertyToID("_BurstPoint");

	private static readonly int s_BurstColorAndIntensity = Shader.PropertyToID("_BurstColorAndIntensity");

	private List<BurstInfo> m_burstInfo = new List<BurstInfo>(10);

	private List<Vector4> m_burstColorAndIntensityArray = new List<Vector4>(10);

	private MaterialPropertyBlock m_block = new MaterialPropertyBlock();

	private bool m_isFlash;

	private float m_maxIntensity = 1f;

	private List<Renderer> m_skinedMeshRenderList;

	private BurstParama m_burstParama;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(List<Renderer> skinedMeshRenderList)
	{
		m_skinedMeshRenderList = skinedMeshRenderList;
		m_burstColorAndIntensityArray.Clear();
		m_burstInfo.Clear();
		for (int i = 0; i < 10; i++)
		{
			m_burstColorAndIntensityArray.Add(Vector4.zero);
			m_burstInfo.Add(default);
		}
		m_isFlash = false;
	}

	public void Clear(float flashRate)
	{
		for (int i = 0; i < m_burstInfo.Count; i++)
		{
			BurstInfo burstInfo = m_burstInfo.get_Item(i);
			if (burstInfo.remainingTime > 0f && burstInfo.burstDuration > 0f)
			{
				burstInfo.remainingTime = 0f;
				m_burstInfo.set_Item(i, burstInfo);
				UpdateBurstColorAndIntensity(i, flashRate, burstInfo);
			}
		}
		m_isFlash = false;
	}

	public void ResetFlashBurst(float flashRate)
	{
		for (int i = 0; i < m_burstInfo.Count; i++)
		{
			BurstInfo burstInfo = m_burstInfo.get_Item(i);
			if (burstInfo.remainingTime > 0f && burstInfo.burstDuration > 0f)
			{
				burstInfo.remainingTime = 0f;
				m_burstInfo.set_Item(i, burstInfo);
				UpdateBurstColorAndIntensity(i, flashRate, burstInfo);
			}
		}
		m_burstInfo.Clear();
		m_isFlash = false;
	}

	public void UpdateFlash(float deltaTime, float flashRate)
	{
		if (!m_isFlash)
		{
			return;
		}
		bool isFlash = false;
		int count = m_burstInfo.Count;
		for (int i = 0; i < count; i++)
		{
			BurstInfo burstInfo = m_burstInfo.get_Item(i);
			if (burstInfo.remainingTime > 0f && burstInfo.burstDuration > 0f)
			{
				isFlash = true;
				burstInfo.remainingTime -= deltaTime;
				burstInfo.remainingTime = Mathf.Max(0f, burstInfo.remainingTime);
				m_burstInfo.set_Item(i, burstInfo);
				UpdateBurstColorAndIntensity(i, flashRate, burstInfo);
			}
		}
		m_isFlash = isFlash;
	}

	private void UpdateBurstColorAndIntensity(int index, float flashRate, BurstInfo burstInfo)
	{
		float num = Mathf.Clamp01(burstInfo.remainingTime / burstInfo.burstDuration);
		num *= m_maxIntensity;
		Vector4 value = m_burstColorAndIntensityArray.get_Item(index);
		value.w = num;
		m_burstColorAndIntensityArray.set_Item(index, value);
		int count = m_skinedMeshRenderList.Count;
		for (int i = 0; i < count; i++)
		{
			if ((bool)m_skinedMeshRenderList.get_Item(i))
			{
				m_skinedMeshRenderList.get_Item(i).AZGetPropertyBlock("BurstRenderEffect", m_block);
				m_block.SetVectorArray(s_BurstColorAndIntensity, m_burstColorAndIntensityArray);
				m_block.SetFloat(s_BurstFrePow, burstInfo.burstFrePow);
				m_block.SetFloat(s_BurstHardness, burstInfo.burstHardness);
				m_block.SetVector(s_BurstFreColor, burstInfo.burstFreColor);
				m_block.SetFloat(s_BurstRadius, flashRate);
				m_block.SetVector(s_BurstPoint, m_burstInfo.get_Item(index).point);
				m_skinedMeshRenderList.get_Item(i).AZSetPropertyBlock("BurstRenderEffect", m_block);
			}
		}
	}

	public void TriggerHitFlash(BurstParama burstParama)
	{
		BattleConfigData.BurstEffect burstEffect = BattleConfigManager.Data.GetBurstEffect(burstParama.burstId);
		m_isFlash = true;
		m_burstColorAndIntensityArray.set_Item((int)burstParama.collisionType, new Vector4(1f, 1f, 1f, 1f));
		m_burstInfo.set_Item((int)burstParama.collisionType, new BurstInfo
		{
			remainingTime = burstEffect.burstDuration,
			burstDuration = burstEffect.burstDuration,
			burstFrePow = burstEffect.burstFrePow,
			burstHardness = burstEffect.burstHardness,
			burstFreColor = burstEffect.burstFreColor,
			point = burstParama.hitPoint
		});
		int count = m_skinedMeshRenderList.Count;
		for (int i = 0; i < count; i++)
		{
			m_skinedMeshRenderList.get_Item(i).AZGetPropertyBlock("BurstRenderEffect", m_block);
			m_block.SetVectorArray(s_BurstColorAndIntensity, m_burstColorAndIntensityArray);
			m_block.SetFloat(s_BurstFrePow, burstEffect.burstFrePow);
			m_block.SetFloat(s_BurstHardness, burstEffect.burstHardness);
			m_block.SetVector(s_BurstFreColor, burstEffect.burstFreColor);
			m_block.SetFloat(s_BurstRadius, burstParama.flashRate);
			m_block.SetVector(s_BurstPoint, burstParama.hitPoint.ToVector3());
			m_skinedMeshRenderList.get_Item(i).AZSetPropertyBlock("BurstRenderEffect", m_block);
		}
	}

	public void OnReset()
	{
		m_skinedMeshRenderList = null;
		m_isFlash = false;
	}
}
