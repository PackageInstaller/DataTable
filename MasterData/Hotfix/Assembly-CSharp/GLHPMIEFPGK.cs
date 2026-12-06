using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GLHPMIEFPGK
{
	[CompilerGenerated]
	private List<MMKGLALANDI> BODHOGJOBDP__BackingField;

	[CompilerGenerated]
	private string ACLAECOIADJ__BackingField;

	[CompilerGenerated]
	private GLHPMIEFPGK NBPOJGPNGJA__BackingField;

	[CompilerGenerated]
	private List<ACBGLJFICDH> PLEKMNOAHOA__BackingField;

	private NPKHDOHIKCD BPGOALJOHBJ;

	public List<MMKGLALANDI> NGDKBFJBFND
	{
		[CompilerGenerated]
		get
		{
			return BODHOGJOBDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BODHOGJOBDP__BackingField = value;
		}
	}

	public string MCJDABPMAJE
	{
		[CompilerGenerated]
		get
		{
			return ACLAECOIADJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ACLAECOIADJ__BackingField = value;
		}
	}

	public GLHPMIEFPGK MCHDLFOLIFB
	{
		[CompilerGenerated]
		get
		{
			return NBPOJGPNGJA__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			NBPOJGPNGJA__BackingField = value;
		}
	}

	public int HOLEGPLFOBP => NGDKBFJBFND.Count;

	public bool NOJLHCAFLIE
	{
		get
		{
			if (BPGOALJOHBJ != null)
			{
				return BPGOALJOHBJ.NLCEOGLCJCH == NPKHDOHIKCD.CHNOBBMIAOB.SavePoint;
			}
			return false;
		}
	}

	public string HJFJNEJJIJJ
	{
		get
		{
			if (BPGOALJOHBJ != null)
			{
				return BPGOALJOHBJ.GOLAOIABNFD;
			}
			return "";
		}
	}

	public List<ACBGLJFICDH> FEDBILGJCIE
	{
		[CompilerGenerated]
		get
		{
			return PLEKMNOAHOA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PLEKMNOAHOA__BackingField = value;
		}
	}

	internal GLHPMIEFPGK(string GCIJEDLMMLL, NPKHDOHIKCD BPGOALJOHBJ, List<ACBGLJFICDH> FLJNDKADJAK)
	{
		MCJDABPMAJE = GCIJEDLMMLL;
		this.BPGOALJOHBJ = BPGOALJOHBJ;
		FEDBILGJCIE = FLJNDKADJAK;
		NGDKBFJBFND = new List<MMKGLALANDI>();
		if (FEDBILGJCIE.Count > 0)
		{
			int num = 0;
			do
			{
				int num2 = num;
				int num3 = FEHBMOHBLJE(num2);
				NGDKBFJBFND.Add(new MMKGLALANDI(this, NGDKBFJBFND.Count, FEDBILGJCIE.GetRange(num2, num3 - num2 + 1)));
				num = num3 + 1;
			}
			while (num < FEDBILGJCIE.Count);
			NGDKBFJBFND.ForEach((MMKGLALANDI x) =>
			{
				x.LPGHBBNLIFA();
			});
		}
	}

	public string FADEOMNNLEI(string EFBNCCHMFCE, string NJBOAKAHENN)
	{
		if (BPGOALJOHBJ != null)
		{
			return BPGOALJOHBJ.IAKKGMJIPML.FADEOMNNLEI(EFBNCCHMFCE);
		}
		return EFBNCCHMFCE + " " + NJBOAKAHENN;
	}

	internal int KPGLDOGCMAG(ACBGLJFICDH IPGDKGJKDNO)
	{
		int num = 0;
		foreach (MMKGLALANDI item in NGDKBFJBFND)
		{
			foreach (ACBGLJFICDH item2 in item.FEDBILGJCIE)
			{
				Type type = item2.GetType();
				if (type == typeof(MBNNDMFEHAC) || type == typeof(MCPEMAJAFBB))
				{
					if (item2 == IPGDKGJKDNO)
					{
						return num;
					}
					num++;
				}
			}
		}
		Debug.LogError("Not found Subroutine Command");
		return -1;
	}

	public MMKGLALANDI FEFKBIIKACO(int LHKIBIICEFP)
	{
		if (LHKIBIICEFP >= NGDKBFJBFND.Count)
		{
			return null;
		}
		return NGDKBFJBFND.get_Item(LHKIBIICEFP);
	}

	private int FEHBMOHBLJE(int NAKFPKIIPBM)
	{
		for (int i = NAKFPKIIPBM; i < FEDBILGJCIE.Count; i++)
		{
			if (!FEDBILGJCIE.get_Item(i).KDLODLDPDKI())
			{
				continue;
			}
			for (int j = i; j < FEDBILGJCIE.Count && !FEDBILGJCIE.get_Item(j).CCECLCNFIIJ(); j++)
			{
				if (FEDBILGJCIE.get_Item(j) is KPLLDBMEPPH)
				{
					return j;
				}
			}
			return i;
		}
		return FEDBILGJCIE.Count - 1;
	}

	internal bool BHIFAJNJIPF(int EGEDHKIHOBG, PIMHHLPOMLJ CBJNHMPKKCN)
	{
		CBJNHMPKKCN.FKDDIOJKLCE = MCJDABPMAJE;
		ACBGLJFICDH aCBGLJFICDH = null;
		int num = 0;
		foreach (MMKGLALANDI item in NGDKBFJBFND)
		{
			foreach (ACBGLJFICDH item2 in item.FEDBILGJCIE)
			{
				Type type = item2.GetType();
				if (aCBGLJFICDH == null)
				{
					if (type == typeof(MBNNDMFEHAC) || type == typeof(MCPEMAJAFBB))
					{
						if (num == EGEDHKIHOBG)
						{
							aCBGLJFICDH = item2;
						}
						else
						{
							num++;
						}
					}
					continue;
				}
				if (aCBGLJFICDH.GetType() == typeof(MBNNDMFEHAC))
				{
					CBJNHMPKKCN.HDCLAICCBGA = item.PHNLHPGCGAO;
					CBJNHMPKKCN.DMCGBENIDPB = item2;
					return true;
				}
				if (!(aCBGLJFICDH.GetType() == typeof(MCPEMAJAFBB)) || !(type != typeof(MCPEMAJAFBB)) || !(type != typeof(MCPEMAJAFBB)))
				{
					continue;
				}
				CBJNHMPKKCN.HDCLAICCBGA = item.PHNLHPGCGAO;
				CBJNHMPKKCN.DMCGBENIDPB = item2;
				return true;
			}
		}
		return false;
	}

	public void OMLOLPKPFOL()
	{
	}
}
