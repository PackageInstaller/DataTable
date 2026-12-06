using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public sealed class GFFFJFAAPML : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class IPFGALIHBGC
	{
		public uint GICFPAGICGE;

		public uint BAHBPMFMOFJ;

		public AHLHMLDPFNL MACMMMPMLHK;

		public Action<AHLHMLDPFNL> HOLNGGADBOO;

		public IPFGALIHBGC()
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

	private readonly IPFGALIHBGC IHFFLIADFLE;

	private KPEELAEAPEE CPFMCLAGOKB;

	private HLIKEDGONHF MKEBDNFIBFA;

	private FAIALDOJJHK AJEIKDPGGEK;

	private ScrollListChild LBEFFOBOMGM;

	private Button IEGMGMJKFGO;

	private float HCCPIPBNMOB;

	private bool DIBKKHLOIFC;

	private ulong MEGHPIFAAKK;

	private void PNBKEKBEALL()
	{
		if (DIBKKHLOIFC)
		{
			return;
		}
		if (!ENIPMMPFDJE())
		{
			PDOCNHDPILG.DLPJCGHFIBL("关卡信息已更新，请重新选择出生点");
			FLKHFKCODLD();
			return;
		}
		List<GAOOFLGBMEG> list = JJGEFJPCBGF.DIIELFEDCEA(IHFFLIADFLE.GICFPAGICGE, IHFFLIADFLE.BAHBPMFMOFJ);
		if (!MKEBDNFIBFA.PEALKIJKMAH(list, out var LFINFBDFFJP))
		{
			AJEIKDPGGEK.OOBMAFNFHCM(list);
			PDOCNHDPILG.DLPJCGHFIBL("出生点不可用或传送道具不足，请重新选择");
		}
		else
		{
			DIBKKHLOIFC = true;
			IHFFLIADFLE.HOLNGGADBOO?.Invoke(LFINFBDFFJP);
			OBBAHOMKLNP();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (DIBKKHLOIFC || AJEIKDPGGEK == null)
		{
			return;
		}
		AJEIKDPGGEK.EFEJEEBLILJ();
		if (!AJEIKDPGGEK.KABEBCLAION && !(Time.unscaledTime < HCCPIPBNMOB))
		{
			HCCPIPBNMOB = Time.unscaledTime + 1f;
			if (!ENIPMMPFDJE())
			{
				FLKHFKCODLD();
				return;
			}
			CPFMCLAGOKB.OOBMAFNFHCM();
			AJEIKDPGGEK.OOBMAFNFHCM(JJGEFJPCBGF.DIIELFEDCEA(IHFFLIADFLE.GICFPAGICGE, IHFFLIADFLE.BAHBPMFMOFJ));
		}
	}

	private bool ENIPMMPFDJE()
	{
		if (MEGHPIFAAKK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			return IHFFLIADFLE.BAHBPMFMOFJ == Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
		}
		return false;
	}

	public GFFFJFAAPML(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO OHEOCFNELMO, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, OHEOCFNELMO, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IHFFLIADFLE = BLBAOLKJKLI.CEGOMBCLFEM as IPFGALIHBGC;
	}

	private void FLKHFKCODLD()
	{
		if (!DIBKKHLOIFC)
		{
			DIBKKHLOIFC = true;
			OBBAHOMKLNP();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (IHFFLIADFLE == null || IHFFLIADFLE.GICFPAGICGE == 0)
		{
			throw new ArgumentException("局外地图缺少关卡参数");
		}
		NCLOFAMEKDM nCLOFAMEKDM = new NCLOFAMEKDM(MLLNNPOCEDM.transform);
		IEGMGMJKFGO = nCLOFAMEKDM.KOEODCJFJFN;
		IEGMGMJKFGO.onClick.AddListener(FLKHFKCODLD);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, FLKHFKCODLD);
		LBEFFOBOMGM = nCLOFAMEKDM.MNNKBJFLKEN;
		LBEFFOBOMGM.PNIJEOPHBEE();
		MEGHPIFAAKK = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		MKEBDNFIBFA = new HLIKEDGONHF(IHFFLIADFLE.MACMMMPMLHK, new IMGKOCPBGNF(MEGHPIFAAKK));
		CPFMCLAGOKB = new KPEELAEAPEE(IHFFLIADFLE.GICFPAGICGE, IHFFLIADFLE.BAHBPMFMOFJ);
		AJEIKDPGGEK = new FAIALDOJJHK(LBEFFOBOMGM.JBJILGPFMHJ(), CPFMCLAGOKB.AOKHNOKFMIC, MKEBDNFIBFA, PNBKEKBEALL);
		AJEIKDPGGEK.OOBMAFNFHCM(JJGEFJPCBGF.DIIELFEDCEA(IHFFLIADFLE.GICFPAGICGE, IHFFLIADFLE.BAHBPMFMOFJ), KAMOOMIPGHD: true);
		HCCPIPBNMOB = Time.unscaledTime + 1f;
		FLHJBPEPDLF.Clear();
		DKBEAICPIBB(MLLNNPOCEDM.transform);
		foreach (Animator item in FLHJBPEPDLF)
		{
			if (item != null)
			{
				item.enabled = false;
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (AJEIKDPGGEK != null && !DIBKKHLOIFC)
		{
			AJEIKDPGGEK.DHPOEPHCIEC();
		}
	}

	protected override void FALCDMCOLAO()
	{
		DIBKKHLOIFC = true;
		if (IEGMGMJKFGO != null)
		{
			IEGMGMJKFGO.onClick.RemoveListener(FLKHFKCODLD);
		}
		AJEIKDPGGEK?.Dispose();
		AJEIKDPGGEK = null;
		CPFMCLAGOKB?.Dispose();
		CPFMCLAGOKB = null;
		LBEFFOBOMGM?.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}
}
