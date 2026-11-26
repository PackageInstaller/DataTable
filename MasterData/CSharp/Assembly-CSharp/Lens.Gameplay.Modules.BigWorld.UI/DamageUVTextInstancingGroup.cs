using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageUVTextInstancingGroup : BaseDamageTextInstancingGroup
{
	protected Vector4[] m_uv;

	protected Vector4[] m_colorTop;

	protected Vector4[] m_mainColor;

	protected Vector4[] m_colorBot;

	protected float[] m_useRamp;

	protected Vector4[] m_rampUV;

	protected float[] m_useSmallTex;

	private static readonly int s_colorTop = Shader.PropertyToID("_FontColorTop");

	private static readonly int s_colorBot = Shader.PropertyToID("_FontColorBot");

	private static readonly int s_mainColor = Shader.PropertyToID("_MainColor");

	private static readonly int s_useRamp = Shader.PropertyToID("_UseRamp");

	private static readonly int s_effectUv = Shader.PropertyToID("_RampTex_UV");

	private static readonly int s_useSmallTex = Shader.PropertyToID("_UseSmallTex");

	public override void Initialize(Mesh m, Material mat)
	{
		base.Initialize(m, mat);
		m_uv = new Vector4[1023];
		m_colorTop = new Vector4[1023];
		m_colorBot = new Vector4[1023];
		m_mainColor = new Vector4[1023];
		m_rampUV = new Vector4[1023];
		m_useRamp = new float[1023];
		m_useSmallTex = new float[1023];
	}

	public override void Dispose()
	{
		base.Dispose();
		m_uv = null;
	}

	private void OnRender(int index, DamageTextCharacter character)
	{
		m_matrix[index] = character.matrix;
		m_uv[index] = character.uv;
		m_color1[index] = Color.white;
		m_color2[index] = Color.white;
		m_flashPercent[index] = character.flash;
		m_alphaPercent[index] = character.alpha;
		m_sweepColor[index] = character.sweepColor;
		m_darkenColor[index] = character.darkenColor;
		m_sweepValue[index] = character.sweepValue;
		m_sweepWidth[index] = character.sweepWidth;
		m_sweepInterval[index] = character.sweepInterval;
		m_colorTop[index] = character.colorTop;
		m_colorBot[index] = character.colorBot;
		m_mainColor[index] = character.mainColor;
		m_useRamp[index] = character.useRamp;
		m_rampUV[index] = character.rampUV;
		m_useSmallTex[index] = character.useSamllTex;
	}

	public void Render(DamageTextDataInfo damageTextDataInfo, ref int index)
	{
		for (int i = 0; i < damageTextDataInfo.textCowInfos.Count; i++)
		{
			DamageTextCowInfo damageTextCowInfo = damageTextDataInfo.textCowInfos.get_Item(i);
			for (int j = 0; j < damageTextCowInfo.Count; j++)
			{
				DamageTextCharacter character = damageTextCowInfo.textCharacters.get_Item(j);
				OnRender(index, character);
				index++;
			}
		}
	}

	public void ApplyRender(int index, Camera camera)
	{
		m_property.SetVectorArray(BaseDamageTextInstancingGroup.s_mainTextureUv, m_uv);
		m_property.SetVectorArray(BaseDamageTextInstancingGroup.s_color1, m_color1);
		m_property.SetVectorArray(BaseDamageTextInstancingGroup.s_color2, m_color2);
		m_property.SetVectorArray(BaseDamageTextInstancingGroup.s_color3, m_color3);
		m_property.SetVectorArray(s_colorTop, m_colorTop);
		m_property.SetVectorArray(s_colorBot, m_colorBot);
		m_property.SetFloatArray(BaseDamageTextInstancingGroup.s_flash, m_flashPercent);
		m_property.SetFloatArray(BaseDamageTextInstancingGroup.s_alpha, m_alphaPercent);
		m_property.SetVectorArray(BaseDamageTextInstancingGroup.s_sweepColor, m_sweepColor);
		m_property.SetVectorArray(BaseDamageTextInstancingGroup.s_darkenColor, m_darkenColor);
		m_property.SetFloatArray(BaseDamageTextInstancingGroup.s_sweepValue, m_sweepValue);
		m_property.SetFloatArray(BaseDamageTextInstancingGroup.s_sweepInterval, m_sweepInterval);
		m_property.SetFloatArray(BaseDamageTextInstancingGroup.s_sweepWidth, m_sweepWidth);
		m_property.SetVectorArray(s_mainColor, m_mainColor);
		m_property.SetFloatArray(s_useRamp, m_useRamp);
		m_property.SetVectorArray(s_effectUv, m_rampUV);
		m_property.SetFloatArray(s_useSmallTex, m_useSmallTex);
		Graphics.DrawMeshInstanced(mesh, 0, material, m_matrix, index, m_property, ShadowCastingMode.Off, receiveShadows: false, 5, camera);
	}

	public override void Renderer(float deltaTime)
	{
		if (m_data.Count == 0)
		{
			return;
		}
		for (int num = m_data.Count - 1; num >= 0; num--)
		{
			DamageText damageText = m_data.get_Item(num);
			if (damageText.complete)
			{
				m_data.RemoveAt(num);
				ClassManager.Free(damageText);
			}
		}
		int index = 0;
		for (int i = 0; i < m_data.Count; i++)
		{
			DamageText damageText2 = m_data.get_Item(i);
			damageText2.OnUpdate(deltaTime);
			if (!damageText2.renderText.OutOfScreen())
			{
				RenderDamageText renderText = m_data.get_Item(i).renderText;
				Render(renderText.damageTextDataInfo, ref index);
			}
		}
		ApplyRender(index, CameraManager.uiCamera);
	}
}
