using System.Runtime.CompilerServices;
using UnityEngine;

public class KNNHIIBCBOO : NNADPDJJFJG
{
	private string LGBBOLLIHHH = "";

	[CompilerGenerated]
	private MANAIJCFABP KIELJMJJAKB__BackingField;

	[CompilerGenerated]
	private bool MLHNFIELKNN__BackingField;

	public MANAIJCFABP ACDLNDIEJHA
	{
		[CompilerGenerated]
		get
		{
			return KIELJMJJAKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIELJMJJAKB__BackingField = value;
		}
	}

	public bool LCBHHBNCDHH
	{
		[CompilerGenerated]
		get
		{
			return MLHNFIELKNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLHNFIELKNN__BackingField = value;
		}
	}

	public void JCLLPJMIGFP()
	{
		if (string.IsNullOrEmpty(LGBBOLLIHHH))
		{
			AFCNKFAELJK.KBECHKOOGKI();
		}
		else
		{
			AFCNKFAELJK.KBECHKOOGKI(LGBBOLLIHHH);
		}
	}

	public bool JMGELGKILIN(MANAIJCFABP NMLOGDNDIPP)
	{
		LCBHHBNCDHH = true;
		if (!string.IsNullOrEmpty(LGBBOLLIHHH))
		{
			AFCNKFAELJK.MNKEFIKDDBH.OBDHHAPDNLL = LGBBOLLIHHH;
		}
		ACDLNDIEJHA = NMLOGDNDIPP;
		if (ACDLNDIEJHA == null)
		{
			Debug.LogError("Scenarios is Blank. Please set .scenarios Asset");
			return false;
		}
		AFCNKFAELJK.MIDGEPDAABH(ACDLNDIEJHA);
		return true;
	}
}
