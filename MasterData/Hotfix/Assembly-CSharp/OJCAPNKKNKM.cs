using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class OJCAPNKKNKM : KJHCBGLKHPJ, HJMBKBNJAML, IAOOPEPOJDO
{
	private bool IFBAPAGJAPD;

	private FxAirDropMaterial NPGMAHMMING;

	private Material IDDPHBAMHNH;

	private bool GHJAPNBAGNA;

	private bool CBEMNJCPNEI = true;

	[CompilerGenerated]
	private void IFJLNAHNAAK()
	{
		DIMLPEDMIBI?.PCBBFPHFMNJ(HAMJCPFIONN: true);
		if ((bool)NPGMAHMMING)
		{
			NPGMAHMMING.enabled = true;
		}
	}

	private void FCHGPGONDMM(bool JLDANEKNAAH)
	{
		if (IFBAPAGJAPD != JLDANEKNAAH)
		{
			IFBAPAGJAPD = JLDANEKNAAH;
			if ((bool)NPGMAHMMING)
			{
				NPGMAHMMING.enabled = IFBAPAGJAPD;
			}
		}
	}

	public void FEFCMDCNIAL(bool OBOOJNPNLGM, bool GHJAPNBAGNA)
	{
		this.GHJAPNBAGNA = GHJAPNBAGNA;
		if (OBOOJNPNLGM)
		{
			IDDPHBAMHNH = Singleton<JIHMNDGPNMF>.Instance.MBCEMMPGHIA("WeaponInteractiveVFX/Fx_holographic05") as Material;
		}
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if ((bool)NPGMAHMMING)
		{
			NPGMAHMMING.enabled = false;
			NPGMAHMMING.FxSourceMat = null;
			NPGMAHMMING = null;
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.Visible)
		{
			FCHGPGONDMM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
		}
	}

	public override void Destroy()
	{
		if ((bool)IDDPHBAMHNH)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(IDDPHBAMHNH);
			IDDPHBAMHNH = null;
		}
	}

	public virtual void NAIAJBDJJHA(bool JLDANEKNAAH)
	{
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if ((bool)IDDPHBAMHNH)
		{
			NPGMAHMMING = IMKMEEMFBJP.PECNJHLPLBO.GGIKAPJFCNL<FxAirDropMaterial>();
			NPGMAHMMING.FxSourceMat = IDDPHBAMHNH;
			NPGMAHMMING.enabled = false;
		}
		if (!GHJAPNBAGNA || !CBEMNJCPNEI)
		{
			return;
		}
		CBEMNJCPNEI = false;
		DIMLPEDMIBI?.PCBBFPHFMNJ(HAMJCPFIONN: false);
		AKGHMMCMBBH bOPHBKDDLNI = new AKGHMMCMBBH(DIMLPEDMIBI.MAOHHLJACDI.COAJIAIFHLN.NNIKPDKALCI, () =>
		{
			DIMLPEDMIBI?.PCBBFPHFMNJ(HAMJCPFIONN: true);
			if ((bool)NPGMAHMMING)
			{
				NPGMAHMMING.enabled = true;
			}
		});
		LoggerHelper.Info("[B_LOG] 暗区 空投表演node push ");
		if (DMAIBPDOCDD.HGKNDCMBABN.NKELJAFCIED(IHFBLBCKPEO.DzCameraState, out var NMKKGABGLBH) && NMKKGABGLBH.DCBPLBMBEOG())
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("[B_LOG] 暗区 空投表演 PerformNodeExecutor:");
			NMKKGABGLBH.MGJHMHJCICJ(stringBuilder);
		}
		bOPHBKDDLNI.DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
	}

	public override void Init()
	{
	}
}
