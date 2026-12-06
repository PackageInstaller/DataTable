using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POHCPEBFHDJ
{
	[CompilerGenerated]
	private sealed class JDFPJBJJKAI
	{
		public POHCPEBFHDJ _003C_003E4__this;

		public bool show;

		public JDFPJBJJKAI()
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

		internal void KAPHKJCBIBL(object obj)
		{
			if (_003C_003E4__this.IIOABMACGMK != null)
			{
				_003C_003E4__this.IIOABMACGMK.gameObject.JMHGAPHAOEO(show);
			}
		}
	}

	private AJKNCHEJGEA JBKOIADHPOB;

	private Animator IOLNINABNNA;

	private AJKNCHEJGEA ILFMCHAJLOJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJNDPJNIHMP;

	[CompilerGenerated]
	private void DPLHIDFKFHA(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 125;
		/*Error near IL_0004: Unknown opcode: 0xAF*/;
	}

	public void LLGBNPIKDCH(string NMDJADKCDGH, float GNBIJIFPGOH = 5f)
	{
		FJNDPJNIHMP.text = NMDJADKCDGH;
		JBKOIADHPOB?.OFCHJEBIIKP();
		JBKOIADHPOB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GNBIJIFPGOH, (object BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 125;
			/*Error near IL_0004: Unknown opcode: 0xAF*/;
		});
	}

	[CompilerGenerated]
	private void JBLIANGNLIM(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 125;
		/*Error near IL_0004: Unknown opcode: 0xAF*/;
	}

	public POHCPEBFHDJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IOLNINABNNA = IIOABMACGMK.GetComponent<Animator>();
	}

	public void MHEEICBDOEE()
	{
		if (null != IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FJNDPJNIHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Des");
	}

	public void PKBKGFGNFBL(string NMDJADKCDGH, float GNBIJIFPGOH = 5f, params string[] HNJDLCLJMPB)
	{
		string text = LobbyHelper.OILHEGHJIFA((int)uint.Parse(NMDJADKCDGH));
		if (HNJDLCLJMPB.Length != 0)
		{
			text = string.Format(text, HNJDLCLJMPB);
		}
		FJNDPJNIHMP.text = text;
		JBKOIADHPOB?.OFCHJEBIIKP();
		JBKOIADHPOB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GNBIJIFPGOH, (object BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 125;
			/*Error near IL_0004: Unknown opcode: 0xAF*/;
		});
		ILFMCHAJLOJ?.OFCHJEBIIKP();
		ILFMCHAJLOJ = null;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		JDFPJBJJKAI CS_0024_003C_003E8__locals8 = new JDFPJBJJKAI();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.show = IDJOLHPECMD;
		if (!CS_0024_003C_003E8__locals8.show)
		{
			if (IOLNINABNNA != null)
			{
				IOLNINABNNA.SetTrigger("FadeOut");
				ILFMCHAJLOJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object obj) =>
				{
					if (CS_0024_003C_003E8__locals8._003C_003E4__this.IIOABMACGMK != null)
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.IIOABMACGMK.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals8.show);
					}
				});
			}
			else
			{
				ILFMCHAJLOJ?.OFCHJEBIIKP();
				ILFMCHAJLOJ = null;
				if (IIOABMACGMK != null)
				{
					IIOABMACGMK.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals8.show);
				}
			}
		}
		else
		{
			ILFMCHAJLOJ?.OFCHJEBIIKP();
			ILFMCHAJLOJ = null;
			if (IIOABMACGMK != null)
			{
				IIOABMACGMK.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals8.show);
			}
		}
	}
}
