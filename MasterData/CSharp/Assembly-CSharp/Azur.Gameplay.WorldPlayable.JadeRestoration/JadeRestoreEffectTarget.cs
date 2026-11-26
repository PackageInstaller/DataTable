using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.JadeRestoration;

public class JadeRestoreEffectTarget : MonoBehaviour
{
	public enum State
	{
		Invalid,
		Normal,
		Fail,
		Success
	}

	private static readonly int Property = Shader.PropertyToID("_OutlineColor");

	private EffectMaterialHelper m_material;

	public Color normalColor = Color.blue;

	public Color failColor = Color.red;

	public Color successColor = Color.green;

	private State m_state;

	private EffectMaterialHelper material
	{
		get
		{
			if ((object)m_material == null)
			{
				m_material = GetComponentInChildren<EffectMaterialHelper>(includeInactive: true);
				if ((bool)material)
				{
					m_material.characterRoot = gameObject;
				}
			}
			return m_material;
		}
	}

	public void HideEffect()
	{
		if ((bool)material)
		{
			material.gameObject.SetActive(value: false);
		}
		m_state = State.Invalid;
	}

	public void SetState(State state)
	{
		if ((bool)material)
		{
			material.gameObject.SetActive(value: true);
		}
		if (m_state != state)
		{
			m_state = state;
			Color value = state switch
			{
				State.Fail => failColor, 
				State.Success => successColor, 
				_ => normalColor, 
			};
			if ((bool)material)
			{
				material.insMaterial?.SetColor(Property, value);
			}
			else
			{
				MJLog.LogError("【玉石修复】无法获取描边特效脚本- EffectMaterialHelper ", ELogModule.Playable);
			}
		}
	}
}
