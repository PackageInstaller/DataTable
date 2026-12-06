using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine.UI;

public class IJMKEAAFKMG
{
	[CompilerGenerated]
	private sealed class AGBLJMPGBAF
	{
		public Text text;

		public int startValue;

		public int endValue;

		public TweenCallback callback;

		public DOGetter<string> _003C_003E9__3;

		public DOSetter<string> _003C_003E9__4;

		internal void FODNMIDLGAH()
		{
			text.text = startValue.ToString();
		}

		internal string JHFLELCBAEB()
		{
			return text.text;
		}

		internal void MLPELEHHHAC(string x)
		{
			text.text = x;
		}

		internal void FHEJLLOFEGC()
		{
			text.text = endValue.ToString();
		}

		public AGBLJMPGBAF()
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

		internal void OFDKFHEHLHE()
		{
			callback?.Invoke();
		}
	}

	public IJMKEAAFKMG()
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

	public static Sequence MPOKJAPNIEC(Text EFAOABPGIJN, int ABLMEECPNBD, int GMOBBPEAJFL, float MKLGCENPBKL, TweenCallback JJKNCOLEFOO = null, float FIKGBNBAOAI = 0f)
	{
		AGBLJMPGBAF CS_0024_003C_003E8__locals21 = new AGBLJMPGBAF();
		CS_0024_003C_003E8__locals21.text = EFAOABPGIJN;
		CS_0024_003C_003E8__locals21.startValue = ABLMEECPNBD;
		CS_0024_003C_003E8__locals21.endValue = GMOBBPEAJFL;
		CS_0024_003C_003E8__locals21.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals21.startValue > CS_0024_003C_003E8__locals21.endValue)
		{
			int startValue = CS_0024_003C_003E8__locals21.endValue;
			int endValue = CS_0024_003C_003E8__locals21.startValue;
			CS_0024_003C_003E8__locals21.startValue = startValue;
			CS_0024_003C_003E8__locals21.endValue = endValue;
		}
		float duration = MKLGCENPBKL / (float)(CS_0024_003C_003E8__locals21.endValue - CS_0024_003C_003E8__locals21.startValue);
		Sequence sequence = DOTween.Sequence();
		sequence.AppendInterval(FIKGBNBAOAI);
		sequence.InsertCallback(FIKGBNBAOAI, () =>
		{
			CS_0024_003C_003E8__locals21.text.text = CS_0024_003C_003E8__locals21.startValue.ToString();
		});
		for (int num = CS_0024_003C_003E8__locals21.startValue; num <= CS_0024_003C_003E8__locals21.endValue; num++)
		{
			sequence.Append(DOTween.To(() => CS_0024_003C_003E8__locals21.text.text, (string x) =>
			{
				CS_0024_003C_003E8__locals21.text.text = x;
			}, num.ToString(), duration));
		}
		sequence.AppendCallback(() =>
		{
			CS_0024_003C_003E8__locals21.text.text = CS_0024_003C_003E8__locals21.endValue.ToString();
		});
		sequence.AppendCallback(() =>
		{
			CS_0024_003C_003E8__locals21.callback?.Invoke();
		});
		sequence.SetAutoKill(autoKillOnCompletion: true);
		return sequence;
	}
}
