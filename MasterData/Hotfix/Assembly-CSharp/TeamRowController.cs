using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TeamRowController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MCKDKJAIHJK<T> where T : IKJFANAPMMB
	{
		public int index;

		public TeamRowController _003C_003E4__this;

		internal void DDHNOHLANGO()
		{
			_003C_003E4__this.KCGMMONDBLL?.Invoke(_003C_003E4__this.side, index);
		}

		internal void CPNDNLOENBC(IMKDEHOBAJP req)
		{
			_003C_003E4__this.FAIMFLDDOKJ?.Invoke(_003C_003E4__this.side, index, req);
		}

		internal void DLGJDIEOJFA()
		{
			_003C_003E4__this.EGAOLPJHGPP?.Invoke(_003C_003E4__this.side, index);
		}

		public MCKDKJAIHJK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public StageSide side;

	public Transform slotContainer;

	public AddSlotItem addSlotPrefab;

	[CompilerGenerated]
	private readonly List<IKJFANAPMMB> DHIGHEAKNJH__BackingField = new List<IKJFANAPMMB>();

	private readonly List<GLFHNJMOHEG> LLMGPFJMIIA = new List<GLFHNJMOHEG>();

	private readonly HashSet<int> HOFDAMHCDKD = new HashSet<int>();

	public Func<IKJFANAPMMB, Sprite> IconResolver;

	public List<IKJFANAPMMB> LDLNLDKLPCA
	{
		[CompilerGenerated]
		get
		{
			return DHIGHEAKNJH__BackingField;
		}
	}

	public event Action<StageSide, int, IMKDEHOBAJP> FAIMFLDDOKJ;

	public event Action<StageSide, int> EGAOLPJHGPP;

	public event Action<StageSide, int> KCGMMONDBLL;

	public event Action<string> LBPGFJLBGBN;

	public event Action HFJAJFPKEMK;

	[CompilerGenerated]
	private void JBPIHDBBILF<T>(string IHIJNGMLPPK) where T : IKJFANAPMMB
	{
		LBPGFJLBGBN?.Invoke(IHIJNGMLPPK);
	}

	public void PEKHMKGBOJN(int JFDBEBMJNEE)
	{
		HOFDAMHCDKD.Add(JFDBEBMJNEE);
	}

	public bool LIABNBIOCLB()
	{
		foreach (IKJFANAPMMB item in LDLNLDKLPCA)
		{
			if (!item.JCKLKPMBLED)
			{
				return true;
			}
		}
		return false;
	}

	public void KGMHJINBNED()
	{
		for (int i = 0; i < LDLNLDKLPCA.Count; i++)
		{
			LDLNLDKLPCA.get_Item(i).NIJCKENBIHJ();
			PLPMKHCEFHH(i);
		}
		HFJAJFPKEMK?.Invoke();
	}

	public void EIMMINNLDOG(int JFDBEBMJNEE)
	{
		HOFDAMHCDKD.Remove(JFDBEBMJNEE);
		if (JFDBEBMJNEE < LDLNLDKLPCA.Count && !LDLNLDKLPCA.get_Item(JFDBEBMJNEE).JCKLKPMBLED)
		{
			PLPMKHCEFHH(JFDBEBMJNEE);
		}
	}

	private void PLPMKHCEFHH(int JFDBEBMJNEE)
	{
		IKJFANAPMMB iKJFANAPMMB = LDLNLDKLPCA.get_Item(JFDBEBMJNEE);
		GLFHNJMOHEG gLFHNJMOHEG = LLMGPFJMIIA.get_Item(JFDBEBMJNEE);
		if (iKJFANAPMMB.JCKLKPMBLED)
		{
			gLFHNJMOHEG.NBOILJEKBNC();
			return;
		}
		Sprite hJANMMINPGN = ((IconResolver != null) ? IconResolver(iKJFANAPMMB) : null);
		bool kHEPIPOPNGJ = HOFDAMHCDKD.Contains(JFDBEBMJNEE);
		gLFHNJMOHEG.KNMDGOFFPIB(hJANMMINPGN, iKJFANAPMMB.KAAFGNGLFGL == PABHHEEENIF.Gun, kHEPIPOPNGJ);
	}

	public void MAJDNJPJBDN(int JFDBEBMJNEE, PABHHEEENIF KAAFGNGLFGL, uint HOLICCINOFK, EGLFEHPMGPN IMJEPJKHLDA)
	{
		IKJFANAPMMB iKJFANAPMMB = LDLNLDKLPCA.get_Item(JFDBEBMJNEE);
		iKJFANAPMMB.JCKLKPMBLED = false;
		iKJFANAPMMB.KAAFGNGLFGL = KAAFGNGLFGL;
		iKJFANAPMMB.HOLICCINOFK = HOLICCINOFK;
		iKJFANAPMMB.PBFPGAOEONK = IMJEPJKHLDA;
		iKJFANAPMMB.HGANLHNOHML = 0;
		iKJFANAPMMB.DNCPPMDLCPE = 0;
		PLPMKHCEFHH(JFDBEBMJNEE);
		HFJAJFPKEMK?.Invoke();
	}

	public void LCDPGLOIAGK<T>(PABHHEEENIF KAAFGNGLFGL, List<T> DEIGPJPMBHI) where T : IKJFANAPMMB
	{
		for (int num = slotContainer.childCount - 1; num >= 0; num--)
		{
			UnityEngine.Object.Destroy(slotContainer.GetChild(num).gameObject);
		}
		LLMGPFJMIIA.Clear();
		LDLNLDKLPCA.Clear();
		for (int i = 0; i < DEIGPJPMBHI.Count; i++)
		{
			MCKDKJAIHJK<T> CS_0024_003C_003E8__locals11 = new MCKDKJAIHJK<T>();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.index = i;
			LDLNLDKLPCA.Add(DEIGPJPMBHI.get_Item(i));
			GLFHNJMOHEG gLFHNJMOHEG = new GLFHNJMOHEG();
			gLFHNJMOHEG.HONDOEGBPHO(addSlotPrefab, slotContainer);
			gLFHNJMOHEG.MOLKNMPJEEP(KAAFGNGLFGL, DEIGPJPMBHI.get_Item(i));
			gLFHNJMOHEG.FAIMFLDDOKJ += (IMKDEHOBAJP req) =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.FAIMFLDDOKJ?.Invoke(CS_0024_003C_003E8__locals11._003C_003E4__this.side, CS_0024_003C_003E8__locals11.index, req);
			};
			gLFHNJMOHEG.LBPGFJLBGBN += (string IHIJNGMLPPK) =>
			{
				LBPGFJLBGBN?.Invoke(IHIJNGMLPPK);
			};
			gLFHNJMOHEG.FIFBFPLLPAE += () =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.EGAOLPJHGPP?.Invoke(CS_0024_003C_003E8__locals11._003C_003E4__this.side, CS_0024_003C_003E8__locals11.index);
			};
			gLFHNJMOHEG.KCGMMONDBLL += () =>
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.KCGMMONDBLL?.Invoke(CS_0024_003C_003E8__locals11._003C_003E4__this.side, CS_0024_003C_003E8__locals11.index);
			};
			LLMGPFJMIIA.Add(gLFHNJMOHEG);
		}
		CPJBEGADIPP();
	}

	public void CPJBEGADIPP()
	{
		for (int i = 0; i < LDLNLDKLPCA.Count; i++)
		{
			PLPMKHCEFHH(i);
		}
		HFJAJFPKEMK?.Invoke();
	}

	public void NLOIIKICOOB(int JFDBEBMJNEE)
	{
		LDLNLDKLPCA.get_Item(JFDBEBMJNEE).NIJCKENBIHJ();
		PLPMKHCEFHH(JFDBEBMJNEE);
		HFJAJFPKEMK?.Invoke();
	}

	public void OPLOEFJAOFF(int JFDBEBMJNEE, IKJFANAPMMB IKFIGPANENK)
	{
		IKJFANAPMMB iKJFANAPMMB = LDLNLDKLPCA.get_Item(JFDBEBMJNEE);
		uint nGLFLNBPMOE = iKJFANAPMMB.NGLFLNBPMOE;
		iKJFANAPMMB.JCKLKPMBLED = IKFIGPANENK.JCKLKPMBLED;
		iKJFANAPMMB.KAAFGNGLFGL = IKFIGPANENK.KAAFGNGLFGL;
		iKJFANAPMMB.HOLICCINOFK = IKFIGPANENK.HOLICCINOFK;
		iKJFANAPMMB.HGANLHNOHML = IKFIGPANENK.HGANLHNOHML;
		iKJFANAPMMB.DNCPPMDLCPE = IKFIGPANENK.DNCPPMDLCPE;
		iKJFANAPMMB.PBFPGAOEONK = IKFIGPANENK.PBFPGAOEONK;
		iKJFANAPMMB.NGLFLNBPMOE = nGLFLNBPMOE;
		PLPMKHCEFHH(JFDBEBMJNEE);
	}
}
