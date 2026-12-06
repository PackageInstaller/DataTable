using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class GOLDJKONGCB : Singleton<GOLDJKONGCB>
{
	public struct KIMBKCCMALI(int CFPDINLKEEA, bool CDOMJFJOLIM)
	{
		public int CFPDINLKEEA = CFPDINLKEEA;

		public bool CDOMJFJOLIM = CDOMJFJOLIM;
	}

	public uint MGOPBLGIHCE;

	public int BEJDCOAPECO;

	public MapField<uint, uint> LEECMLDCCLK = new MapField<uint, uint>();

	public MapField<uint, uint> DNIFBOPGFDC = new MapField<uint, uint>();

	public void LAOBOMDJPAI(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	protected override void PPDFDNHBAIB()
	{
		base.PPDFDNHBAIB();
		HIEEPMPIBJD();
		Singleton<MessageSystemEx>.Instance.RemoveListener(33008u, JEAEBGDHFJM);
	}

	public void EKKBJMKJLDA(uint CFPDINLKEEA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KEFDIGHBOBB kEFDIGHBOBB = new KEFDIGHBOBB();
		kEFDIGHBOBB.BJHIGAPDGBP = Singleton<DKLFMKBIOFE>.Instance.IHKDMJPMDDO().IHCHOJFOAAJ;
		kEFDIGHBOBB.OOPCDMFNNIE = CFPDINLKEEA;
		foreach (KeyValuePair<uint, uint> item in LEECMLDCCLK)
		{
			kEFDIGHBOBB.CBIMAIIILPB.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, uint> item2 in DNIFBOPGFDC)
		{
			kEFDIGHBOBB.JCDENBABKEK.Add(item2.Key, item2.Value);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kEFDIGHBOBB, JJKNCOLEFOO);
	}

	public void JEAEBGDHFJM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HHDHEEPJKHB();
	}

	public void HMCFIEBKPBA(uint CFPDINLKEEA)
	{
		if (MGOPBLGIHCE < CFPDINLKEEA)
		{
			MGOPBLGIHCE = CFPDINLKEEA;
		}
	}

	public void JPGFLFFGBDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	public void HIEEPMPIBJD()
	{
		BEJDCOAPECO = 0;
		LEECMLDCCLK.Clear();
		DNIFBOPGFDC.Clear();
	}

	public GOLDJKONGCB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, JEAEBGDHFJM);
	}
}
