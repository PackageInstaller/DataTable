using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CIKPGOIOPMA : JIIDFEPFEID
{
	[CompilerGenerated]
	private sealed class LKHOIOJNKNK
	{
		public CIKPGOIOPMA _003C_003E4__this;

		public OKFDNLAHEJO changePerform;

		public OKFDNLAHEJO removePerform;

		public LKHOIOJNKNK()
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

		internal void IHDCGMPLHOI(int allBulletNum, int bulletIndex)
		{
			_003C_003E4__this.IDFJCEJAIJD(changePerform, removePerform, allBulletNum, bulletIndex);
		}

		internal void JNDPLILEDNK(object data)
		{
			ICGIBJMKKJL.HCACLDKOOCC("错误 ：_shotCallBackTimer frame{0}", Time.frameCount);
			_003C_003E4__this.IDFJCEJAIJD(changePerform, removePerform);
			_003C_003E4__this.HPEIKBOCHAI.MFNJDMDKFLP?.MCMNCLPAAAJ.OJJNDBPJCFB(null);
		}
	}

	private AJKNCHEJGEA APKANMDOLDO;

	private List<BDMBBEEBBJP> AMKEIJDJJBB = new List<BDMBBEEBBJP>();

	protected override void MHEEICBDOEE()
	{
		PLPFJHHHODC.HDKLOGKOANF(HPEIKBOCHAI.CJFMKBOELMI);
		BDMBBEEBBJP bDMBBEEBBJP = HPEIKBOCHAI.MFNJDMDKFLP;
		BDMBBEEBBJP bDMBBEEBBJP2 = HPEIKBOCHAI.CJFMKBOELMI;
		if (bDMBBEEBBJP.KFBECIBMOEF != null)
		{
			bDMBBEEBBJP.KFBECIBMOEF.GBNOEHEOHOI = false;
		}
		if (bDMBBEEBBJP2.KFBECIBMOEF != null)
		{
			bDMBBEEBBJP2.KFBECIBMOEF.GBNOEHEOHOI = false;
		}
		foreach (BDMBBEEBBJP item in AMKEIJDJJBB)
		{
			PLPFJHHHODC.HDKLOGKOANF(item);
		}
	}

	protected override void BAGIIONBDNB(Queue<OKFDNLAHEJO> HKAOAFCKCIP)
	{
		LKHOIOJNKNK CS_0024_003C_003E8__locals13 = new LKHOIOJNKNK();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (HKAOAFCKCIP.Count <= 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals13.changePerform = HKAOAFCKCIP.Peek();
		if (CS_0024_003C_003E8__locals13.changePerform is AIAHGAOHOON)
		{
			HKAOAFCKCIP.Dequeue();
		}
		CS_0024_003C_003E8__locals13.removePerform = null;
		if (HKAOAFCKCIP.Count > 0 && HKAOAFCKCIP.Peek() is DPIFPDOEDEP)
		{
			CS_0024_003C_003E8__locals13.removePerform = HKAOAFCKCIP.Dequeue();
			foreach (BDMBBEEBBJP item in CS_0024_003C_003E8__locals13.removePerform.DPAMBCHCEKO())
			{
				if (item.EOOGFICNNAN == CCPAMCMKACC.Monster)
				{
					item.NCFAPAOJKLP = true;
				}
			}
		}
		HPEIKBOCHAI.MFNJDMDKFLP?.GPOLBJDHLIF.AFFJFIKMNJI(HPEIKBOCHAI.AOGFJJLNIOD);
		APKANMDOLDO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(10f, (object data) =>
		{
			ICGIBJMKKJL.HCACLDKOOCC("错误 ：_shotCallBackTimer frame{0}", Time.frameCount);
			CS_0024_003C_003E8__locals13._003C_003E4__this.IDFJCEJAIJD(CS_0024_003C_003E8__locals13.changePerform, CS_0024_003C_003E8__locals13.removePerform);
			CS_0024_003C_003E8__locals13._003C_003E4__this.HPEIKBOCHAI.MFNJDMDKFLP?.MCMNCLPAAAJ.OJJNDBPJCFB(null);
		});
		HPEIKBOCHAI.MFNJDMDKFLP?.MCMNCLPAAAJ.OJJNDBPJCFB((int allBulletNum, int bulletIndex) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.IDFJCEJAIJD(CS_0024_003C_003E8__locals13.changePerform, CS_0024_003C_003E8__locals13.removePerform, allBulletNum, bulletIndex);
		});
	}

	private void IDFJCEJAIJD(OKFDNLAHEJO HOLMDKKCBMJ, OKFDNLAHEJO GEGGHLEJGMK, int HGLFKDOLOIE = 1, int IABNFFCPJNA = 1)
	{
		if (IABNFFCPJNA == 1 && HOLMDKKCBMJ is AIAHGAOHOON aIAHGAOHOON)
		{
			if (aIAHGAOHOON.BFNMHCFDELN == IGGNGIGKCGC.Wait)
			{
				aIAHGAOHOON.BCAPDAOGDPO();
			}
			AMKEIJDJJBB.Clear();
			AMKEIJDJJBB.AddRange(aIAHGAOHOON.DPAMBCHCEKO());
			foreach (BDMBBEEBBJP item in aIAHGAOHOON.DPAMBCHCEKO())
			{
				PLPFJHHHODC.NGKDOHBKJGJ(HPEIKBOCHAI, item);
			}
		}
		if (IABNFFCPJNA != HGLFKDOLOIE)
		{
			return;
		}
		HPEIKBOCHAI.MFNJDMDKFLP?.GPOLBJDHLIF.KKNCELNHENH(HPEIKBOCHAI.AOGFJJLNIOD);
		if (GEGGHLEJGMK is DPIFPDOEDEP dPIFPDOEDEP)
		{
			foreach (BDMBBEEBBJP item2 in dPIFPDOEDEP.DPAMBCHCEKO())
			{
				PLPFJHHHODC.JLHIHPCCPAD(item2);
			}
			try
			{
				dPIFPDOEDEP.BCAPDAOGDPO();
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
		APKANMDOLDO?.CMDIPCEEPHO();
		Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(APKANMDOLDO);
		HPEIKBOCHAI.MFNJDMDKFLP?.GPOLBJDHLIF.GAAOABOKAPM();
	}
}
