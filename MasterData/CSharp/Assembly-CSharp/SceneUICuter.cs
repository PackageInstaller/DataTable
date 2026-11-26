using System.Collections;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Rendering.Azur;

[RequireComponent(typeof(LImage))]
public class SceneUICuter : MonoBehaviour
{
	public Material cutInMaterial;

	public Material cutOutMaterial;

	public float phaseTime1 = 0.4f;

	public float phaseTime2 = 0.8f;

	private RenderTexture m_screenTexture;

	private Material m_currentMat;

	public LImage m_currentImg;

	private readonly int _MainTex = Shader.PropertyToID("_MainTex");

	private readonly int _PhaseRange1 = Shader.PropertyToID("_PhaseRange1");

	private readonly int _PhaseRange2 = Shader.PropertyToID("_PhaseRange2");

	public void OnDestroy()
	{
		if ((bool)m_screenTexture)
		{
			RTManager.Release(ref m_screenTexture);
		}
	}

	private RenderTexture GetRenderTexture()
	{
		if ((bool)m_screenTexture)
		{
			RTManager.Release(ref m_screenTexture);
		}
		m_screenTexture = RTManager.Get(ERTTier.Tier2, "SceneUICuter-loading_1");
		return m_screenTexture;
	}

	public void StartSceneCutIn()
	{
		if ((bool)cutInMaterial)
		{
			m_currentMat = cutInMaterial;
			m_currentImg.material = cutInMaterial;
			m_currentImg.enabled = false;
			RenderTexture tex = GetRenderTexture();
			UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, tex, _capture3D: false, _linear: false, () =>
			{
				m_currentImg.sprite = null;
				m_currentImg.material = cutInMaterial;
				m_currentImg.enabled = true;
				cutInMaterial.SetTexture(_MainTex, tex);
				DoPhase1(phaseTime1);
			});
		}
	}

	public void StartSceneCutOutAndCapture()
	{
		if ((bool)cutOutMaterial)
		{
			Material mat = cutOutMaterial;
			m_currentMat = mat;
			m_currentImg.material = mat;
			m_currentImg.enabled = false;
			RenderTexture tex = GetRenderTexture();
			UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, tex, _capture3D: false, _linear: false, () =>
			{
				m_currentImg.sprite = null;
				m_currentImg.material = mat;
				m_currentImg.enabled = true;
				mat.SetTexture(_MainTex, tex);
				DoPhase1(phaseTime1);
				CameraManager.ExitBattle();
			});
		}
	}

	public void StartSceneCutOut(float time = -1f)
	{
		if ((bool)cutOutMaterial)
		{
			m_currentMat = cutOutMaterial;
			m_currentImg.material = cutOutMaterial;
			m_currentImg.enabled = false;
			m_currentImg.enabled = true;
			DoPhase1((time == -1f) ? phaseTime1 : time);
		}
	}

	public void ContinueSceneCut()
	{
		DoPhase2(phaseTime2);
	}

	private void DoPhase1(float time)
	{
		m_currentMat.SetFloat(_PhaseRange1, 0f);
		m_currentMat.SetFloat(_PhaseRange2, 0f);
		StartCoroutine(DoPhase(m_currentMat, time, _PhaseRange1));
	}

	private void DoPhase2(float time)
	{
		StartCoroutine(DoPhase(m_currentMat, time, _PhaseRange2));
	}

	private IEnumerator DoPhase(Material mat, float totalTime, int propertyID)
	{
		float time = 0f;
		while (time < totalTime)
		{
			time += Time.deltaTime;
			float value = time / totalTime;
			mat.SetFloat(propertyID, value);
			yield return null;
		}
	}

	public Texture2D RenderScreenTexture()
	{
		if (m_screenTexture == null)
		{
			m_screenTexture = GetRenderTexture();
		}
		RenderTexture rt = RTManager.GetBySize(m_screenTexture.width, m_screenTexture.height, "SceneUICuter-loading_2", temp: true, 24);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = rt;
		Graphics.Blit(m_currentMat.mainTexture, rt, m_currentMat);
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("SceneUICuter", rt.width, rt.height, TextureFormat.ARGB32);
		texture2D.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		RTManager.Release(ref rt);
		return texture2D;
	}
}
