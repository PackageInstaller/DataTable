using System;
using CommonFrameWork;
using GF2.Message;
using StaticTable;

public static class PKCELBLFAOO
{
	public static void CGBMGEIFLKD(int APCBDNPEGGB, int EKHIPFGGHHD, Action LBMGENDDBAI)
	{
		JCKFIGDOFFE jCKFIGDOFFE = Singleton<OLOPEGPBALI>.Instance.KIBDCFHAHFG(OLOPEGPBALI.JIIHPOBAENM.Main);
		if (jCKFIGDOFFE != null && jCKFIGDOFFE.EDIPEPHAHKE())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110081u, null);
			LBMGENDDBAI?.Invoke();
			return;
		}
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(APCBDNPEGGB);
		string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(EKHIPFGGHHD);
		MessageBox.FJCKNDEFDKB(languageStringContent, languageStringContent2, MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xE3*/;
		}, (object o) =>
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xE3*/;
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	private static void BIAMONFFMOA(Action LBMGENDDBAI)
	{
		JCKFIGDOFFE jCKFIGDOFFE = Singleton<OLOPEGPBALI>.Instance.KIBDCFHAHFG(OLOPEGPBALI.JIIHPOBAENM.Main);
		if (jCKFIGDOFFE != null && jCKFIGDOFFE.EDIPEPHAHKE())
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.BPDEEIPELBJ();
		}
		LBMGENDDBAI?.Invoke();
	}

	public static void NCAMHHKCGJC(int APCBDNPEGGB, int EKHIPFGGHHD)
	{
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI) && !(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is FKOFOGILLFP))
		{
			string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(APCBDNPEGGB);
			string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(EKHIPFGGHHD);
			Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ForceStopDarkZone, null, null);
			MessageBox.FJCKNDEFDKB(languageStringContent, languageStringContent2, MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				BIAMONFFMOA(null);
			}, (object o) =>
			{
				BIAMONFFMOA(null);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		}
	}
}
