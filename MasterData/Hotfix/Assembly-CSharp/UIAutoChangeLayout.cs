using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

public class UIAutoChangeLayout : MonoBehaviour
{
	public DJHKGCCKDDH mChangeType;

	public float mHorizontalMinValue;

	public float mHorizontalMaxValue;

	public float mVerticalMinValue;

	public float mVerticalMaxValue;

	public float lerpTime = 0.5f;

	[SerializeField]
	private LayoutElement layout;

	public TweenCallback startAction;

	public TweenCallback finishAction;

	private TweenerCore<float, float, FloatOptions> AJHOEHBBFLO;

	private TweenerCore<float, float, FloatOptions> BJNNEBHJNIC;

	public void GGFFEAHDAJN()
	{
		NBPHFAMKOOI(JMIBAFKJDJF: true);
	}

	private void MIMNMEJADIA(float IMBDBDFDNLH)
	{
		layout.minWidth = IMBDBDFDNLH;
	}

	public void PIMLBJGKNFG()
	{
		startAction = null;
		finishAction = null;
	}

	public void BAFLHDKCBMD()
	{
		finishAction?.Invoke();
		NBPHFAMKOOI(JMIBAFKJDJF: false);
	}

	private float MANEBDGAHKM()
	{
		return layout.minWidth;
	}

	private void NBPHFAMKOOI(bool JMIBAFKJDJF, TweenCallback JJKNCOLEFOO = null)
	{
		float num = 0f;
		AJHOEHBBFLO?.Kill();
		BJNNEBHJNIC?.Kill();
		switch (mChangeType)
		{
		case DJHKGCCKDDH.Horizontal:
			num = (JMIBAFKJDJF ? mHorizontalMaxValue : mHorizontalMinValue);
			AJHOEHBBFLO = FLDPHCBCHLC.BKEFJIPAPEF(MANEBDGAHKM, MIMNMEJADIA, num, lerpTime, JJKNCOLEFOO);
			break;
		case DJHKGCCKDDH.Vertical:
			num = (JMIBAFKJDJF ? mVerticalMaxValue : mVerticalMinValue);
			BJNNEBHJNIC = FLDPHCBCHLC.BKEFJIPAPEF(AGDKKFIHHIC, MIPBCJIIOFM, num, lerpTime, JJKNCOLEFOO);
			break;
		case DJHKGCCKDDH.HorizontalAndVertical:
			num = (JMIBAFKJDJF ? mHorizontalMaxValue : mHorizontalMinValue);
			AJHOEHBBFLO = FLDPHCBCHLC.BKEFJIPAPEF(MANEBDGAHKM, MIMNMEJADIA, num, lerpTime);
			num = (JMIBAFKJDJF ? mVerticalMaxValue : mVerticalMinValue);
			BJNNEBHJNIC = FLDPHCBCHLC.BKEFJIPAPEF(AGDKKFIHHIC, MIPBCJIIOFM, num, lerpTime, JJKNCOLEFOO);
			break;
		}
	}

	public void PHKNLAFAINO()
	{
		NBPHFAMKOOI(JMIBAFKJDJF: true, startAction);
	}

	private float AGDKKFIHHIC()
	{
		return layout.minHeight;
	}

	private void Awake()
	{
		layout = transform.GetComponent<LayoutElement>();
	}

	private void MIPBCJIIOFM(float IMBDBDFDNLH)
	{
		layout.minHeight = IMBDBDFDNLH;
	}
}
