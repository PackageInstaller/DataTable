using Cinemachine;
using DarkSpace;

public struct FNPDKGDPNBF
{
	public DzCameraStateBlenderSettings.CameraStateBlend BDEAJPOEEHD;

	public bool IFFPPDILBLP(JFMFIBLOPCJ FEJNILNCPEL, JFMFIBLOPCJ BHPNAHLMIHE)
	{
		if (BDEAJPOEEHD.m_To == JFMFIBLOPCJ.UnDefine && BDEAJPOEEHD.m_From == JFMFIBLOPCJ.UnDefine)
		{
			return false;
		}
		bool num = BHPNAHLMIHE == BDEAJPOEEHD.m_To || BDEAJPOEEHD.m_To == JFMFIBLOPCJ.UnDefine;
		bool flag = FEJNILNCPEL == BDEAJPOEEHD.m_From || BDEAJPOEEHD.m_From == JFMFIBLOPCJ.UnDefine;
		return num & flag;
	}

	public void COLDJCAAFOG(DzCameraStateBlenderSettings.CameraStateBlend DMLAAAJAFLL)
	{
		BDEAJPOEEHD = DMLAAAJAFLL;
	}

	public void FEPIFGODLBC(ref CinemachineBlendDefinition FDNCNDOFLEF)
	{
		FDNCNDOFLEF = BDEAJPOEEHD.m_Blend;
	}
}
