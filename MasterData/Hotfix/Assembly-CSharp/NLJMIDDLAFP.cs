using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Message;
using UnityEngine;

public abstract class NLJMIDDLAFP : DDGJKDGNNNK
{
	public class CKLCLHMIBPL
	{
		[CompilerGenerated]
		private EDJAKPLCBOF NOIJPCKOFCP__BackingField;

		[CompilerGenerated]
		private StageSide HKJMBPOCFAK__BackingField;

		public readonly bool HAGDNPJEBKE;

		public JPKGADFIJAC MAAHNFPPCKM;

		public uint GLOIKPNOPKP;

		public uint OOPCDMFNNIE;

		public Exception NIAJEENLKBF;

		public EDJAKPLCBOF ILFMDHCHEIA
		{
			[CompilerGenerated]
			get
			{
				return NOIJPCKOFCP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NOIJPCKOFCP__BackingField = value;
			}
		}

		public StageSide HPMLIOLJFFH
		{
			[CompilerGenerated]
			get
			{
				return HKJMBPOCFAK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HKJMBPOCFAK__BackingField = value;
			}
		}

		public CKLCLHMIBPL(EDJAKPLCBOF HIEJNPHOLBP, StageSide ECPLMNIMDGH, uint IJLCDKDHHDI, bool CPLNJMDJLCO, JPKGADFIJAC MOCNOCHBIGD, uint CFPDINLKEEA)
		{
			ILFMDHCHEIA = HIEJNPHOLBP;
			HPMLIOLJFFH = ECPLMNIMDGH;
			HAGDNPJEBKE = CPLNJMDJLCO;
			GLOIKPNOPKP = IJLCDKDHHDI;
			MAAHNFPPCKM = MOCNOCHBIGD;
			OOPCDMFNNIE = OOPCDMFNNIE;
		}
	}

	[CompilerGenerated]
	private sealed class AEOIIGGPENB
	{
		public NLJMIDDLAFP _003C_003E4__this;

		public NBCRecorder recorder;

		public Action callBack;

		internal void FHIPKHKBNAE(IABCJINPGJE core)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(699u, null);
			core.NCHAOPMPIGE().MMPLDGPFEHG(core);
			core.PKLCIDMAGMO();
			IBNIPDLJNJP jPBKFJGOIKG = core.PIHMDJCIJOG();
			Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new BINNJLDMMKI(_003C_003E4__this.LEADNIFHFPD, recorder, jPBKFJGOIKG, callBack));
		}

		public AEOIIGGPENB()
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

	[CompilerGenerated]
	private sealed class OFCCFDNHEDK
	{
		public NLJMIDDLAFP _003C_003E4__this;

		public PCOILLAMMGA scStageResult;

		public DNJBEJGCEKM msg;

		public OFCCFDNHEDK()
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

		internal void FCBEPMCJNBB(Action action, bool skipAll)
		{
			_003C_003E4__this.HJDIOOGMHAB(scStageResult, msg);
			if (_003C_003E4__this.KPKPJCEPAIC)
			{
				HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
			}
			else
			{
				HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且失败");
			}
		}
	}

	[CompilerGenerated]
	private sealed class JDPDAPOIIJF
	{
		public POAGNKEACJG state;

		public OFCCFDNHEDK CS_0024_003C_003E8__locals1;

		public JDPDAPOIIJF()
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

		internal void JPICLEGKBGP(object o)
		{
			KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals1._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, state, (Action action, bool skipAll) =>
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.HJDIOOGMHAB(CS_0024_003C_003E8__locals1.scStageResult, CS_0024_003C_003E8__locals1.msg);
				if (CS_0024_003C_003E8__locals1._003C_003E4__this.KPKPJCEPAIC)
				{
					HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
				}
				else
				{
					HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且失败");
				}
			}, FJHIADICLKM: false);
		}
	}

	[CompilerGenerated]
	private sealed class DAHGPHICNMP
	{
		public NLJMIDDLAFP _003C_003E4__this;

		public POAGNKEACJG state;

		internal void BMGNACMGLCN(object o)
		{
			KECMOMBLHJL.MJCGJPPMLNB(_003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, state, (Action action, bool skipAll) =>
			{
				_003C_003E4__this.ADMNKOFDMJB();
				HNPDKPBBNJF.CKHGCCLDHFA("悔棋 - 战斗结算前且失败");
			}, FJHIADICLKM: false);
		}

		public DAHGPHICNMP()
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

		internal void PKFCMNBOPDB(Action action, bool skipAll)
		{
			_003C_003E4__this.ADMNKOFDMJB();
			HNPDKPBBNJF.CKHGCCLDHFA("悔棋 - 战斗结算前且失败");
		}
	}

	[CompilerGenerated]
	private sealed class NBKAKFHIFPL
	{
		public NLJMIDDLAFP _003C_003E4__this;

		public PCOILLAMMGA scStageResult;

		public DNJBEJGCEKM msg;

		public StageSide clientStage;

		internal void EFCACLIEBME(object o)
		{
			if (_003C_003E4__this.MEPEGIKJGCD != null)
			{
				_003C_003E4__this.MEPEGIKJGCD.GCOIBHGFMOC();
				_003C_003E4__this.MEPEGIKJGCD = null;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1429u, null);
			FAACJNEEKPB.BDNLAAMGANC(0);
			FAACJNEEKPB.EJEGKPANDLI(5f);
			if (scStageResult.JIFHNBIEFDF == LBMCDLFGLAE.WinNotEnd)
			{
				return;
			}
			if (_003C_003E4__this.KPKPJCEPAIC && (_003C_003E4__this.PLIAKPIMEOB.PAPJDGEPNMB != 12 || !_003C_003E4__this.LGMFNFLECGH()))
			{
				if (_003C_003E4__this.LODIPHHGMFE != null && !_003C_003E4__this.LODIPHHGMFE.AIKNGJMOEGA() && !_003C_003E4__this.JJPFELPADHE)
				{
					_003C_003E4__this.LODIPHHGMFE?.ODALPMDIHKP(msg);
				}
				else
				{
					_003C_003E4__this.LODIPHHGMFE?.IMOOPLCBNPD(msg, clientStage);
				}
			}
			else
			{
				_003C_003E4__this.LODIPHHGMFE?.JGOAMCJOGAH(msg);
			}
		}

		public NBKAKFHIFPL()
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

	private const int CPIALAFMECI = 6;

	private readonly Dictionary<string, int> LFCPGOGJNCD = new Dictionary<string, int>();

	protected BFKNODAKDKC LODIPHHGMFE = new BFKNODAKDKC();

	protected JEDDCELOEPH MEPEGIKJGCD;

	[CompilerGenerated]
	private readonly OJKLJBHFLLF JJLEBAEIJLH__BackingField;

	private float NHKMJBHMNEE;

	private float PKMGJIHNNCJ;

	private float PPHBHMDPBJB;

	[CompilerGenerated]
	private bool KAOBKPEHFEO__BackingField;

	protected bool PANAJHILJBB;

	protected CKLCLHMIBPL GDJBHJCHADH;

	private bool CAODEDPPDDK;

	private bool KPKPJCEPAIC;

	public JEDDCELOEPH PIIILPPHICJ
	{
		get
		{
			return MEPEGIKJGCD;
		}
		set
		{
			MEPEGIKJGCD = value;
		}
	}

	public OJKLJBHFLLF MEFJMGAHFDG
	{
		[CompilerGenerated]
		get
		{
			return JJLEBAEIJLH__BackingField;
		}
	}

	protected bool PNINMOINHIB
	{
		[CompilerGenerated]
		get
		{
			return KAOBKPEHFEO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KAOBKPEHFEO__BackingField = value;
		}
	}

	protected virtual void FMACPHOOEBB()
	{
		OGLGIOJGMNN();
	}

	public virtual void NIEJMDCBFDE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DAHGPHICNMP CS_0024_003C_003E8__locals9 = new DAHGPHICNMP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (BFNMHCFDELN != JNPLIJFMHMB.eUpdate && BFNMHCFDELN != JNPLIJFMHMB.eEmbattle)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.state = POAGNKEACJG.SETTLE_BEFORE_FAILED;
		if (PNINMOINHIB || Singleton<AccountNetCmdHandler>.Instance.PPBJMIGBHAO(PLIAKPIMEOB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals9.state))
		{
			float num = Singleton<OGNDAJIEOHA>.Instance.HDLBGJMLGIM + 2f - Time.time;
			if (num > 0f)
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object o) =>
				{
					KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals9._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals9.state, (Action action, bool skipAll) =>
					{
						CS_0024_003C_003E8__locals9._003C_003E4__this.ADMNKOFDMJB();
						HNPDKPBBNJF.CKHGCCLDHFA("悔棋 - 战斗结算前且失败");
					}, FJHIADICLKM: false);
				});
			}
			else
			{
				KECMOMBLHJL.MJCGJPPMLNB(PLIAKPIMEOB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals9.state, (Action action, bool skipAll) =>
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.ADMNKOFDMJB();
					HNPDKPBBNJF.CKHGCCLDHFA("悔棋 - 战斗结算前且失败");
				}, FJHIADICLKM: false);
			}
		}
		else
		{
			CS_0024_003C_003E8__locals9.PKFCMNBOPDB(null, skipAll: false);
		}
	}

	private void IONFCGIFOIN()
	{
		float num = EBCJIPKAPGO.HLBOKFABCKD();
		PKMGJIHNNCJ += Time.deltaTime;
		while (PKMGJIHNNCJ >= num)
		{
			PKMGJIHNNCJ -= num;
			Singleton<INILNBIPACN>.Instance.KBIEPEIGKDF();
		}
	}

	protected void EFPAFAJKLJK()
	{
		CABDKIHGEDP.GGMBBFPLMHH(LEADNIFHFPD.PLPMIMIMGCB, LEADNIFHFPD.PEMKBPECDED);
		LEADNIFHFPD.Start();
		BFNMHCFDELN = JNPLIJFMHMB.eUpdate;
		FFBIIDJJBHB();
		Singleton<KACKDCBAFGE>.Instance.MAHOEIKNBOG(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(101031u, false, false);
		Singleton<MessageSystemEx>.Instance.SendMessage(101208u, DOIAAKIFOEE.NMCKCGOLLLK);
		if (JMGIPECJDGI || !Singleton<HAMNFKMOPPG>.Instance.NPCKGKIPJEJ())
		{
			CGBMGEDJEOK.PEFGABHKBJH(PLIAKPIMEOB?.LNJDKNAAIAJ ?? 0);
		}
	}

	protected virtual void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		OFCCFDNHEDK oFCCFDNHEDK = new OFCCFDNHEDK();
		oFCCFDNHEDK._003C_003E4__this = this;
		oFCCFDNHEDK.msg = IHIJNGMLPPK;
		PANAJHILJBB = false;
		GDJBHJCHADH = null;
		if (PLIAKPIMEOB.PAPJDGEPNMB == 10)
		{
			return;
		}
		oFCCFDNHEDK.scStageResult = (PCOILLAMMGA)oFCCFDNHEDK.msg.PGLIFEADPLM;
		if (BFNMHCFDELN != JNPLIJFMHMB.eUpdate && BFNMHCFDELN != JNPLIJFMHMB.eEmbattle)
		{
			return;
		}
		BFNMHCFDELN = JNPLIJFMHMB.eEnd;
		bool num = PLIAKPIMEOB.PFIHIPFBJPN == 1 && PLIAKPIMEOB.NLCEOGLCJCH != 20;
		CAODEDPPDDK = FDHLAHEOKPN.OHANFJMBBFB(oFCCFDNHEDK.scStageResult, PLIAKPIMEOB);
		KPKPJCEPAIC = FDHLAHEOKPN.KCLBFJAADFJ(oFCCFDNHEDK.scStageResult, PLIAKPIMEOB);
		if (!num || CAODEDPPDDK)
		{
			JDPDAPOIIJF CS_0024_003C_003E8__locals15 = new JDPDAPOIIJF();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = oFCCFDNHEDK;
			CS_0024_003C_003E8__locals15.state = (KPKPJCEPAIC ? POAGNKEACJG.SETTLE_BEFORE_SUCCESS : POAGNKEACJG.SETTLE_BEFORE_FAILED);
			if (PNINMOINHIB || Singleton<AccountNetCmdHandler>.Instance.PPBJMIGBHAO(PLIAKPIMEOB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals15.state))
			{
				float num2 = Singleton<OGNDAJIEOHA>.Instance.HDLBGJMLGIM + 2f - Time.time;
				if (num2 > 0f)
				{
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2, (object o) =>
					{
						KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.PLIAKPIMEOB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals15.state, (Action action, bool skipAll) =>
						{
							CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.HJDIOOGMHAB(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.scStageResult, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.msg);
							if (CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.KPKPJCEPAIC)
							{
								HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
							}
							else
							{
								HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且失败");
							}
						}, FJHIADICLKM: false);
					});
				}
				else
				{
					KECMOMBLHJL.MJCGJPPMLNB(PLIAKPIMEOB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals15.state, (Action action, bool skipAll) =>
					{
						CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.HJDIOOGMHAB(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.scStageResult, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.msg);
						if (CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.KPKPJCEPAIC)
						{
							HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且成功");
						}
						else
						{
							HNPDKPBBNJF.CKHGCCLDHFA("战斗结算前且失败");
						}
					}, FJHIADICLKM: false);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.FCBEPMCJNBB(null, skipAll: false);
			}
		}
		else
		{
			CAKMACKOGJP(oFCCFDNHEDK.scStageResult, oFCCFDNHEDK.msg);
		}
		Singleton<INKLJKHHPFJ>.Instance.BCFPBHNMAOC();
		Singleton<BACPBJAAMDE>.Instance.GCOIBHGFMOC();
		if (MEPEGIKJGCD != null)
		{
			MEPEGIKJGCD.OFCHJEBIIKP();
		}
	}

	public override void KBIEPEIGKDF()
	{
		Singleton<BGDJPLGKDON>.Instance.KBIEPEIGKDF();
		IONFCGIFOIN();
	}

	[CompilerGenerated]
	private void FHKFELMJACJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101029u, this);
	}

	public override void KOFOEHPFELD()
	{
		base.KOFOEHPFELD();
		Singleton<MFLIDGNAOFD>.Instance.LPGHBBNLIFA(LEADNIFHFPD.EMLACPILNKI());
		Singleton<KIHBDALKFNK>.Instance.LPGHBBNLIFA(LEADNIFHFPD.EMLACPILNKI());
		Singleton<OGNDAJIEOHA>.Instance.LPGHBBNLIFA(LEADNIFHFPD, this);
		(LEADNIFHFPD.EMLACPILNKI() as MLGCBFDMNPA)?.DKOAFMOOAJI.CGEBGDMOMBO();
	}

	public NLJMIDDLAFP(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		JJLEBAEIJLH__BackingField = (OJKLJBHFLLF)IAFDJEGAPCB.JOKJKBCBJAG("StageRecord");
		EINLJKCLLCC.DMKDBNOALCD();
		Singleton<MessageSystemEx>.Instance.AddListener(11u, NJKDDNEAFPC);
		Singleton<MessageSystemEx>.Instance.AddListener(601u, FKMNHDAJJEB);
		Singleton<MessageSystemEx>.Instance.AddListener(660u, ANBLLGBNHCE);
		Singleton<MessageSystemEx>.Instance.AddListener(678u, NIEJMDCBFDE);
	}

	private bool LGMFNFLECGH()
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(BNFDLPKJGHE, ignoreEmpty: true);
		if (dataById != null)
		{
			CNIHEGJDDHA cNIHEGJDDHA = BFKNODAKDKC.NMAABJDIGLD((IPJEBGDPLAL)PLIAKPIMEOB.PAPJDGEPNMB, dataById.IHCHOJFOAAJ, out var IHLBNNCELJB);
			if (!IHLBNNCELJB && cNIHEGJDDHA != null)
			{
				if (cNIHEGJDDHA.DDEBGGPJONC <= 100 && cNIHEGJDDHA.PAPJDGEPNMB == 1)
				{
					Singleton<ANLAMDLLMCM>.Instance.LIFHJEMODJO = cNIHEGJDDHA;
				}
				CriWareAudioController.AHLADIMICNF();
				HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(cNIHEGJDDHA.AKLDKDNDKIP);
				OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(cNIHEGJDDHA.AKLDKDNDKIP);
				if (dataById2.PAPJDGEPNMB == 12 && cNIHEGJDDHA.JAOFDLKHIMD == dataById.JAOFDLKHIMD)
				{
					Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(dataById2, hBPIDIGCCAA, cNIHEGJDDHA.IHCHOJFOAAJ);
					return true;
				}
			}
		}
		return false;
	}

	protected virtual void HEBBMDIKPKC()
	{
		ADJBIICJBGD();
	}

	protected virtual void HJDIOOGMHAB(PCOILLAMMGA FKPAKAAAKIA, DNJBEJGCEKM IHIJNGMLPPK)
	{
		NBKAKFHIFPL CS_0024_003C_003E8__locals21 = new NBKAKFHIFPL();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.scStageResult = FKPAKAAAKIA;
		CS_0024_003C_003E8__locals21.msg = IHIJNGMLPPK;
		CS_0024_003C_003E8__locals21.clientStage = LEADNIFHFPD.PLPMIMIMGCB;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(0, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<EAEEOLAIHFF>.Instance.ICOMKCAIPHE(Singleton<EAEEOLAIHFF>.Instance.IKJOLIHPJBI());
		Singleton<EAEEOLAIHFF>.Instance.PHOFJBGPPMF();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals21._003C_003E4__this.MEPEGIKJGCD != null)
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.MEPEGIKJGCD.GCOIBHGFMOC();
				CS_0024_003C_003E8__locals21._003C_003E4__this.MEPEGIKJGCD = null;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1429u, null);
			FAACJNEEKPB.BDNLAAMGANC(0);
			FAACJNEEKPB.EJEGKPANDLI(5f);
			if (CS_0024_003C_003E8__locals21.scStageResult.JIFHNBIEFDF != LBMCDLFGLAE.WinNotEnd)
			{
				if (CS_0024_003C_003E8__locals21._003C_003E4__this.KPKPJCEPAIC && (CS_0024_003C_003E8__locals21._003C_003E4__this.PLIAKPIMEOB.PAPJDGEPNMB != 12 || !CS_0024_003C_003E8__locals21._003C_003E4__this.LGMFNFLECGH()))
				{
					if (CS_0024_003C_003E8__locals21._003C_003E4__this.LODIPHHGMFE != null && !CS_0024_003C_003E8__locals21._003C_003E4__this.LODIPHHGMFE.AIKNGJMOEGA() && !CS_0024_003C_003E8__locals21._003C_003E4__this.JJPFELPADHE)
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.LODIPHHGMFE?.ODALPMDIHKP(CS_0024_003C_003E8__locals21.msg);
					}
					else
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.LODIPHHGMFE?.IMOOPLCBNPD(CS_0024_003C_003E8__locals21.msg, CS_0024_003C_003E8__locals21.clientStage);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals21._003C_003E4__this.LODIPHHGMFE?.JGOAMCJOGAH(CS_0024_003C_003E8__locals21.msg);
				}
			}
		});
	}

	protected void AAIPLOHGODN()
	{
		LEADNIFHFPD.Update();
		MEPEGIKJGCD?.Update();
		Singleton<BACPBJAAMDE>.Instance.Update();
		Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ?.Update();
		Singleton<OGNDAJIEOHA>.Instance.MHNANCHBMJF?.Update();
		Singleton<LEHIILJECNA>.Instance.Update();
		Singleton<OGNDAJIEOHA>.Instance.JCIHICCNEEC?.Update();
		Singleton<KIHBDALKFNK>.Instance.Update();
		IOLKEAIOONG();
		Singleton<INILNBIPACN>.Instance.AAIPLOHGODN(Time.deltaTime);
	}

	protected void NJKDDNEAFPC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MEPEGIKJGCD?.NJKDDNEAFPC();
		Singleton<MessageSystemEx>.Instance.SendMessage(69u, null);
		Singleton<MessageSystemEx>.Instance.RemoveListener(11u, NJKDDNEAFPC);
		Singleton<KACKDCBAFGE>.Instance.MAHOEIKNBOG(this);
	}

	protected virtual void ECPMPKNEJGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OGLGIOJGMNN();
		EFPAFAJKLJK();
	}

	private void NBOPDBCEGOL()
	{
		if (PLIAKPIMEOB.IALDFLCHACM != 0)
		{
			DBKEODOONIL(PLIAKPIMEOB.IALDFLCHACM, () =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101029u, this);
			});
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101029u, this);
		}
		HEBBMDIKPKC();
	}

	protected virtual void FFBIIDJJBHB()
	{
	}

	protected void LJLLGHNNJOP(NBCRecorder JEBLCNHOKLF, Action LBMGENDDBAI)
	{
		AEOIIGGPENB CS_0024_003C_003E8__locals8 = new AEOIIGGPENB();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.recorder = JEBLCNHOKLF;
		CS_0024_003C_003E8__locals8.callBack = LBMGENDDBAI;
		IABCJINPGJE iABCJINPGJE = LEADNIFHFPD.AKKOFPMMLNN;
		iABCJINPGJE.COJPCIPHGIN().NKGFNBPBCGI<KFNDMCPBANJ>().FNNENEGFAPK(new OMGPEICGDJG());
		iABCJINPGJE.AAOGPAHNNHK(NFFBAGPNLOF.Restore);
		if (Singleton<AccountNetCmdHandler>.Instance.NKNNIOEBJMM == null)
		{
			LEADNIFHFPD.BFDANJGANNM(CS_0024_003C_003E8__locals8.recorder.StageStart, BPGBGHNBPBI);
			LEADNIFHFPD.BLFPGCKKFLE(CS_0024_003C_003E8__locals8.recorder.StageInto, BPGBGHNBPBI);
		}
		else
		{
			LEADNIFHFPD.BFDANJGANNM(Singleton<AccountNetCmdHandler>.Instance.NKNNIOEBJMM.MKFKIGOPDGB, BPGBGHNBPBI);
			LEADNIFHFPD.BLFPGCKKFLE(Singleton<AccountNetCmdHandler>.Instance.NKNNIOEBJMM.MKFKIGOPDGB, BPGBGHNBPBI);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(672u, this);
		iABCJINPGJE.OIDGFPIENGH((IABCJINPGJE core) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(699u, null);
			core.NCHAOPMPIGE().MMPLDGPFEHG(core);
			core.PKLCIDMAGMO();
			IBNIPDLJNJP jPBKFJGOIKG = core.PIHMDJCIJOG();
			Singleton<LCKEFILLOCC>.Instance.LDLOOKIHCMO(new BINNJLDMMKI(CS_0024_003C_003E8__locals8._003C_003E4__this.LEADNIFHFPD, CS_0024_003C_003E8__locals8.recorder, jPBKFJGOIKG, CS_0024_003C_003E8__locals8.callBack));
		});
	}

	protected virtual void ADMNKOFDMJB()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1429u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(679u, null);
		});
	}

	private void OGLGIOJGMNN()
	{
		Singleton<OGNDAJIEOHA>.Instance.JEPIDOGOOKG(LEADNIFHFPD.PLPMIMIMGCB, FMDHHEJLPML: false);
		Singleton<OGNDAJIEOHA>.Instance.GIPAOGEONLP = true;
	}

	private bool KGFHCNOONEF()
	{
		if (PLIAKPIMEOB.PAPJDGEPNMB == 50 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI)
		{
			JDENBPILABA value = null;
			Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(bOMIGPKFMMI.JFHENJJPPGE, out value);
			if (value == null)
			{
				return false;
			}
			long num = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value.PFINJNBFBFG)?.DPNEGCDHJHI ?? 0;
			if (num <= 0)
			{
				return false;
			}
			if ((int)(num - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) <= 0)
			{
				Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
				return true;
			}
		}
		return false;
	}

	public override void HPKAAMFOCCB()
	{
	}

	protected virtual void ANBLLGBNHCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	protected void DJCMMCOFOPJ()
	{
		List<GEDOJPFMCMG> list = new List<GEDOJPFMCMG>();
		JPIBEPHOMCD jPIBEPHOMCD = LEADNIFHFPD.EMLACPILNKI().NKGFNBPBCGI<JPIBEPHOMCD>();
		List<HCMEGELGGDA> list2 = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		jPIBEPHOMCD.FIODGKHBNAF(LEADNIFHFPD.PLPMIMIMGCB, list2);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(LEADNIFHFPD.PLPMIMIMGCB, list);
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list2);
		List<string> list3 = new List<string>();
		foreach (HCMEGELGGDA item in list)
		{
			try
			{
				AnimationClip[] animationClips = item.JEMOHMDKCNI.PPLFOJFOEFD.BAOFPGPGJPI.animationClips;
				foreach (AnimationClip animationClip in animationClips)
				{
					if (animationClip == null)
					{
						NKPCJIMOOLG.HCACLDKOOCC("检测到" + item.BOJNNPENBGF.HEAKDELLBPK + "丢失了动画片段, 检查下状态机是否有动画片段missing!");
						continue;
					}
					AnimationEvent[] events = animationClip.events;
					foreach (AnimationEvent animationEvent in events)
					{
						if (!animationEvent.functionName.Equals("PlayRoleEffect"))
						{
							continue;
						}
						AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(animationEvent.intParameter);
						if (aMOLJFDNBBA == null || !animationEvent.stringParameter.Equals("True"))
						{
							continue;
						}
						foreach (AMOLJFDNBBA.MAOGKMCLGNL item2 in aMOLJFDNBBA.CKDDHNBDPGN)
						{
							foreach (AMOLJFDNBBA.EPPNNPLCEAH item3 in item2.GCIKAEAEKGE)
							{
								list3.Add(item3.OPGMMCKPDLJ);
							}
						}
					}
				}
			}
			catch (Exception arg)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"检查角色{item.BOJNNPENBGF.HEAKDELLBPK}是否存在状态机,或者是否存在动画片段 {arg}");
				throw;
			}
		}
		if (list3.Count > 0)
		{
			Singleton<INILNBIPACN>.Instance.DJCMMCOFOPJ<CJNHBNIKHAO>(list3, NBOPDBCEGOL);
		}
		else
		{
			NBOPDBCEGOL();
		}
	}

	protected void HNMCGPHDKCP()
	{
		float num = 1f / 15f;
		NHKMJBHMNEE += Time.deltaTime;
		while (NHKMJBHMNEE >= num)
		{
			Singleton<INKLJKHHPFJ>.Instance.Update();
			Singleton<IMMEAJFCEDG>.Instance.CKIPFBIEOBL(NHKMJBHMNEE);
			NHKMJBHMNEE -= num;
		}
	}

	public override void GCOIBHGFMOC()
	{
		try
		{
			base.GCOIBHGFMOC();
			Singleton<INKLJKHHPFJ>.Instance.BCFPBHNMAOC();
			Singleton<BACPBJAAMDE>.Instance.GCOIBHGFMOC();
			Singleton<OGNDAJIEOHA>.Instance.DPNLECBGFGI();
			LODIPHHGMFE?.GCOIBHGFMOC();
			LODIPHHGMFE = null;
			PANAJHILJBB = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(11u, NJKDDNEAFPC);
			Singleton<ADBOKEOJBJO>.Instance.GCOIBHGFMOC();
			Singleton<JKKJNAHBGNJ>.Instance.BCFPBHNMAOC();
			Singleton<IMMEAJFCEDG>.Instance.NIJCKENBIHJ();
			Singleton<FOPICDHHOMJ>.Instance.NIJCKENBIHJ();
			if (MEPEGIKJGCD != null)
			{
				MEPEGIKJGCD.GCOIBHGFMOC();
				MEPEGIKJGCD = null;
			}
			Singleton<GCGFPPCLEOH>.Instance.DACBMJGCAPK();
			Singleton<MFLIDGNAOFD>.Instance.GCOIBHGFMOC();
			DOIAAKIFOEE.GGMBBFPLMHH();
			Singleton<BGDJPLGKDON>.Instance.GCOIBHGFMOC();
			GameRoot.Instance.GetComponentInChildren<UnityAssetLoader>()?.ReleaseLoadedAsset();
			JDBOEGLHBBG.IMEHFOJFKKB.GCOIBHGFMOC(NOALJIHLIII: true);
			Singleton<KIHBDALKFNK>.Instance.GCOIBHGFMOC();
			Singleton<MessageSystemEx>.Instance.SendMessage(716u, null);
			Singleton<ICLOEBCIDHN>.Instance.NIJCKENBIHJ();
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC("SLGBattleStageBase.Release exception, Fatal Error, " + ex.Message + Environment.NewLine + ex.StackTrace);
		}
		finally
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(601u, FKMNHDAJJEB);
			Singleton<MessageSystemEx>.Instance.RemoveListener(660u, ANBLLGBNHCE);
			Singleton<MessageSystemEx>.Instance.RemoveListener(678u, NIEJMDCBFDE);
			if (LEADNIFHFPD != null)
			{
				LEADNIFHFPD.GCOIBHGFMOC();
				LEADNIFHFPD = null;
			}
			Singleton<OGNDAJIEOHA>.Instance.BCFPBHNMAOC();
		}
	}

	public override void PPBPGJPKPJB()
	{
		Singleton<OGNDAJIEOHA>.Instance.KBJEEOMGKAI();
		DJCMMCOFOPJ();
		Singleton<KACKDCBAFGE>.Instance.MAHOEIKNBOG(this);
	}

	public virtual void PDICOMHIJFN(bool PMPPDHAHPPK, EDJAKPLCBOF HIEJNPHOLBP, StageSide GHCGIPIDMMI, uint JDJEJOHPFIP, bool CPLNJMDJLCO, JPKGADFIJAC MLOOJILCKCA, uint CFPDINLKEEA)
	{
		GDJBHJCHADH = new CKLCLHMIBPL(HIEJNPHOLBP, GHCGIPIDMMI, JDJEJOHPFIP, CPLNJMDJLCO, MLOOJILCKCA, CFPDINLKEEA);
		PANAJHILJBB = true;
	}

	public virtual void FHCHCDJJMBC()
	{
		if (PANAJHILJBB && GDJBHJCHADH != null)
		{
			Singleton<MFLIDGNAOFD>.Instance.EGHACGOKGOJ(GDJBHJCHADH.ILFMDHCHEIA, GDJBHJCHADH.HPMLIOLJFFH, GDJBHJCHADH.GLOIKPNOPKP, GDJBHJCHADH.HAGDNPJEBKE, GDJBHJCHADH.MAAHNFPPCKM, GDJBHJCHADH.OOPCDMFNNIE);
		}
	}

	protected void IOLKEAIOONG()
	{
		float num = EBCJIPKAPGO.HLBOKFABCKD();
		PPHBHMDPBJB += Time.deltaTime;
		while (PPHBHMDPBJB >= num)
		{
			PPHBHMDPBJB -= num;
			Singleton<INILNBIPACN>.Instance.Update(PPHBHMDPBJB);
		}
	}

	protected virtual void CAKMACKOGJP(PCOILLAMMGA FKPAKAAAKIA, DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!KGFHCNOONEF())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(0, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		FAACJNEEKPB.BDNLAAMGANC(0);
		FAACJNEEKPB.EJEGKPANDLI(5f);
		LODIPHHGMFE?.JGOAMCJOGAH(IHIJNGMLPPK);
	}

	public override void HOKBKJCEMDF()
	{
		OJMODEOLOHO();
	}

	public override void Update()
	{
		Singleton<BGDJPLGKDON>.Instance.Update();
		LODIPHHGMFE?.Update();
	}

	protected void OJMODEOLOHO()
	{
		JPIBEPHOMCD jPIBEPHOMCD = LEADNIFHFPD?.EMLACPILNKI()?.NKGFNBPBCGI<JPIBEPHOMCD>();
		if (jPIBEPHOMCD != null)
		{
			List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
			jPIBEPHOMCD.FIODGKHBNAF(LEADNIFHFPD.PLPMIMIMGCB, list);
			foreach (HCMEGELGGDA item in list)
			{
				if (item != null)
				{
					CriWareAudioController.CHFAGCMMNNH((int)item.MPFHIJHNEIP);
				}
			}
			global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		}
		if (GGOAFPJADHM == null)
		{
			return;
		}
		foreach (uint item2 in GGOAFPJADHM.CJMNKOPNMGO)
		{
			KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(item2);
			if (dataById != null)
			{
				CriWareAudioController.FBALMLJOGCO((int)dataById.MPFHIJHNEIP);
			}
		}
	}
}
