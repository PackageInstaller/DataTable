using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using MiniGames.Chess;
using UnityEngine;

[DefaultMember("Item")]
public class KOLKCGIIHIP : KNENPGBDCJE
{
	[CompilerGenerated]
	private sealed class OHPHMIBDKBB
	{
		public List<object> tmp;

		public OHPHMIBDKBB()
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

		internal void BOMBNBHLFCL(float f)
		{
			tmp.Add(f);
		}
	}

	public Dictionary<int, NDFEELKFOCD> ILMNDEBNCNG = new Dictionary<int, NDFEELKFOCD>();

	private HashSet<int> EMJOPPGDDKJ = new HashSet<int>();

	private HashSet<int> FIMIHPJLJOI = new HashSet<int>();

	private bool KLMFBEDKCBC;

	private AKJAHNFLLBL BMNOAEHEDLF;

	private MIDCHPOCOAJ DKJINDDIEJG;

	private MIDCHPOCOAJ EBGNGKKJCNG;

	public int OPNLDJDHLHI => ILMNDEBNCNG.Count;

	public MIDCHPOCOAJ AMOLKPBCCLB => DKJINDDIEJG;

	public MIDCHPOCOAJ PNLKAMHDFNG => EBGNGKKJCNG;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public NDFEELKFOCD JOKJKBCBJAG(uint JDIOPLGDMBD)
	{
		return this.JOKJKBCBJAG((int)JDIOPLGDMBD);
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public NDFEELKFOCD JOKJKBCBJAG(int JDIOPLGDMBD)
	{
		return JLDFADONOKJ(JDIOPLGDMBD);
	}

	private bool AGGHPCMEDBF(List<string> JPIJNGIIFJG, int CCFNJIAIHMB)
	{
		bool flag = JPIJNGIIFJG.Count >= CCFNJIAIHMB;
		if (!flag && ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff-Error] Buff Params 参数不匹配，期望参数:[{CCFNJIAIHMB}], 实际参数[{JPIJNGIIFJG.Count}]");
		}
		return flag;
	}

	public void KNDBDCBBPOH(int PEDPBELODOD, FDCMMMEJFPM FCMKJABEDAA = null)
	{
		foreach (NDFEELKFOCD item in ILMNDEBNCNG.Values.ToList())
		{
			if (item.EPJLJEHHCFI && item.PGLFKGMIOIB == PEDPBELODOD && GHMONBKKEKC(item, PEDPBELODOD, out var MOBGPOBABKP, FCMKJABEDAA) && (!(AGFOOEIJDHF is MIDCHPOCOAJ mIDCHPOCOAJ) || (mIDCHPOCOAJ.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die && mIDCHPOCOAJ.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Final)))
			{
				item.BHJJHABHLIL(MOBGPOBABKP);
			}
		}
	}

	public void FFIPGFDMAAD()
	{
		uint num = HFDJAMHIMAA<KOHBNEOHIPJ>()?.HLAOPOMLMFN ?? 0;
		if (num != 0)
		{
			Singleton<CCIBFPNNJGO>.Instance.NPPKNGBNDEH(num);
			if (ChessDebug.DBGPrintResult)
			{
				LoggerHelper.Info($"[ChessChannel] 引导组[{num}]结束，已清除场上该组引导 buff");
			}
		}
	}

	public bool GBBEGEEJPOA(int JDIOPLGDMBD)
	{
		return JLDFADONOKJ(JDIOPLGDMBD) != null;
	}

	public override void BMMBONAJGPO(FBHGKEFNKJO ILCDDLDDHCM, MDOOOEFIHNC FEJNILNCPEL, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == FBHGKEFNKJO.OnEntityArriveTile && AGFOOEIJDHF is AKJAHNFLLBL aKJAHNFLLBL && aKJAHNFLLBL.JJHIEGJDPCP == (uint)AAIHONDHEGA)
		{
			KNDBDCBBPOH(10, new FDCMMMEJFPM(ICNBOCJADDK.OnThroughBy, null, new List<object> { FEJNILNCPEL }));
		}
	}

	public NDFEELKFOCD JLDFADONOKJ(int JDIOPLGDMBD)
	{
		if (!ILMNDEBNCNG.TryGetValue(JDIOPLGDMBD, out var value))
		{
			return null;
		}
		return value;
	}

	public override void EPAEMFLAKDN()
	{
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			item.Value.KLLMPBLCMNF();
		}
		ILMNDEBNCNG.Clear();
		FIMIHPJLJOI.Clear();
		EMJOPPGDDKJ.Clear();
		KLMFBEDKCBC = false;
		BMNOAEHEDLF = null;
		DKJINDDIEJG = null;
		EBGNGKKJCNG = null;
	}

	public override void MGNDPPLEBDM(ACKOOLJKGCD ILCDDLDDHCM, object AAIHONDHEGA)
	{
		OHPHMIBDKBB CS_0024_003C_003E8__locals5 = new OHPHMIBDKBB();
		switch (ILCDDLDDHCM)
		{
		case ACKOOLJKGCD.OnDie:
			KNDBDCBBPOH(5);
			break;
		case ACKOOLJKGCD.OnTakeDamage:
			DKJINDDIEJG = ((List<object>)AAIHONDHEGA).get_Item(2) as MIDCHPOCOAJ;
			KNDBDCBBPOH(6, new FDCMMMEJFPM(ICNBOCJADDK.OnTakeDamage, null, (List<object>)AAIHONDHEGA));
			break;
		case ACKOOLJKGCD.OnStartMove:
			if (AGFOOEIJDHF is MIDCHPOCOAJ mIDCHPOCOAJ2)
			{
				BMNOAEHEDLF = mIDCHPOCOAJ2.GKHFIMHFEOP;
			}
			break;
		case ACKOOLJKGCD.OnEndMove:
			if (BMNOAEHEDLF != null && AGFOOEIJDHF is MIDCHPOCOAJ mIDCHPOCOAJ)
			{
				int item = (int)DLPLGNHPJKE.NDBEAIKIAEE(BMNOAEHEDLF.JJHIEGJDPCP, mIDCHPOCOAJ.GKHFIMHFEOP.JJHIEGJDPCP);
				KNDBDCBBPOH(10, new FDCMMMEJFPM(ICNBOCJADDK.AfterMove, new List<int> { item }));
				BMNOAEHEDLF = null;
			}
			break;
		case ACKOOLJKGCD.OnBuffChanged:
			IKAMGBJGDDH();
			break;
		case ACKOOLJKGCD.OnAttrChanged:
			CS_0024_003C_003E8__locals5.tmp = new List<object>();
			((List<float>)AAIHONDHEGA).ForEach((float f) =>
			{
				CS_0024_003C_003E8__locals5.tmp.Add(f);
			});
			KNDBDCBBPOH(7, new FDCMMMEJFPM(ICNBOCJADDK.OnAttrChanged, null, CS_0024_003C_003E8__locals5.tmp));
			KNDBDCBBPOH(15, new FDCMMMEJFPM(ICNBOCJADDK.OnEnterAttrInterval, null, CS_0024_003C_003E8__locals5.tmp));
			KNDBDCBBPOH(18, new FDCMMMEJFPM(ICNBOCJADDK.AccumulateDelta, null, CS_0024_003C_003E8__locals5.tmp));
			break;
		}
	}

	public void PBGBGPNEIGL(int JDIOPLGDMBD, int MOOIAKONNFG = 1, bool FEGCDGBOEAE = false)
	{
		if (!GBBEGEEJPOA(JDIOPLGDMBD))
		{
			if (ChessDebug.DBGPrintBuff)
			{
				LoggerHelper.Info($"[ChessBuff-WARNING] Dispose失败, 列表中未找到id=[{JDIOPLGDMBD}]的buff,ownerId=[{AGFOOEIJDHF?.OKNPJEMAEGG}]");
			}
			return;
		}
		NDFEELKFOCD nDFEELKFOCD = JLDFADONOKJ(JDIOPLGDMBD);
		if (FEGCDGBOEAE)
		{
			nDFEELKFOCD.MAJGKFIAEMH(nDFEELKFOCD.MPGDGALNHOB);
		}
		else
		{
			nDFEELKFOCD.MAJGKFIAEMH(MOOIAKONNFG);
		}
	}

	private void IOBONFNBEOH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is FDCMMMEJFPM fDCMMMEJFPM)
		{
			KNDBDCBBPOH((int)fDCMMMEJFPM.NLCEOGLCJCH, fDCMMMEJFPM);
		}
	}

	public override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnBuffTriggerCond, IOBONFNBEOH);
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnEntityDie, ILKAEMJBJMI);
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnDamage, ACHPIPCFJII);
	}

	private bool GHMONBKKEKC(NDFEELKFOCD OCHPJOOGPJG, int PEDPBELODOD, out object MOBGPOBABKP, FDCMMMEJFPM FCMKJABEDAA = null)
	{
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info($"[ChessBuff] 开始Buff条件判断 buffid=[{OCHPJOOGPJG?.MCECGOJNAPA}], triggerType=[{PEDPBELODOD}], content=[{FCMKJABEDAA}]");
		}
		MOBGPOBABKP = null;
		bool flag = true;
		List<string> list = OCHPJOOGPJG.LHDJANCHGAA;
		int count = list.Count;
		CEPLGABIMLC cEPLGABIMLC = HFDJAMHIMAA<CEPLGABIMLC>();
		if (count > 0)
		{
			switch ((ICNBOCJADDK)PEDPBELODOD)
			{
			case ICNBOCJADDK.Acquire:
				flag = FCMKJABEDAA?.JJJJFNFNCAI?.get_Item(0) == OCHPJOOGPJG.MCECGOJNAPA && (list.Count == 0 || list.get_Item(0).BGEHJPHGIKO() == 0 || list.Select((string e) => e.KBPCOLMMOPB()).ToList().Contains(KFNJFGGPNCE.INPCDELNIBI().PAPJDGEPNMB));
				break;
			case ICNBOCJADDK.GlobalBuffLayerChanged:
				if (!AGGHPCMEDBF(list, 3))
				{
					flag = false;
				}
				else if (FCMKJABEDAA.JJJJFNFNCAI.get_Item(0) == list.get_Item(0).BGEHJPHGIKO())
				{
					int num13 = FCMKJABEDAA.JJJJFNFNCAI.get_Item(1);
					int num14 = list.get_Item(1).BGEHJPHGIKO();
					int num15 = list.get_Item(2).BGEHJPHGIKO();
					switch (num15)
					{
					case 0:
						flag = num13 == num14;
						break;
					case 1:
						flag = num13 > num14;
						break;
					case 2:
						flag = num13 >= num14;
						break;
					case 3:
						flag = num13 < num14;
						break;
					case 4:
						flag = num13 <= num14;
						break;
					default:
						flag = false;
						if (ChessDebug.DBGPrintBuff)
						{
							LoggerHelper.Info($"[ChessBuff-WARNING] 未处理的 EChessBuffTriggerType.GlobalAddon 操作类型, opcode=[{num15}]");
						}
						break;
					}
				}
				else
				{
					flag = false;
				}
				break;
			case ICNBOCJADDK.GlobalAddon:
				if (!AGGHPCMEDBF(list, 3))
				{
					flag = false;
				}
				else if (FCMKJABEDAA.JJJJFNFNCAI.get_Item(0) == list.get_Item(0).BGEHJPHGIKO())
				{
					int num21 = FCMKJABEDAA.JJJJFNFNCAI.get_Item(1);
					int num22 = list.get_Item(1).BGEHJPHGIKO();
					int num23 = list.get_Item(2).BGEHJPHGIKO();
					switch (num23)
					{
					case 0:
						flag = num21 == num22;
						break;
					case 1:
						flag = num21 > num22;
						break;
					case 2:
						flag = num21 >= num22;
						break;
					case 3:
						flag = num21 < num22;
						break;
					case 4:
						flag = num21 <= num22;
						break;
					default:
						flag = false;
						if (ChessDebug.DBGPrintBuff)
						{
							LoggerHelper.Info($"[ChessBuff-WARNING] 未处理的 EChessBuffTriggerType.GlobalAddon 操作类型, opcode=[{num23}]");
						}
						break;
					}
				}
				else
				{
					flag = false;
				}
				break;
			case ICNBOCJADDK.DisposeLayer:
				flag = AGGHPCMEDBF(list, 1) && FCMKJABEDAA?.EGMEIHAGDED.get_Item(0) is MIDCHPOCOAJ && FCMKJABEDAA.EGMEIHAGDED.get_Item(0) == AGFOOEIJDHF && Convert.ToInt32(FCMKJABEDAA.EGMEIHAGDED.get_Item(1)) == list.get_Item(0).BGEHJPHGIKO();
				break;
			case ICNBOCJADDK.Interval:
				flag = AGGHPCMEDBF(list, 1) && (Mathf.Approximately(OCHPJOOGPJG.HKNFNJFENIB, 0f) || Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK >= OCHPJOOGPJG.HKNFNJFENIB + (float)(int)DLPLGNHPJKE.OBMBLPHCNOB(AGFOOEIJDHF, null, list.get_Item(0)));
				break;
			case ICNBOCJADDK.OnDamageCount:
			{
				if (!AGGHPCMEDBF(list, 2))
				{
					flag = false;
					break;
				}
				if (!(FCMKJABEDAA.EGMEIHAGDED?.get_Item(0) as MIDCHPOCOAJ).OKNPJEMAEGG.Equals(AGFOOEIJDHF.OKNPJEMAEGG))
				{
					flag = false;
					break;
				}
				int num3 = list.get_Item(0).BGEHJPHGIKO();
				string[] array = list.get_Item(1).Split(',');
				foreach (string iNDFEGPJJLP in array)
				{
					if (!FCMKJABEDAA.JJJJFNFNCAI.Contains(iNDFEGPJJLP.BGEHJPHGIKO()))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					OCHPJOOGPJG.KBAPPLMJGEM();
					flag = OCHPJOOGPJG.AMHKHEFCHAO >= num3;
				}
				break;
			}
			case ICNBOCJADDK.OnHostEntityDie:
				flag = true;
				break;
			case ICNBOCJADDK.OnTakeDamage:
			{
				if (!AGGHPCMEDBF(list, 3))
				{
					flag = false;
					break;
				}
				bool flag5 = list.get_Item(0).BGEHJPHGIKO() == 1;
				bool flag6 = list.get_Item(1).BGEHJPHGIKO() == 1;
				List<uint> list3 = (from e in list.get_Item(2).Split(',')
					select e.KBPCOLMMOPB()).ToList();
				int num10 = ((list.Count > 3) ? list.get_Item(3).BGEHJPHGIKO() : 0);
				int num11 = ((list.Count > 4) ? list.get_Item(4).BGEHJPHGIKO() : 0);
				bool flag7 = (int)FCMKJABEDAA.EGMEIHAGDED.get_Item(0) == 1;
				bool flag8 = (int)FCMKJABEDAA.EGMEIHAGDED.get_Item(1) == 1;
				MDOOOEFIHNC mDOOOEFIHNC = (MDOOOEFIHNC)FCMKJABEDAA.EGMEIHAGDED.get_Item(2);
				uint num12 = (uint)FCMKJABEDAA.EGMEIHAGDED.get_Item(3);
				bool flag9 = FCMKJABEDAA.EGMEIHAGDED.Count > 4 && (int)FCMKJABEDAA.EGMEIHAGDED.get_Item(4) == 1;
				if (mDOOOEFIHNC != KFNJFGGPNCE)
				{
					flag = ((flag && !flag5) | flag7) && (!flag6 | flag8) && (num12 == 0 || !list3.Contains(num12));
					switch (num10)
					{
					case 1:
						flag = flag && !DLPLGNHPJKE.HBHPMJLBJMM(mDOOOEFIHNC, KFNJFGGPNCE);
						break;
					case 2:
						flag = flag && DLPLGNHPJKE.HBHPMJLBJMM(mDOOOEFIHNC, KFNJFGGPNCE);
						break;
					}
					switch (num11)
					{
					case 1:
						flag = flag && !flag9;
						break;
					case 2:
						flag &= flag9;
						break;
					}
				}
				else
				{
					flag = false;
				}
				break;
			}
			case ICNBOCJADDK.OnAttrChanged:
			{
				if (!AGGHPCMEDBF(list, 2))
				{
					flag = false;
					break;
				}
				int num6 = list.get_Item(0).BGEHJPHGIKO();
				int num7 = list.get_Item(1).BGEHJPHGIKO();
				int num8 = Convert.ToInt32(FCMKJABEDAA?.EGMEIHAGDED.get_Item(0));
				int num9 = Convert.ToInt32(FCMKJABEDAA?.EGMEIHAGDED.get_Item(1));
				flag = num6 == num8 && (num7 == 0 || num7 == num9);
				break;
			}
			case ICNBOCJADDK.OnSlayEnemy:
			{
				if (FCMKJABEDAA == null || FCMKJABEDAA.EGMEIHAGDED.Count < 2)
				{
					flag = false;
					break;
				}
				object obj = FCMKJABEDAA.EGMEIHAGDED.get_Item(0);
				flag = FCMKJABEDAA.EGMEIHAGDED.get_Item(1) == AGFOOEIJDHF && DLPLGNHPJKE.HBHPMJLBJMM(obj as MDOOOEFIHNC, AGFOOEIJDHF);
				break;
			}
			case ICNBOCJADDK.OnAnyEntityMoving:
				flag = true;
				break;
			case ICNBOCJADDK.AfterMove:
			{
				if (!AGGHPCMEDBF(list, 1))
				{
					flag = false;
					break;
				}
				int num5 = list.get_Item(0).BGEHJPHGIKO();
				flag = FCMKJABEDAA.JJJJFNFNCAI.get_Item(0) >= num5;
				break;
			}
			case ICNBOCJADDK.OnEntityDie:
			{
				if (!AGGHPCMEDBF(list, 1))
				{
					flag = false;
					break;
				}
				bool flag10 = list.get_Item(0).BGEHJPHGIKO() == 1;
				flag = DLPLGNHPJKE.HBHPMJLBJMM(FCMKJABEDAA.EGMEIHAGDED.get_Item(0) as MDOOOEFIHNC, AGFOOEIJDHF);
				if (flag10)
				{
					flag = !flag;
				}
				break;
			}
			case ICNBOCJADDK.OnThroughBy:
				flag = DLPLGNHPJKE.HBHPMJLBJMM(OCHPJOOGPJG.GIHKAGKCKEL, FCMKJABEDAA?.EGMEIHAGDED.get_Item(0) as MDOOOEFIHNC);
				break;
			case ICNBOCJADDK.OnCritCount:
			{
				if (!AGGHPCMEDBF(list, 2))
				{
					flag = false;
					break;
				}
				if (!(FCMKJABEDAA.EGMEIHAGDED?.get_Item(0) as MIDCHPOCOAJ).OKNPJEMAEGG.Equals(AGFOOEIJDHF.OKNPJEMAEGG))
				{
					flag = false;
					break;
				}
				int num16 = list.get_Item(0).BGEHJPHGIKO();
				string[] array = list.get_Item(1).Split(',');
				foreach (string iNDFEGPJJLP2 in array)
				{
					if (!FCMKJABEDAA.JJJJFNFNCAI.Contains(iNDFEGPJJLP2.BGEHJPHGIKO()))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					OCHPJOOGPJG.KBAPPLMJGEM();
					flag = OCHPJOOGPJG.AMHKHEFCHAO >= num16;
				}
				break;
			}
			case ICNBOCJADDK.OnDeadlyDamageTaking:
				flag = AGGHPCMEDBF(list, 1) && list.get_Item(0).BGEHJPHGIKO() switch
				{
					1 => (FCMKJABEDAA.EGMEIHAGDED.get_Item(0) as MDOOOEFIHNC).OKNPJEMAEGG == AGFOOEIJDHF.OKNPJEMAEGG, 
					2 => !DLPLGNHPJKE.HBHPMJLBJMM(FCMKJABEDAA.EGMEIHAGDED.get_Item(0) as MDOOOEFIHNC, AGFOOEIJDHF), 
					3 => DLPLGNHPJKE.HBHPMJLBJMM(FCMKJABEDAA.EGMEIHAGDED.get_Item(0) as MDOOOEFIHNC, AGFOOEIJDHF), 
					_ => false, 
				};
				break;
			case ICNBOCJADDK.OnEnterAttrInterval:
			{
				if (!AGGHPCMEDBF(list, 3) || MFOJJCADFLK.FNGCCMMKDEK(list.get_Item(1)))
				{
					flag = false;
					break;
				}
				int num17 = list.get_Item(0).BGEHJPHGIKO();
				if (num17 <= 0 || num17 >= 41)
				{
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info($"[ChessBuff-WARNING] 监听的属性id不合法:id[{num17}]");
					}
					flag = false;
					break;
				}
				string[] array2 = list.get_Item(1).Split(',');
				if (array2.Length < 2)
				{
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info($"[ChessBuff-WARNING] 监听的属性区间:interval[{list.get_Item(1)}]//Count:[{array2.Length}]");
					}
					flag = false;
					break;
				}
				int num18 = list.get_Item(2).BGEHJPHGIKO();
				if (cEPLGABIMLC == null)
				{
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info("[ChessBuff-WARNING] 未找到 AttrComponent");
					}
					flag = false;
					break;
				}
				switch (num18)
				{
				case 0:
				{
					float num19 = cEPLGABIMLC.HGNGLNLFKPO(num17);
					flag = num19 >= 1f * (float)array2[0].BGEHJPHGIKO() / 1000f && num19 <= 1f * (float)array2[1].BGEHJPHGIKO() / 1000f;
					if (flag)
					{
						if (!cEPLGABIMLC.EECKONMGGDE(num17))
						{
							cEPLGABIMLC.ALEMJDDDFAD(num17, MDLMNDHGPAN: true);
						}
						else
						{
							flag = false;
						}
					}
					else if (cEPLGABIMLC.EECKONMGGDE(num17))
					{
						cEPLGABIMLC.ALEMJDDDFAD(num17, MDLMNDHGPAN: false);
					}
					break;
				}
				case 1:
				{
					float num20 = cEPLGABIMLC.JOKJKBCBJAG(num17);
					flag = num20 >= 1f * (float)array2[0].BGEHJPHGIKO() && num20 <= 1f * (float)array2[1].BGEHJPHGIKO();
					break;
				}
				default:
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info($"[ChessBuff-WARNING] 未知的监听类型:[{num18}]");
					}
					flag = false;
					break;
				}
				break;
			}
			case ICNBOCJADDK.BeforeDamage:
			{
				if (!AGGHPCMEDBF(list, 3))
				{
					flag = false;
					break;
				}
				int num = list.get_Item(0).BGEHJPHGIKO();
				List<uint> list2 = (from e in list.get_Item(1).Split(',')
					select e.KBPCOLMMOPB()).ToList();
				MIDCHPOCOAJ mIDCHPOCOAJ = ((FCMKJABEDAA != null && FCMKJABEDAA.EGMEIHAGDED?.Count > 0) ? (FCMKJABEDAA.EGMEIHAGDED.get_Item(0) as MIDCHPOCOAJ) : null);
				bool flag3 = true;
				flag3 = num == 0 && (list2.Contains(0u) || list2.Contains((uint)(((int?)mIDCHPOCOAJ?.INPCDELNIBI()?.PAPJDGEPNMB) ?? (-1))));
				int num2 = list.get_Item(2).BGEHJPHGIKO();
				bool flag4 = true;
				if (num2 > 0)
				{
					flag4 = mIDCHPOCOAJ != null && (int)((uint)num2 & ((mIDCHPOCOAJ.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Stun) ? 1u : 0u)) > 0;
				}
				flag = flag3 & flag4;
				break;
			}
			case ICNBOCJADDK.BeforeTakeDamage:
			{
				if (!AGGHPCMEDBF(list, 1))
				{
					flag = false;
					break;
				}
				bool flag11 = KFNJFGGPNCE.HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Shield) > 0f;
				switch (list.get_Item(0).BGEHJPHGIKO())
				{
				case 0:
					flag = true;
					break;
				case 1:
					flag = flag11;
					break;
				case 2:
					flag = !flag11;
					break;
				default:
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info($"[ChessBuff-WARNING] BeforeTakeDamage 未知参数=[{list.get_Item(0).BGEHJPHGIKO()}]");
					}
					flag = false;
					break;
				}
				break;
			}
			case ICNBOCJADDK.AccumulateDelta:
				if (!AGGHPCMEDBF(list, 2))
				{
					flag = false;
				}
				else if (cEPLGABIMLC == null)
				{
					if (ChessDebug.DBGPrintBuff)
					{
						LoggerHelper.Info("[ChessBuff-WARNING] 未找到 AttrComponent");
					}
					flag = false;
				}
				else
				{
					flag = cEPLGABIMLC.JOKJKBCBJAG(list.get_Item(0).BGEHJPHGIKO()) >= (cEPLGABIMLC.JEOPMIBMJII(list.get_Item(0).BGEHJPHGIKO()) ? ((float)list.get_Item(1).BGEHJPHGIKO() / 1000f) : ((float)list.get_Item(1).BGEHJPHGIKO()));
					if (flag)
					{
						cEPLGABIMLC.IHDCCHPJCBH(list.get_Item(0).BGEHJPHGIKO());
					}
				}
				break;
			case ICNBOCJADDK.HealBefore:
			case ICNBOCJADDK.HealAfter:
			{
				if (!AGGHPCMEDBF(list, 2))
				{
					flag = false;
					break;
				}
				for (int i = 0; i < 2; i++)
				{
					bool flag2 = FCMKJABEDAA?.EGMEIHAGDED.get_Item(i) == AGFOOEIJDHF;
					switch (list.get_Item(i).BGEHJPHGIKO())
					{
					case 0:
						flag &= flag2;
						break;
					case 1:
						flag = flag && !DLPLGNHPJKE.HBHPMJLBJMM((MDOOOEFIHNC)(FCMKJABEDAA?.EGMEIHAGDED.get_Item(i)), AGFOOEIJDHF) && !flag2;
						break;
					case 2:
						flag = flag && !DLPLGNHPJKE.HBHPMJLBJMM((MDOOOEFIHNC)(FCMKJABEDAA?.EGMEIHAGDED.get_Item(i)), AGFOOEIJDHF);
						break;
					case 3:
						flag = flag && DLPLGNHPJKE.HBHPMJLBJMM((MDOOOEFIHNC)(FCMKJABEDAA?.EGMEIHAGDED.get_Item(i)), AGFOOEIJDHF);
						break;
					}
				}
				MOBGPOBABKP = FCMKJABEDAA?.EGMEIHAGDED.get_Item(1);
				break;
			}
			default:
				flag = false;
				LoggerHelper.Error($"[ChessBuff-WARNING] 未处理的triggerType类型=[{PEDPBELODOD}] // 看到这个请at相关程序");
				LoggerHelper.Error($"[ChessBuff-WARNING] 未处理的triggerType类型=[{PEDPBELODOD}] // 看到这个请at相关程序");
				LoggerHelper.Error($"[ChessBuff-WARNING] 未处理的triggerType类型=[{PEDPBELODOD}] // 看到这个请at相关程序");
				break;
			}
		}
		if (ChessDebug.DBGPrintBuff)
		{
			LoggerHelper.Info("[ChessBuff] Buff条件判断结果=>[" + (flag ? "通过" : "不通过") + "]");
		}
		return flag;
	}

	public void IKAMGBJGDDH()
	{
		int num = 0;
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			string text = item.Value?.DBFKIMHNINJ?.AFPLGHGFEIO;
			if (!string.IsNullOrEmpty(text))
			{
				int num2 = int.Parse(text);
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		HFDJAMHIMAA<EFEOGLDKDEB>().HBJIPEHDFBB(num);
	}

	public void MGENFCLAJHM(int JDIOPLGDMBD, MIDCHPOCOAJ IMJEPJKHLDA, int MOOIAKONNFG = 1, bool ENEANMHCBIP = false, uint BNOHMDCHBAM = 0u)
	{
		if (LKPKEOCIFAI.GJNPILPNENE.GetDataById(JDIOPLGDMBD) == null || FIMIHPJLJOI.Contains(JDIOPLGDMBD))
		{
			return;
		}
		NDFEELKFOCD nDFEELKFOCD = JLDFADONOKJ(JDIOPLGDMBD);
		if (nDFEELKFOCD == null)
		{
			FIMIHPJLJOI.Add(JDIOPLGDMBD);
			nDFEELKFOCD = new NDFEELKFOCD(JDIOPLGDMBD, this, IMJEPJKHLDA, MOOIAKONNFG, ENEANMHCBIP, BNOHMDCHBAM);
			ILMNDEBNCNG.Add(JDIOPLGDMBD, nDFEELKFOCD);
			FIMIHPJLJOI.Remove(JDIOPLGDMBD);
			NDFEELKFOCD.JPEFIHEOBJL(JDIOPLGDMBD);
			KNDBDCBBPOH(0, new FDCMMMEJFPM(ICNBOCJADDK.Acquire, new List<int> { JDIOPLGDMBD }));
			nDFEELKFOCD.HIKBLMGNBEH();
			KNDBDCBBPOH(15, new FDCMMMEJFPM(ICNBOCJADDK.OnEnterAttrInterval));
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.GlobalBuffLayerChanged, new List<int> { JDIOPLGDMBD, MOOIAKONNFG }));
		}
		else
		{
			for (int i = 0; i < MOOIAKONNFG; i++)
			{
				nDFEELKFOCD.PCAOGANCGPC();
			}
		}
	}

	private void COEDFJFOAKG()
	{
		foreach (NDFEELKFOCD item in ILMNDEBNCNG.Values.ToList())
		{
			item?.IEMCLILCILM();
		}
		KLMFBEDKCBC = true;
		foreach (KeyValuePair<int, NDFEELKFOCD> item2 in ILMNDEBNCNG)
		{
			if (item2.Value.MPGDGALNHOB == 0)
			{
				EMJOPPGDDKJ.Add(item2.Key);
			}
		}
		foreach (int item3 in EMJOPPGDDKJ)
		{
			ILMNDEBNCNG.get_Item(item3).FKBEHNIDJED();
			ILMNDEBNCNG.Remove(item3);
		}
		EMJOPPGDDKJ.Clear();
		KLMFBEDKCBC = false;
	}

	public void AOKLPJNCDHD(uint BNOHMDCHBAM)
	{
		if (BNOHMDCHBAM == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			if (item.Value.PFKHHCLLGDN.Contains(4) && item.Value.BBDOHCJJNOP == BNOHMDCHBAM)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			PBGBGPNEIGL(item2, 1, FEGCDGBOEAE: true);
		}
	}

	public void EEABDLONLCC(List<NDFEELKFOCD> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Clear();
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			JPFCMHEDDEJ.Add(item.Value);
		}
	}

	private void ILKAEMJBJMI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MIDCHPOCOAJ mIDCHPOCOAJ = IHIJNGMLPPK.PGLIFEADPLM as MIDCHPOCOAJ;
		uint? num = mIDCHPOCOAJ?.OKNPJEMAEGG;
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			MIDCHPOCOAJ fOGGPDJOKBP = item.Value.FOGGPDJOKBP;
			if ((fOGGPDJOKBP != null) ? (fOGGPDJOKBP.OKNPJEMAEGG == num) : (!num.HasValue))
			{
				item.Value.FOGGPDJOKBP = null;
			}
			item.Value.BGIAKABKKGO(mIDCHPOCOAJ);
		}
	}

	public override void PPDFDNHBAIB()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnBuffTriggerCond, IOBONFNBEOH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnEntityDie, ILKAEMJBJMI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnDamage, ACHPIPCFJII);
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			item.Value.FKBEHNIDJED();
		}
		ILMNDEBNCNG.Clear();
	}

	public void JPHMAELECHF(int LCHEENAAGGA, int CDNEHIJFFOK = 0)
	{
		int num = 0;
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			NDFEELKFOCD value = item.Value;
			if (value.PFKHHCLLGDN.Contains(LCHEENAAGGA))
			{
				value.MAJGKFIAEMH();
				num++;
			}
			if (CDNEHIJFFOK > 0 && num >= CDNEHIJFFOK)
			{
				break;
			}
		}
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		base.ODMOPHHJKIN(PHLIBECGKMO);
		COEDFJFOAKG();
		KNDBDCBBPOH(3);
	}

	public int BFFGMMEHEDI(int NBEMDNHEFHO)
	{
		int num = 0;
		foreach (KeyValuePair<int, NDFEELKFOCD> item in ILMNDEBNCNG)
		{
			NDFEELKFOCD value = item.Value;
			num += (value.PFKHHCLLGDN.Contains(NBEMDNHEFHO) ? 1 : 0);
		}
		return num;
	}

	private void ACHPIPCFJII(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM == KFNJFGGPNCE)
		{
			EBGNGKKJCNG = IHIJNGMLPPK.NGKDJOAJPGD as MIDCHPOCOAJ;
		}
	}
}
