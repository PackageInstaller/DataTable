using UnityEngine;
using UnityEngine.UI;

public class GlassImage : MonoBehaviour
{
	[Range(1f, 3f)]
	public int scale = 1;

	[Range(1f, 5f)]
	public int blurTime = 1;

	[Range(0f, 5f)]
	public float blurSize = 1f;

	private RenderTexture HHMINAACLIF;

	private RawImage IDDEGFINOOH;

	private void JNPBIOKOCLH()
	{
		if (HHMINAACLIF != null)
		{
			RenderTexture.ReleaseTemporary(HHMINAACLIF);
		}
		HHMINAACLIF = CPCHHGOFGPK.MFKBKJGLFNO(scale, blurTime, blurSize);
		IDDEGFINOOH.texture = HHMINAACLIF;
	}

	public void Start()
	{
		IDDEGFINOOH = GetComponent<RawImage>();
		if (IDDEGFINOOH == null)
		{
			IDDEGFINOOH = gameObject.AddComponent<RawImage>();
		}
		JNPBIOKOCLH();
	}

	public void BGEOHDGJPOC()
	{
		if (HHMINAACLIF != null)
		{
			RenderTexture.ReleaseTemporary(HHMINAACLIF);
			HHMINAACLIF = null;
		}
	}
}
