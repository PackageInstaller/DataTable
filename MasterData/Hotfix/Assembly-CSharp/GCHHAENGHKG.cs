using System.Collections.Generic;
using CommonFrameWork;

public class GCHHAENGHKG : Singleton<GCHHAENGHKG>
{
	private bool MDMHFHKPFOB;

	private string EMDNMINJBPJ = "";

	public bool NNDMKDCAFBN
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void CDPIBICHPEC()
	{
		if (!(EMDNMINJBPJ == ""))
		{
			if (MDMHFHKPFOB)
			{
				PDOCNHDPILG.DBMKKEFBMDF(EMDNMINJBPJ);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(EMDNMINJBPJ);
			}
			MDMHFHKPFOB = false;
			EMDNMINJBPJ = "";
		}
	}

	public bool GNDBIKCJOHH(byte[] JPBJLJKIPIP, string FKJAIBBLNCA, uint AAODBABKOBL, string OBEPFFMHAFB)
	{
		_ = string.Empty;
		_ = string.Empty;
		return true;
	}

	public void HIEEPMPIBJD()
	{
	}

	public void EHJLNNLKPDB(string NOEFMOIEJAD, bool GLHBGBMADKM)
	{
		MDMHFHKPFOB = GLHBGBMADKM;
		EMDNMINJBPJ = NOEFMOIEJAD;
	}

	public void FDGPNLMDJKJ()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_first_time_selfie", 1);
	}

	public void LPGHBBNLIFA()
	{
	}

	public void MFBDCMBGLLP()
	{
		NativeGallery.OpenSettings();
	}

	public void CEEGAJJPNED(List<uint> JNKKOLEILFA)
	{
	}

	public bool HNPNIJPLPNK()
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_first_time_selfie") == 0;
	}
}
