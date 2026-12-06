using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class HDOAMOOLFKC : KODADNOCELN
{
	[CompilerGenerated]
	private sealed class HLKOCBAPDEP
	{
		public int version;

		public HDOAMOOLFKC _003C_003E4__this;

		public KDLPIMMJOOH previousSnapshot;

		internal void DEFPJIDLNDC(int ret)
		{
			if (version != _003C_003E4__this.NHPNMBMLMHB)
			{
				return;
			}
			_003C_003E4__this.FLJDKMNLFCE = false;
			if (ret == -1000001 && LobbyHelper.CPNLJKGNMAK())
			{
				KDLPIMMJOOH kDLPIMMJOOH = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
				if (kDLPIMMJOOH == previousSnapshot || kDLPIMMJOOH.JICINJDPCJL == 0)
				{
					LoggerHelper.Error("[DarkovLoot] Cannot open editor without a refreshed selected season snapshot.");
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditESTrophiePanel);
				}
			}
		}

		public HLKOCBAPDEP()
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

	private bool FLJDKMNLFCE;

	private int NHPNMBMLMHB;

	public override void PJGMCHGLMAD()
	{
		HLKOCBAPDEP CS_0024_003C_003E8__locals8 = new HLKOCBAPDEP();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		if (!DBNPAAANAGL())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(805121));
		}
		else
		{
			if (FLJDKMNLFCE)
			{
				return;
			}
			CS_0024_003C_003E8__locals8.previousSnapshot = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
			if (CS_0024_003C_003E8__locals8.previousSnapshot.JICINJDPCJL != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditESTrophiePanel);
				return;
			}
			FLJDKMNLFCE = true;
			CS_0024_003C_003E8__locals8.version = ++NHPNMBMLMHB;
			if (!Singleton<ELCLECKEIGP>.Instance.PBPOJAJCHNC((int ret) =>
			{
				if (CS_0024_003C_003E8__locals8.version == CS_0024_003C_003E8__locals8._003C_003E4__this.NHPNMBMLMHB)
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.FLJDKMNLFCE = false;
					if (ret == -1000001 && LobbyHelper.CPNLJKGNMAK())
					{
						KDLPIMMJOOH kDLPIMMJOOH = Singleton<ELCLECKEIGP>.Instance.GNPDCFPAEPP;
						if (kDLPIMMJOOH == CS_0024_003C_003E8__locals8.previousSnapshot || kDLPIMMJOOH.JICINJDPCJL == 0)
						{
							LoggerHelper.Error("[DarkovLoot] Cannot open editor without a refreshed selected season snapshot.");
						}
						else
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditESTrophiePanel);
						}
					}
				}
			}))
			{
				FLJDKMNLFCE = false;
			}
		}
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		if (!KODADNOCELN.DDJOICBAOMO(636u))
		{
			return new List<JJMMCMGCCEC>();
		}
		LNMAFCEEAKK jGLDNCBICLO = ((Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/Lobby/DarkovLoot") > 0) ? LNMAFCEEAKK.NormalRedPoint : LNMAFCEEAKK.None);
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 636u, null, jGLDNCBICLO)
		};
	}

	private static bool DBNPAAANAGL()
	{
		LKPKEOCIFAI.EOKMMELMKFM.ForcePreLoadAll();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (NBKJEELCDOO item in LKPKEOCIFAI.EOKMMELMKFM.GetList())
		{
			if (num >= item.ACFFDNHHDGH)
			{
				return true;
			}
		}
		return false;
	}

	public override void OONPKLNIDAK()
	{
		NHPNMBMLMHB++;
		FLJDKMNLFCE = false;
		base.OONPKLNIDAK();
	}

	public HDOAMOOLFKC()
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
}
