using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShaderEffectManager
{
	public class FreezeCtrl : LerpEffectCtrl
	{
		public Vector2[] OriginUVFlow;

		public FreezeCtrl(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<FreezeCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease)
			: base(materials, delayTime, durationTime, beginFunc, (LerpEffectCtrl ctrl, float f) =>
			{
				updateFunc?.Invoke((FreezeCtrl)ctrl, f);
			}, doneFunc, autoRelease)
		{
			OriginUVFlow = new Vector2[materials.Length];
			for (int num = 0; num < materials.Length; num++)
			{
				OriginUVFlow[num] = materials[num].GetVector(UVFlowSpeedID);
			}
		}

		public override void Release()
		{
			if (!Done)
			{
				if (DoneFunc != null)
				{
					DoneFunc(this);
				}
				Done = true;
			}
			for (int i = 0; i < TargetMaterials.Length; i++)
			{
				TargetMaterials[i].SetVector(UVFlowSpeedID, OriginUVFlow[i]);
			}
			m_BeginFunc = null;
			DoneFunc = null;
			m_UpdateFunc = null;
			TargetMaterials = null;
		}
	}

	public class LerpEffectCtrl : EnemyMaterialLerpCtrl
	{
		protected Action<LerpEffectCtrl> m_BeginFunc;

		public Action<LerpEffectCtrl> DoneFunc;

		protected Action<LerpEffectCtrl, float> m_UpdateFunc;

		public bool NeedAutoRelease;

		public float NormalizedLife
		{
			get
			{
				if (Done)
				{
					return 1f;
				}
				if (m_CurrentTime > m_DelayTime)
				{
					return (m_CurrentTime - m_DelayTime) * 1f / m_DurationTime;
				}
				return 0f;
			}
		}

		public LerpEffectCtrl(Material[] materials, float delayTime, float durationTime, Action<LerpEffectCtrl> beginFunc, Action<LerpEffectCtrl, float> updateFunc, Action<LerpEffectCtrl> doneFunc, bool autoRelease)
			: base(delayTime, durationTime)
		{
			m_BeginFunc = beginFunc;
			DoneFunc = doneFunc;
			m_UpdateFunc = updateFunc;
			TargetMaterials = materials;
			m_CurrentTime = 0f;
			Done = false;
			NeedAutoRelease = autoRelease;
			if (m_BeginFunc != null)
			{
				m_BeginFunc(this);
			}
		}

		public override void UpdateTime(float elapseTime)
		{
			if (Done)
			{
				return;
			}
			m_CurrentTime += elapseTime;
			if (m_CurrentTime - m_DelayTime - m_DurationTime > 0f)
			{
				if (DoneFunc != null)
				{
					DoneFunc(this);
				}
				Done = true;
			}
			if (m_UpdateFunc != null)
			{
				float normalizedLife = NormalizedLife;
				m_UpdateFunc(this, normalizedLife);
			}
		}

		public override void Release()
		{
			if (!Done)
			{
				if (DoneFunc != null)
				{
					DoneFunc(this);
				}
				Done = true;
			}
			m_BeginFunc = null;
			DoneFunc = null;
			m_UpdateFunc = null;
			TargetMaterials = null;
		}
	}

	public abstract class EnemyMaterialLerpCtrl
	{
		public Material[] TargetMaterials;

		protected float m_CurrentTime;

		protected readonly float m_DelayTime;

		protected readonly float m_DurationTime;

		public bool Done { get; protected set; }

		protected EnemyMaterialLerpCtrl(float delayTime, float durationTime)
		{
			m_DelayTime = delayTime;
			m_DurationTime = durationTime;
		}

		public abstract void UpdateTime(float elapseTime);

		public abstract void Release();
	}

	public enum EffectType
	{
		Dissolve,
		Freeze
	}

	private static EnemyShaderEffectManager _Instance;

	private readonly string m_DissolveKeyword = "_DISSOLVE_ON";

	private readonly string m_FreezeKeyword = "_FREEZE_ON";

	private readonly int m_DissolveIntensityID = Shader.PropertyToID("_DissolveIntensity");

	private readonly int m_FreezeLerpID = Shader.PropertyToID("_FreezeLerp");

	private static readonly int UVFlowSpeedID = Shader.PropertyToID("_UVFlowSpeed");

	private List<LerpEffectCtrl> m_LerpEffectControllers;

	public static EnemyShaderEffectManager Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = new EnemyShaderEffectManager();
				_Instance.m_LerpEffectControllers = new List<LerpEffectCtrl>();
			}
			return _Instance;
		}
	}

	public LerpEffectCtrl SetEnemyUberShaderEffect(Material[] materials, EffectType effectType, float delayTime, float switchDurationTime, bool autoRelease = true)
	{
		switch (effectType)
		{
		case EffectType.Dissolve:
		{
			LerpEffectCtrl lerpEffectCtrl = new LerpEffectCtrl(materials, delayTime, switchDurationTime, EnableDissolve, SetDissolveLerp, null, autoRelease);
			m_LerpEffectControllers.Add(lerpEffectCtrl);
			return lerpEffectCtrl;
		}
		case EffectType.Freeze:
		{
			LerpEffectCtrl lerpEffectCtrl = new FreezeCtrl(materials, delayTime, switchDurationTime, EnableFreeze, SetFreezeLerp, null, autoRelease);
			m_LerpEffectControllers.Add(lerpEffectCtrl);
			return lerpEffectCtrl;
		}
		default:
			Debug.LogError("Enemy Shader Effect Manager Got Unknown EffectType!");
			return null;
		}
	}

	public void Update(float elapseTime)
	{
		int num = 0;
		while (num < m_LerpEffectControllers.Count)
		{
			LerpEffectCtrl lerpEffectCtrl = m_LerpEffectControllers.get_Item(num);
			lerpEffectCtrl.UpdateTime(elapseTime);
			if (lerpEffectCtrl.NeedAutoRelease && lerpEffectCtrl.Done)
			{
				m_LerpEffectControllers.RemoveAt(num);
				lerpEffectCtrl.Release();
			}
			else
			{
				num++;
			}
		}
	}

	public void UpdateOneController(LerpEffectCtrl effectController, float elapseTime)
	{
		effectController.UpdateTime(elapseTime);
		if (effectController.Done)
		{
			m_LerpEffectControllers.Remove(effectController);
			effectController.Release();
		}
	}

	public void ReleaseManager(bool needDoneFunc = true)
	{
		foreach (LerpEffectCtrl lerpEffectController in m_LerpEffectControllers)
		{
			if (needDoneFunc)
			{
				lerpEffectController.Release();
				continue;
			}
			lerpEffectController.DoneFunc = null;
			lerpEffectController.Release();
		}
		m_LerpEffectControllers.Clear();
		_Instance = null;
	}

	public void ReleaseOneController(LerpEffectCtrl effectController, bool needDoneFunc = true)
	{
		if (needDoneFunc)
		{
			effectController.Release();
		}
		else
		{
			effectController.DoneFunc = null;
			effectController.Release();
		}
		m_LerpEffectControllers.Remove(effectController);
	}

	private void EnableDissolve(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				Debug.LogError("Dissolve Material is Null ! Please Check Dissolve Target Materials");
				continue;
			}
			SetKeywordState(material, m_FreezeKeyword, enable: false);
			SetKeywordState(material, m_DissolveKeyword, enable: true);
		}
	}

	private void DisableDissolve(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				Debug.LogError("Dissolve Material is Null ! Please Check Dissolve Target Materials");
			}
			else
			{
				SetKeywordState(material, m_DissolveKeyword, enable: false);
			}
		}
	}

	private void SetDissolveLerp(LerpEffectCtrl controller, float lerpValue)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				Debug.LogError("Dissolve Material is Null ! Please Check Dissolve Target Materials");
			}
			else
			{
				material.SetFloat(m_DissolveIntensityID, lerpValue);
			}
		}
	}

	private void EnableFreeze(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				Debug.LogError("Freeze Material is Null ! Please Check Freeze Target Materials");
			}
			else
			{
				SetKeywordState(material, m_FreezeKeyword, enable: true);
			}
		}
	}

	private void DisableFreeze(LerpEffectCtrl controller)
	{
		Material[] targetMaterials = controller.TargetMaterials;
		foreach (Material material in targetMaterials)
		{
			if (material == null)
			{
				Debug.LogError("Freeze Material is Null ! Please Check Freeze Target Materials");
			}
			else
			{
				SetKeywordState(material, m_FreezeKeyword, enable: false);
			}
		}
	}

	private void SetFreezeLerp(FreezeCtrl controller, float lerpValue)
	{
		for (int i = 0; i < controller.TargetMaterials.Length; i++)
		{
			Material material = controller.TargetMaterials[i];
			if (material == null)
			{
				Debug.LogError("Freeze Material is Null ! Please Check Freeze Target Materials");
				continue;
			}
			material.SetFloat(m_FreezeLerpID, lerpValue);
			material.SetVector(UVFlowSpeedID, Vector4.Lerp(controller.OriginUVFlow[i], Vector4.zero, lerpValue));
		}
	}

	private void SetKeywordState(Material mat, string keyWord, bool enable)
	{
		if (enable)
		{
			mat.EnableKeyword(keyWord);
		}
		else
		{
			mat.DisableKeyword(keyWord);
		}
	}
}
