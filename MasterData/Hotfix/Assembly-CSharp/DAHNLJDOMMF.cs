using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class DAHNLJDOMMF
{
	[CompilerGenerated]
	private sealed class AMJDDPINFAL
	{
		public DAHNLJDOMMF _003C_003E4__this;

		public int index;

		public AMJDDPINFAL()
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

		internal void NPLHPONLPIK()
		{
			_003C_003E4__this.GEPGBNGGAIL(index);
		}
	}

	private int NPIKBOHEJED;

	private int OGHBDGPNPJM;

	private OCGEOHHNMEE DDIIEGKAFLO;

	private JBCOIKLKMMC LHNOEHMLIPE;

	private bool DFJBJJAJCDH;

	private LHAAEBOPGNA BLOJDHFANHI;

	public bool LMJOHLCNKHD => DFJBJJAJCDH;

	public DAHNLJDOMMF()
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

	public void FALIBFHCJBE()
	{
		if (DFJBJJAJCDH)
		{
			AELCNNFIJBJ();
		}
		NPIKBOHEJED = 0;
		Singleton<MessageSystemEx>.Instance.AddListener(HEODNAMEOGK.OnGuildWarExploreWaitInput, HBBHFANNEJO);
	}

	public void LPGHBBNLIFA()
	{
		BLOJDHFANHI = new LHAAEBOPGNA();
		DDIIEGKAFLO = LKPKEOCIFAI.BPECCBFLGPI.GetDataById(1L);
		OGHBDGPNPJM = DDIIEGKAFLO.BJHIGAPDGBP.Count;
	}

	public void AELCNNFIJBJ()
	{
		if (DFJBJJAJCDH)
		{
			LHNOEHMLIPE.OFCHJEBIIKP();
			BLOJDHFANHI.GIIEGPAAPGD(LHNOEHMLIPE);
		}
		IGBBLDOGJEL();
	}

	private void IGBBLDOGJEL()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuideBaseDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
		DFJBJJAJCDH = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(HEODNAMEOGK.OnGuildWarExploreWaitInput, HBBHFANNEJO);
	}

	private void GEPGBNGGAIL(int JFDBEBMJNEE)
	{
		AMJDDPINFAL CS_0024_003C_003E8__locals6 = new AMJDDPINFAL();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals6.index >= OGHBDGPNPJM)
		{
			return;
		}
		DFJBJJAJCDH = true;
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIGuideBaseDialog, KOOODOBOGBA.OFPKOLFGBEM.Tutorial))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuideBaseDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Tutorial, null, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.GEPGBNGGAIL(CS_0024_003C_003E8__locals6.index);
			});
			return;
		}
		try
		{
			PAFBAFAIPLO dataById = LKPKEOCIFAI.DDFMOEELKAE.GetDataById(DDIIEGKAFLO.BJHIGAPDGBP[CS_0024_003C_003E8__locals6.index]);
			LHNOEHMLIPE = BLOJDHFANHI.KOBAFKGJBGG(dataById);
			LHNOEHMLIPE.DGFCIHCNDKP(KKFDBJAJIDL);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[GuildWar Tutorial]Exception: " + ex.ToString());
			KKFDBJAJIDL(DMABCFMOFHP: false);
		}
	}

	private void HBBHFANNEJO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!DFJBJJAJCDH)
		{
			GEPGBNGGAIL(NPIKBOHEJED);
		}
	}

	private void KKFDBJAJIDL(bool DMABCFMOFHP)
	{
		BLOJDHFANHI.GIIEGPAAPGD(LHNOEHMLIPE);
		if (!DMABCFMOFHP)
		{
			IGBBLDOGJEL();
			return;
		}
		NPIKBOHEJED++;
		if (NPIKBOHEJED < OGHBDGPNPJM)
		{
			GEPGBNGGAIL(NPIKBOHEJED);
		}
		else
		{
			IGBBLDOGJEL();
		}
	}
}
