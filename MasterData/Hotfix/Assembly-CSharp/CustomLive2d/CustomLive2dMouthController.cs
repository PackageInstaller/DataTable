using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dMouthController : MonoBehaviour, CAKKIBNOMFF
{
	[SerializeField]
	public CustomLive2dLipSynchData[] LipSynchData;

	[Range(0f, 1f)]
	[SerializeField]
	public float MouthOpening;

	public int FrameCount;

	private CustomLive2dRender[] DHCNFBDKPOI;

	private CustomLive2dExpressionController ENEIEHCGOAD;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	public int FHLFFMNNOAP => EBAALPIFLFI.ILGKHKIIBEM;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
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

	public void GBMAMCOEABP()
	{
		if (DHCNFBDKPOI == null || LipSynchData == null || LipSynchData.Length == 0)
		{
			return;
		}
		string eLCCGHFPCJJ = ((ENEIEHCGOAD != null) ? ENEIEHCGOAD.KCFOJIBKGHI() : string.Empty);
		string text = ((ENEIEHCGOAD != null) ? ENEIEHCGOAD.MIJNCIKHCJD : null);
		CustomLive2dLipSynchData customLive2dLipSynchData = AOLNMLDPGGO(eLCCGHFPCJJ);
		CustomLive2dLipSynchData customLive2dLipSynchData2 = ((text != null) ? AOLNMLDPGGO(text) : null);
		if (customLive2dLipSynchData == null && customLive2dLipSynchData2 == null)
		{
			return;
		}
		float num = JKNAPFNFEBK(FPNMIMNEDCE());
		float pMPFKPHJBBP = ((text != null) ? JKNAPFNFEBK(ENEIEHCGOAD.LHADIMPONHF) : 0f);
		FrameCount = ((num >= 2.1474836E+09f) ? int.MaxValue : Mathf.CeilToInt(num));
		CustomLive2dRender[] dHCNFBDKPOI = DHCNFBDKPOI;
		foreach (CustomLive2dRender customLive2dRender in dHCNFBDKPOI)
		{
			if (!(customLive2dRender == null))
			{
				string bLDBPLGAPEH = customLive2dRender.name;
				CustomLive2dLipSynchData.AHFFMCLPLPP? nABLGHAAJAN = MFFFGIJCDJD(customLive2dLipSynchData, bLDBPLGAPEH, num);
				CustomLive2dLipSynchData.AHFFMCLPLPP? jDKECNKNEHE = MFFFGIJCDJD(customLive2dLipSynchData2, bLDBPLGAPEH, pMPFKPHJBBP);
				if (nABLGHAAJAN.HasValue || jDKECNKNEHE.HasValue)
				{
					customLive2dRender.PPCAOBJPFOG(jDKECNKNEHE, nABLGHAAJAN);
				}
			}
		}
	}

	private void Start()
	{
		_ = LipSynchData;
		ENEIEHCGOAD = GetComponent<CustomLive2dExpressionController>();
		DHCNFBDKPOI = GetComponentsInChildren<CustomLive2dRender>();
	}

	private static CustomLive2dLipSynchData.AHFFMCLPLPP? MFFFGIJCDJD(CustomLive2dLipSynchData DMLAAAJAFLL, string BLDBPLGAPEH, float PMPFKPHJBBP)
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
		CustomLive2dLipSynchData.DrawableMouthFrameData drawableMouthFrameData = DMLAAAJAFLL.DrawableFrameDataList[num];
		if (drawableMouthFrameData.FrameDatas == null || drawableMouthFrameData.FrameDatas.Length == 0)
		{
			return null;
		}
		PMPFKPHJBBP = Mathf.Clamp(PMPFKPHJBBP, 0f, drawableMouthFrameData.FrameDatas.Length - 1);
		int num2 = Mathf.FloorToInt(PMPFKPHJBBP);
		int pMPFKPHJBBP = Mathf.CeilToInt(PMPFKPHJBBP);
		return new CustomLive2dLipSynchData.AHFFMCLPLPP
		{
			POCODBPIKJM = drawableMouthFrameData.NHOPMILLDMK(num2),
			MCHDLFOLIFB = drawableMouthFrameData.NHOPMILLDMK(pMPFKPHJBBP),
			NAEJIDJEDKH = PMPFKPHJBBP - (float)num2
		};
	}

	private CustomLive2dLipSynchData AOLNMLDPGGO(string ELCCGHFPCJJ)
	{
		for (int i = 0; i < LipSynchData.Length; i++)
		{
			CustomLive2dLipSynchData customLive2dLipSynchData = LipSynchData[i];
			if (!(customLive2dLipSynchData == null) && (string.IsNullOrEmpty(ELCCGHFPCJJ) || customLive2dLipSynchData.ExpressionName == ELCCGHFPCJJ))
			{
				return customLive2dLipSynchData;
			}
		}
		return null;
	}

	public void IFEOEGOLKAI()
	{
		if (enabled)
		{
			GBMAMCOEABP();
		}
	}

	private float JKNAPFNFEBK(float KKHCPNMBMCC)
	{
		float num = (float.IsNaN(KKHCPNMBMCC) ? 1f : Mathf.Max(1f, KKHCPNMBMCC));
		float num2 = (float.IsNaN(MouthOpening) ? 0f : MouthOpening);
		float num3 = 30f * (num - num2);
		if (!float.IsNaN(num3))
		{
			return Mathf.Max(0f, num3);
		}
		return 0f;
	}

	public CustomLive2dMouthController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnDisable()
	{
		Debug.Log(" OnDisable");
	}

	private float FPNMIMNEDCE()
	{
		if (ENEIEHCGOAD == null || ENEIEHCGOAD.ExpressionsList == null)
		{
			return 0f;
		}
		CustomLive2dExpressionData[] listExpression = ENEIEHCGOAD.ExpressionsList.ListExpression;
		int currentExpressionIndex = ENEIEHCGOAD.CurrentExpressionIndex;
		if (listExpression == null || currentExpressionIndex < 0 || currentExpressionIndex >= listExpression.Length || listExpression[currentExpressionIndex] == null)
		{
			return 0f;
		}
		return listExpression[currentExpressionIndex].MouthOpenValue;
	}
}
