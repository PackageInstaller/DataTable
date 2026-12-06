using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class MFIAHBGKBOD : KNENPGBDCJE
{
	[CompilerGenerated]
	private float AFPJNHEOBCI__BackingField;

	[CompilerGenerated]
	private float FMOMDDGKAGF__BackingField;

	[CompilerGenerated]
	private float NJNMLNLMDED__BackingField;

	public float DOIKNOJGGDL
	{
		[CompilerGenerated]
		get
		{
			return AFPJNHEOBCI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFPJNHEOBCI__BackingField = value;
		}
	}

	public float PFNMINLLJFD
	{
		[CompilerGenerated]
		get
		{
			return FMOMDDGKAGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FMOMDDGKAGF__BackingField = value;
		}
	}

	public float MNHIACEIELC
	{
		[CompilerGenerated]
		get
		{
			return NJNMLNLMDED__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NJNMLNLMDED__BackingField = value;
		}
	}

	private uint AJOLKBDEEKI => (AGFOOEIJDHF as EGAEFMHBKFJ)?.IMMJDDPMPDO ?? 0;

	public void NGJIFGOGMGM(float IMBDBDFDNLH)
	{
		DOIKNOJGGDL += Math.Abs(IMBDBDFDNLH);
		CFAGEAGKLIM(IDAHHPMGNIM.Damage, DOIKNOJGGDL);
	}

	public override void EPAEMFLAKDN()
	{
		GGMBBFPLMHH();
	}

	public void GGMBBFPLMHH()
	{
		DOIKNOJGGDL = 0f;
		PFNMINLLJFD = 0f;
		MNHIACEIELC = 0f;
	}

	public override void FAGHHFMMNLH()
	{
		GGMBBFPLMHH();
	}

	private void CFAGEAGKLIM(IDAHHPMGNIM PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		uint num = AJOLKBDEEKI;
		if (num != 0)
		{
			Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> eGGNKFOJFPF = Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF;
			if (!eGGNKFOJFPF.ContainsKey(num))
			{
				Singleton<CCIBFPNNJGO>.Instance.IJOABDLKKCG(num);
			}
			eGGNKFOJFPF.get_Item(num).set_Item(PAPJDGEPNMB, IMBDBDFDNLH);
		}
	}

	public override void PPDFDNHBAIB()
	{
		GGMBBFPLMHH();
	}

	public void MPKHIALFCKA(float IMBDBDFDNLH)
	{
		PFNMINLLJFD += Math.Abs(IMBDBDFDNLH);
		CFAGEAGKLIM(IDAHHPMGNIM.TakeDamage, PFNMINLLJFD);
	}

	public void JNKIMHMJMMN(float IMBDBDFDNLH)
	{
		MNHIACEIELC += Math.Abs(IMBDBDFDNLH);
		CFAGEAGKLIM(IDAHHPMGNIM.Heal, MNHIACEIELC);
	}
}
