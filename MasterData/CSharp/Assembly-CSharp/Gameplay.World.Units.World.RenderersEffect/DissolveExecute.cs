using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.Units.World.RenderersEffect;

public class DissolveExecute : WorldRendererExecuteBase
{
	private int dissolveTexID = Shader.PropertyToID("_DissolveTex");

	private int dissolveColorID = Shader.PropertyToID("_DissolveColor");

	private int texDissolveRangeID = Shader.PropertyToID("_TexDissolveRange");

	private int texDissolveValueID = Shader.PropertyToID("_TexDissolveValue");

	private int uvDissolveRangeID = Shader.PropertyToID("_UvDissolveRange");

	private int uvDissolveValueID = Shader.PropertyToID("_UvDissolveValue");

	private int uvDissolveNoiseIntensityID = Shader.PropertyToID("_UvDissolveNoiseIntensity");

	private int alphaIntensityID = Shader.PropertyToID("_AlphaIntensity");

	private DissolveConfig m_DissolveConfig;

	private List<Renderer> m_RendererList = new List<Renderer>();

	private float m_ShowTime;

	private float m_DelaySolveTime;

	private bool m_IsShow;

	private float m_RunningTime;

	protected override EffectExecuteType OnGetExecuteType()
	{
		return EffectExecuteType.Dissolve;
	}

	protected override bool OnPlay(ExecuteData data)
	{
		if (!(data is DissolveExecuteData dissolveExecuteData))
		{
			MJLog.LogError("大世界溶解效果传入的值不对", ELogModule.Renderers);
			ExecuteEnd(isForce: false);
			return false;
		}
		if (dissolveExecuteData.showTime == 0f)
		{
			MJLog.LogError("大世界溶解效果传入的值不对 表现时间为：{0}", dissolveExecuteData.showTime, ELogModule.Renderers);
			ExecuteEnd(isForce: false);
			return false;
		}
		m_RendererList.AddRange(dissolveExecuteData.rendererMeshes);
		m_ShowTime = dissolveExecuteData.showTime;
		m_DelaySolveTime = dissolveExecuteData.delaySolveTime;
		m_IsShow = dissolveExecuteData.isShow;
		LoadConfig();
		InitRenderer();
		SetMaterialShaderPass(enabled: false);
		return true;
	}

	private void LoadConfig()
	{
		m_DissolveConfig = BattleConfigManager.GetDissolveConfig();
	}

	private void InitRenderer()
	{
		if (m_RendererList == null)
		{
			return;
		}
		EffectUtility.DissolveArgs args = new EffectUtility.DissolveArgs
		{
			tex = m_DissolveConfig.dissolveTex,
			color = m_DissolveConfig.dissolveColor,
			texDissolveRange = m_DissolveConfig.texDissolveRange,
			uvDissolveRange = m_DissolveConfig.uvDissolveRange,
			uvDissolveNoiseIntensity = m_DissolveConfig.uvDissolveNoiseIntensity
		};
		foreach (Renderer renderer in m_RendererList)
		{
			if (renderer == null || renderer.materials == null)
			{
				continue;
			}
			for (int i = 0; i < renderer.materials.Length; i++)
			{
				Material material = renderer.materials[i];
				if ((bool)material)
				{
					EffectUtility.InitDissolveConfig(material, in args, EffectUtility.DissolveValueMode.ValueAndAlpha);
				}
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_DelaySolveTime > 0f)
		{
			m_DelaySolveTime -= deltaTime;
			return;
		}
		if (m_RunningTime > m_ShowTime)
		{
			ExecuteEnd(isForce: true);
			return;
		}
		m_RunningTime += deltaTime;
		RefreshRendererValue(GetValue(Mathf.Clamp01(m_RunningTime / m_ShowTime)));
	}

	protected override bool OnStop(bool isSuccess)
	{
		ClearRenderer();
		if (m_IsShow)
		{
			SetMaterialShaderPass(enabled: true);
		}
		m_RendererList.Clear();
		return true;
	}

	private void ClearRenderer()
	{
		if (m_RendererList == null)
		{
			return;
		}
		foreach (Renderer renderer in m_RendererList)
		{
			for (int i = 0; i < renderer.materials.Length; i++)
			{
				Material material = renderer.materials[i];
				if ((bool)material)
				{
					EffectUtility.ClearDissolveConfig(material, EffectUtility.DissolveValueMode.ValueAndAlpha);
				}
			}
		}
	}

	private float GetValue(float value)
	{
		if (m_IsShow)
		{
			return 1f - value;
		}
		return value;
	}

	private void RefreshRendererValue(float value)
	{
		foreach (Renderer renderer in m_RendererList)
		{
			for (int i = 0; i < renderer.materials.Length; i++)
			{
				Material material = renderer.materials[i];
				if ((bool)material)
				{
					EffectUtility.SetDissolveValue(material, value, EffectUtility.DissolveValueMode.ValueAndAlpha);
				}
			}
		}
	}

	private void SetMaterialShaderPass(bool enabled)
	{
		if (m_RendererList == null)
		{
			return;
		}
		foreach (Renderer renderer in m_RendererList)
		{
			for (int i = 0; i < renderer.materials.Length; i++)
			{
				Material material = renderer.materials[i];
				if ((bool)material)
				{
					EffectUtility.SetOutlineOn(material, enabled);
				}
			}
		}
	}
}
