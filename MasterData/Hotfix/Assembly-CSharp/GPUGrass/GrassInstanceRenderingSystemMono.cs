using UnityEngine;

namespace GPUGrass;

public class GrassInstanceRenderingSystemMono : MonoBehaviour
{
	[Header("渲染方式")]
	public OIBNHEMDJIN grassRenderMode;

	[Header("草地设置")]
	public GrassDistribution grassDistribution;

	public float[] lodDistanceBands = new float[3] { 20f, 40f, 60f };

	public bool lodStrippingEnabled;

	[Header("调试")]
	public bool debugEnabled;

	public IGMAPNPPCDK debugMode;

	public bool EnableDepthPass;

	private bool PKMOINEKCNC;

	private bool JEMCBKCHBIF;

	private JIGFEFMMCMJ LAKIBBGAHGB => JIGFEFMMCMJ.IMEHFOJFKKB;

	private void Update()
	{
		EKAFLOPAEEJ();
		LAKIBBGAHGB.Update();
		if (EnableDepthPass != JEMCBKCHBIF)
		{
			LAKIBBGAHGB.PIGEEBOOFGM = EnableDepthPass;
			JEMCBKCHBIF = EnableDepthPass;
		}
	}

	private void OnDisable()
	{
		LAKIBBGAHGB.OONPKLNIDAK();
		PKMOINEKCNC = false;
	}

	private void EKAFLOPAEEJ()
	{
		LAKIBBGAHGB.ABHEFDADAMO = grassRenderMode;
		LAKIBBGAHGB.PANICNLFIIM = grassDistribution;
		LAKIBBGAHGB.GLFPGEIDAMP = lodDistanceBands;
		LAKIBBGAHGB.APJJLPGFMAG = lodStrippingEnabled;
		LAKIBBGAHGB.BPGFADAPGJD = debugEnabled;
		LAKIBBGAHGB.CHAHDINNPII = debugMode;
	}

	private void OnDrawGizmos()
	{
		LAKIBBGAHGB.NNDKGGNAOCK();
	}

	public void OGKLMDDFHCK()
	{
		LAKIBBGAHGB.OGKLMDDFHCK();
	}

	public void GKJFLLLGLLG()
	{
		LAKIBBGAHGB.GKJFLLLGLLG();
	}

	private void OnEnable()
	{
		if (!PKMOINEKCNC)
		{
			Start();
		}
	}

	private void Start()
	{
		EKAFLOPAEEJ();
		if (!ResUpdateConfig.Instance.UseAB)
		{
			LAKIBBGAHGB.BNOPKDNNFDN = true;
		}
		LAKIBBGAHGB.NKNEIOMHCII(Camera.main);
		PKMOINEKCNC = true;
	}

	private void OnDestroy()
	{
		LAKIBBGAHGB.OONPKLNIDAK();
	}
}
