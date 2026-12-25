using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class FsrRender
{
	public static class ConstantBuffer
	{
		public static int fsrMipBias = Shader.PropertyToID("_FsrMipBias");

		public static int fsrMipBiasPow2 = Shader.PropertyToID("_FsrMipBiasPow2");

		public static int inputTexRes = Shader.PropertyToID("_InputTexture");

		public static int upSampleTex = Shader.PropertyToID("_upSampleTex");

		public static int con0 = Shader.PropertyToID("con0");

		public static int con1 = Shader.PropertyToID("con1");

		public static int con2 = Shader.PropertyToID("con2");

		public static int con3 = Shader.PropertyToID("con3");

		public static int RCASConstant = Shader.PropertyToID("_RcasConstant");
	}

	private const string m_FsrShaderPath = "Assets/GameProject/RuntimeAssets/Shader_ABS/Fsr/Fsr.shader";

	public static FSRGrade m_gmTestGrade;

	public FSRGrade m_grade;

	private Material m_FsrMaterial;

	private float m_sharpness = 0.2f;

	private Vector4 m_con0;

	private Vector4 m_con1;

	private Vector4 m_con2;

	private Vector4 m_con3;

	private static FsrRender m_instance;

	public static FsrRender Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new FsrRender();
			}
			return m_instance;
		}
	}

	private FsrRender()
	{
		Shader shader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/Fsr/Fsr.shader") as Shader;
		if (shader == null)
		{
			Debug.Log("fsrShader load fail");
			return;
		}
		if (!shader.isSupported)
		{
			Debug.Log("fsrShader not support");
			return;
		}
		Debug.Log("fsrShader load success");
		m_FsrMaterial = new Material(shader);
	}

	public void SetFsrGrade(FSRGrade p1)
	{
		m_grade = p1;
	}

	public float GetRenderTextureScale()
	{
		if (m_FsrMaterial == null)
		{
			return 1f;
		}
		return GradeToScale(m_grade);
	}

	public FSRGrade ScaleToCloseGrade(float p1)
	{
		FSRGrade result = FSRGrade.None;
		float num = 1f;
		for (FSRGrade fSRGrade = FSRGrade.Ultra_Quality; fSRGrade <= FSRGrade.Performance; fSRGrade++)
		{
			float num2 = Mathf.Abs(GradeToScale(fSRGrade) - p1);
			if (num2 < num)
			{
				result = fSRGrade;
				num = num2;
			}
		}
		return result;
	}

	public float GradeToScale(FSRGrade p1)
	{
		return p1 switch
		{
			FSRGrade.Ultra_Quality => 0.77f, 
			FSRGrade.Quality => 0.67f, 
			FSRGrade.Balanced => 0.59f, 
			FSRGrade.Performance => 0.5f, 
			_ => 1f, 
		};
	}

	public float GradeToMipBias(FSRGrade p1)
	{
		float result = 0f;
		switch (p1)
		{
		case FSRGrade.Ultra_Quality:
			result = -0.38f;
			break;
		case FSRGrade.Quality:
			result = -0.58f;
			break;
		case FSRGrade.Balanced:
			result = -0.79f;
			break;
		case FSRGrade.Performance:
			result = -1f;
			break;
		}
		return result;
	}

	private void SetupConstant(float p1, float p2)
	{
		m_con0.x = p1 / (float)Screen.width;
		m_con0.y = p2 / (float)Screen.height;
		m_con0.z = 0.5f * p1 / (float)Screen.width - 0.5f;
		m_con0.w = 0.5f * p2 / (float)Screen.height - 0.5f;
		m_con1.x = 1f / p1;
		m_con1.y = 1f / p2;
		m_con1.z = m_con1.x;
		m_con1.w = 0f - m_con1.y;
		m_con2.x = 0f - m_con1.x;
		m_con2.y = 2f / p2;
		m_con2.z = m_con1.x;
		m_con2.w = m_con2.y;
		m_con3.y = 4f / p2;
		m_FsrMaterial.SetVector(ConstantBuffer.con0, m_con0);
		m_FsrMaterial.SetVector(ConstantBuffer.con1, m_con1);
		m_FsrMaterial.SetVector(ConstantBuffer.con2, m_con2);
		m_FsrMaterial.SetVector(ConstantBuffer.con3, m_con3);
	}

	public bool Render(CommandBuffer p1, RenderTexture p2)
	{
		p1.SetGlobalFloat(ConstantBuffer.fsrMipBias, 0f);
		p1.SetGlobalFloat(ConstantBuffer.fsrMipBiasPow2, 1f);
		if (m_FsrMaterial == null)
		{
			return false;
		}
		float num = GradeToMipBias(m_grade);
		float value = Mathf.Pow(2f, num);
		p1.SetGlobalFloat(ConstantBuffer.fsrMipBias, num);
		p1.SetGlobalFloat(ConstantBuffer.fsrMipBiasPow2, value);
		if (m_grade == FSRGrade.None)
		{
			return false;
		}
		p1.GetTemporaryRT(desc: new RenderTextureDescriptor
		{
			width = Screen.width,
			height = Screen.height,
			colorFormat = RenderTextureFormat.ARGB32,
			sRGB = true,
			volumeDepth = 1,
			msaaSamples = 1,
			dimension = TextureDimension.Tex2D,
			depthBufferBits = 0
		}, nameID: ConstantBuffer.upSampleTex);
		RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(ConstantBuffer.upSampleTex);
		SetupConstant(p2.width, p2.height);
		p1.SetRenderTarget(renderTargetIdentifier, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
		p1.SetViewport(new Rect(0f, 0f, Screen.width, Screen.height));
		p1.SetGlobalTexture(ConstantBuffer.inputTexRes, p2);
		p1.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, m_FsrMaterial, 0, 0);
		float value2 = Mathf.Pow(2f, 0f - m_sharpness);
		m_FsrMaterial.SetFloat(ConstantBuffer.RCASConstant, value2);
		p1.SetGlobalTexture(ConstantBuffer.inputTexRes, renderTargetIdentifier);
		p1.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, BuiltinRenderTextureType.CameraTarget, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
		p1.SetViewport(new Rect(0f, 0f, Screen.width, Screen.height));
		p1.SetGlobalFloat("_ScreenHeight", (long)Screen.height - 1L);
		p1.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, m_FsrMaterial, 0, 1);
		return true;
	}

	private Object GetObject(string p1)
	{
		if (ResourceManager.Instance != null)
		{
			return ResourceManager.Instance.LoadAssetSync<Object>(p1);
		}
		return null;
	}
}
