using System.Collections.Generic;
using Google.Protobuf;
using LogEngine;

public class CIAPKEOJNIC
{
	private List<uint> BMJJCODFOGO = new List<uint>();

	public List<uint> OAFFBNPFDLK = new List<uint>();

	public List<uint> KGACBGFADGP = new List<uint>();

	private Dictionary<uint, LHPPKDFDOLP> GINENILJDCF = new Dictionary<uint, LHPPKDFDOLP>();

	private Dictionary<uint, LHPPKDFDOLP> AJDLGKJPGIM = new Dictionary<uint, LHPPKDFDOLP>();

	public bool KIKEHOLLJHP(uint HOLGLJJKALN, out LHPPKDFDOLP GKNMHBNCIKH)
	{
		if (GINENILJDCF.TryGetValue(HOLGLJJKALN, out GKNMHBNCIKH))
		{
			return true;
		}
		return false;
	}

	public void BGMKGLLLMML(JMMDAPJDKHB.JFIHFKOCMFJ.JADCPOEDICP GGJJBJEHCJM)
	{
		LHPPKDFDOLP lHPPKDFDOLP = new LHPPKDFDOLP();
		lHPPKDFDOLP.MergeFrom(GGJJBJEHCJM.NNHJJLMMAJO);
		switch (GGJJBJEHCJM.GPOBKFJFIDK)
		{
		case ALHJGPGADJP.Turn:
			GINENILJDCF.set_Item(GGJJBJEHCJM.OKEJKLPHHEM, lHPPKDFDOLP);
			break;
		case ALHJGPGADJP.Operation:
			AJDLGKJPGIM.set_Item(GGJJBJEHCJM.OKEJKLPHHEM, lHPPKDFDOLP);
			break;
		}
	}

	public void JHNHPGKCDLD()
	{
		OAFFBNPFDLK.Clear();
		KGACBGFADGP.Clear();
	}

	private void PCBEMDAEJCK(uint HOLGLJJKALN)
	{
		BMJJCODFOGO.Clear();
		foreach (KeyValuePair<uint, LHPPKDFDOLP> item in GINENILJDCF)
		{
			if (item.Key < HOLGLJJKALN)
			{
				BMJJCODFOGO.Add(item.Key);
			}
		}
		for (int i = 0; i < BMJJCODFOGO.Count; i++)
		{
			GINENILJDCF.Remove(BMJJCODFOGO.get_Item(i));
		}
		BMJJCODFOGO.Clear();
	}

	private void KPAHFAMKDCE(uint MHJBBFJDLNF)
	{
		BMJJCODFOGO.Clear();
		foreach (KeyValuePair<uint, LHPPKDFDOLP> item in AJDLGKJPGIM)
		{
			if (item.Key > MHJBBFJDLNF)
			{
				BMJJCODFOGO.Add(item.Key);
			}
		}
		for (int i = 0; i < BMJJCODFOGO.Count; i++)
		{
			AJDLGKJPGIM.Remove(BMJJCODFOGO.get_Item(i));
		}
		BMJJCODFOGO.Clear();
	}

	public void BOIKKAPGDHM(ALHJGPGADJP PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		switch (PAPJDGEPNMB)
		{
		case ALHJGPGADJP.Operation:
			KPAHFAMKDCE(IMBDBDFDNLH);
			break;
		case ALHJGPGADJP.Turn:
			KPAHFAMKDCE(0u);
			AMOIKIAJKFJ(IMBDBDFDNLH);
			break;
		default:
			LoggerHelper.Error($"[GuildWar]未定义的回溯类型：{PAPJDGEPNMB}");
			break;
		}
	}

	public void NIJCKENBIHJ()
	{
		OAFFBNPFDLK.Clear();
		KGACBGFADGP.Clear();
		GINENILJDCF.Clear();
		AJDLGKJPGIM.Clear();
	}

	public bool DFHMADGIJBJ(uint OKNIKKGECJI, out LHPPKDFDOLP GKNMHBNCIKH)
	{
		if (AJDLGKJPGIM.TryGetValue(OKNIKKGECJI, out GKNMHBNCIKH))
		{
			return true;
		}
		return false;
	}

	private void AMOIKIAJKFJ(uint HOLGLJJKALN)
	{
		BMJJCODFOGO.Clear();
		foreach (KeyValuePair<uint, LHPPKDFDOLP> item in GINENILJDCF)
		{
			if (item.Key > HOLGLJJKALN)
			{
				BMJJCODFOGO.Add(item.Key);
			}
		}
		for (int i = 0; i < BMJJCODFOGO.Count; i++)
		{
			GINENILJDCF.Remove(BMJJCODFOGO.get_Item(i));
		}
		BMJJCODFOGO.Clear();
	}

	public void EAEHMLEJPIG(JMMDAPJDKHB.JFIHFKOCMFJ.ANEJELBEAGN GLJCEGGBFHC)
	{
		OAFFBNPFDLK.Clear();
		OAFFBNPFDLK.AddRange(GLJCEGGBFHC.JKJKLNFNMHJ);
		OAFFBNPFDLK.Sort();
		KGACBGFADGP.Clear();
		KGACBGFADGP.AddRange(GLJCEGGBFHC.HAGGLHELCBO);
		KGACBGFADGP.Sort();
		if (KGACBGFADGP.Count > 0 && KGACBGFADGP.get_Item(0) > 1)
		{
			KGACBGFADGP.Insert(0, 1u);
		}
		uint hOLGLJJKALN = 0u;
		if (OAFFBNPFDLK.Count > 0)
		{
			hOLGLJJKALN = OAFFBNPFDLK.get_Item(0);
		}
		PCBEMDAEJCK(hOLGLJJKALN);
		KPAHFAMKDCE(0u);
	}
}
