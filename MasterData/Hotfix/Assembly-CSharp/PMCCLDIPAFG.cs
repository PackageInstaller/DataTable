using System.Runtime.CompilerServices;
using UnityEngine;

public class PMCCLDIPAFG : NNADPDJJFJG
{
	[SerializeField]
	private bool dontUseSystemSaveData;

	[SerializeField]
	private bool isAutoSaveOnQuit = true;

	[SerializeField]
	private string directoryName = "Save";

	[SerializeField]
	private string fileName = "system";

	[CompilerGenerated]
	private string BDOHFDHKBFD__BackingField;

	public OFFFGNPJAGL IFJAEFKKJOB = new OFFFGNPJAGL();

	public JFNPPANJNEH FEAEJGFCJAD = new JFNPPANJNEH();

	protected bool PKMOINEKCNC;

	public bool CGGDDHCAGNM
	{
		get
		{
			return dontUseSystemSaveData;
		}
		set
		{
			dontUseSystemSaveData = value;
		}
	}

	public bool BNNHAHGHHDO
	{
		get
		{
			return isAutoSaveOnQuit;
		}
		set
		{
			isAutoSaveOnQuit = value;
		}
	}

	public string IOHAMELKALM
	{
		get
		{
			return directoryName;
		}
		set
		{
			directoryName = value;
		}
	}

	public string BPOBEPCMNIC
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
		}
	}

	public string LPKNPCOLKDJ
	{
		[CompilerGenerated]
		get
		{
			return BDOHFDHKBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDOHFDHKBFD__BackingField = value;
		}
	}

	public virtual void LPGHBBNLIFA()
	{
		PKMOINEKCNC = true;
	}

	public void KKOFLOEDLCF()
	{
	}

	protected virtual void OHJMBLKEGPP()
	{
		AFCNKFAELJK.AKFBPHIKGDJ.OHJMBLKEGPP();
	}

	public virtual void JHMKOHKHPFB()
	{
	}

	protected virtual void MKIBMFGPFHB(bool BADKBOIFAAO)
	{
		if (BADKBOIFAAO)
		{
			IKMHJFKNMEF();
		}
	}

	protected virtual void FJLLINDMFFE()
	{
		IKMHJFKNMEF();
	}

	protected virtual void IKMHJFKNMEF()
	{
		_ = BNNHAHGHHDO;
	}

	protected virtual void OMGHGIHLNEA()
	{
		JHMKOHKHPFB();
		isAutoSaveOnQuit = false;
	}
}
