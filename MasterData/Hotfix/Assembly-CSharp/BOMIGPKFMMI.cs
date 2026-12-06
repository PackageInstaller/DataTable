using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using UnityEngine;

public class BOMIGPKFMMI : NPJHBDMNFLC
{
	private uint DIDIFDBHEOC;

	private RepeatedField<uint> CKEFLOLCMKN;

	private readonly RepeatedField<uint> JLODNNJCEMH = new RepeatedField<uint>();

	private uint GNMEAMLADBP;

	private bool KENDHBLOKBB;

	private int FMBIOPPCNFE;

	private List<int> GEGCGCOHDIN;

	private List<List<uint>> CMONJLJHMEI;

	private List<uint> AMADDEDDAEP;

	private RepeatedField<uint> DIHKDACMJIL;

	private RepeatedField<uint> FANNJKJMNLK;

	private RepeatedField<uint> EJJGJOJPIHB;

	private uint COLBJAMECCN;

	private bool DGDADIDBLAG;

	public RepeatedField<uint> MNLOBDNHMLN => CKEFLOLCMKN;

	public RepeatedField<uint> AJJKCKLJLEN => JLODNNJCEMH;

	public uint JFHENJJPPGE => DIDIFDBHEOC;

	public int INAMGLMBJLK => FMBIOPPCNFE;

	public uint AFLAEPOKDGH => COLBJAMECCN;

	public List<int> GKFGNLDMGMD => GEGCGCOHDIN;

	public List<List<uint>> BLKFJPCJEMJ => CMONJLJHMEI;

	public List<uint> OFJJPEFOPKH => AMADDEDDAEP;

	public RepeatedField<uint> JLNIDNOPOLG => DIHKDACMJIL;

	public RepeatedField<uint> BAGKICDNMPD => FANNJKJMNLK;

	private unsafe void LKFHPIAIMBM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is KHCAKNMEDLL kHCAKNMEDLL))
		{
			return;
		}
		Debug.LogError($"[ExpandBattleStage] OnReLogin Status={kHCAKNMEDLL.OFCHBADIANN}  {BFNMHCFDELN}");
		if (kHCAKNMEDLL.OFCHBADIANN == JKOOCLMHKOP.StatusBattle && BFNMHCFDELN == JNPLIJFMHMB.eLoading)
		{
			Debug.LogError("[ExpandBattleStage] ReLogin in battle, exit battle");
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(304), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false, KFAEDMADGKO: true);
				DebugCenter.Instance.KPEIFOJEGOH();
				Singleton<MFLIDGNAOFD>.Instance.BHCFOBHIGNJ();
				Singleton<MessageSystemEx>.Instance.SendMessage(660u, true);
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		}
		if (kHCAKNMEDLL.OFCHBADIANN == JKOOCLMHKOP.StatusBattle)
		{
			return;
		}
		Debug.LogError("扩编站断线重连异常  退出战斗");
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(195001), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(195002L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void OLALJLJIOAI()
	{
		JLODNNJCEMH.Clear();
		int bDDBLBIJHFH = ((!LNCAPBNNMON()) ? 1 : 2);
		MPKOFKOBDKG(CKEFLOLCMKN, bDDBLBIJHFH);
		MPKOFKOBDKG(FANNJKJMNLK, bDDBLBIJHFH);
		MPKOFKOBDKG(DIHKDACMJIL, bDDBLBIJHFH);
	}

	private RepeatedField<uint> FGFJDPJALNE()
	{
		if (EJJGJOJPIHB != null && EJJGJOJPIHB.Count > 0)
		{
			return EJJGJOJPIHB;
		}
		return CKEFLOLCMKN;
	}

	protected override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		base.FKMNHDAJJEB(IHIJNGMLPPK);
		ANLABPOHFDB(IHIJNGMLPPK);
		ALFCODKNEDA();
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(35023u, LKFHPIAIMBM);
	}

	private bool LNCAPBNNMON()
	{
		IILCJCLDEJN iILCJCLDEJN = IEALFKLHOEJ();
		if (iILCJCLDEJN != null && iILCJCLDEJN.KKOJIKIGGNO != 0)
		{
			return iILCJCLDEJN.KKOJIKIGGNO == GNMEAMLADBP;
		}
		return false;
	}

	public void LJBOCBHJPFL()
	{
		IILCJCLDEJN iILCJCLDEJN = IEALFKLHOEJ();
		if (iILCJCLDEJN == null || iILCJCLDEJN.KKOJIKIGGNO == 0)
		{
			LoggerHelper.Error("EnterSecondBattlefield 扩编战缺少第二战场配置");
			return;
		}
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(iILCJCLDEJN.KKOJIKIGGNO);
		if (dataById == null)
		{
			LoggerHelper.Error($"EnterSecondBattlefield 第二战场stage配置不存在 stage2={iILCJCLDEJN.KKOJIKIGGNO}");
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(dataById, Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(iILCJCLDEJN.KKOJIKIGGNO), DIDIFDBHEOC, DIHKDACMJIL, KENDHBLOKBB, DGDADIDBLAG, FMBIOPPCNFE, GEGCGCOHDIN, CMONJLJHMEI, DIHKDACMJIL, FGFJDPJALNE(), AMADDEDDAEP);
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		ALFCODKNEDA();
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(35023u, LKFHPIAIMBM);
	}

	public bool JLHKKAIANMG()
	{
		if (Singleton<KILGDGPEMBF>.Instance == null)
		{
			LoggerHelper.Error("IsSpStage() NetCmdSimulateBattleData.Instance is null!");
			return false;
		}
		Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(DIDIFDBHEOC, out var value);
		if (value == null)
		{
			return false;
		}
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(value.PHFCPKNENHD);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.LFDIBLKCBNJ)
		{
			IILCJCLDEJN dataById2 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(item);
			if (dataById2 != null && (dataById2.MKFKIGOPDGB == GNMEAMLADBP || dataById2.KKOJIKIGGNO == GNMEAMLADBP))
			{
				return dataById2.ANPOOLOPBPL;
			}
		}
		return false;
	}

	private void ANLABPOHFDB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		RepeatedField<MFMNNPAKPGG> repeatedField = (IHIJNGMLPPK.PGLIFEADPLM as PCOILLAMMGA)?.HANLLKICLBO?.Unite?.AGLJALFIIIG;
		if (!LNCAPBNNMON() && repeatedField != null && repeatedField.Count > 0 && repeatedField[0] != null && repeatedField[0].FLAMOBEPOGN.Count > 0)
		{
			EJJGJOJPIHB = new RepeatedField<uint>();
			EJJGJOJPIHB.AddRange(repeatedField[0].FLAMOBEPOGN);
		}
	}

	private void MPKOFKOBDKG(RepeatedField<uint> ECIEEIFPAII, int BDDBLBIJHFH)
	{
		if (ECIEEIFPAII == null)
		{
			return;
		}
		foreach (uint item in ECIEEIFPAII)
		{
			JCCMMKKEOCC dataById = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(item);
			if (dataById != null && (dataById.NPACGBKJCFF == 0 || dataById.NPACGBKJCFF == BDDBLBIJHFH) && !JLODNNJCEMH.Contains(item))
			{
				JLODNNJCEMH.Add(item);
			}
		}
	}

	public BOMIGPKFMMI(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		DIDIFDBHEOC = IAFDJEGAPCB.CBPPBBIJIFP<uint>("ExpandMissionID");
		CKEFLOLCMKN = IAFDJEGAPCB.CBPPBBIJIFP<RepeatedField<uint>>("ExpandMissionBuffIDs");
		KENDHBLOKBB = IAFDJEGAPCB.CBPPBBIJIFP<bool>("TestMode");
		FMBIOPPCNFE = IAFDJEGAPCB.CBPPBBIJIFP<int>("ExpandUniteChapterItemIndex");
		GEGCGCOHDIN = IAFDJEGAPCB.CBPPBBIJIFP<List<int>>("ExpandUniteSupportFormationIds");
		CMONJLJHMEI = IAFDJEGAPCB.CBPPBBIJIFP<List<List<uint>>>("ExpandUniteLineUpGunIds");
		AMADDEDDAEP = IAFDJEGAPCB.CBPPBBIJIFP<List<uint>>("ExpandUniteFormationIds");
		DIHKDACMJIL = IAFDJEGAPCB.CBPPBBIJIFP<RepeatedField<uint>>("ExpandUniteTwoBuffIds");
		FANNJKJMNLK = IAFDJEGAPCB.CBPPBBIJIFP<RepeatedField<uint>>("ExpandUniteOneBuffIds");
		if (CKEFLOLCMKN == null)
		{
			LoggerHelper.Error($"IsTest {JJPFELPADHE} IsReconnect {JMGIPECJDGI} 扩编战数据错误 检查是否是GM关卡进入");
		}
		GNMEAMLADBP = DMLAAAJAFLL.BJHIGAPDGBP;
		OLALJLJIOAI();
		DGDADIDBLAG = IAFDJEGAPCB.CBPPBBIJIFP<bool>("TestModeWithNormalStage");
		if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(DIDIFDBHEOC, out var value) && value != null)
		{
			COLBJAMECCN = value.MDDPNHHJHFK;
		}
		HJOMJBKODMC();
	}

	public int JMKGKCEIKGG(int HGBKGKIJFCN)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			return 0;
		}
		if (GEGCGCOHDIN != null && HGBKGKIJFCN >= 0 && HGBKGKIJFCN < GEGCGCOHDIN.Count && GEGCGCOHDIN.get_Item(HGBKGKIJFCN) > 0)
		{
			return GEGCGCOHDIN.get_Item(HGBKGKIJFCN);
		}
		return HGBKGKIJFCN + 1;
	}

	private RepeatedField<uint> DMIOKJFBGPF()
	{
		if (FANNJKJMNLK != null && FANNJKJMNLK.Count > 0)
		{
			return FANNJKJMNLK;
		}
		if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(DIDIFDBHEOC, out var value) && value != null && value.AGLJALFIIIG != null && value.AGLJALFIIIG.Count > 0 && value.AGLJALFIIIG[0] != null)
		{
			return value.AGLJALFIIIG[0].FLAMOBEPOGN;
		}
		return null;
	}

	protected override void IHNICLNKPGL()
	{
		StageOther stageOther = new StageOther();
		GCEHGLAJLGP gCEHGLAJLGP = new GCEHGLAJLGP();
		gCEHGLAJLGP.PHFCPKNENHD = DIDIFDBHEOC;
		gCEHGLAJLGP.FJBHLDKGPEO = (uint)FMBIOPPCNFE;
		for (int i = 0; i < CKEFLOLCMKN.Count; i++)
		{
			gCEHGLAJLGP.FLAMOBEPOGN.Add(CKEFLOLCMKN[i]);
		}
		MFMNNPAKPGG mFMNNPAKPGG;
		MFMNNPAKPGG mFMNNPAKPGG2;
		int num;
		MFMNNPAKPGG mFMNNPAKPGG3;
		if (CMONJLJHMEI != null && CMONJLJHMEI.Count > 1)
		{
			mFMNNPAKPGG = new MFMNNPAKPGG();
			for (int j = 0; j < CKEFLOLCMKN.Count; j++)
			{
				mFMNNPAKPGG.FLAMOBEPOGN.Add(CKEFLOLCMKN[j]);
			}
			mFMNNPAKPGG2 = new MFMNNPAKPGG();
			RepeatedField<uint> repeatedField = (LNCAPBNNMON() ? DMIOKJFBGPF() : DIHKDACMJIL);
			if (repeatedField != null)
			{
				for (int k = 0; k < repeatedField.Count; k++)
				{
					mFMNNPAKPGG2.FLAMOBEPOGN.Add(repeatedField[k]);
				}
			}
			if (!LNCAPBNNMON())
			{
				num = 0;
				if (num == 0)
				{
					mFMNNPAKPGG3 = mFMNNPAKPGG;
					goto IL_0107;
				}
			}
			else
			{
				num = 1;
			}
			mFMNNPAKPGG3 = mFMNNPAKPGG2;
			goto IL_0107;
		}
		goto IL_012c;
		IL_012c:
		if (CMONJLJHMEI != null)
		{
			for (int l = 0; l < CMONJLJHMEI.Count; l++)
			{
				List<uint> list = CMONJLJHMEI.get_Item(l);
				if (list != null)
				{
					EGHEMKJJCAM eGHEMKJJCAM = new EGHEMKJJCAM();
					for (int m = 0; m < list.Count; m++)
					{
						eGHEMKJJCAM.MBKDIPHKEFF.Add(list.get_Item(m));
					}
					eGHEMKJJCAM.HMLOCELPAKD = (uint)JMKGKCEIKGG(l);
					if (AMADDEDDAEP != null && l < AMADDEDDAEP.Count)
					{
						eGHEMKJJCAM.OOPADFOEHKM = AMADDEDDAEP.get_Item(l);
					}
					gCEHGLAJLGP.BJJGALGICKD.Add(eGHEMKJJCAM);
				}
			}
		}
		stageOther.Unite = gCEHGLAJLGP;
		Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PLIAKPIMEOB.IHCHOJFOAAJ, KENDHBLOKBB, stageOther);
		return;
		IL_0107:
		MFMNNPAKPGG item = mFMNNPAKPGG3;
		MFMNNPAKPGG item2 = ((num == 0) ? mFMNNPAKPGG2 : mFMNNPAKPGG);
		gCEHGLAJLGP.AGLJALFIIIG.Add(item);
		gCEHGLAJLGP.AGLJALFIIIG.Add(item2);
		goto IL_012c;
	}

	private IILCJCLDEJN IEALFKLHOEJ()
	{
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(DIDIFDBHEOC);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.LFDIBLKCBNJ)
		{
			IILCJCLDEJN dataById2 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(item);
			if (dataById2 != null && (dataById2.MKFKIGOPDGB == GNMEAMLADBP || dataById2.KKOJIKIGGNO == GNMEAMLADBP))
			{
				return dataById2;
			}
		}
		return null;
	}
}
