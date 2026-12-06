using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class EMIJDLKGHOF
{
	[CompilerGenerated]
	private bool KEBPIDPJGPE__BackingField;

	[CompilerGenerated]
	private bool BHFOMLDFPFB__BackingField;

	[CompilerGenerated]
	private bool MCENMELCFFF__BackingField;

	[CompilerGenerated]
	private float DPNIAGCLIHK__BackingField;

	[CompilerGenerated]
	private float NNHBAKCHJIC__BackingField;

	[CompilerGenerated]
	private float KFKACDGLBOP__BackingField;

	[CompilerGenerated]
	private float EPPOFNFNBLA__BackingField;

	[CompilerGenerated]
	private float FFINFFDCFJO__BackingField;

	private readonly List<KeyValuePair<AnimationClip, AnimationClip>> HABODKHJOLD = new List<KeyValuePair<AnimationClip, AnimationClip>>();

	public bool ODBGJKLCNOG
	{
		[CompilerGenerated]
		get
		{
			return KEBPIDPJGPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KEBPIDPJGPE__BackingField = value;
		}
	}

	public bool NCPJDFJKEME
	{
		[CompilerGenerated]
		get
		{
			return BHFOMLDFPFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHFOMLDFPFB__BackingField = value;
		}
	}

	public bool NAHLMFCGNHO
	{
		[CompilerGenerated]
		get
		{
			return MCENMELCFFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCENMELCFFF__BackingField = value;
		}
	}

	public float NGHDKLBMDHD
	{
		[CompilerGenerated]
		get
		{
			return DPNIAGCLIHK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPNIAGCLIHK__BackingField = value;
		}
	}

	public float KGLCGBLDEBO
	{
		[CompilerGenerated]
		get
		{
			return NNHBAKCHJIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNHBAKCHJIC__BackingField = value;
		}
	}

	public float JNBOMIBIFGK
	{
		[CompilerGenerated]
		get
		{
			return KFKACDGLBOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKACDGLBOP__BackingField = value;
		}
	}

	public float KNBJJHCPFDK
	{
		[CompilerGenerated]
		get
		{
			return EPPOFNFNBLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPPOFNFNBLA__BackingField = value;
		}
	}

	public float HACMBALHJMN
	{
		[CompilerGenerated]
		get
		{
			return FFINFFDCFJO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFINFFDCFJO__BackingField = value;
		}
	}

	private void PECMKHBCMHK(AnimationClip DKKCGBOHGBL, AnimationClip ELADFEILMKF)
	{
		if (!(DKKCGBOHGBL == null) && !(ELADFEILMKF == null))
		{
			string name = DKKCGBOHGBL.name;
			if (name.Contains("RunStart") || name.Contains("Run_0_Start"))
			{
				ODBGJKLCNOG = true;
				NGHDKLBMDHD = Mathf.Max(NGHDKLBMDHD, ELADFEILMKF.length);
			}
			else if (name.Contains("Run_0_Loop"))
			{
				KGLCGBLDEBO = Mathf.Max(KGLCGBLDEBO, ELADFEILMKF.length);
			}
			else if (name.Contains("Walk_0_Loop"))
			{
				JNBOMIBIFGK = Mathf.Max(JNBOMIBIFGK, ELADFEILMKF.length);
			}
			else if (name.Contains("EndRunLeft") || name.Contains("Run_0_End_L"))
			{
				NCPJDFJKEME = true;
				KNBJJHCPFDK = Mathf.Max(KNBJJHCPFDK, ELADFEILMKF.length);
			}
			else if (name.Contains("EndRunRight") || name.Contains("Run_0_End_R"))
			{
				NAHLMFCGNHO = true;
				HACMBALHJMN = Mathf.Max(HACMBALHJMN, ELADFEILMKF.length);
			}
		}
	}

	public void OOBMAFNFHCM(RuntimeAnimatorController OINGEAGOEFI)
	{
		HABODKHJOLD.Clear();
		ODBGJKLCNOG = false;
		NCPJDFJKEME = false;
		NAHLMFCGNHO = false;
		NGHDKLBMDHD = 0f;
		KGLCGBLDEBO = 0f;
		JNBOMIBIFGK = 0f;
		KNBJJHCPFDK = 0f;
		HACMBALHJMN = 0f;
		if (OINGEAGOEFI == null)
		{
			return;
		}
		if (!(OINGEAGOEFI is AnimatorOverrideController animatorOverrideController))
		{
			AnimationClip[] animationClips = OINGEAGOEFI.animationClips;
			foreach (AnimationClip animationClip in animationClips)
			{
				PECMKHBCMHK(animationClip, animationClip);
			}
			return;
		}
		animatorOverrideController.GetOverrides(HABODKHJOLD);
		foreach (KeyValuePair<AnimationClip, AnimationClip> item in HABODKHJOLD)
		{
			if (!(item.Key == null))
			{
				AnimationClip value = item.Value;
				if (!(value == null))
				{
					PECMKHBCMHK(item.Key, value);
				}
			}
		}
	}
}
