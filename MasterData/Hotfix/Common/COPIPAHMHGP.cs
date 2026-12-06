using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class COPIPAHMHGP : KGKGCEPHPHG, GBGKODMIKAO, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[AKKEFECJKHH]
	private Dictionary<uint, List<AADMMJGCHJK>> MPOLDJKIHIE = new Dictionary<uint, List<AADMMJGCHJK>>();

	[AKKEFECJKHH]
	private List<AADMMJGCHJK> OJKHJLJDKDF = new List<AADMMJGCHJK>();

	[AKKEFECJKHH]
	private StringBuilder NMAPODCHBAK;

	public void SendMessage(uint IHCHOJFOAAJ, object KLEKEKBHFIK)
	{
		SendMessage(new DNJBEJGCEKM(IHCHOJFOAAJ, KLEKEKBHFIK));
	}

	public void AddListener(uint IHCHOJFOAAJ, AADMMJGCHJK IAAGNCCAAII)
	{
		INECGNKDLMB();
		lock (MPOLDJKIHIE)
		{
			if (IAAGNCCAAII == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"添加监听时，传入空的messageevent，id is {IHCHOJFOAAJ}");
				return;
			}
			List<AADMMJGCHJK> list = null;
			if (MPOLDJKIHIE.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				list = value;
			}
			else
			{
				list = new List<AADMMJGCHJK>();
				MPOLDJKIHIE.Add(IHCHOJFOAAJ, list);
			}
			foreach (AADMMJGCHJK item in list)
			{
				if (item.Target == IAAGNCCAAII.Target && item.Method == IAAGNCCAAII.Method && !item.Target.GetType().Name.Contains("XLua") && !item.Target.GetType().Name.Contains("DelegateBridge"))
				{
					NKPCJIMOOLG.HCACLDKOOCC("重复注册相同的监听事件");
					return;
				}
			}
			list.Add(IAAGNCCAAII);
		}
	}

	public void SendMessage(uint IHCHOJFOAAJ, object KLEKEKBHFIK, object FCMKJABEDAA)
	{
		SendMessage(new DNJBEJGCEKM(IHCHOJFOAAJ, KLEKEKBHFIK, FCMKJABEDAA));
	}

	protected void KDDHKNKGMEJ(in KAJMHFOIPPM PGIBHICBPDC, EEOOCJKKFLF MLJAAIOBKGA)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void RemoveListener(uint IHCHOJFOAAJ, AADMMJGCHJK IAAGNCCAAII)
	{
		INECGNKDLMB();
		lock (MPOLDJKIHIE)
		{
			if (IAAGNCCAAII == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"移除监听时，传入空的messageevent，id is {IHCHOJFOAAJ}");
			}
			else
			{
				if (!MPOLDJKIHIE.TryGetValue(IHCHOJFOAAJ, out var value))
				{
					return;
				}
				OJKHJLJDKDF.Clear();
				foreach (AADMMJGCHJK item in value)
				{
					if (item.Target == IAAGNCCAAII.Target && item.Method == IAAGNCCAAII.Method)
					{
						OJKHJLJDKDF.Add(item);
					}
				}
				{
					foreach (AADMMJGCHJK item2 in OJKHJLJDKDF)
					{
						value.Remove(item2);
					}
					return;
				}
			}
		}
	}

	public void SendMessage(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BNMHENPFLCB(DKMPBDOFJNA);
	}

	public void Release()
	{
		DOECAGNAICG();
		RemoveAllListener();
		OJKHJLJDKDF.Clear();
	}

	public string GetFullMessageInfo()
	{
		if (NMAPODCHBAK == null)
		{
			return string.Empty;
		}
		return NMAPODCHBAK.ToString();
	}

	private void BNMHENPFLCB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (CABDKIHGEDP.JOKNECPHLJB)
		{
			if (NMAPODCHBAK == null)
			{
				NMAPODCHBAK = new StringBuilder(1024);
			}
			NMAPODCHBAK.Clear();
			NMAPODCHBAK.AppendLine(DKMPBDOFJNA.ToString());
			NMAPODCHBAK.AppendLine(new StackTrace().ToString());
			NKPCJIMOOLG.CKHGCCLDHFA("////--Message--//// : " + NMAPODCHBAK);
		}
		lock (MPOLDJKIHIE)
		{
			if (MPOLDJKIHIE != null && MPOLDJKIHIE.TryGetValue(DKMPBDOFJNA.GPNEDNDNELJ, out var value))
			{
				List<AADMMJGCHJK> list = global::CBJBMMNFNCJ<List<AADMMJGCHJK>>.BPNNBLKPKGL();
				list.Clear();
				list.AddRange(value);
				for (int i = 0; i < list.Count; i++)
				{
					list.get_Item(i)?.Invoke(DKMPBDOFJNA);
				}
				global::CBJBMMNFNCJ<List<AADMMJGCHJK>>.ReleaseGlobal(list);
			}
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<KAJMHFOIPPM>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	private void INECGNKDLMB()
	{
		if (Thread.CurrentThread.ManagedThreadId != 1)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"Thread.CurrentThread.ManagedThreadId({Thread.CurrentThread.ManagedThreadId}) != m_MainThreadID");
		}
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BHOOJAAGIMA(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public KAJMHFOIPPM BHOOJAAGIMA(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return default;
	}

	public void RemoveAllListener()
	{
		INECGNKDLMB();
		lock (MPOLDJKIHIE)
		{
			foreach (KeyValuePair<uint, List<AADMMJGCHJK>> item in MPOLDJKIHIE)
			{
				item.Value.Clear();
			}
			MPOLDJKIHIE.Clear();
		}
	}

	private void DOECAGNAICG()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void SendMessage(uint IHCHOJFOAAJ, object KLEKEKBHFIK, object FCMKJABEDAA, params object[] LIBPBOIFNBL)
	{
		SendMessage(new DNJBEJGCEKM(IHCHOJFOAAJ, KLEKEKBHFIK, FCMKJABEDAA, LIBPBOIFNBL));
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
