[ExecuteInEditMode]
public class TextResizing : MonoBehaviour
{
	public TMP_Text tmp;

	[Tooltip("缩放高度")]
	[Range(0f, 2f)]
	public float ExtraHeight;

	[Tooltip("频率")]
	[Range(1f, 5f)]
	public float Frequency = 1f;

	[Tooltip("抖动频率")]
	public float JitterFrequency;

	[Tooltip("抖动高度")]
	public float JitterHeight = 2f;

	private void Update()
	{
		if (WrappersManagerImpl.IsPatched(69))
		{
			WrappersManagerImpl.GetPatch(69).__Gen_Wrap_11(this);
		}
		else
		{
			if (!tmp)
			{
				return;
			}
			tmp.ForceMeshUpdate();
			TMP_TextInfo textInfo = tmp.textInfo;
			float width = tmp.rectTransform.rect.width;
			for (int i = 0; i < textInfo.characterCount; i++)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
				if (tMP_CharacterInfo.isVisible)
				{
					Vector3[] vertices = textInfo.meshInfo[tMP_CharacterInfo.materialReferenceIndex].vertices;
					Vector3 zero = Vector3.zero;
					for (int j = 0; j < 4; j++)
					{
						zero += vertices[tMP_CharacterInfo.vertexIndex + j];
					}
					zero /= 4f;
					for (int k = 0; k < 4; k++)
					{
						Vector3 a = vertices[tMP_CharacterInfo.vertexIndex + k] - zero;
						float num = Mathf.Clamp(Mathf.Sin(((float)i / (float)textInfo.characterCount * 0.5f - ExtraHeight - 0.25f - 0.5f) * 3.14f * Frequency) * 0.9f + 0.1f, 0f, 1f);
						float y = Mathf.Sin(Time.time * JitterFrequency) * JitterHeight;
						Vector3 vector = Vector3.Scale(a, new Vector3(1f + num, 1f + num, 1f));
						vertices[tMP_CharacterInfo.vertexIndex + k] = vector + new Vector3(width / (float)textInfo.characterCount * ((float)i + 0.4f), y, 1f - (float)i);
					}
				}
			}
			for (int l = 0; l < textInfo.meshInfo.Length; l++)
			{
				TMP_MeshInfo tMP_MeshInfo = textInfo.meshInfo[l];
				tMP_MeshInfo.mesh.vertices = tMP_MeshInfo.vertices;
				tmp.UpdateGeometry(tMP_MeshInfo.mesh, l);
			}
		}
	}
}
