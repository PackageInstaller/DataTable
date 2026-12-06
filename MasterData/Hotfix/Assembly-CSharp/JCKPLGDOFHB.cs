using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class JCKPLGDOFHB : EGDFHCLGNNK
{
	[CompilerGenerated]
	private int MDGGIHKICNB__BackingField;

	[CompilerGenerated]
	private int OLLIGGIKFGI__BackingField;

	[CompilerGenerated]
	private bool FLKDHAINEEN__BackingField;

	[CompilerGenerated]
	private global::ADHEAPEAPHH<uint> FFOFOBKPMKD__BackingField = new global::ADHEAPEAPHH<uint>(0u);

	public bool EAODIHKNKFP;

	public bool KCHDLOLPGKE;

	public bool IDDOEJLJPML;

	private readonly int[] BACPNEMEGFJ = new int[3];

	private Dictionary<int, string> KKMGBKJGPAA;

	private Dictionary<int, string> JLPHGBPBLFC = new Dictionary<int, string>();

	private Dictionary<int, string> GLKAHHKLMMH = new Dictionary<int, string>();

	public int JDFDIFOJBFH
	{
		[CompilerGenerated]
		get
		{
			return MDGGIHKICNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDGGIHKICNB__BackingField = value;
		}
	}

	public int LNCIBKPCABF
	{
		[CompilerGenerated]
		get
		{
			return OLLIGGIKFGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLLIGGIKFGI__BackingField = value;
		}
	}

	public bool IJHAPBNHPNI
	{
		[CompilerGenerated]
		get
		{
			return FLKDHAINEEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLKDHAINEEN__BackingField = value;
		}
	}

	public global::ADHEAPEAPHH<uint> BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public int JOKJKBCBJAG(AAICLHCNDMK JJHIEGJDPCP)
	{
		if (JJHIEGJDPCP >= AAICLHCNDMK.Count)
		{
			return -1;
		}
		return BACPNEMEGFJ[(int)JJHIEGJDPCP];
	}

	public void IEKLGNBJNFB(Dictionary<int, string> BJMJIJMEGOC)
	{
		KKMGBKJGPAA = BJMJIJMEGOC;
	}

	public void OLJMHPDBNNA(AAICLHCNDMK JJHIEGJDPCP, uint DCNCKLOKFJM)
	{
		if (JJHIEGJDPCP >= AAICLHCNDMK.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0}超出EUnitStateType定义", JJHIEGJDPCP);
		}
		else
		{
			BACPNEMEGFJ[(int)JJHIEGJDPCP] = (int)DCNCKLOKFJM;
		}
	}

	public override void NIJCKENBIHJ()
	{
		KKMGBKJGPAA = null;
		JLPHGBPBLFC?.Clear();
		GLKAHHKLMMH?.Clear();
		JCEPGFALJKI(KPLJGJAKILE.DHCJHBNLKOC.State, BFNMHCFDELN);
	}

	public (Dictionary<int, string> enterChange, Dictionary<int, string> levelChange) LPPAJJGAGKC(uint MOAADBFFOJF, KEPKGPJDHAP LIGNEHLDCCF)
	{
		JLPHGBPBLFC.Clear();
		GLKAHHKLMMH.Clear();
		if (KKMGBKJGPAA != null)
		{
			uint num = global::ADHEAPEAPHH<uint>.MEKONCAOKFG(BFNMHCFDELN) ^ MOAADBFFOJF;
			foreach (KeyValuePair<int, string> item in KKMGBKJGPAA)
			{
				if ((num & item.Key) > 0)
				{
					if ((item.Key & MOAADBFFOJF) == item.Key)
					{
						JLPHGBPBLFC.Add(item.Key, item.Value);
					}
					else
					{
						GLKAHHKLMMH.Add(item.Key, item.Value);
					}
				}
			}
		}
		IJHAPBNHPNI = LIGNEHLDCCF.ANGMFCGPDLL();
		BFNMHCFDELN.DNKINNAGKKE = MOAADBFFOJF;
		return (enterChange: JLPHGBPBLFC, levelChange: GLKAHHKLMMH);
	}

	public JCKPLGDOFHB()
	{
		for (int i = 0; i < BACPNEMEGFJ.Length; i++)
		{
			BACPNEMEGFJ[i] = -1;
		}
	}

	public bool EGGGHJBPPBC(int AGJGCDIDOIH)
	{
		return (global::ADHEAPEAPHH<uint>.MEKONCAOKFG(BFNMHCFDELN) & AGJGCDIDOIH) > 0;
	}

	public override void GGMBBFPLMHH()
	{
	}

	public void HHMNOEPBGNG(CCOKNHBKJJI PAPJDGEPNMB, int AFGENGNGGDF)
	{
		switch (PAPJDGEPNMB)
		{
		case CCOKNHBKJJI.Action:
			JDFDIFOJBFH = AFGENGNGGDF;
			break;
		case CCOKNHBKJJI.Function:
			LNCIBKPCABF = AFGENGNGGDF;
			break;
		}
	}

	public override void LPGHBBNLIFA(PMAJBIADNEP DMLAAAJAFLL = null)
	{
		base.LPGHBBNLIFA(DMLAAAJAFLL);
		DNGOOEBKGBL(KPLJGJAKILE.DHCJHBNLKOC.State, BFNMHCFDELN);
	}
}
