using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class KJGJGHBOIJM : KODADNOCELN
{
	private bool GIPIEKABMIK;

	public override void OONPKLNIDAK()
	{
		base.OONPKLNIDAK();
		JPNOPOCODEK();
	}

	public void IMLHHDFHLJE()
	{
		AVG3DMainSystem.IMEHFOJFKKB.transform.localPosition = Vector3.zero;
	}

	public void FNNNNBOJNNJ()
	{
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		string gKLHMFMBJBG = "ASMR";
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(603L);
		if (dataById != null)
		{
			gKLHMFMBJBG = JPKBLHJDOAI.MEKONCAOKFG(dataById.NCOPNCBIPHH);
		}
		if (list.IndexOf(907u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 907u, gKLHMFMBJBG)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 603u, gKLHMFMBJBG)
		};
	}

	public void JPNOPOCODEK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
		}
	}

	private void OBBJOINHMHN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMREndDialog);
	}

	public KJGJGHBOIJM()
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

	public override void PJGMCHGLMAD()
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.HBBEAFADBMK)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.EMOGDIJFBAE(JNDFOMBONDE);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMRPanelV3);
		}
	}

	public override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		FGJBANIBOHB();
	}

	private void LLHJIAMAHKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CJABGJDPIJP cJABGJDPIJP = (CJABGJDPIJP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (cJABGJDPIJP != null)
		{
			string fOPAOAMGKIC = cJABGJDPIJP.FOPAOAMGKIC;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMOGMBLHBGF(fOPAOAMGKIC);
		}
	}

	public void FGJBANIBOHB()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
		}
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null)
		{
			return;
		}
		_ = iNLAKKOIMAP.BJHIGAPDGBP;
		_ = iNLAKKOIMAP.BPOBEPCMNIC;
		string fOPAOAMGKIC = iNLAKKOIMAP.FOPAOAMGKIC;
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AMOGMBLHBGF(fOPAOAMGKIC))
		{
			return;
		}
		Singleton<COGHNFFEMCF>.Instance.BFDGCPFNCKN();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JKJLMKMMMCO(IHLBNNCELJB: false);
		bool flag = false;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.DHPHLPBFIHD)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.JCEACOAHIKO(iNLAKKOIMAP.JPBDHEBDCGC);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyASMREndDialog);
			flag = true;
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		}
		Singleton<FBMILMFLJFI>.Instance.CLFPPLOHJMP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.PHDPCLGKBEA);
		IMLHHDFHLJE();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.NDFHFFMLHEH && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.DHPHLPBFIHD)
		{
			LoggerHelper.Error($"==OnAvg3DEnd ASMR 自动关闭游戏 PlatformLoginManager.Instance.QuitClient =  {MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.ACBDHLCBPJF()} - {MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.CMMPIOAIOKE}");
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xAC*/;
			}, Ease.Linear, EECHJBEKAJE: false);
			return;
		}
		if (!flag)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(2f, () =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xE2*/;
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(41321u, 1);
	}

	[CompilerGenerated]
	private void PKCGJICMPID()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}
}
