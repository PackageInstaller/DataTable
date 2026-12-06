using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;

public class ECOBKBPNAAC : FFKENNGPGKI
{
	private uint GIJLCKFENBN;

	private PCEPNDJDGOD LFOLHADEAGN;

	private uint OJMDFGCHDPM;

	public override LGAFFKLLECD PGCPEMEDFHF => LGAFFKLLECD.UiAction;

	private void KJPPLLIEHBG(bool PLDNADKNAIA)
	{
		GONMDIAFIKN();
		PEFMBBAICOH(PLDNADKNAIA);
	}

	protected override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0003: Not a type handle*/;
		}
		_ = 2;
		/*Error near IL_0029: Unknown opcode: 0xE2*/;
	}

	protected override void HPEMFOAJBLD()
	{
		if (LFOLHADEAGN != null)
		{
			if (LFOLHADEAGN.NDPNBENBNIG())
			{
				CLMFPALNBFK();
			}
			else
			{
				LFOLHADEAGN.GGOEFEDMPDH();
			}
		}
		else
		{
			CLMFPALNBFK();
		}
	}

	private void CLMFPALNBFK()
	{
		if (OJMDFGCHDPM != 0)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(300007u, BONGAOLHDDP);
		}
		Singleton<POIKMNKBCAF>.Instance.ODLINCHEKNG(GIJLCKFENBN, MKOBFMOMBIO);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr?.DPNAMPEBAKL.JGMHBDFODND(PDDDDAPJKJM.LobbyTutorialUIGuide, EBALAKAHFCL.All);
		Singleton<MessageSystemEx>.Instance.AddListener(300005u, EINDFOAJFOL);
	}

	private void GONMDIAFIKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0003: Not a type handle*/;
		}
		_ = 2;
		/*Error near IL_0029: Unknown opcode: 0xE2*/;
	}

	public override void OFCHJEBIIKP()
	{
		uint gIJLCKFENBN = GIJLCKFENBN;
		GONMDIAFIKN();
		Singleton<POIKMNKBCAF>.Instance.PGAMNHBIHCO(gIJLCKFENBN);
	}

	private void BONGAOLHDDP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.PGLIFEADPLM == OJMDFGCHDPM)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(300007u, BONGAOLHDDP);
			LoggerHelper.Info($"[LobbyTutorial][PageAction][UIGuide] 数据完成页已完成 systemPage={OJMDFGCHDPM}, 提前通知组完成(引导继续播完)");
			HEFLDBKJEJB();
		}
	}

	private void EINDFOAJFOL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == GIJLCKFENBN)
		{
			KJPPLLIEHBG(PLDNADKNAIA: true);
		}
		else
		{
			LoggerHelper.Error($"[LobbyTutorial][PageAction][UIGuide]当前结束的系统引导为: {num}, 与等待的引导不符:{GIJLCKFENBN}。当前不应该触发有其他group的系统引导");
		}
	}

	private void MKOBFMOMBIO(bool PBNADOHGNCL)
	{
		if (!PBNADOHGNCL)
		{
			KJPPLLIEHBG(PLDNADKNAIA: false);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		GIJLCKFENBN = JPOCADNPBHI.AEFGIBDDDPM[0];
		OJMDFGCHDPM = ((JPOCADNPBHI.JEILHDJCGGP > 1) ? JPOCADNPBHI.JEILHDJCGGP : 0u);
		if (JPOCADNPBHI.AEFGIBDDDPM.Length >= 2)
		{
			LFOLHADEAGN = BODAKJJOPLD.KNBPIGBPJNC(JPOCADNPBHI.AEFGIBDDDPM[1]);
			LFOLHADEAGN.IKPFCPJJHAA(DADFCLANLIP);
		}
		else
		{
			LFOLHADEAGN = null;
		}
	}

	private void DADFCLANLIP(uint FLAGOKDGNPL)
	{
		LFOLHADEAGN.EFPJKJCANDF();
		CLMFPALNBFK();
	}
}
