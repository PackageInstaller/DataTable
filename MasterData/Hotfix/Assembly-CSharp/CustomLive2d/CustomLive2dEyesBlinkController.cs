using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dEyesBlinkController : MonoBehaviour, CAKKIBNOMFF
{
	[SerializeField]
	public CustomLive2dEyesBlinkData[] EyesBlinkData;

	[SerializeField]
	[Range(0f, 1f)]
	public float EyesOpening = 1f;

	private float HPCFPANCEHL = 1f;

	public int FrameCount;

	private CustomLive2dRender[] DHCNFBDKPOI;

	private Vector2[][] LHJLLDFIKED;

	private Vector2[][] OEJACFFOMMC;

	private CustomLive2dExpressionController ENEIEHCGOAD;

	[CompilerGenerated]
	private readonly bool EMKALNECDBI__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	public int FHLFFMNNOAP => EBAALPIFLFI.LIKNBGIJGDJ;

	public bool CHNIADMGAJM
	{
		[CompilerGenerated]
		get
		{
			return EMKALNECDBI__BackingField;
		}
	}

	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public void IFEOEGOLKAI()
	{
		if (enabled)
		{
			LHBAFILBNCE();
		}
	}

	private void OnEnable()
	{
		Debug.Log("Eyeblink Enable");
		HPCFPANCEHL = 1f;
	}

	private static CustomLive2dEyesBlinkData.EyesFrameData? HJMCKDIEGBJ(CustomLive2dEyesBlinkData DMLAAAJAFLL, string BLDBPLGAPEH, int HGGPKJANDII, int EBNMHCNICGE, float DEFOAMHMDLH, ref Vector2[] JDEPPHKMMHG)
	{
		if (DMLAAAJAFLL == null || DMLAAAJAFLL.DrawableFrameDataList == null)
		{
			return null;
		}
		int num = DMLAAAJAFLL.GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < 0 || num >= DMLAAAJAFLL.DrawableFrameDataList.Length)
		{
			return null;
		}
		CustomLive2dEyesBlinkData.DrawableEyeFrameData drawableEyeFrameData = DMLAAAJAFLL.DrawableFrameDataList[num];
		if (drawableEyeFrameData.FrameDatas == null || drawableEyeFrameData.FrameDatas.Length == 0)
		{
			return null;
		}
		int b = drawableEyeFrameData.FrameDatas.Length - 1;
		CustomLive2dEyesBlinkData.EyesFrameData value = drawableEyeFrameData.NHOPMILLDMK(Mathf.Min(HGGPKJANDII, b));
		CustomLive2dEyesBlinkData.EyesFrameData value2 = drawableEyeFrameData.NHOPMILLDMK(Mathf.Min(EBNMHCNICGE, b));
		Vector2[] vertices = value.Vertices;
		Vector2[] vertices2 = value2.Vertices;
		if (vertices2 == null || vertices2.Length == 0)
		{
			if (vertices == null || vertices.Length == 0)
			{
				return null;
			}
			return value;
		}
		if (vertices == null || vertices.Length != vertices2.Length)
		{
			return value2;
		}
		if (HGGPKJANDII == EBNMHCNICGE || DEFOAMHMDLH <= 0f || vertices == vertices2)
		{
			return value;
		}
		if (JDEPPHKMMHG == null || JDEPPHKMMHG.Length != vertices2.Length)
		{
			JDEPPHKMMHG = new Vector2[vertices2.Length];
		}
		for (int i = 0; i < JDEPPHKMMHG.Length; i++)
		{
			JDEPPHKMMHG[i] = Vector2.Lerp(vertices[i], vertices2[i], DEFOAMHMDLH);
		}
		value2.Vertices = JDEPPHKMMHG;
		return value2;
	}

	public void LHBAFILBNCE()
	{
		if (DHCNFBDKPOI == null || EyesBlinkData == null || EyesBlinkData.Length == 0)
		{
			return;
		}
		float num = (float.IsNaN(EyesOpening) ? 1f : Mathf.Clamp01(EyesOpening));
		float num2 = 20f * (1f - num);
		int num3 = Mathf.FloorToInt(num2);
		int eBNMHCNICGE = Mathf.CeilToInt(num2);
		float dEFOAMHMDLH = num2 - (float)num3;
		FrameCount = num3;
		string eLCCGHFPCJJ = ((ENEIEHCGOAD != null) ? ENEIEHCGOAD.KCFOJIBKGHI() : string.Empty);
		string text = ((ENEIEHCGOAD != null) ? ENEIEHCGOAD.MIJNCIKHCJD : null);
		CustomLive2dEyesBlinkData customLive2dEyesBlinkData = LJBIGGIAIPG(eLCCGHFPCJJ);
		CustomLive2dEyesBlinkData customLive2dEyesBlinkData2 = ((text != null) ? LJBIGGIAIPG(text) : null);
		if (customLive2dEyesBlinkData == null && customLive2dEyesBlinkData2 == null)
		{
			return;
		}
		if (LHJLLDFIKED == null || LHJLLDFIKED.Length != DHCNFBDKPOI.Length)
		{
			LHJLLDFIKED = new Vector2[DHCNFBDKPOI.Length][];
			OEJACFFOMMC = new Vector2[DHCNFBDKPOI.Length][];
		}
		for (int i = 0; i < DHCNFBDKPOI.Length; i++)
		{
			CustomLive2dRender customLive2dRender = DHCNFBDKPOI[i];
			if (!(customLive2dRender == null))
			{
				string bLDBPLGAPEH = customLive2dRender.name;
				CustomLive2dEyesBlinkData.EyesFrameData? jOCLPKEJGPM = HJMCKDIEGBJ(customLive2dEyesBlinkData, bLDBPLGAPEH, num3, eBNMHCNICGE, dEFOAMHMDLH, ref LHJLLDFIKED[i]);
				CustomLive2dEyesBlinkData.EyesFrameData? nHLLDNKMFMG = HJMCKDIEGBJ(customLive2dEyesBlinkData2, bLDBPLGAPEH, num3, eBNMHCNICGE, dEFOAMHMDLH, ref OEJACFFOMMC[i]);
				if (jOCLPKEJGPM.HasValue || nHLLDNKMFMG.HasValue)
				{
					customLive2dRender.PFCKGINGOMP(nHLLDNKMFMG, jOCLPKEJGPM);
				}
			}
		}
	}

	public void EOGLIFOBJPB(int JFDBEBMJNEE)
	{
		EyesOpening = 1f;
		HPCFPANCEHL = EyesOpening;
	}

	private CustomLive2dEyesBlinkData LJBIGGIAIPG(string ELCCGHFPCJJ)
	{
		for (int i = 0; i < EyesBlinkData.Length; i++)
		{
			CustomLive2dEyesBlinkData customLive2dEyesBlinkData = EyesBlinkData[i];
			if (!(customLive2dEyesBlinkData == null) && (string.IsNullOrEmpty(ELCCGHFPCJJ) || customLive2dEyesBlinkData.ExpressionName == ELCCGHFPCJJ))
			{
				return customLive2dEyesBlinkData;
			}
		}
		return null;
	}

	private void Start()
	{
		_ = EyesBlinkData;
		DHCNFBDKPOI = GetComponentsInChildren<CustomLive2dRender>();
		ENEIEHCGOAD = GetComponent<CustomLive2dExpressionController>();
	}
}
