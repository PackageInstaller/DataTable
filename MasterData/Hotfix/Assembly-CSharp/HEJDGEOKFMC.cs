using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class HEJDGEOKFMC : NNOCOMOKKFG, EBJHONHIIDB
{
	[CompilerGenerated]
	private GIACOCLLGNB BBAJPFOFICB__BackingField;

	public readonly global::GENBBHIBOKB<OKBKKKGMBLL> FPIOIHDBDNE = new global::GENBBHIBOKB<OKBKKKGMBLL>();

	[CompilerGenerated]
	private bool GOGALKDHDDO__BackingField;

	public GIACOCLLGNB HONHLOHHEBI
	{
		[CompilerGenerated]
		get
		{
			return BBAJPFOFICB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBAJPFOFICB__BackingField = value;
		}
	}

	public bool MLKLIBDEEHN
	{
		[CompilerGenerated]
		get
		{
			return GOGALKDHDDO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GOGALKDHDDO__BackingField = value;
		}
	}

	private void MEIBLHNDOOA(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		if (FPIOIHDBDNE.IJPBNGKKNBN(OKBKKKGMBLL.IsReconnectGame))
		{
			FPIOIHDBDNE.DDFFPKBKAHM(OKBKKKGMBLL.IsReconnectGame);
		}
	}

	public void DMACILDKJIL()
	{
		HONHLOHHEBI = GIACOCLLGNB.Normal;
		Singleton<MessageSystemEx>.Instance.AddListener(4011u, OHNFLMAIDNB);
		Singleton<MessageSystemEx>.Instance.AddListener(1010007u, MEIBLHNDOOA);
	}

	public void OJPJFGCBEHH(string GFNKLLBLKLK)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDzRebuildDebug))
		{
			LoggerHelper.Error(GFNKLLBLKLK);
		}
	}

	protected override void OONPKLNIDAK()
	{
	}

	public void GINALHJMHKE()
	{
		MLKLIBDEEHN = false;
	}

	public bool DPNKNGCHECH()
	{
		return HONHLOHHEBI == GIACOCLLGNB.Normal;
	}

	public override void FAGHHFMMNLH()
	{
	}

	public void AACIMPNIPAA()
	{
		if (HONHLOHHEBI == GIACOCLLGNB.Disconnect)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[新暗区重连诊断] 状态机:请求恢复连接 → DisconnectToNormal");
			}
			OJPJFGCBEHH($"切换 State Current = {HONHLOHHEBI} next = DisconnectToNormal");
			HONHLOHHEBI = GIACOCLLGNB.DisconnectToNormal;
		}
	}

	public void BIAFEHHDHEF()
	{
		FPIOIHDBDNE.HHMAJHLPDKB(OKBKKKGMBLL.InDarKovGame);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!FPIOIHDBDNE.IJPBNGKKNBN(OKBKKKGMBLL.InDarKovGame))
		{
			return;
		}
		switch (HONHLOHHEBI)
		{
		case GIACOCLLGNB.DisconnectToNormal:
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[新暗区重连诊断] 状态机:恢复完成 → Normal(玩法恢复)");
			}
			HONHLOHHEBI = GIACOCLLGNB.Normal;
			Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.DarKovDisconnectToNormal, null, null);
			break;
		case GIACOCLLGNB.NormalToDisconnect:
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[新暗区重连诊断] 状态机:确认断线 → Disconnect");
			}
			OJPJFGCBEHH("标记 NormalToDisconnect -> Disconnect");
			HONHLOHHEBI = GIACOCLLGNB.Disconnect;
			Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.DarKovNormal2Disconnect, null, null);
			break;
		case GIACOCLLGNB.Stop:
		case GIACOCLLGNB.Normal:
		case GIACOCLLGNB.Disconnect:
			break;
		}
	}

	public void HFDIIEGCJFF()
	{
		FPIOIHDBDNE.DDFFPKBKAHM(OKBKKKGMBLL.InDarKovGame);
		HONHLOHHEBI = GIACOCLLGNB.Stop;
		Singleton<MessageSystemEx>.Instance.RemoveListener(4011u, OHNFLMAIDNB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010007u, MEIBLHNDOOA);
		FPIOIHDBDNE.PIBEJPHFOJI();
	}

	public void CCAMHONPADN()
	{
		MLKLIBDEEHN = true;
	}

	private void MCACKEEEDBK()
	{
		if (HONHLOHHEBI != GIACOCLLGNB.NormalToDisconnect && HONHLOHHEBI != GIACOCLLGNB.Disconnect)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[新暗区重连诊断] 状态机:检测到断线 → NormalToDisconnect");
			}
			OJPJFGCBEHH($"切换 State Last = {HONHLOHHEBI} current = NormalToDisconnect");
			HONHLOHHEBI = GIACOCLLGNB.NormalToDisconnect;
		}
	}

	private void OHNFLMAIDNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MCACKEEEDBK();
	}
}
