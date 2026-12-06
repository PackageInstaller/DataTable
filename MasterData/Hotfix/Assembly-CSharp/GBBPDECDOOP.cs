using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GBBPDECDOOP : ACLOOMKNCEL
{
	[CompilerGenerated]
	private uint LEDNBHFHDFB__BackingField;

	private readonly Action<GBBPDECDOOP> EBIAILAOOHD;

	public uint EILOIEHMOBA
	{
		[CompilerGenerated]
		get
		{
			return LEDNBHFHDFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEDNBHFHDFB__BackingField = value;
		}
	}

	protected override void MHEEICBDOEE()
	{
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		EBIAILAOOHD?.Invoke(this);
	}

	public GBBPDECDOOP(string IPHKEPIABKB, uint EAMJLOPNMCI, Action<GBBPDECDOOP> CAMEGHEIHKI = null)
	{
		BEDLNMOFOIA = IPHKEPIABKB;
		EBIAILAOOHD = CAMEGHEIHKI;
		EILOIEHMOBA = EAMJLOPNMCI;
	}
}
