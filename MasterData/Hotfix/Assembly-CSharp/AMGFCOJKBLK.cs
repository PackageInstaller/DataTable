using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class AMGFCOJKBLK
{
	[CompilerGenerated]
	private sealed class GHKMPKFIJGA
	{
		public Action onDone;

		internal void FFCJINMILAP(int _)
		{
			onDone?.Invoke();
		}

		public GHKMPKFIJGA()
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

	private List<uint> HMEKFPLGLEH = new List<uint>();

	private uint IKMDFOOPGAK;

	private uint FGEDHDNBODL;

	private bool FNAHOPEPOPF;

	private EJEJCEJHBFF KKKGMLPNJPP = new EJEJCEJHBFF();

	private LICEBHBMGND PHCODAGHAGI;

	private Action NBMEINEPCOJ;

	private Action<uint> MPOFGDLDJOO;

	[CompilerGenerated]
	private bool JAGFMONINCN__BackingField;

	public bool PKDGPAJBEAC
	{
		[CompilerGenerated]
		get
		{
			return JAGFMONINCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAGFMONINCN__BackingField = value;
		}
	}

	public uint OOFIIEMNJEE => IKMDFOOPGAK;

	public uint AIBPKPMGBCD => FGEDHDNBODL;

	private void GBJDHONEIOG()
	{
		LoggerHelper.Info($"[LobbyTutorial][Group] 组完成 group={IKMDFOOPGAK}");
		PHCODAGHAGI?.NIJCKENBIHJ();
		PHCODAGHAGI = null;
		HMEKFPLGLEH.Clear();
		IKMDFOOPGAK = 0u;
		FGEDHDNBODL = 0u;
		FNAHOPEPOPF = false;
		PKDGPAJBEAC = false;
		NBMEINEPCOJ?.Invoke();
	}

	private void FLECONOPJJM()
	{
		if (LKPKEOCIFAI.DKELLAFCEJP.GetDataById(FGEDHDNBODL, ignoreEmpty: true) == null)
		{
			LoggerHelper.Error($"[LobbyTutorial][Page] 找不到页配置 page={FGEDHDNBODL}");
			GBJDHONEIOG();
		}
		else
		{
			LoggerHelper.Info($"[LobbyTutorial][Page] 开始页 group={IKMDFOOPGAK}, page={FGEDHDNBODL}");
			KKKGMLPNJPP.DGFCIHCNDKP(FGEDHDNBODL, PHCODAGHAGI, AMBAJIFLNCL, HKKFOMPEMDD);
		}
	}

	public void GCOIBHGFMOC()
	{
		PHCODAGHAGI?.NIJCKENBIHJ();
		PHCODAGHAGI = null;
		KKKGMLPNJPP.GCOIBHGFMOC();
		HMEKFPLGLEH.Clear();
		IKMDFOOPGAK = 0u;
		FGEDHDNBODL = 0u;
		PKDGPAJBEAC = false;
		NBMEINEPCOJ = null;
		MPOFGDLDJOO = null;
	}

	private void AMBAJIFLNCL(bool DMABCFMOFHP)
	{
		if (!DMABCFMOFHP)
		{
			LoggerHelper.Error($"[LobbyTutorial][Page] 页执行失败 group={IKMDFOOPGAK}, page={FGEDHDNBODL}, 跳过本组(不记录完成)");
			GBJDHONEIOG();
			return;
		}
		HNPDBOFHFHA dataById = LKPKEOCIFAI.DKELLAFCEJP.GetDataById(FGEDHDNBODL, ignoreEmpty: true);
		if (dataById == null)
		{
			GBJDHONEIOG();
			return;
		}
		if (dataById.JEILHDJCGGP == 1)
		{
			HKKFOMPEMDD();
		}
		LGEALCFLCOL(PFOEACIOPHK);
	}

	private void PFOEACIOPHK()
	{
		HNPDBOFHFHA dataById = LKPKEOCIFAI.DKELLAFCEJP.GetDataById(FGEDHDNBODL, ignoreEmpty: true);
		if (dataById != null && dataById.PAILNEKCDKO != 0)
		{
			LoggerHelper.Info($"[LobbyTutorial][Page] 推进下一页 page={FGEDHDNBODL}→{dataById.PAILNEKCDKO}");
			FGEDHDNBODL = dataById.PAILNEKCDKO;
			FLECONOPJJM();
		}
		else
		{
			HKKFOMPEMDD();
			GBJDHONEIOG();
		}
	}

	private void HKKFOMPEMDD()
	{
		if (!FNAHOPEPOPF)
		{
			FNAHOPEPOPF = true;
			LoggerHelper.Info($"[LobbyTutorial][Complete] 数据层标记完成 group={IKMDFOOPGAK}, page={FGEDHDNBODL}");
			MPOFGDLDJOO?.Invoke(IKMDFOOPGAK);
		}
	}

	public void GDAJBAKHCLG(IAAPFJDJJHG AMFKDBCCHIE, Action NBMEINEPCOJ, Action<uint> MPOFGDLDJOO = null)
	{
		this.NBMEINEPCOJ = NBMEINEPCOJ;
		this.MPOFGDLDJOO = MPOFGDLDJOO;
		FNAHOPEPOPF = false;
		PHCODAGHAGI = new LICEBHBMGND();
		IKMDFOOPGAK = AMFKDBCCHIE.IHCHOJFOAAJ;
		PKDGPAJBEAC = true;
		JDDLDOGENFE dataById = LKPKEOCIFAI.NLGEELMMLGP.GetDataById(AMFKDBCCHIE.IHCHOJFOAAJ);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyTutorial][Group] 组无可执行页 group={AMFKDBCCHIE.IHCHOJFOAAJ}");
			GBJDHONEIOG();
			return;
		}
		HMEKFPLGLEH.Clear();
		HMEKFPLGLEH.AddRange(dataById.BJHIGAPDGBP);
		LoggerHelper.Info($"[LobbyTutorial][Group] 开始组 group={AMFKDBCCHIE.IHCHOJFOAAJ}, 页数={HMEKFPLGLEH.Count}");
		FGEDHDNBODL = uint.MaxValue;
		for (int i = 0; i < HMEKFPLGLEH.Count; i++)
		{
			if (HMEKFPLGLEH.get_Item(i) < FGEDHDNBODL)
			{
				FGEDHDNBODL = HMEKFPLGLEH.get_Item(i);
			}
		}
		FLECONOPJJM();
	}

	private void LGEALCFLCOL(Action AFPDENFADAA)
	{
		GHKMPKFIJGA CS_0024_003C_003E8__locals3 = new GHKMPKFIJGA();
		CS_0024_003C_003E8__locals3.onDone = AFPDENFADAA;
		HNPDBOFHFHA dataById = LKPKEOCIFAI.DKELLAFCEJP.GetDataById(FGEDHDNBODL, ignoreEmpty: true);
		if (dataById != null && dataById.AGIAEBKPEIM != null && dataById.AGIAEBKPEIM.Count > 0 && !Singleton<BMBOLPLPHGK>.Instance.PDFNJAHLJND(FGEDHDNBODL))
		{
			LoggerHelper.Info($"[LobbyTutorial][Page] 发放页奖励 page={FGEDHDNBODL}");
			Singleton<BMBOLPLPHGK>.Instance.GIDJHHNGOFP(FGEDHDNBODL, (int _) =>
			{
				CS_0024_003C_003E8__locals3.onDone?.Invoke();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals3.onDone?.Invoke();
		}
	}
}
