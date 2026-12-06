using System;
using System.IO;
using System.Runtime.CompilerServices;

public class BMPEMEFFIAJ
{
	private string KBHLJDGLNMJ;

	private bool GNHMCGFPCBN;

	[CompilerGenerated]
	private readonly string HELMIODGDHF__BackingField;

	[CompilerGenerated]
	private readonly bool JLNDADHEMOB__BackingField;

	public Type ILCBHCICCNI;

	public string DMMMCJNEBOB
	{
		[CompilerGenerated]
		get
		{
			return HELMIODGDHF__BackingField;
		}
	}

	public string JFALKJFCCDE => KBHLJDGLNMJ;

	public bool GHBNMFAJLPJ
	{
		[CompilerGenerated]
		get
		{
			return JLNDADHEMOB__BackingField;
		}
	}

	public bool DOGAHDFLLFJ => GNHMCGFPCBN;

	public BMPEMEFFIAJ(string EHPLDGOLFJJ, Type IHDOLLGDFEG, bool OHFDBPPNDNM, bool HDHBIKMLEON = false)
	{
		if (OHFDBPPNDNM)
		{
			string text = IPLBBEFEDIP.CJFACLOEAON();
			string[] array = EHPLDGOLFJJ.Split(FOLNGIKNDAM.NPALCHGPCEG);
			KBHLJDGLNMJ = array[0] + text + "." + array[1];
		}
		else
		{
			KBHLJDGLNMJ = EHPLDGOLFJJ;
		}
		if (string.IsNullOrEmpty(KBHLJDGLNMJ))
		{
			HELMIODGDHF__BackingField = string.Empty;
		}
		else
		{
			HELMIODGDHF__BackingField = new FileInfo(KBHLJDGLNMJ).Name;
		}
		ILCBHCICCNI = IHDOLLGDFEG;
		JLNDADHEMOB__BackingField = OHFDBPPNDNM;
		GNHMCGFPCBN = HDHBIKMLEON;
	}
}
