using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public class KNEPIGBKJCF
{
	[Serializable]
	public class JoystickEvent : UnityEvent<Vector2>
	{
		public JoystickEvent()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}
	}

	public JoystickEvent BDKNOKGCHKB = new JoystickEvent();

	public JoystickEvent JCFOHGPFPIK = new JoystickEvent();

	public JoystickEvent NLKENMHHMMI = new JoystickEvent();

	[CompilerGenerated]
	private bool OFMCGKJLHJF__BackingField = true;

	private bool IMCFMEGMIAH;

	private bool CGNAAJKJDHD;

	private bool HGFKHDNNPFA;

	private bool LALMOALHAJM;

	private int JCPPOOJMECB;

	private int CEMNAIINLCF;

	private int FBOBEOBBBLN;

	private int BMDHHNGPNDG;

	private Vector2 NNPJDFNAOIN;

	private Vector2 BLJCPPEAHFH;

	public bool JEKKLONAJKK
	{
		[CompilerGenerated]
		get
		{
			return OFMCGKJLHJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OFMCGKJLHJF__BackingField = value;
		}
	}

	public Vector2 NLNIOFKGBOH
	{
		get
		{
			if (!JEKKLONAJKK)
			{
				return Vector2.zero;
			}
			return NNPJDFNAOIN;
		}
	}

	public void DNHLMFOACCO()
	{
		LALMOALHAJM = false;
	}

	public void DOOABEABNIE()
	{
		if (!CGNAAJKJDHD)
		{
			CGNAAJKJDHD = true;
			JCPPOOJMECB = 1;
		}
	}

	public void KOEODCJFJFN()
	{
		if (!LALMOALHAJM)
		{
			LALMOALHAJM = true;
			CEMNAIINLCF = -1;
		}
	}

	public void KEDKDBNFCJF()
	{
		if (!HGFKHDNNPFA)
		{
			HGFKHDNNPFA = true;
			CEMNAIINLCF = 1;
		}
	}

	public void KBIEPEIGKDF()
	{
		int num = JPGLDAIJGCO(IMCFMEGMIAH, CGNAAJKJDHD, JCPPOOJMECB);
		int num2 = JPGLDAIJGCO(LALMOALHAJM, HGFKHDNNPFA, CEMNAIINLCF);
		if (num != FBOBEOBBBLN || num2 != BMDHHNGPNDG)
		{
			FBOBEOBBBLN = num;
			BMDHHNGPNDG = num2;
			if (num == 0 && num2 == 0)
			{
				BLJCPPEAHFH = Vector2.zero;
				NNPJDFNAOIN = Vector2.zero;
				NLKENMHHMMI.Invoke(Vector2.zero);
				return;
			}
			BLJCPPEAHFH = new Vector2(num, num2).normalized;
			if (NNPJDFNAOIN == Vector2.zero || OBBEBPICOBA.KEOODDDBIGI <= 0f || Vector2.Angle(NNPJDFNAOIN, BLJCPPEAHFH) >= OBBEBPICOBA.CPFIHDGOLOG)
			{
				NNPJDFNAOIN = BLJCPPEAHFH;
				BDKNOKGCHKB.Invoke(NLNIOFKGBOH);
				return;
			}
		}
		if (!(BLJCPPEAHFH == Vector2.zero) && !(NNPJDFNAOIN == BLJCPPEAHFH))
		{
			float num3 = OBBEBPICOBA.KEOODDDBIGI * Time.deltaTime;
			float f = Vector2.SignedAngle(NNPJDFNAOIN, BLJCPPEAHFH);
			if (num3 <= 0f || Mathf.Abs(f) <= num3)
			{
				NNPJDFNAOIN = BLJCPPEAHFH;
			}
			else
			{
				float f2 = Mathf.Sign(f) * num3 * ((float)Math.PI / 180f);
				float num4 = Mathf.Cos(f2);
				float num5 = Mathf.Sin(f2);
				NNPJDFNAOIN = new Vector2(NNPJDFNAOIN.x * num4 - NNPJDFNAOIN.y * num5, NNPJDFNAOIN.x * num5 + NNPJDFNAOIN.y * num4);
			}
			BDKNOKGCHKB.Invoke(NLNIOFKGBOH);
		}
	}

	private static int JPGLDAIJGCO(bool GKLEAFAJHBA, bool PJABBCFKPIC, int PNEDJKKAINH)
	{
		if (GKLEAFAJHBA & PJABBCFKPIC)
		{
			return PNEDJKKAINH;
		}
		if (GKLEAFAJHBA)
		{
			return -1;
		}
		if (PJABBCFKPIC)
		{
			return 1;
		}
		return 0;
	}

	public void IDLMGMIAKJP()
	{
		if (!IMCFMEGMIAH)
		{
			IMCFMEGMIAH = true;
			JCPPOOJMECB = -1;
		}
	}

	public void GGMBBFPLMHH()
	{
		IMCFMEGMIAH = false;
		CGNAAJKJDHD = false;
		HGFKHDNNPFA = false;
		LALMOALHAJM = false;
		JCPPOOJMECB = 0;
		CEMNAIINLCF = 0;
		FBOBEOBBBLN = 0;
		BMDHHNGPNDG = 0;
		NNPJDFNAOIN = Vector2.zero;
		BLJCPPEAHFH = Vector2.zero;
	}

	public void BGEOHDGJPOC()
	{
		BDKNOKGCHKB.RemoveAllListeners();
		NLKENMHHMMI.RemoveAllListeners();
		JCFOHGPFPIK.RemoveAllListeners();
	}

	public void CPNGHMDJHKJ()
	{
		IMCFMEGMIAH = false;
	}

	public KNEPIGBKJCF(UnityAction<Vector2> GIINMGPHJHD, UnityAction<Vector2> GPHEPPFMBNF, UnityAction<Vector2> AAFICHJBFAP)
	{
		BDKNOKGCHKB.AddListener(GPHEPPFMBNF);
		NLKENMHHMMI.AddListener(AAFICHJBFAP);
		JCFOHGPFPIK.AddListener(GIINMGPHJHD);
	}

	public void JHPBPHNNDNB(bool NMBFAHLNFFF)
	{
		JEKKLONAJKK = NMBFAHLNFFF;
	}

	public void ANFIODAKOIF()
	{
		CGNAAJKJDHD = false;
	}

	public void PJAGEKMKLFI()
	{
		HGFKHDNNPFA = false;
	}
}
