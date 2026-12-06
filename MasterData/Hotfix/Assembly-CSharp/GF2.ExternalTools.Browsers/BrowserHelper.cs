using System;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UnityEngine;
using ZenFulcrum.EmbeddedBrowser;

namespace GF2.ExternalTools.Browsers;

public class BrowserHelper : MonoBehaviour, PPDJJDMJNHM
{
	[CompilerGenerated]
	private sealed class HJCFKOEBGCJ
	{
		public BrowserHelper _003C_003E4__this;

		public Action onShowFinished;

		public HJCFKOEBGCJ()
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

		internal void JDBBCAAFJLG()
		{
			UITweenManager.FOOIDLOIMFC(((Component)(object)_003C_003E4__this.OOPBKOINELO).transform);
			onShowFinished?.OIGDDKFNLFK();
		}
	}

	private Action GIDEBFAJJAP;

	private Browser OOPBKOINELO;

	public void NPDMGKJOMDO()
	{
		if (!BrowserNative.NativeLoaded)
		{
			DPPLLFELKGK();
		}
		OOPBKOINELO = GetComponentInChildren<Browser>(includeInactive: true);
		if ((UnityEngine.Object)(object)OOPBKOINELO != null)
		{
			((Component)(object)OOPBKOINELO).gameObject.SetActive(value: true);
		}
		if ((UnityEngine.Object)(object)OOPBKOINELO == null)
		{
			Debug.LogError("没有找到Browser脚本");
		}
	}

	public void ENGADFKMDHK()
	{
		OOPBKOINELO.Stop();
	}

	public void FJCKNDEFDKB(string FMBBPDFFBOA, DBCBNIIACHO NCKJEFLCKJB = DBCBNIIACHO.Normal, Action ECBBJPIFALP = null)
	{
		HJCFKOEBGCJ CS_0024_003C_003E8__locals4 = new HJCFKOEBGCJ();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.onShowFinished = ECBBJPIFALP;
		OOPBKOINELO.LoadURL(FMBBPDFFBOA, true);
		OOPBKOINELO.WhenLoaded((Action)(() =>
		{
			UITweenManager.FOOIDLOIMFC(((Component)(object)CS_0024_003C_003E8__locals4._003C_003E4__this.OOPBKOINELO).transform);
			CS_0024_003C_003E8__locals4.onShowFinished?.OIGDDKFNLFK();
		}));
	}

	private void Awake()
	{
		NPDMGKJOMDO();
	}

	public void GCOIBHGFMOC()
	{
	}

	public void HHDHEEPJKHB()
	{
	}

	public void HPJINMPKBEM(bool NMBFAHLNFFF)
	{
		OOPBKOINELO.EnableInput = NMBFAHLNFFF;
	}

	public string AEGLHJHNINN(string MBJBNNADIMN, string LOHHLDEAAMG, string LMKNLLDDOIG)
	{
		return "";
	}

	private void DPPLLFELKGK()
	{
		if (BrowserNative.NativeLoaded)
		{
			return;
		}
		try
		{
			if (string.IsNullOrEmpty(BrowserNative.ProfilePath))
			{
				if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
				{
					BrowserNative.ProfilePath = FFHMEDHDOCG.AFCJHBHEIOE() + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_BrowserProfile";
				}
				else
				{
					BrowserNative.ProfilePath = FFHMEDHDOCG.AFCJHBHEIOE() + "BrowserProfile";
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("设置ProfilePath异常：" + ex);
		}
	}

	public BrowserHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public string PMPPMDLOMOA(string EFBNCCHMFCE)
	{
		StringBuilder stringBuilder = new StringBuilder();
		byte[] bytes = Encoding.UTF8.GetBytes(EFBNCCHMFCE);
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append("%" + Convert.ToString(bytes[i], 16));
		}
		return stringBuilder.ToString();
	}

	public void IGAKFEBDJKI(bool NMBFAHLNFFF)
	{
		if (!((UnityEngine.Object)(object)OOPBKOINELO == null))
		{
			((Component)(object)OOPBKOINELO).transform.localScale = (NMBFAHLNFFF ? Vector3.one : Vector3.zero);
		}
	}
}
