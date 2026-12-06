using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class UserDataTextUI : UserDataUI<Text>
{
	public enum DPKHDLANOGI
	{
		UID,
		Name,
		Level
	}

	public DPKHDLANOGI m_UserDataTextType;

	public bool IsFormat;

	private void MEGBENKDIPG(Text EFAOABPGIJN, string GIAFBFDFPJF, string KELEBMCAFFM)
	{
		if (IsFormat)
		{
			if (CPCHHGOFGPK.JMBNLJEODLA(GIAFBFDFPJF) == 1)
			{
				EFAOABPGIJN.text = string.Format(GIAFBFDFPJF, KELEBMCAFFM);
			}
		}
		else
		{
			EFAOABPGIJN.text = KELEBMCAFFM.Insert(0, GIAFBFDFPJF);
		}
	}

	public override void PKBKGFGNFBL()
	{
		string gIAFBFDFPJF;
		if (IsLocalizedText)
		{
			LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(hintId);
			gIAFBFDFPJF = ((dataById != null) ? dataById.EIMFKKINHMG.EFBNCCHMFCE : "");
		}
		else
		{
			gIAFBFDFPJF = Prefix;
		}
		switch (m_UserDataTextType)
		{
		case DPKHDLANOGI.UID:
		{
			string kELEBMCAFFM = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
			MEGBENKDIPG(LBJCPDAMMCL as Text, gIAFBFDFPJF, kELEBMCAFFM);
			break;
		}
		case DPKHDLANOGI.Name:
		{
			string kELEBMCAFFM = Singleton<AccountNetCmdHandler>.Instance.GetName();
			MEGBENKDIPG(LBJCPDAMMCL as Text, gIAFBFDFPJF, kELEBMCAFFM);
			break;
		}
		case DPKHDLANOGI.Level:
		{
			string kELEBMCAFFM = Singleton<AccountNetCmdHandler>.Instance.GetLevel().ToString();
			MEGBENKDIPG(LBJCPDAMMCL as Text, gIAFBFDFPJF, kELEBMCAFFM);
			break;
		}
		}
	}
}
