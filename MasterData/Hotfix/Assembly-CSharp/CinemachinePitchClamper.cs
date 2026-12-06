using Cinemachine;
using UnityEngine;

public class CinemachinePitchClamper : CinemachineExtension
{
	private JEDDCELOEPH OGAHJJLDFAI;

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState DCNCKLOKFJM, float PHLIBECGKMO)
	{
		if (OGAHJJLDFAI != null && OGAHJJLDFAI.HGMNHDGNFJH != null && OGAHJJLDFAI.HGMNHDGNFJH.JEKKLONAJKK && FGFDEEDIBAO == CinemachineCore.Stage.Aim)
		{
			Vector3 eulerAngles = DCNCKLOKFJM.RawOrientation.eulerAngles;
			bool flag = false;
			float hPHDIAGFFEM = OGAHJJLDFAI.HGMNHDGNFJH.HPHDIAGFFEM;
			float kDCFLMKOKDM = OGAHJJLDFAI.HGMNHDGNFJH.KDCFLMKOKDM;
			float num = GBAEPEIHKLE(eulerAngles.x, hPHDIAGFFEM, kDCFLMKOKDM);
			if (!Mathf.Approximately(num, eulerAngles.x))
			{
				eulerAngles.x = num;
				flag = true;
			}
			float cJOGNLFGMLC = OGAHJJLDFAI.HGMNHDGNFJH.CJOGNLFGMLC;
			float gDIKNNPEMLL = OGAHJJLDFAI.HGMNHDGNFJH.GDIKNNPEMLL;
			float num2 = GBAEPEIHKLE(eulerAngles.y, cJOGNLFGMLC, gDIKNNPEMLL);
			if (!Mathf.Approximately(num2, eulerAngles.y))
			{
				eulerAngles.y = num2;
				flag = true;
			}
			if (flag)
			{
				DCNCKLOKFJM.RawOrientation = Quaternion.Euler(eulerAngles);
			}
		}
	}

	private static float GBAEPEIHKLE(float DHGMFPJDFNG, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		if (AHODKMPDNEP <= HIDMHKCBMGC)
		{
			return Mathf.Clamp(DHGMFPJDFNG, AHODKMPDNEP, HIDMHKCBMGC);
		}
		if (!(DHGMFPJDFNG >= AHODKMPDNEP) && !(DHGMFPJDFNG <= HIDMHKCBMGC))
		{
			if (!(Mathf.Abs(DHGMFPJDFNG - AHODKMPDNEP) < Mathf.Abs(DHGMFPJDFNG - HIDMHKCBMGC)))
			{
				return HIDMHKCBMGC;
			}
			return AHODKMPDNEP;
		}
		return DHGMFPJDFNG;
	}

	public void DDPPCKBJBHN(JEDDCELOEPH AGFOOEIJDHF)
	{
		OGAHJJLDFAI = AGFOOEIJDHF;
	}
}
