using System.Collections.Generic;
using CommonFrameWork;

public class BGDJPLGKDON : Singleton<BGDJPLGKDON>, ODNDGNACLCE
{
	private readonly List<KOPOLCBDIDH> BLHODNGJKHJ = new List<KOPOLCBDIDH>();

	private readonly List<KOPOLCBDIDH> NMNAGAEHKMJ = new List<KOPOLCBDIDH>();

	public void GCOIBHGFMOC()
	{
		NMNAGAEHKMJ.Clear();
		foreach (KOPOLCBDIDH item in BLHODNGJKHJ)
		{
			item.GCOIBHGFMOC();
		}
		BLHODNGJKHJ.Clear();
	}

	public KOPOLCBDIDH CPHAJOBJLKL(FOLIEOFGDCF IOJPEFJHEJM, PFGCFLADCDD GDOKHMHOCKH)
	{
		KOPOLCBDIDH kOPOLCBDIDH = KOPOLCBDIDH.CPHAJOBJLKL(IOJPEFJHEJM, GDOKHMHOCKH);
		BLHODNGJKHJ.Add(kOPOLCBDIDH);
		return kOPOLCBDIDH;
	}

	public void Update()
	{
		NMNAGAEHKMJ.Clear();
		NMNAGAEHKMJ.AddRange(BLHODNGJKHJ);
		foreach (KOPOLCBDIDH item in NMNAGAEHKMJ)
		{
			item.Update();
		}
	}

	public void AGOCBNJKFCJ()
	{
		GCOIBHGFMOC();
	}

	public void KBIEPEIGKDF()
	{
		NMNAGAEHKMJ.Clear();
		NMNAGAEHKMJ.AddRange(BLHODNGJKHJ);
		foreach (KOPOLCBDIDH item in NMNAGAEHKMJ)
		{
			item.KBIEPEIGKDF();
		}
	}

	public void KNJIHMLIOMF(KOPOLCBDIDH OINGEAGOEFI)
	{
		BLHODNGJKHJ.Remove(OINGEAGOEFI);
	}
}
