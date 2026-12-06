using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class CELCHKNHOEB : Singleton<CELCHKNHOEB>
{
	public class IBCMIIAPDGC
	{
		public uint BPFBMBGFAMF;

		public MapField<uint, uint> LEECMLDCCLK = new MapField<uint, uint>();

		public MapField<uint, uint> DNIFBOPGFDC = new MapField<uint, uint>();
	}

	public struct FJKJHKNCNAD(int CFPDINLKEEA, bool CDOMJFJOLIM)
	{
		public int CFPDINLKEEA = CFPDINLKEEA;

		public bool CDOMJFJOLIM = CDOMJFJOLIM;
	}

	public uint MGOPBLGIHCE;

	public int BEJDCOAPECO;

	public Dictionary<uint, IBCMIIAPDGC> GGANJABHNBI = new Dictionary<uint, IBCMIIAPDGC>();

	public void JEAEBGDHFJM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HHDHEEPJKHB();
	}

	public void ABBMDOEBGNE(uint GFBHBCPPEAF, uint MHNEDBJJAJC, uint CCFNJIAIHMB)
	{
		if (!GGANJABHNBI.ContainsKey(GFBHBCPPEAF))
		{
			GGANJABHNBI.set_Item(GFBHBCPPEAF, new IBCMIIAPDGC());
		}
		IBCMIIAPDGC iBCMIIAPDGC = GGANJABHNBI.get_Item(GFBHBCPPEAF);
		if (iBCMIIAPDGC.LEECMLDCCLK.ContainsKey(MHNEDBJJAJC))
		{
			iBCMIIAPDGC.LEECMLDCCLK[MHNEDBJJAJC]++;
		}
		else
		{
			iBCMIIAPDGC.LEECMLDCCLK.Add(MHNEDBJJAJC, 1u);
		}
	}

	public void NHEBMJCDOLP(uint GFBHBCPPEAF, uint KOKKEMABOMA, uint CCFNJIAIHMB)
	{
		if (!GGANJABHNBI.ContainsKey(GFBHBCPPEAF))
		{
			GGANJABHNBI.set_Item(GFBHBCPPEAF, new IBCMIIAPDGC());
		}
		IBCMIIAPDGC iBCMIIAPDGC = GGANJABHNBI.get_Item(GFBHBCPPEAF);
		if (iBCMIIAPDGC.DNIFBOPGFDC.ContainsKey(KOKKEMABOMA))
		{
			iBCMIIAPDGC.DNIFBOPGFDC[KOKKEMABOMA]++;
		}
		else
		{
			iBCMIIAPDGC.DNIFBOPGFDC.Add(KOKKEMABOMA, 1u);
		}
	}

	public void HIEEPMPIBJD()
	{
		BEJDCOAPECO = 0;
		GGANJABHNBI.Clear();
	}

	public void LAOBOMDJPAI(DNJBEJGCEKM IHIJNGMLPPK)
	{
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

	protected override void PPDFDNHBAIB()
	{
		base.PPDFDNHBAIB();
		HIEEPMPIBJD();
		Singleton<MessageSystemEx>.Instance.RemoveListener(33008u, JEAEBGDHFJM);
	}

	public CELCHKNHOEB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, JEAEBGDHFJM);
	}
}
