using System.Collections.Generic;
using Cinemachine;
using DarkSpace;
using LogEngine;

public class CBOMPLFIGBF
{
	private Dictionary<AMKFHCNBOGD, FNPDKGDPNBF> INIPMNFMIED = new Dictionary<AMKFHCNBOGD, FNPDKGDPNBF>();

	private List<FNPDKGDPNBF> IHMFHBLJNHL = new List<FNPDKGDPNBF>(5);

	private Dictionary<string, JFMFIBLOPCJ> JFLILPHGAOM = new Dictionary<string, JFMFIBLOPCJ>(10);

	private Dictionary<JFMFIBLOPCJ, string> OMMKJNIAMIC = new Dictionary<JFMFIBLOPCJ, string>(10);

	private JFMFIBLOPCJ LIDCMPHONEH(string LOFOELMBDBM)
	{
		if (!JFLILPHGAOM.TryGetValue(LOFOELMBDBM, out var value))
		{
			return JFMFIBLOPCJ.UnDefine;
		}
		return value;
	}

	public void MKPPDJJKKME(DFKBMKJGBHE[] BJFADKFHDDO)
	{
		if (BJFADKFHDDO == null)
		{
			return;
		}
		JFLILPHGAOM.Clear();
		OMMKJNIAMIC.Clear();
		for (int i = 0; i < BJFADKFHDDO.Length; i++)
		{
			APKIMNJGBFI aPKIMNJGBFI;
			if ((aPKIMNJGBFI = BJFADKFHDDO[i]) != null)
			{
				HGONAOMICJH(aPKIMNJGBFI.GDFKCANJPHO, aPKIMNJGBFI.NEEEBMNANPD);
			}
		}
		HGONAOMICJH("AirdropStepOneCamera", JFMFIBLOPCJ.Airdrop1Step);
		HGONAOMICJH("AirdropStepTwoCamera", JFMFIBLOPCJ.Airdrop2Step);
	}

	public void EMOMMGJJGHF(AMKFHCNBOGD PAPJDGEPNMB)
	{
		FPNPPHIPMGF(PAPJDGEPNMB, JLDANEKNAAH: false);
	}

	public void PKJCLDKECGG(DzCameraStateBlenderSettings CMIHKPCKILA)
	{
		DzCameraStateBlenderSettings.CameraStateBlend[] customBlends = CMIHKPCKILA.m_CustomBlends;
		if (customBlends == null || customBlends.Length == 0)
		{
			return;
		}
		DzCameraStateBlenderSettings.CameraStateBlend[] array = customBlends;
		for (int i = 0; i < array.Length; i++)
		{
			DzCameraStateBlenderSettings.CameraStateBlend dMLAAAJAFLL = array[i];
			if (INIPMNFMIED.ContainsKey(dMLAAAJAFLL.cameraLockType))
			{
				LoggerHelper.Error($"存在多种激活类型 请检查配置 type = {dMLAAAJAFLL.cameraLockType}");
				continue;
			}
			FNPDKGDPNBF value = default;
			value.COLDJCAAFOG(dMLAAAJAFLL);
			INIPMNFMIED.Add(dMLAAAJAFLL.cameraLockType, value);
		}
	}

	public bool ACICCCDGLIF()
	{
		return IHMFHBLJNHL.Count <= 0;
	}

	private JFMFIBLOPCJ LIDCMPHONEH(ICinemachineCamera JOHEHEFCMHP)
	{
		if (JOHEHEFCMHP == null)
		{
			return JFMFIBLOPCJ.UnDefine;
		}
		if (!JFLILPHGAOM.TryGetValue(JOHEHEFCMHP.Name, out var value))
		{
			return JFMFIBLOPCJ.UnDefine;
		}
		return value;
	}

	public void HGONAOMICJH(string GILEJMNNJDD, JFMFIBLOPCJ EPBHEGNPPCP)
	{
		if (!JFLILPHGAOM.ContainsKey(GILEJMNNJDD))
		{
			JFLILPHGAOM.Add(GILEJMNNJDD, EPBHEGNPPCP);
		}
		if (!OMMKJNIAMIC.ContainsKey(EPBHEGNPPCP))
		{
			OMMKJNIAMIC.Add(EPBHEGNPPCP, GILEJMNNJDD);
		}
	}

	public bool CCCHBCIBJEE(ICinemachineCamera OAFBBPFFGKN, ICinemachineCamera LAAFMPBNNEC, out FNPDKGDPNBF KLPHOMGDKOJ)
	{
		if (!NGFNNABLDKK(out var NMHIDLMLBHE))
		{
			KLPHOMGDKOJ = default;
			return false;
		}
		JFMFIBLOPCJ fEJNILNCPEL = LIDCMPHONEH(OAFBBPFFGKN);
		JFMFIBLOPCJ bHPNAHLMIHE = LIDCMPHONEH(LAAFMPBNNEC);
		bool flag = NMHIDLMLBHE.IFFPPDILBLP(fEJNILNCPEL, bHPNAHLMIHE);
		KLPHOMGDKOJ = (flag ? NMHIDLMLBHE : default(FNPDKGDPNBF));
		return flag;
	}

	public bool NGFNNABLDKK(out FNPDKGDPNBF NMHIDLMLBHE)
	{
		if (ACICCCDGLIF())
		{
			NMHIDLMLBHE = default;
			return false;
		}
		NMHIDLMLBHE = IHMFHBLJNHL.get_Item(0);
		return true;
	}

	public void FCEGFNAPGHC(AMKFHCNBOGD PAPJDGEPNMB)
	{
		FPNPPHIPMGF(PAPJDGEPNMB, JLDANEKNAAH: true);
	}

	public void ADCDMMFNDCH()
	{
	}

	private void FPNPPHIPMGF(AMKFHCNBOGD PAPJDGEPNMB, bool JLDANEKNAAH)
	{
		if (INIPMNFMIED.TryGetValue(PAPJDGEPNMB, out var value))
		{
			IHMFHBLJNHL.Clear();
			if (JLDANEKNAAH)
			{
				IHMFHBLJNHL.Add(value);
			}
		}
	}
}
