using System;
using System.Collections.Generic;

public static class GKHOAKDBCCJ
{
	private static readonly OBPJFJLJIJN[] BPFIAEGFEME = new OBPJFJLJIJN[22]
	{
		new OBPJFJLJIJN(MLOPDAPGEGH.Born, typeof(ABBMIDFNING), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Stand, typeof(IGBPNDDFDLM), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Move, typeof(FKAGJOOOPJG), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Move, typeof(DJAOPEJKEAC), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Run, typeof(MPAINPPFELE), "IsRun"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Roll, typeof(GJOCCOPKCIO), "IsRoll"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Tac, typeof(OOMBBKHOAPC), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Shoot, typeof(AHEKHNDJIBA), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Reload, typeof(PEIDPBNKGCL), "Reload"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Throw, typeof(DFMMBGHJKFD), "Throwing"),
		new OBPJFJLJIJN(MLOPDAPGEGH.UseESItem, typeof(OMCAAGCKLKI), "UseIteming"),
		new OBPJFJLJIJN(MLOPDAPGEGH.HalfSkill, typeof(JPKIOACIDFO), "IsHalfSkill"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Skill, typeof(FECIPAKKBGM), "IsSkill"),
		new OBPJFJLJIJN(MLOPDAPGEGH.KnockBack, typeof(BLFMFCBHAJC), "IsKnockBack"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Stun, typeof(KEGDNPLBFDM), "IsStun"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Fall, typeof(HFNNMJEJJOJ), "IsFall"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Interact, typeof(CONGKJFBOPN), "IsInteract"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Grapple, typeof(HCLEJKDGIAA), "IsGrapple"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Dying, typeof(LLHBAALPINA), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.Death, typeof(MAPBPPFFDKB), null),
		new OBPJFJLJIJN(MLOPDAPGEGH.FullBodyTurn, null, "FullBodyTurning"),
		new OBPJFJLJIJN(MLOPDAPGEGH.Aim, null, null)
	};

	private static readonly Type[] JELMIDEBHOG = new Type[4]
	{
		typeof(FMGAPMAIOPI),
		typeof(GCHLCLBJFFM),
		typeof(LJHOLPHHKJB),
		typeof(GDJBMKAMDAJ)
	};

	private static readonly Dictionary<Type, OBPJFJLJIJN> FOMPKJJJEJM = OANDMHCJDJK();

	private static readonly OBPJFJLJIJN[] GGNAJOHNEDE = GNLAMMIHHDD();

	private static readonly string[] EPJFCBAFJHI = NODOFCJEHBL();

	public static OBPJFJLJIJN[] LDLNLDKLPCA => BPFIAEGFEME;

	public static string[] PABONOEDNMN => EPJFCBAFJHI;

	public static Type[] KFDLKGLIFHE => JELMIDEBHOG;

	public static OBPJFJLJIJN CDGHKGAIJHJ(MLOPDAPGEGH KAAFGNGLFGL)
	{
		if (!KKLCDLIJPOO.AFFJPPPMDLD(KAAFGNGLFGL))
		{
			return null;
		}
		return GGNAJOHNEDE[(uint)KAAFGNGLFGL];
	}

	private static string[] NODOFCJEHBL()
	{
		List<string> list = new List<string>(BPFIAEGFEME.Length * 2);
		for (int i = 0; i < BPFIAEGFEME.Length; i++)
		{
			OBPJFJLJIJN oBPJFJLJIJN = BPFIAEGFEME[i];
			if (!string.IsNullOrEmpty(oBPJFJLJIJN.DICBPLAODIN) && !list.Contains(oBPJFJLJIJN.DICBPLAODIN))
			{
				list.Add(oBPJFJLJIJN.DICBPLAODIN);
			}
			if (!(oBPJFJLJIJN.PGCPEMEDFHF == null))
			{
				string fullName = oBPJFJLJIJN.PGCPEMEDFHF.FullName;
				if (!list.Contains(fullName))
				{
					list.Add(fullName);
				}
			}
		}
		return list.ToArray();
	}

	private static Dictionary<Type, OBPJFJLJIJN> OANDMHCJDJK()
	{
		Dictionary<Type, OBPJFJLJIJN> dictionary = new Dictionary<Type, OBPJFJLJIJN>(BPFIAEGFEME.Length);
		for (int i = 0; i < BPFIAEGFEME.Length; i++)
		{
			if (!(BPFIAEGFEME[i].PGCPEMEDFHF == null))
			{
				dictionary.set_Item(BPFIAEGFEME[i].PGCPEMEDFHF, BPFIAEGFEME[i]);
			}
		}
		return dictionary;
	}

	public static MLOPDAPGEGH NHHBIDALIPA(OHMBIBHOBLB IMJEPJKHLDA)
	{
		switch (IMJEPJKHLDA)
		{
		case OHMBIBHOBLB.ActiveRoll:
			return MLOPDAPGEGH.Roll;
		case OHMBIBHOBLB.Interact:
			return MLOPDAPGEGH.Interact;
		case OHMBIBHOBLB.KnockUp:
		case OHMBIBHOBLB.Repel:
			return MLOPDAPGEGH.KnockBack;
		case OHMBIBHOBLB.Stun:
			return MLOPDAPGEGH.Stun;
		case OHMBIBHOBLB.Fall:
			return MLOPDAPGEGH.Fall;
		case OHMBIBHOBLB.Death:
			return MLOPDAPGEGH.Death;
		default:
			return MLOPDAPGEGH.None;
		}
	}

	public static bool BFMMDEHEPPO(MLOPDAPGEGH KAAFGNGLFGL)
	{
		OBPJFJLJIJN oBPJFJLJIJN = CDGHKGAIJHJ(KAAFGNGLFGL);
		if (oBPJFJLJIJN == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(oBPJFJLJIJN.DICBPLAODIN))
		{
			return true;
		}
		if (oBPJFJLJIJN.PGCPEMEDFHF != null)
		{
			return typeof(OMMJFDDFHCO).IsAssignableFrom(oBPJFJLJIJN.PGCPEMEDFHF);
		}
		return false;
	}

	private static OBPJFJLJIJN[] GNLAMMIHHDD()
	{
		OBPJFJLJIJN[] array = new OBPJFJLJIJN[22];
		for (int i = 0; i < BPFIAEGFEME.Length; i++)
		{
			array[(uint)BPFIAEGFEME[i].HPJHGCMDJAB] = BPFIAEGFEME[i];
		}
		return array;
	}

	public static MLOPDAPGEGH LOAGODNHBAK(MLOPDAPGEGH MBGNAOPMGKG)
	{
		if (MBGNAOPMGKG == MLOPDAPGEGH.Aim)
		{
			return MLOPDAPGEGH.Tac;
		}
		return MBGNAOPMGKG;
	}

	public static bool GLADHHIACBA(Type FPGBGDIPLOG)
	{
		for (int i = 0; i < JELMIDEBHOG.Length; i++)
		{
			if (JELMIDEBHOG[i] == FPGBGDIPLOG)
			{
				return true;
			}
		}
		return false;
	}

	public static OBPJFJLJIJN EODEHALMFEC(Type FPGBGDIPLOG)
	{
		if (FPGBGDIPLOG == null)
		{
			return null;
		}
		if (FOMPKJJJEJM.TryGetValue(FPGBGDIPLOG, out var value))
		{
			return value;
		}
		return null;
	}

	public static MLOPDAPGEGH NHHBIDALIPA(DCDDNHJIFOI BACILMHKPHB)
	{
		return BACILMHKPHB switch
		{
			DCDDNHJIFOI.Run => MLOPDAPGEGH.Run, 
			DCDDNHJIFOI.Shoot => MLOPDAPGEGH.Shoot, 
			DCDDNHJIFOI.Aim => MLOPDAPGEGH.Aim, 
			DCDDNHJIFOI.Reload => MLOPDAPGEGH.Reload, 
			DCDDNHJIFOI.UseItem => MLOPDAPGEGH.UseESItem, 
			DCDDNHJIFOI.Throw => MLOPDAPGEGH.Throw, 
			_ => MLOPDAPGEGH.Skill, 
		};
	}
}
