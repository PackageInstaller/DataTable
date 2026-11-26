using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class EnergyPointComponent : MonoBehaviour
{
	public LImage img;

	public UIEffectControl effect;

	public UIEffectControl effectLoop;

	public Animation animationClips;

	public Animation fill1Animation;

	public Animation fill2Animation;

	public MeshRenderer[] fill1Lights;

	private MaterialPropertyBlock[] m_block = new MaterialPropertyBlock[2];

	public int type;

	private MyFloat[] m_lastValue = new MyFloat[2] { 0, 0 };

	private bool[] m_inBattle = new bool[2];

	private float m_crossFadeTime = 0.1f;

	public GameObject[] battleNode;

	private bool needReset;

	private int m_targetType;

	private void Start()
	{
	}

	public void Reset()
	{
		animationClips.CrossFade("anim_battle_energy_reset", m_crossFadeTime);
		m_lastValue[0] = MyFloat.Zero;
		m_lastValue[1] = MyFloat.Zero;
		m_inBattle[0] = false;
		m_inBattle[1] = false;
	}

	public void PlayFade(int type)
	{
		string animation = ((type == 0) ? "anim_battle_energy_fade1" : "anim_battle_energy_fade2");
		needReset = true;
		animationClips.Play(animation);
		m_inBattle[type] = false;
		battleNode[type].SetActive(value: false);
	}

	public void PlayShow(int type)
	{
		string animation = ((type == 0) ? "anim_battle_energy_show1" : "anim_battle_energy_show2");
		animationClips.Play(animation);
		battleNode[type].SetActive(value: false);
	}

	public void PlayInBattle(int type)
	{
		battleNode[type].SetActive(value: true);
		if (type == 0)
		{
			fill1Animation.Play("anim_battle_energy_inbattle");
		}
		else
		{
			fill2Animation.Play("anim_battle_energy_inbattle");
		}
	}

	public void PlayOutBattle(int type)
	{
		battleNode[type].SetActive(value: true);
		if (type == 0)
		{
			fill1Animation.Play("anim_battle_energy_outbattle");
		}
		else
		{
			fill2Animation.Play("anim_battle_energy_outbattle");
		}
	}

	public void SetFillAmount(MyFloat f, int type, bool inBattle)
	{
		if (needReset && !animationClips.isPlaying)
		{
			animationClips.Play("anim_battle_energy_reset");
			needReset = false;
		}
		if (type == 0 && m_lastValue[type] <= 0 && f > 0)
		{
			Reset();
		}
		float num = 0f;
		if (f <= 0)
		{
			num = 0.5f;
		}
		else
		{
			num = ((!(f > 0) || !(f < 1)) ? 0f : Mathf.Lerp(0.437f, 0.075f, f));
		}
		if (type == 0)
		{
			SetMaterialBlock(fill1Lights, num);
		}
		if (m_lastValue[type] < 1 && f >= 1)
		{
			PlayShow(type);
		}
		if (m_lastValue[type] >= 1 && f < 1)
		{
			PlayFade(type);
		}
		if (f >= 1)
		{
			if (m_inBattle[type] != inBattle)
			{
				if (inBattle)
				{
					PlayInBattle(type);
				}
				else
				{
					PlayOutBattle(type);
				}
			}
			m_inBattle[type] = inBattle;
		}
		else
		{
			m_inBattle[type] = false;
		}
		m_lastValue[type] = f;
	}

	private void SetMaterialBlock(MeshRenderer[] renderers, float fill)
	{
		if (m_block[0] == null)
		{
			m_block[0] = new MaterialPropertyBlock();
		}
		if (m_block[1] == null)
		{
			m_block[1] = new MaterialPropertyBlock();
		}
		MeshRenderer r = renderers[0];
		r.AZGetPropertyBlock("EnergyPointComponent", m_block[0]);
		Vector4 vector = m_block[0].GetVector("_MaskTex_ST");
		vector.x = 0.15f;
		vector.y = 0.5f;
		Color color = m_block[0].GetColor("_MainColor");
		color = Color.white;
		color.a = 1f;
		m_block[0].SetColor("_MainColor", color);
		vector.w = fill;
		m_block[0].SetVector("_MaskTex_ST", vector);
		r.AZSetPropertyBlock("EnergyPointComponent", m_block[0]);
		MeshRenderer meshRenderer = renderers[1];
		meshRenderer.AZGetPropertyBlock("EnergyPointComponent", m_block[1]);
		vector = m_block[1].GetVector("_DissolveTex_ST");
		vector.x = 0.15f;
		vector.y = 0.5f;
		vector.w = fill;
		m_block[1].SetVector("_DissolveTex_ST", vector);
		meshRenderer.AZSetPropertyBlock("EnergyPointComponent", m_block[1]);
		if (fill <= 0f)
		{
			meshRenderer.gameObject.SetActive(value: false);
		}
		else
		{
			meshRenderer.gameObject.SetActive(value: true);
		}
	}
}
