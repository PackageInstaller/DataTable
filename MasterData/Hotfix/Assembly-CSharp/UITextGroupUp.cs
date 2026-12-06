using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UITextGroupUp : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MOOOCNHJEEH
	{
		public UITextGroupUp _003C_003E4__this;

		public int toValue;

		internal void MHANGNNNNIC()
		{
			_003C_003E4__this.EFAOABPGIJN.text = toValue.ToString();
		}

		public MOOOCNHJEEH()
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

	public int formValue;

	public int toValue;

	public float duration;

	public float delay;

	private Tween NPCHHNHDMCO;

	private Text EFAOABPGIJN;

	private bool PGAAFLKDKPM;

	public void IJBBBNBGFFC()
	{
		if (NPCHHNHDMCO != null)
		{
			NPCHHNHDMCO.Complete(withCallbacks: true);
			NPCHHNHDMCO.Kill();
			NPCHHNHDMCO = null;
			PGAAFLKDKPM = false;
		}
	}

	public void LLCFHNLCHIG(int DCMNFNCAPJN, int ONFIHEPMCAI)
	{
		MOOOCNHJEEH CS_0024_003C_003E8__locals6 = new MOOOCNHJEEH();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.toValue = ONFIHEPMCAI;
		if (PGAAFLKDKPM)
		{
			IJBBBNBGFFC();
			PGAAFLKDKPM = false;
		}
		formValue = DCMNFNCAPJN;
		toValue = CS_0024_003C_003E8__locals6.toValue;
		EFAOABPGIJN = GetComponent<Text>();
		if ((bool)EFAOABPGIJN)
		{
			NPCHHNHDMCO = EFAOABPGIJN.DOCounter(DCMNFNCAPJN, CS_0024_003C_003E8__locals6.toValue, duration).SetDelay(delay).SetAutoKill(autoKillOnCompletion: true)
				.OnComplete(() =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.EFAOABPGIJN.text = CS_0024_003C_003E8__locals6.toValue.ToString();
				});
			NPCHHNHDMCO.Play();
			PGAAFLKDKPM = true;
		}
		else
		{
			NPCHHNHDMCO = null;
		}
	}

	public UITextGroupUp()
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
}
