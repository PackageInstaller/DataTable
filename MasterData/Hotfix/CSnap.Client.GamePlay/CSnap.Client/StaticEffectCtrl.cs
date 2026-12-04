using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class StaticEffectCtrl : LerpEffectCtrl
{
	public bool EffectState;

	public bool[] IsTransparent;

	public Dictionary<Texture, Texture> ChangedTextures;

	private static Shader m_TransparentShader;

	public static Shader TransparentShader
	{
		get
		{
			if (m_TransparentShader == null)
			{
				m_TransparentShader = AssetFacade4Battle.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_ubertrans.shader");
			}
			return m_TransparentShader;
		}
	}

	public override void Reset()
	{
		if (!NeedAutoRelease || !Done)
		{
			if (DoneFunc != null)
			{
				DoneFunc(this);
			}
			Done = true;
		}
		NeedAutoRelease = true;
		HasBegan = false;
		m_BeginFunc = null;
		DoneFunc = null;
		m_UpdateFunc = null;
		EffectState = false;
		if (ChangedTextures != null)
		{
			ChangedTextures.Clear();
			ChangedTextures = null;
		}
		base.Reset();
	}

	public void Init(Material[] materials, Action<LerpEffectCtrl, float> updateFunc, Action<LerpEffectCtrl> resetFunc)
	{
		Init(0f, 0f);
		EffectState = false;
		m_BeginFunc = null;
		DoneFunc = resetFunc;
		m_UpdateFunc = updateFunc;
		TargetMaterials = materials;
		IsTransparent = new bool[TargetMaterials.Length];
		for (int i = 0; i < TargetMaterials.Length; i++)
		{
			IsTransparent[i] = TargetMaterials[i].shader == TransparentShader;
		}
		Done = false;
		NeedAutoRelease = false;
	}

	public override void UpdateTime(float elapseTime)
	{
	}

	public void SetLerpValue(float normaliedLerp)
	{
		if (m_UpdateFunc != null)
		{
			m_UpdateFunc(this, normaliedLerp);
		}
	}
}
