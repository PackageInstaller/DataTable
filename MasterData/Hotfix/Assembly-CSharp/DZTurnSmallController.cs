using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class DZTurnSmallController : MonoBehaviour
{
	public Animator m_Animtor;

	public AJKNCHEJGEA m_Timer;

	private bool KDBKFDLHFCH;

	private float CPEDCOJECMA;

	private float DEFLMMOGHLJ = 3f;

	public bool AJFOPBEKJPA => KDBKFDLHFCH;

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(34u, PPLPIGFMLJO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(67u, KFPDABCPJAD);
		m_Timer?.OFCHJEBIIKP();
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(34u, PPLPIGFMLJO);
		Singleton<MessageSystemEx>.Instance.AddListener(67u, KFPDABCPJAD);
	}

	[CompilerGenerated]
	private void BNKKELLLOCM(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	public void PPLPIGFMLJO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA)
		{
			return;
		}
		StageSide stageSide = (StageSide)IHIJNGMLPPK.PGLIFEADPLM;
		KDBKFDLHFCH = true;
		CPEDCOJECMA = Time.realtimeSinceStartup;
		gameObject.transform.SetAsLastSibling();
		gameObject.SetActive(value: true);
		int num = 1;
		num = ((stageSide == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? 1 : 0);
		m_Animtor.SetInteger("Color", num);
		m_Timer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		});
	}

	private unsafe void KFPDABCPJAD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}
}
