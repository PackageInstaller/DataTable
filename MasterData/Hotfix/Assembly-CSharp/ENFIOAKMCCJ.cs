using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ENFIOAKMCCJ
{
	private readonly DFOIFJAPJLD JPFCMHEDDEJ;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>();

	[CompilerGenerated]
	private Action FHAFGOCDDGI__BackingField;

	public Action ANJPDGACMLO
	{
		[CompilerGenerated]
		get
		{
			return FHAFGOCDDGI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FHAFGOCDDGI__BackingField = value;
		}
	}

	public bool BDGOPDJJDBE
	{
		get
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private void GFFHNCJCIKO(float PKDJIHDKIIE)
	{
		DKALPIKAHKA((int)PKDJIHDKIIE);
	}

	public ENFIOAKMCCJ(DFOIFJAPJLD JPFCMHEDDEJ)
	{
		this.JPFCMHEDDEJ = JPFCMHEDDEJ;
	}

	public void PCPEGGNLDLG()
	{
		foreach (AMNFKBNDFOA item in AFNGPMOHCIG)
		{
			if (item.JMMIOGKNOAD != null)
			{
				item.JMMIOGKNOAD.IMBDBDFDNLH = KIGDIMJCADD();
			}
		}
	}

	private static float KIGDIMJCADD()
	{
		int num = DOIAAKIFOEE.IGECGDACECE;
		return num switch
		{
			0 => 0f, 
			-1 => 1f, 
			_ => num, 
		};
	}

	public void LCDPGLOIAGK(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DONIJOKCEHD)
	{
		AFNGPMOHCIG.Clear();
		if (BDGOPDJJDBE)
		{
			PIDKCNDGKEF.Add(AMNFKBNDFOA.LFCAACDEBMK(HOMJKCMHFCE.OEFJKLGKDEC(801401), DONIJOKCEHD));
			AMNFKBNDFOA item = AMNFKBNDFOA.CMBOBBAAMAE(new MIPGMOJKKFA.GJLHJGOCJNJ
			{
				IHCHOJFOAAJ = 21,
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(104046),
				PAPJDGEPNMB = 2,
				JPFCMHEDDEJ = EJEMGPIPONK(),
				IMBDBDFDNLH = KIGDIMJCADD(),
				FGNENDIPBHM = (float PKDJIHDKIIE) =>
				{
					DKALPIKAHKA((int)PKDJIHDKIIE);
				}
			});
			AFNGPMOHCIG.Add(item);
			PIDKCNDGKEF.Add(item);
		}
	}

	private void DKALPIKAHKA(int IMBDBDFDNLH)
	{
		int iMBDBDFDNLH = IMBDBDFDNLH;
		if (IMBDBDFDNLH == 1)
		{
			iMBDBDFDNLH = -1;
		}
		DOIAAKIFOEE.IGECGDACECE = iMBDBDFDNLH;
		ANJPDGACMLO?.Invoke();
	}

	private static List<string> EJEMGPIPONK()
	{
		List<string> list = new List<string>();
		List<Resolution> list2 = Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN;
		for (int i = 0; i < list2.Count; i++)
		{
			switch (i)
			{
			case 0:
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(104047));
				break;
			case 1:
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(104061));
				break;
			default:
			{
				Resolution resolution = list2.get_Item(i - 1);
				list.Add(resolution.width + " * " + resolution.height);
				break;
			}
			}
		}
		return list;
	}
}
