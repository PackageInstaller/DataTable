using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class UIAutoRoll : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JELFHHIIPBE
	{
		public RectTransform rollItem;

		public UIAutoRoll _003C_003E4__this;

		internal void CPKOPGINJOA(object o)
		{
			if (!(rollItem == null))
			{
				float x = rollItem.sizeDelta.x;
				if (x > 0f)
				{
					float duration = x / _003C_003E4__this.speed;
					_003C_003E4__this.NPCHHNHDMCO = rollItem.DOAnchorPosX(0f - x, duration).SetEase(Ease.Linear).SetAutoKill(autoKillOnCompletion: true);
				}
			}
		}

		public JELFHHIIPBE()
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

	public float speed;

	public float delayTime;

	private Tween NPCHHNHDMCO;

	private AJKNCHEJGEA EJGCOLHEKKL;

	public void OnDisable()
	{
		if (NPCHHNHDMCO != null)
		{
			NPCHHNHDMCO.Kill();
		}
		if (EJGCOLHEKKL != null)
		{
			EJGCOLHEKKL.OFCHJEBIIKP();
			EJGCOLHEKKL = null;
		}
		(transform as RectTransform).anchoredPosition = Vector2.zero;
	}

	public UIAutoRoll()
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

	public void OBCBGFBEIOB()
	{
		JELFHHIIPBE CS_0024_003C_003E8__locals8 = new JELFHHIIPBE();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.rollItem = transform as RectTransform;
		CS_0024_003C_003E8__locals8.rollItem.anchoredPosition = Vector2.zero;
		EJGCOLHEKKL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(delayTime, (object o) =>
		{
			if (!(CS_0024_003C_003E8__locals8.rollItem == null))
			{
				float x = CS_0024_003C_003E8__locals8.rollItem.sizeDelta.x;
				if (x > 0f)
				{
					float duration = x / CS_0024_003C_003E8__locals8._003C_003E4__this.speed;
					CS_0024_003C_003E8__locals8._003C_003E4__this.NPCHHNHDMCO = CS_0024_003C_003E8__locals8.rollItem.DOAnchorPosX(0f - x, duration).SetEase(Ease.Linear).SetAutoKill(autoKillOnCompletion: true);
				}
			}
		});
	}

	public void FBDEAFJOHGE()
	{
		if (NPCHHNHDMCO != null)
		{
			NPCHHNHDMCO.Kill();
		}
		if (EJGCOLHEKKL != null)
		{
			EJGCOLHEKKL.OFCHJEBIIKP();
			EJGCOLHEKKL = null;
		}
		OBCBGFBEIOB();
	}
}
