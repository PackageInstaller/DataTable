using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class PMDFLGNELHJ : PropertyAttribute
{
	public readonly float AHODKMPDNEP;

	public readonly float HIDMHKCBMGC;

	public PMDFLGNELHJ()
		: this(0f, 1f)
	{
	}

	public PMDFLGNELHJ(float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		this.AHODKMPDNEP = AHODKMPDNEP;
		this.HIDMHKCBMGC = HIDMHKCBMGC;
	}
}
