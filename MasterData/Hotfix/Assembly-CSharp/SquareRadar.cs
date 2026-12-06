using DG.Tweening;
using UnityEngine;

public class SquareRadar : CustomPolygon
{
	private const float DFEEMMPPENE = 300f;

	private float ABLMEECPNBD = 60f;

	private float HIEIONGJBHK = 0.24f;

	public float[] v = new float[4];

	private float JFGHDPLPDDC()
	{
		return -1f * VertexLocalPos[2].y;
	}

	private void KKIJCPKGEGH(float IMBDBDFDNLH)
	{
		VertexLocalPos[0] = new Vector3(0f, IMBDBDFDNLH, 0f);
	}

	private float DNLPLJBFCJE()
	{
		return -1f * VertexLocalPos[1].x;
	}

	public void GODHBEHJIGJ(float[] MHJJIJFELHB)
	{
		v = MHJJIJFELHB;
		FLDPHCBCHLC.BKEFJIPAPEF(JAFNDJFIDHO, KKIJCPKGEGH, DPLLFMBBOJK(MHJJIJFELHB[0], ABLMEECPNBD), 0.3f).SetEase(Ease.InSine);
		FLDPHCBCHLC.BKEFJIPAPEF(DNLPLJBFCJE, CMEDHBLKGCP, DPLLFMBBOJK(MHJJIJFELHB[1], ABLMEECPNBD), 0.3f).SetEase(Ease.InSine);
		FLDPHCBCHLC.BKEFJIPAPEF(JFGHDPLPDDC, NMBGKCCDFGA, DPLLFMBBOJK(MHJJIJFELHB[2], ABLMEECPNBD), 0.3f).SetEase(Ease.InSine);
		FLDPHCBCHLC.BKEFJIPAPEF(GNJDAFKNKFP, GIOOIDEEANJ, DPLLFMBBOJK(MHJJIJFELHB[3], ABLMEECPNBD), 0.3f).SetEase(Ease.InSine);
	}

	private void GIOOIDEEANJ(float IMBDBDFDNLH)
	{
		VertexLocalPos[3] = new Vector3(IMBDBDFDNLH, 0f, 0f);
	}

	private float GNJDAFKNKFP()
	{
		return VertexLocalPos[3].x;
	}

	public void LHDFGNMEDHB(float GEMIMMMEDFO, float ILDEBEKHMED)
	{
		ABLMEECPNBD = 300f * GEMIMMMEDFO;
		HIEIONGJBHK = (300f - ABLMEECPNBD) / ILDEBEKHMED;
	}

	private float JAFNDJFIDHO()
	{
		return VertexLocalPos[0].y;
	}

	private void NMBGKCCDFGA(float IMBDBDFDNLH)
	{
		VertexLocalPos[2] = new Vector3(0f, -1f * IMBDBDFDNLH, 0f);
	}

	public void ONGKIAMFGCL(float[] OGDIELENCNL)
	{
		VertexLocalPos[0] = new Vector3(0f, DPLLFMBBOJK(OGDIELENCNL[0], ABLMEECPNBD), 0f);
		VertexLocalPos[1] = new Vector3(DPLLFMBBOJK(-1f * OGDIELENCNL[1], 0f - ABLMEECPNBD), 0f, 0f);
		VertexLocalPos[2] = new Vector3(0f, DPLLFMBBOJK(-1f * OGDIELENCNL[2], 0f - ABLMEECPNBD), 0f);
		VertexLocalPos[3] = new Vector3(DPLLFMBBOJK(OGDIELENCNL[3], ABLMEECPNBD), 0f, 0f);
		SetAllDirty();
	}

	private new void Start()
	{
		VertexLocalPos = new Vector3[4];
	}

	private float DPLLFMBBOJK(float IMBDBDFDNLH, float CONEILLICCH)
	{
		return IMBDBDFDNLH * HIEIONGJBHK + CONEILLICCH;
	}

	private void CMEDHBLKGCP(float IMBDBDFDNLH)
	{
		VertexLocalPos[1] = new Vector3(-1f * IMBDBDFDNLH, 0f, 0f);
	}
}
