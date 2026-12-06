using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using LogEngine;

public class HGKIFNMPKMA : FFKENNGPGKI
{
	private bool KLDKCOCBDFC;

	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void OFCHJEBIIKP()
	{
		KLDKCOCBDFC = true;
	}

	protected override void FAGHHFMMNLH()
	{
	}

	[CompilerGenerated]
	private void AJFOLDDGCDM()
	{
		if (!KLDKCOCBDFC)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
	}

	[CompilerGenerated]
	private void IMIAILNDFAI()
	{
		if (!KLDKCOCBDFC)
		{
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
	}

	protected override void MHEEICBDOEE()
	{
		KLDKCOCBDFC = false;
	}

	protected override void HPEMFOAJBLD()
	{
		KLDKCOCBDFC = false;
		if (JPOCADNPBHI.AEFGIBDDDPM.Count < 2)
		{
			LoggerHelper.Error("[LobbyTutorial] BlackScreen: ActionList 参数不足");
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		bool flag = JPOCADNPBHI.AEFGIBDDDPM[0] == 1;
		bool flag2 = JPOCADNPBHI.AEFGIBDDDPM[1] == 1;
		float num = ((JPOCADNPBHI.AEFGIBDDDPM.Count >= 3) ? ((float)JPOCADNPBHI.AEFGIBDDDPM[2] / 1000f) : 0f);
		LoggerHelper.Info($"[LobbyTutorial] BlackScreen: hasFadeIn={flag}, isUnload={flag2}, time={num}");
		if (flag && num > 0f)
		{
			if (flag2)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(num, () =>
				{
					if (!KLDKCOCBDFC)
					{
						PEFMBBAICOH(PLDNADKNAIA: true);
					}
				});
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyMainPanelBlackBg, 0u, null);
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(num, () =>
			{
				if (!KLDKCOCBDFC)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
					PEFMBBAICOH(PLDNADKNAIA: true);
				}
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		else
		{
			if (flag2)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			}
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
	}
}
