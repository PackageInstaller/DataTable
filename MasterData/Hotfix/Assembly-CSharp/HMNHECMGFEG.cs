using System;
using System.IO;
using CommonFrameWork;
using StaticTable;
using UnityEngine.Networking;

public class HMNHECMGFEG : DownloadHandlerScript
{
	private FileStream BOCMJPANNKH;

	private ulong FNAABNBJMEJ;

	private ulong HDLEKPFLHFF;

	private string BNPBPCBCNHG;

	private string FKJAIBBLNCA;

	private ulong MKDEOHHBEHJ => FNAABNBJMEJ;

	public ulong JIBPIFMIOFI => HDLEKPFLHFF;

	public string BPOBEPCMNIC => BNPBPCBCNHG;

	public string PPHMPMOPOCL => BNPBPCBCNHG + ".temp";

	public string FPGMDGDMNMF => FKJAIBBLNCA.Substring(0, FKJAIBBLNCA.LastIndexOf('/'));

	private event Action<ulong> IECCCLIBAOD;

	private event Action<float> EDKEKEACFLF;

	private event Action<string> AGLCAIEENOJ;

	public void NHFBHOAFKDK(Action<string> BILBGGNPGLN)
	{
		if (BILBGGNPGLN != null)
		{
			AGLCAIEENOJ += BILBGGNPGLN;
		}
	}

	protected override bool ReceiveData(byte[] DMLAAAJAFLL, int FEDPHEGPKGJ)
	{
		if (DMLAAAJAFLL == null || DMLAAAJAFLL.Length == 0)
		{
			return false;
		}
		try
		{
			BOCMJPANNKH.Write(DMLAAAJAFLL, 0, FEDPHEGPKGJ);
			BOCMJPANNKH.Flush();
		}
		catch (IOException)
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(101L), LanguageDataManager.Instance.GetLanguageStringContent(102L), null, null, null, -100, showCancelButton: false);
		}
		HDLEKPFLHFF += (ulong)FEDPHEGPKGJ;
		if (EDKEKEACFLF != null)
		{
			EDKEKEACFLF((float)HDLEKPFLHFF / (float)FNAABNBJMEJ);
		}
		return true;
	}

	public void KOPGGHOIFLA(Action<float> BILBGGNPGLN)
	{
		if (BILBGGNPGLN != null)
		{
			EDKEKEACFLF += BILBGGNPGLN;
		}
	}

	public void PPDFDNHBAIB()
	{
		BOCMJPANNKH.Close();
		BOCMJPANNKH.Dispose();
	}

	protected override void ReceiveContentLengthHeader(ulong DPPMPPJMFKI)
	{
		FNAABNBJMEJ = DPPMPPJMFKI + HDLEKPFLHFF;
		if (IECCCLIBAOD != null)
		{
			IECCCLIBAOD(FNAABNBJMEJ);
		}
	}

	public HMNHECMGFEG(string FBIHLBMACFJ)
		: base(new byte[204800])
	{
		FKJAIBBLNCA = FBIHLBMACFJ.Replace('\\', '/');
		BNPBPCBCNHG = FKJAIBBLNCA.Substring(FKJAIBBLNCA.LastIndexOf('/') + 1);
		string text = FKJAIBBLNCA + ".temp";
		text = "\\\\?\\" + text;
		if (Singleton<ResUpdateSys>.Instance.FGNFKLDIGFC)
		{
			if (File.Exists(text))
			{
				BOCMJPANNKH = File.OpenRead(text);
				BOCMJPANNKH.Position = BOCMJPANNKH.Length;
			}
			else
			{
				BOCMJPANNKH = new FileStream(text, FileMode.Create);
			}
		}
		else
		{
			BOCMJPANNKH = new FileStream(text, FileMode.Create);
		}
		HDLEKPFLHFF = (ulong)BOCMJPANNKH.Length;
	}

	protected override void CompleteContent()
	{
		string text = FPGMDGDMNMF + "/" + BPOBEPCMNIC;
		string name = BOCMJPANNKH.Name;
		PPDFDNHBAIB();
		if (KBEBLHEANKM.FNDHHNMBBIP(name))
		{
			KBEBLHEANKM.MJDJGCKFIPP(text);
			string name2 = BOCMJPANNKH.Name;
			text = "\\\\?\\" + text;
			new FileInfo(name2).MoveTo(text);
		}
		if (AGLCAIEENOJ != null)
		{
			AGLCAIEENOJ(text);
		}
	}

	public string DBBKMDGDMCN()
	{
		return FPGMDGDMNMF + "/" + BPOBEPCMNIC;
	}

	public void NPBOEDPAAGE(Action<ulong> BILBGGNPGLN)
	{
		if (BILBGGNPGLN != null)
		{
			IECCCLIBAOD += BILBGGNPGLN;
		}
	}
}
