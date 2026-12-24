[RequireComponent(typeof(TMP_Text))]
public class CombatJumpText : MonoBehaviour
{
	private TMP_Text text;

	public JumpTextSettings textSetting;

	private bool isPlay;

	private float customTime;

	private int listLine;

	private Material material;

	private Matrix4x4 matrix;

	public const string k_TextResizing = "_TEXTRESIZING_ON";

	public const string k_Canvas2Localg = "_Canvas2Local";

	public const string k_Local2Canvas = "_Local2Canvas";

	public const string k_PlaybackSpeed = "_PlaybackSpeed";

	public const string k_ScalingSize = "_ScalingSize";

	public const string k_CustomTime = "_CustomTime";

	private void Awake()
	{
		if (WrappersManagerImpl.IsPatched(21))
		{
			WrappersManagerImpl.GetPatch(21).__Gen_Wrap_11(this);
			return;
		}
		text = GetComponent<TMP_Text>();
		material = text.fontMaterial;
		if (material == null)
		{
			UnityEngine.Debug.LogError("text材质不能为空!");
		}
	}

	public void Play()
	{
		if (WrappersManagerImpl.IsPatched(22))
		{
			WrappersManagerImpl.GetPatch(22).__Gen_Wrap_11(this);
			return;
		}
		isPlay = true;
		customTime = 0f;
		TextMagnification();
		UpdateMatrix();
	}

	public void Stop()
	{
		if (WrappersManagerImpl.IsPatched(26))
		{
			WrappersManagerImpl.GetPatch(26).__Gen_Wrap_11(this);
		}
		else if (isPlay)
		{
			customTime = 0f;
			if (material != null)
			{
				material.DisableKeyword("_TEXTRESIZING_ON");
			}
			isPlay = false;
		}
	}

	private void Update()
	{
		if (WrappersManagerImpl.IsPatched(27))
		{
			WrappersManagerImpl.GetPatch(27).__Gen_Wrap_11(this);
		}
		else if (isPlay)
		{
			UpdateMatrix();
			CustomTime();
		}
	}

	private void OnDisable()
	{
		if (WrappersManagerImpl.IsPatched(29))
		{
			WrappersManagerImpl.GetPatch(29).__Gen_Wrap_11(this);
		}
		else
		{
			Stop();
		}
	}

	private void TextMagnification()
	{
		if (WrappersManagerImpl.IsPatched(23))
		{
			WrappersManagerImpl.GetPatch(23).__Gen_Wrap_11(this);
			return;
		}
		matrix = CalcCanvas2LocalMatrix();
		TMP_TextInfo textInfo = text.textInfo;
		Mesh mesh = text.mesh;
		Vector4[] array = new Vector4[mesh.vertexCount];
		int characterCount = textInfo.characterCount;
		material.EnableKeyword("_TEXTRESIZING_ON");
		if (textSetting != null && textSetting.jumpTextSetting.Count != 0)
		{
			if (characterCount < 4)
			{
				listLine = 0;
			}
			else if (characterCount < 6)
			{
				listLine = 1;
			}
			else
			{
				listLine = 2;
			}
		}
		for (int i = 0; i < characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (!tMP_CharacterInfo.isVisible || tMP_CharacterInfo.materialReferenceIndex > textInfo.meshInfo.Length)
			{
				continue;
			}
			Vector3[] vertices = textInfo.meshInfo[tMP_CharacterInfo.materialReferenceIndex].vertices;
			Vector3 zero = Vector3.zero;
			int vertexIndex = tMP_CharacterInfo.vertexIndex;
			float y = (float)i / (float)characterCount;
			for (int j = 0; j < 4; j++)
			{
				if (tMP_CharacterInfo.vertexIndex + j < vertices.Length)
				{
					zero += vertices[tMP_CharacterInfo.vertexIndex + j];
				}
			}
			Vector4 vector = new Vector4((zero / 4f).x, y, 0f, 1f);
			for (int k = 0; k < 4; k++)
			{
				array[vertexIndex + k] = vector;
			}
		}
		mesh.tangents = array;
		text.ForceMeshUpdate();
	}

	private Matrix4x4 CalcCanvas2LocalMatrix()
	{
		if (WrappersManagerImpl.IsPatched(24))
		{
			return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_13(this);
		}
		Canvas[] componentsInParent = GetComponentsInParent<Canvas>();
		if (componentsInParent != null && componentsInParent.Length != 0)
		{
			Canvas canvas = componentsInParent[componentsInParent.Length - 1];
			if (canvas != null)
			{
				return transform.worldToLocalMatrix * canvas.transform.localToWorldMatrix;
			}
		}
		UnityEngine.Debug.LogWarning("当前对象没有父级Canvas组件。");
		return Matrix4x4.identity;
	}

	private void UpdateMatrix()
	{
		if (WrappersManagerImpl.IsPatched(25))
		{
			WrappersManagerImpl.GetPatch(25).__Gen_Wrap_11(this);
		}
		else if (textSetting != null && textSetting.jumpTextSetting.Count != 0 && listLine <= textSetting.jumpTextSetting.Count)
		{
			material.SetMatrix("_Canvas2Local", matrix);
			material.SetMatrix("_Local2Canvas", matrix.inverse);
			material.SetFloat("_PlaybackSpeed", textSetting.jumpTextSetting[listLine].playbackSpeed);
			material.SetFloat("_ScalingSize", textSetting.jumpTextSetting[listLine].scalingSize);
		}
	}

	private void CustomTime()
	{
		if (WrappersManagerImpl.IsPatched(28))
		{
			WrappersManagerImpl.GetPatch(28).__Gen_Wrap_11(this);
			return;
		}
		customTime += Time.deltaTime;
		material.SetFloat("_CustomTime", customTime);
	}
}
