using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ProportionalScalingFill : MonoBehaviour
{
	public ProportionalScalingFillBasisMode basisMode;

	public int basisWidth;

	public int basisHeight;

	public RectTransform basisTrans;

	private int realBasisWidth;

	private int realBasisHeight;

	private void OnEnable()
	{
		if (basisMode == ProportionalScalingFillBasisMode.ReferenceTransform)
		{
			if (basisTrans != null)
			{
				realBasisWidth = (int)basisTrans.rect.width;
				realBasisHeight = (int)basisTrans.rect.height;
			}
		}
		else
		{
			realBasisWidth = basisWidth;
			realBasisHeight = basisHeight;
		}
		Adapt();
	}

	private void OnDisable()
	{
	}

	private void OnScreenSizeChanged()
	{
		Adapt();
	}

	private void Adapt()
	{
		if (realBasisWidth > 0 && realBasisHeight > 0)
		{
			float num = (float)realBasisWidth / (float)realBasisHeight;
			float num2 = (float)Screen.width / (float)Screen.height;
			float num3 = 1f;
			num3 = ((!(num > num2)) ? ((float)Screen.width / (float)realBasisWidth) : ((float)Screen.height / (float)realBasisHeight));
			transform.localScale = new Vector3(num3, num3, 1f);
		}
	}
}
