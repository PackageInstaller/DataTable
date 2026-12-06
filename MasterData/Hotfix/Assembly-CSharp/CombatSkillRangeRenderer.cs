using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CombatSkillRangeRenderer : MonoBehaviour
{
	public enum ECPBEFAFBFD
	{
		_9x9 = 9,
		_17x17 = 17,
		_19x19 = 19
	}

	public Image uiImage;

	private ECPBEFAFBFD INADBLBCNJD = ECPBEFAFBFD._9x9;

	private int CKOJMDAONBB;

	private ComputeBuffer PJOEPJLIBJB;

	private static readonly int KACOJFCCKKP = Shader.PropertyToID("_ColorBuffer");

	private static readonly int JONMLIPBAFM = Shader.PropertyToID("_PixelCount");

	public void NCOAPLKPHMA(ECPBEFAFBFD INADBLBCNJD, Color[] FCCBAOGFLFI)
	{
		this.INADBLBCNJD = INADBLBCNJD;
		CKOJMDAONBB = (int)INADBLBCNJD;
		CKOJMDAONBB *= CKOJMDAONBB;
		JBGMLCDGBCP(ref PJOEPJLIBJB, CKOJMDAONBB);
		PJOEPJLIBJB.SetData(FCCBAOGFLFI);
		if (uiImage != null)
		{
			Material material = uiImage.material;
			material.SetFloat(JONMLIPBAFM, (float)INADBLBCNJD);
			material.SetBuffer(KACOJFCCKKP, PJOEPJLIBJB);
		}
	}

	private void JBGMLCDGBCP(ref ComputeBuffer PJOEPJLIBJB, int CCFNJIAIHMB)
	{
		if (PJOEPJLIBJB == null || PJOEPJLIBJB.count != CCFNJIAIHMB)
		{
			if (PJOEPJLIBJB != null)
			{
				PJOEPJLIBJB.Release();
			}
			PJOEPJLIBJB = new ComputeBuffer(CCFNJIAIHMB, 16, ComputeBufferType.Structured);
		}
	}

	private void OnDestroy()
	{
		if (PJOEPJLIBJB != null)
		{
			PJOEPJLIBJB.Release();
		}
	}
}
