using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ANMBJPNCFOB : CDBNACFAIOK
{
	public enum DIIJJEMBOJK
	{
		DownloadPreDownloadRes,
		DownloadBarrackAnim,
		DownloadCriware,
		DownloadStoryChapter,
		DownloadAll
	}

	[CompilerGenerated]
	private bool IACPGLBHHPG__BackingField;

	[CompilerGenerated]
	private bool KCDGDGLIMAE__BackingField;

	[CompilerGenerated]
	private DIIJJEMBOJK MKBPGFCNDMD__BackingField;

	[CompilerGenerated]
	private Queue<OBOJLHAINBO> OLABLKBGAMC__BackingField;

	[CompilerGenerated]
	private List<OBOJLHAINBO> EFMDMPFJJFO__BackingField;

	public bool EPIAJHEGNKJ
	{
		[CompilerGenerated]
		get
		{
			return IACPGLBHHPG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IACPGLBHHPG__BackingField = value;
		}
	}

	public bool COGEDLDLOHH
	{
		[CompilerGenerated]
		get
		{
			return KCDGDGLIMAE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KCDGDGLIMAE__BackingField = value;
		}
	}

	public DIIJJEMBOJK DPCMKELPGFE
	{
		[CompilerGenerated]
		get
		{
			return MKBPGFCNDMD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MKBPGFCNDMD__BackingField = value;
		}
	}

	public Queue<OBOJLHAINBO> KMHMLNKJACO
	{
		[CompilerGenerated]
		get
		{
			return OLABLKBGAMC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OLABLKBGAMC__BackingField = value;
		}
	}

	public List<OBOJLHAINBO> DEBFIBMKAGC
	{
		[CompilerGenerated]
		get
		{
			return EFMDMPFJJFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EFMDMPFJJFO__BackingField = value;
		}
	}

	public virtual void EBKCLCBFKAL()
	{
	}

	public List<string> MPLFBBBPGGE()
	{
		return HJKEJOAHJMN?.AMKCKOJFGLI();
	}

	public ANMBJPNCFOB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: starg 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public virtual ulong NEJBAFCJDJP()
	{
		if (KMHMLNKJACO == null)
		{
			return 0uL;
		}
		long num = 0L;
		foreach (OBOJLHAINBO item in KMHMLNKJACO)
		{
			num += item.EPFEHJOOPNG;
		}
		return (ulong)num;
	}

	public void EJMKLEDEAGM(Queue<OBOJLHAINBO> MNAMDMFBPIF)
	{
		if (MNAMDMFBPIF != null && MNAMDMFBPIF.Count != 0)
		{
			if (KMHMLNKJACO == null)
			{
				KMHMLNKJACO = new Queue<OBOJLHAINBO>();
			}
			while (MNAMDMFBPIF.Count > 0)
			{
				KMHMLNKJACO.Enqueue(MNAMDMFBPIF.Dequeue());
			}
		}
	}

	public void ODIBCAAOLKN(OBOJLHAINBO EAEPGOEEHOH)
	{
		if (DEBFIBMKAGC == null)
		{
			DEBFIBMKAGC = new List<OBOJLHAINBO>();
		}
		DEBFIBMKAGC.Add(EAEPGOEEHOH);
	}
}
