using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class KIENJEIHOOM : global::MMAJNENNFBA<KIENJEIHOOM>
{
	[CompilerGenerated]
	private sealed class ELKDGEHALOA
	{
		public KIENJEIHOOM _003C_003E4__this;

		public bool isAllFinish;

		public ELKDGEHALOA()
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

		internal void KHLAJCCHKIJ(int ret)
		{
			if (ret.PDGJBGCPCDD())
			{
				_003C_003E4__this.CDJOMCPLLMJ = isAllFinish;
				_003C_003E4__this.KOHILINLAGE = true;
			}
		}
	}

	public bool EKCOHAHMHBJ;

	public bool MPPODPFAKAE;

	private List<PBPLEOGBFDJ> NAHPLEIOIGJ = new List<PBPLEOGBFDJ>();

	private PBPLEOGBFDJ BPOKJBCINIH;

	private Dictionary<uint, PBPLEOGBFDJ> AKLLDPFCMOP = new Dictionary<uint, PBPLEOGBFDJ>();

	public bool CDJOMCPLLMJ;

	public OCIEHHIFJED HJPAABGGOED;

	public bool KOHILINLAGE;

	private static uint EHEBJPNGKEI;

	private static uint CHBLJOMNMGA;

	private static Action CCNOEHNFMGL;

	private static void FLBNHEBOOKG(int FKIIPJDABHC)
	{
		CHBLJOMNMGA++;
		if (CHBLJOMNMGA >= EHEBJPNGKEI)
		{
			CCNOEHNFMGL?.Invoke();
		}
	}

	public void NLHHPINCFEO()
	{
		Singleton<CPODIFCBKBB>.Instance.HBNMFMAFPJE((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				NAHPLEIOIGJ.Clear();
				List<EPNAAAKLIGB> list = Singleton<CPODIFCBKBB>.Instance.IIKBEJBFINI();
				for (int i = 0; i < list.Count; i++)
				{
					EPNAAAKLIGB ePNAAAKLIGB = list.get_Item(i);
					if (AKLLDPFCMOP.ContainsKey(ePNAAAKLIGB.IHCHOJFOAAJ) && AKLLDPFCMOP.get_Item(ePNAAAKLIGB.IHCHOJFOAAJ).DKENJBEGMMI())
					{
						NAHPLEIOIGJ.Add(AKLLDPFCMOP.get_Item(ePNAAAKLIGB.IHCHOJFOAAJ));
					}
				}
				EKCOHAHMHBJ = true;
				MPPODPFAKAE = false;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAFKAssistantTipsDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			}
		});
	}

	private void KKFIPHECBON(OCIEHHIFJED PAPJDGEPNMB, Type GIANBBJADPH)
	{
		PBPLEOGBFDJ pBPLEOGBFDJ = Activator.CreateInstance(GIANBBJADPH) as PBPLEOGBFDJ;
		pBPLEOGBFDJ.CNDBCNJGIHB = PAPJDGEPNMB;
		AKLLDPFCMOP.Add((uint)PAPJDGEPNMB, pBPLEOGBFDJ);
	}

	public void GPHCBFPLGFC()
	{
		MPPODPFAKAE = true;
		BPOKJBCINIH?.FANBMNGPLKC();
	}

	public void IJLOBKNAMBJ(bool HIEHKHFLBDM = false)
	{
		ELKDGEHALOA CS_0024_003C_003E8__locals6 = new ELKDGEHALOA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.isAllFinish = HIEHKHFLBDM;
		if (!EKCOHAHMHBJ)
		{
			return;
		}
		Singleton<CPODIFCBKBB>.Instance.JDFKNJPMCAA(CS_0024_003C_003E8__locals6.isAllFinish, (int ret) =>
		{
			if (ret.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.CDJOMCPLLMJ = CS_0024_003C_003E8__locals6.isAllFinish;
				CS_0024_003C_003E8__locals6._003C_003E4__this.KOHILINLAGE = true;
			}
		});
		CJCJFCCIDPP.EBKHBDLNBLG();
		EKCOHAHMHBJ = false;
		BPOKJBCINIH = null;
	}

	private void IJLOBKNAMBJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IJLOBKNAMBJ();
	}

	public void LOPMBDOKECI()
	{
		MPPODPFAKAE = false;
		BPOKJBCINIH?.EKELMLFAEFL();
	}

	[CompilerGenerated]
	private void POHEAEANEOM(int FBALCCPOKGO)
	{
		if (!FBALCCPOKGO.PDGJBGCPCDD())
		{
			return;
		}
		NAHPLEIOIGJ.Clear();
		List<EPNAAAKLIGB> list = Singleton<CPODIFCBKBB>.Instance.IIKBEJBFINI();
		for (int i = 0; i < list.Count; i++)
		{
			EPNAAAKLIGB ePNAAAKLIGB = list.get_Item(i);
			if (AKLLDPFCMOP.ContainsKey(ePNAAAKLIGB.IHCHOJFOAAJ) && AKLLDPFCMOP.get_Item(ePNAAAKLIGB.IHCHOJFOAAJ).DKENJBEGMMI())
			{
				NAHPLEIOIGJ.Add(AKLLDPFCMOP.get_Item(ePNAAAKLIGB.IHCHOJFOAAJ));
			}
		}
		EKCOHAHMHBJ = true;
		MPPODPFAKAE = false;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAFKAssistantTipsDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	public void MCFLJJPFNCE(PBPLEOGBFDJ CALAGKJPPDG)
	{
		if (BPOKJBCINIH == CALAGKJPPDG)
		{
			BPOKJBCINIH = null;
		}
		else
		{
			LoggerHelper.Error("当前任务状态错误 请检查逻辑");
		}
	}

	public PBPLEOGBFDJ IKMNEAFHKNE(OCIEHHIFJED PAPJDGEPNMB)
	{
		return AKLLDPFCMOP.get_Item((uint)PAPJDGEPNMB);
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		if (!EKCOHAHMHBJ || MPPODPFAKAE)
		{
			return;
		}
		if (BPOKJBCINIH != null)
		{
			BPOKJBCINIH.LKOLLIOIEBI();
		}
		else if (NAHPLEIOIGJ.Count > 0)
		{
			BPOKJBCINIH = NAHPLEIOIGJ.get_Item(0);
			NAHPLEIOIGJ.Remove(BPOKJBCINIH);
			if (BPOKJBCINIH.IJMABHHNHPM())
			{
				LoggerHelper.Info(BPOKJBCINIH.GetType().Name + "开始执行挂机");
				BPOKJBCINIH.HEDCNIKFCDC();
				HJPAABGGOED = BPOKJBCINIH.CNDBCNJGIHB;
			}
			else
			{
				LoggerHelper.Error(BPOKJBCINIH.GetType().Name + "执行条件不满足");
				BPOKJBCINIH = null;
			}
		}
		else
		{
			IJLOBKNAMBJ(HIEHKHFLBDM: true);
		}
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		NAHPLEIOIGJ.Clear();
	}

	public static void BIDJHJEJAKC(Action LHJNMFECFPF)
	{
		CCNOEHNFMGL = LHJNMFECFPF;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.AfkAssistant))
		{
			return;
		}
		EHEBJPNGKEI++;
		Singleton<CPODIFCBKBB>.Instance.IHPBOFABBOB(FLBNHEBOOKG);
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Nrtpvp))
		{
			if (!Singleton<IPEDFCLPJCD>.Instance.AOHJJAPNLAD)
			{
				EHEBJPNGKEI++;
				Singleton<IPEDFCLPJCD>.Instance.PCCIIENIGPA(FLBNHEBOOKG);
			}
			EHEBJPNGKEI++;
			Singleton<IPEDFCLPJCD>.Instance.BIFGKOMOHCN(FLBNHEBOOKG);
			Singleton<IPEDFCLPJCD>.Instance.GGPOIFBCKBB();
			if (!Singleton<IPEDFCLPJCD>.Instance.PFMNDNAEFAH)
			{
				Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(2u, (int ret) =>
				{
					FLBNHEBOOKG(ret);
					if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
					{
						Singleton<IPEDFCLPJCD>.Instance.GHGILLEHCGO();
					}
				});
				EHEBJPNGKEI++;
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			EHEBJPNGKEI++;
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN(FLBNHEBOOKG);
			DHEFFNPAPKL dataById = LKPKEOCIFAI.HFDKJKIIHHK.GetDataById(Singleton<BGOLELMCJCK>.Instance.BJJDGJBHGNC);
			if (dataById != null)
			{
				NBABNBLDAOI oJONEPKHCFD = new NBABNBLDAOI
				{
					GICFPAGICGE = dataById.NDPDLEEFKFJ,
					LDOEJICGLLC = NBABNBLDAOI.GKMHPPIAPAM.FBHPJDBFAHP.NrtPvpAttack
				};
				EHEBJPNGKEI++;
				LPODCIIGHID.PJJDODHEOAJ(oJONEPKHCFD, FLBNHEBOOKG);
			}
			EHEBJPNGKEI++;
			Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG(FLBNHEBOOKG);
		}
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			EHEBJPNGKEI++;
			Singleton<FHBNACNALEO>.Instance.HPBHHHLIENN(FLBNHEBOOKG);
		}
	}

	public static void GEGDDGMIFNB()
	{
		EHEBJPNGKEI = 0u;
		CHBLJOMNMGA = 0u;
		BIDJHJEJAKC(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAFKAssistantPanel);
		});
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		AKLLDPFCMOP.Clear();
		KKFIPHECBON(OCIEHHIFJED.ResourceExp, typeof(AELCEJBCPLJ));
		KKFIPHECBON(OCIEHHIFJED.ResourceComp, typeof(GFFFJPJMJIN));
		KKFIPHECBON(OCIEHHIFJED.ResourceCash, typeof(PDIPOIAIEHN));
		KKFIPHECBON(OCIEHHIFJED.ResourceRam, typeof(GLOPJFKCPFK));
		KKFIPHECBON(OCIEHHIFJED.ResourceWeaponExp, typeof(MOAAFDONCCN));
		KKFIPHECBON(OCIEHHIFJED.PVP, typeof(HDBGGOJCGDK));
		KKFIPHECBON(OCIEHHIFJED.GuildQuest, typeof(OPPNEGBIJGP));
		KKFIPHECBON(OCIEHHIFJED.GuildBattle, typeof(GCBLJEDJAHC));
		KKFIPHECBON(OCIEHHIFJED.ControlRoom, typeof(BJNCIFOPEPI));
		KKFIPHECBON(OCIEHHIFJED.SimCombatHard, typeof(LNDIKLLFKLM));
		KKFIPHECBON(OCIEHHIFJED.DailyQuest, typeof(OHEOBOJNJFO));
		KKFIPHECBON(OCIEHHIFJED.FriendReward, typeof(EFPJIFFDEFA));
		KKFIPHECBON(OCIEHHIFJED.Lobby, typeof(IMNJIMNKOBH));
		KKFIPHECBON(OCIEHHIFJED.GuildReward, typeof(DFNGBAELCIB));
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, IJLOBKNAMBJ);
	}
}
