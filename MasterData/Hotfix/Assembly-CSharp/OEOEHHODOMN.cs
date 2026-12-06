using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine.SceneManagement;

[DefaultMember("Item")]
public class OEOEHHODOMN
{
	private Dictionary<string, object> IJEOHMPLPHK = new Dictionary<string, object>();

	[CompilerGenerated]
	private readonly string FFBKPFAOHNK__BackingField;

	[CompilerGenerated]
	private string EEIIHOHPBBP__BackingField;

	[CompilerGenerated]
	private string NLPMOIEFMOF__BackingField;

	public Scene DFEGCAIJOBG;

	public Dictionary<string, object> POEEBJLJJLP => IJEOHMPLPHK;

	public string LOFOELMBDBM
	{
		[CompilerGenerated]
		get
		{
			return FFBKPFAOHNK__BackingField;
		}
	}

	public string NKLOIHCAJOG
	{
		[CompilerGenerated]
		get
		{
			return EEIIHOHPBBP__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			EEIIHOHPBBP__BackingField = value;
		}
	}

	public string IGCJFEMAFAG
	{
		[CompilerGenerated]
		get
		{
			return NLPMOIEFMOF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NLPMOIEFMOF__BackingField = value;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public object JOKJKBCBJAG(string JJHIEGJDPCP)
	{
		if (IJEOHMPLPHK.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return null;
	}

	public void HPBNKJPDKIC(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		IJEOHMPLPHK.set_Item(JJHIEGJDPCP, value);
	}

	public T CBPPBBIJIFP<T>(string LOFOELMBDBM)
	{
		object obj = this.JOKJKBCBJAG(LOFOELMBDBM);
		if (obj is T)
		{
			return (T)obj;
		}
		return default;
	}

	public OEOEHHODOMN(string KBHLJDGLNMJ)
		: this(KBHLJDGLNMJ, KBHLJDGLNMJ)
	{
	}

	public OEOEHHODOMN(string LOFOELMBDBM, string NKLOIHCAJOG)
	{
		FFBKPFAOHNK__BackingField = LOFOELMBDBM;
		this.NKLOIHCAJOG = NKLOIHCAJOG;
		if (string.IsNullOrEmpty(NKLOIHCAJOG))
		{
			IGCJFEMAFAG = string.Empty;
		}
		else
		{
			IGCJFEMAFAG = new FileInfo(NKLOIHCAJOG).Name;
		}
	}
}
