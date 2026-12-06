using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public class GGIHFEKIBIG : PropertyAttribute
{
	[CompilerGenerated]
	private string HBJEMKCCLKC__BackingField;

	public string DMIMCAFFDKF
	{
		[CompilerGenerated]
		get
		{
			return HBJEMKCCLKC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBJEMKCCLKC__BackingField = value;
		}
	}

	public GGIHFEKIBIG(string ACNCCANDGGJ)
	{
		DMIMCAFFDKF = ACNCCANDGGJ;
	}

	public bool DMJLOACCBPO(AFKDMDMGOAJ OJONEPKHCFD)
	{
		bool flag = !string.IsNullOrEmpty(DMIMCAFFDKF);
		if (flag)
		{
			flag = Regex.IsMatch(OJONEPKHCFD.ToString(), DMIMCAFFDKF, RegexOptions.IgnoreCase);
		}
		return flag;
	}
}
