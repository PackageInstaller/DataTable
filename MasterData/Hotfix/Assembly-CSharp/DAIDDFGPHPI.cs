using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class DAIDDFGPHPI : KODADNOCELN
{
	[CompilerGenerated]
	private sealed class DDBFFDNPPMC
	{
		public NGNCPDILFCJ.EINLFGEEMHA uiParam;

		internal void NPJLNOHPBOA(int o)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPlotSelectPanel, uiParam);
		}

		public DDBFFDNPPMC()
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

	public const string OFNEFMAPIEN = "LobbyDual";

	private bool CACHFNCNFMC;

	private JJMMCMGCCEC FPBHAAALJBL;

	public override bool DDJOICBAOMO()
	{
		if (BMJJNJKOHMM.DFHBADPIPPG(JNDFOMBONDE).Count <= 0)
		{
			return false;
		}
		return base.DDJOICBAOMO();
	}

	public override void BLPDIPMOJAA()
	{
		base.BLPDIPMOJAA();
		CACHFNCNFMC = false;
	}

	public override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		FPBHAAALJBL = new JJMMCMGCCEC(this, () =>
		{
			DDBFFDNPPMC CS_0024_003C_003E8__locals2 = new DDBFFDNPPMC();
			if (!CACHFNCNFMC)
			{
				CS_0024_003C_003E8__locals2.uiParam = new NGNCPDILFCJ.EINLFGEEMHA
				{
					BJEDINIKPNH = this,
					OMPKIALFHKL = 0u
				};
				CACHFNCNFMC = true;
				INDNGCLJBCG.IFOOJHGDAKD();
				Singleton<BMJJNJKOHMM>.Instance.KFIABAFBAFE((int o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPlotSelectPanel, CS_0024_003C_003E8__locals2.uiParam);
				});
			}
		}, 601u);
	}

	[CompilerGenerated]
	private void DLNICKJJENL()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	public DAIDDFGPHPI()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void GNIIKKMCIKC()
	{
		DDBFFDNPPMC CS_0024_003C_003E8__locals2 = new DDBFFDNPPMC();
		if (!CACHFNCNFMC)
		{
			CS_0024_003C_003E8__locals2.uiParam = new NGNCPDILFCJ.EINLFGEEMHA
			{
				BJEDINIKPNH = this,
				OMPKIALFHKL = 0u
			};
			CACHFNCNFMC = true;
			INDNGCLJBCG.IFOOJHGDAKD();
			Singleton<BMJJNJKOHMM>.Instance.KFIABAFBAFE((int o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPlotSelectPanel, CS_0024_003C_003E8__locals2.uiParam);
			});
		}
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		if (BMJJNJKOHMM.DFHBADPIPPG(JNDFOMBONDE).Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (list.IndexOf(908u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 908u)
			};
		}
		return new List<JJMMCMGCCEC> { FPBHAAALJBL };
	}
}
