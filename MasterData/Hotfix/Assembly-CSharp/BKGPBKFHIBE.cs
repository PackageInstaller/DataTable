using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class BKGPBKFHIBE : CFDNFMMILMM, IMACBEIAMOK.CMIKBIPJAIL
{
	[CompilerGenerated]
	private sealed class JJKJIGBIKBG
	{
		public BHJKFCLIGPC data;

		public HBLOAPNMMHD battleTarget;

		public HOOKCBGHHLC skillData;

		public BKGPBKFHIBE _003C_003E4__this;

		internal void FLHOBJNEJKB()
		{
			if (_003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD == _003C_003E4__this)
			{
				_003C_003E4__this.OGAHJJLDFAI.BNDCHBCLCDI(data, battleTarget, skillData);
			}
		}

		public JJKJIGBIKBG()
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
	private sealed class KEAIGDOPFNA
	{
		public BKGPBKFHIBE _003C_003E4__this;

		public NCNLJOAEJGK targetGrid;

		public KEAIGDOPFNA()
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
	private sealed class BNJPHOEONCM
	{
		public BHJKFCLIGPC data;

		public KEAIGDOPFNA CS_0024_003C_003E8__locals1;

		public BNJPHOEONCM()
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

		internal void OHLLDCOJHHK()
		{
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD != CS_0024_003C_003E8__locals1._003C_003E4__this)
			{
				return;
			}
			Singleton<OGNDAJIEOHA>.Instance.HDJBLLMJFGP = data;
			if (data.BPICINGCFAP(CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA.GPNEDNDNELJ, out var GJDBMFBMHBB))
			{
				if (!GJDBMFBMHBB.BPILEHJOEJO)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101204u, CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA.GPNEDNDNELJ, data);
					Singleton<MessageSystemEx>.Instance.SendMessage(101166u, CS_0024_003C_003E8__locals1.targetGrid.GPNEDNDNELJ, CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101212u, CS_0024_003C_003E8__locals1.targetGrid.GPNEDNDNELJ, CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA);
				}
			}
		}
	}

	private GEDOJPFMCMG IOGFBKLIEBA;

	private Dictionary<uint, PJLBEMJEBEL> NLAJEPPFENG = new Dictionary<uint, PJLBEMJEBEL>();

	private Dictionary<uint, GLKMFDJKPKJ> BGLFEIPLHLG = new Dictionary<uint, GLKMFDJKPKJ>();

	private List<uint> HJFNENOOJGI = new List<uint>();

	[CompilerGenerated]
	private bool JEPEGGDEANF__BackingField = true;

	private bool JOFLMEIICNA;

	public override bool PBGMBLADPAK
	{
		[CompilerGenerated]
		get
		{
			return JEPEGGDEANF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			JEPEGGDEANF__BackingField = value;
		}
	}

	protected override bool DNHHJFMMIDH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (KLEKEKBHFIK is HKGPJAKNMDP pAICNDDONKG)
		{
			int mMABMKNFHBL = (int)((DNJBEJGCEKM)LCHDHKPOFMB).NGKDJOAJPGD;
			IDDJCDEKACM.FAACLMAMNKB fAACLMAMNKB = new IDDJCDEKACM.FAACLMAMNKB
			{
				PAICNDDONKG = pAICNDDONKG,
				MMABMKNFHBL = mMABMKNFHBL,
				LCHDHKPOFMB = IOGFBKLIEBA.BHHDFGNPJGE
			};
			OBOONDNMPED<ONCJJGHGGDK>(fAACLMAMNKB);
		}
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		OGNDAJIEOHA oGNDAJIEOHA = IMGJCKONECM;
		oGNDAJIEOHA.MPENGFBMNJI = oGNDAJIEOHA.JONCJHGAKLE;
		IOGFBKLIEBA = oGNDAJIEOHA.JONCJHGAKLE;
		IIGMGOMOBJO(LCHDHKPOFMB as NCNLJOAEJGK);
		IMGJCKONECM.BMOOKBGPDKJ = LCHDHKPOFMB as NCNLJOAEJGK;
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		OBLFJLMNIND(ABMFGNDBCDL.SettingBtn, ABMFGNDBCDL.RoundTrans, ABMFGNDBCDL.AutoCombatBtn, ABMFGNDBCDL.CameraBtn, ABMFGNDBCDL.UnitInfo, ABMFGNDBCDL.RoundOverBtn, ABMFGNDBCDL.RoleList, ABMFGNDBCDL.TurnBackBtn, ABMFGNDBCDL.TacticSkill, ABMFGNDBCDL.NamePlate, ABMFGNDBCDL.BossNameplate, ABMFGNDBCDL.StandByBtn, ABMFGNDBCDL.StageStepList, ABMFGNDBCDL.GuideInfoBtn, ABMFGNDBCDL.SpecialCmdBtn, ABMFGNDBCDL.PlayerSkillList, ABMFGNDBCDL.ConcentrationEnergy, ABMFGNDBCDL.RoundCount, ABMFGNDBCDL.CountDown, ABMFGNDBCDL.AffixBuff, ABMFGNDBCDL.Score, ABMFGNDBCDL.Energy, ABMFGNDBCDL.SubStage);
		if (IOGFBKLIEBA == null || IOGFBKLIEBA != Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI || (INEKKKBCCKI.LHGGJCBBHBA != this && !(INEKKKBCCKI.LHGGJCBBHBA is IALCCEACIJG)))
		{
			NLAJEPPFENG.Clear();
			BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
			bACPBJAAMDE.IPKFIHBCGGK();
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.NormalMoveRange, DKEGFJLECIO.MGILGFPAGAG());
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.NormalPrepareMove, DKEGFJLECIO.JONCJHGAKLE());
			bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.EnemyUnselected, DKEGFJLECIO.JJMHIANHHKO());
			bACPBJAAMDE.BDPEEKGNCAP();
			foreach (GLKMFDJKPKJ item in bACPBJAAMDE.OAALINCDLDD())
			{
				if (NLAJEPPFENG.ContainsKey(item.BHHDFGNPJGE.GPNEDNDNELJ) && item.GODBDPCIMGN >= NLAJEPPFENG.get_Item(item.BHHDFGNPJGE.GPNEDNDNELJ))
				{
					NLAJEPPFENG.set_Item(item.BHHDFGNPJGE.GPNEDNDNELJ, item.GODBDPCIMGN);
				}
				else if (!NLAJEPPFENG.ContainsKey(item.BHHDFGNPJGE.GPNEDNDNELJ))
				{
					NLAJEPPFENG.Add(item.BHHDFGNPJGE.GPNEDNDNELJ, item.GODBDPCIMGN);
				}
			}
		}
		else
		{
			HJFNENOOJGI.Clear();
			BGLFEIPLHLG.Clear();
			BACPBJAAMDE bACPBJAAMDE2 = Singleton<BACPBJAAMDE>.Instance;
			bACPBJAAMDE2.IPILJGLIIAC();
			bACPBJAAMDE2.MMEPKKIGJPF(PJLBEMJEBEL.NormalMoveRange, DKEGFJLECIO.JHJHHFMILIF());
			bACPBJAAMDE2.MMEPKKIGJPF(PJLBEMJEBEL.NormalPrepareMove, DKEGFJLECIO.JONCJHGAKLE());
			bACPBJAAMDE2.MMEPKKIGJPF(PJLBEMJEBEL.EnemyUnselected, DKEGFJLECIO.JJMHIANHHKO());
			foreach (GLKMFDJKPKJ item2 in bACPBJAAMDE2.OAALINCDLDD())
			{
				if (BGLFEIPLHLG.ContainsKey(item2.BHHDFGNPJGE.GPNEDNDNELJ) && item2.GODBDPCIMGN >= BGLFEIPLHLG.get_Item(item2.BHHDFGNPJGE.GPNEDNDNELJ).GODBDPCIMGN)
				{
					BGLFEIPLHLG.set_Item(item2.BHHDFGNPJGE.GPNEDNDNELJ, item2);
				}
				else if (!BGLFEIPLHLG.ContainsKey(item2.BHHDFGNPJGE.GPNEDNDNELJ))
				{
					BGLFEIPLHLG.Add(item2.BHHDFGNPJGE.GPNEDNDNELJ, item2);
				}
			}
			foreach (KeyValuePair<uint, GLKMFDJKPKJ> item3 in BGLFEIPLHLG)
			{
				if (NLAJEPPFENG.ContainsKey(item3.Key))
				{
					if (NLAJEPPFENG.get_Item(item3.Key) != item3.Value.GODBDPCIMGN)
					{
						NLAJEPPFENG.set_Item(item3.Key, item3.Value.GODBDPCIMGN);
						HJFNENOOJGI.Add(item3.Key);
					}
				}
				else
				{
					NLAJEPPFENG.Add(item3.Key, item3.Value.GODBDPCIMGN);
					HJFNENOOJGI.Add(item3.Key);
				}
			}
			bACPBJAAMDE2.CILHIMBHFAP(HJFNENOOJGI);
		}
		FEGJJICOOGI();
		OGAHJJLDFAI.KENCNNBIKJC();
		OGAHJJLDFAI.MKJLPLIHIKD(0.25f);
		List<GLKMFDJKPKJ> list = global::CBJBMMNFNCJ<List<GLKMFDJKPKJ>>.BPNNBLKPKGL();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> list3 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		list.Clear();
		list2.Clear();
		list3.Clear();
		DKEGFJLECIO.MMBIELECOEG(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill)).HKKOALHFELP(list, list2, list3);
		foreach (GLKMFDJKPKJ item4 in list)
		{
			KJJGJOKJEMG pAPJDGEPNMB = NLBEPDOOAID.HGMNMKINKCG(item4.HLONCDAPKEE);
			OGAHJJLDFAI.LBHGLHODKDM(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill), new HBLOAPNMMHD(item4.HLONCDAPKEE.GPNEDNDNELJ, pAPJDGEPNMB));
		}
		OGAHJJLDFAI.IGHCBNJGGLN(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.GPNEDNDNELJ);
		OGAHJJLDFAI.FILMOOKAFFC(Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.GPNEDNDNELJ, 0L);
		global::CBJBMMNFNCJ<List<GLKMFDJKPKJ>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list3);
		HDFOBHCJJOI(IMGJCKONECM.JEGKFCOOABH, ALLDNCIAOMD: false, BPEPMPBCMNJ: true);
		Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
		CBMEHAFJMCH();
		POPCJDFNNHP();
		Singleton<MessageSystemEx>.Instance.SendMessage(669u, this, IMGJCKONECM.BMOOKBGPDKJ);
	}

	private void FEGJJICOOGI()
	{
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		bACPBJAAMDE.KGLBMNBHBCE();
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.Normal, DKEGFJLECIO.MMBIELECOEG(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill, EPFPBNPACOM: true)));
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.UnattackLine, DKEGFJLECIO.DBBHCOPFNKP(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill, EPFPBNPACOM: true)));
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.AllEnemyAttack, DKEGFJLECIO.LHFEALLPCNL(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE));
		bACPBJAAMDE.FOCODIFONDK();
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		if (JOFLMEIICNA)
		{
			Singleton<BACPBJAAMDE>.Instance.MILMHEPDKCJ();
		}
		Singleton<BACPBJAAMDE>.Instance.KGLBMNBHBCE();
		if (PPDCFMMNJGJ != null)
		{
			if (!(PPDCFMMNJGJ is KBJFLCJLIIA) && !(PPDCFMMNJGJ is IDDJCDEKACM) && !(PPDCFMMNJGJ is IDCPCFKHGDE) && IOGFBKLIEBA is HCMEGELGGDA fEDDJPKOJIM)
			{
				LHJJAIIBOKM(fEDDJPKOJIM, !(PPDCFMMNJGJ is IINJNLJECNL));
			}
			if (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE is HDNNIADDKFP && IOGFBKLIEBA is HCMEGELGGDA fEDDJPKOJIM2)
			{
				LHJJAIIBOKM(fEDDJPKOJIM2, EJOMBMBEGEK: true);
			}
			if (!(PPDCFMMNJGJ is BKGPBKFHIBE))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(619u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(101153u, null);
				List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				foreach (KeyValuePair<uint, PJLBEMJEBEL> item in NLAJEPPFENG)
				{
					if (item.Value == PJLBEMJEBEL.NormalPrepareMove)
					{
						list.Add(item.Key);
					}
				}
				foreach (uint item2 in list)
				{
					if (NLAJEPPFENG.ContainsKey(item2))
					{
						NLAJEPPFENG.set_Item(item2, PJLBEMJEBEL.NormalMoveRange);
					}
				}
				global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			}
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (PPDCFMMNJGJ == null || (!(PPDCFMMNJGJ is KBEABDFFONN) && !(PPDCFMMNJGJ is IDKCPCIGGPF) && !(PPDCFMMNJGJ is BKGPBKFHIBE) && !(PPDCFMMNJGJ is ONCJJGHGGDK)))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101179u, null);
		}
		OGAHJJLDFAI.EJBPJGBPKNC();
		IOGFBKLIEBA = null;
		CAIIBMFCNHO();
		PIHGHGCMMEA = default;
	}

	private void IIGMGOMOBJO(NCNLJOAEJGK NBFCCOJHGKC)
	{
		KEAIGDOPFNA kEAIGDOPFNA = new KEAIGDOPFNA();
		kEAIGDOPFNA._003C_003E4__this = this;
		kEAIGDOPFNA.targetGrid = NBFCCOJHGKC;
		if (!(IOGFBKLIEBA is HCMEGELGGDA hCMEGELGGDA))
		{
			return;
		}
		if (IOGFBKLIEBA.HPMLIOLJFFH == StageSide.Player1)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101166u, kEAIGDOPFNA.targetGrid.GPNEDNDNELJ, IOGFBKLIEBA);
		}
		if (kEAIGDOPFNA.targetGrid == null || kEAIGDOPFNA.targetGrid == hCMEGELGGDA.BHHDFGNPJGE)
		{
			return;
		}
		JOFLMEIICNA = Singleton<BACPBJAAMDE>.Instance.MFOOBDPLJHG(kEAIGDOPFNA.targetGrid.GPNEDNDNELJ);
		LOFFNBDMICK lOFFNBDMICK = hCMEGELGGDA.DJBJAINKOFD.NJHGAEGMDOC(kEAIGDOPFNA.targetGrid.GPNEDNDNELJ);
		if (lOFFNBDMICK != null && lOFFNBDMICK.CJGGMGEDAPJ.Count > 1)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(507u, this, kEAIGDOPFNA.targetGrid);
			hCMEGELGGDA.DPHOLKCILLN(lOFFNBDMICK);
			OGAHJJLDFAI.BOBFNLLPMAB().FJCKNDEFDKB(hCMEGELGGDA, lOFFNBDMICK.CJGGMGEDAPJ, (hCMEGELGGDA.MJKKDIJGFNA & PNPHCOMDJDL.eFly) != 0);
			Vector3 vector = lOFFNBDMICK.CJGGMGEDAPJ.get_Item(lOFFNBDMICK.CJGGMGEDAPJ.Count - 1).FIKBKOKEOIB - lOFFNBDMICK.CJGGMGEDAPJ.get_Item(lOFFNBDMICK.CJGGMGEDAPJ.Count - 2).FIKBKOKEOIB;
			JEMOHMDKCNI jEMOHMDKCNI = hCMEGELGGDA.JEMOHMDKCNI;
			if (jEMOHMDKCNI != null && jEMOHMDKCNI.CIENNEBFEHB.IOFEFLCDKNN == 102)
			{
				List<NCNLJOAEJGK> cJGGMGEDAPJ = lOFFNBDMICK.CJGGMGEDAPJ;
				Vector3 vector2 = hCMEGELGGDA.JILALONNJLE.KEDKDBNFCJF;
				Vector3 hJLOLBKCMOJ = GLOHNDDICHG.FALOGGGHMHL(cJGGMGEDAPJ.get_Item(0), cJGGMGEDAPJ.get_Item(1));
				LAPHFPGPNCG.ADMKOEIFFIG aDMKOEIFFIG = LAPHFPGPNCG.BHHCPANKCJP(cJGGMGEDAPJ, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ(), Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE);
				if (LAPHFPGPNCG.EAKPCJEAFDO(vector2, hJLOLBKCMOJ, aDMKOEIFFIG == LAPHFPGPNCG.ADMKOEIFFIG.LongMove, cJGGMGEDAPJ.Count))
				{
					vector = vector2;
				}
			}
			Singleton<INKLJKHHPFJ>.Instance.BMKMIBILAKP(hCMEGELGGDA, kEAIGDOPFNA.targetGrid, vector.normalized);
			float num = (float)LKPKEOCIFAI.CAHFMCNKGKL.NIOFGNPMMPK;
			if (num >= 0f)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221032u, Vector3.Lerp(hCMEGELGGDA.HCPKAHOHHNO.DNDDFBCEICN, kEAIGDOPFNA.targetGrid.DNDDFBCEICN, num), 0f);
			}
		}
		else
		{
			Debug.LogError($"预期外错误，预移动到错误的格子{kEAIGDOPFNA.targetGrid}!");
		}
		if (IOGFBKLIEBA.HPMLIOLJFFH != StageSide.Player1 || !IOGFBKLIEBA.BPILEHJOEJO)
		{
			return;
		}
		BNJPHOEONCM CS_0024_003C_003E8__locals14 = new BNJPHOEONCM();
		CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1 = kEAIGDOPFNA;
		_ = CBNFIGPGPBK;
		CS_0024_003C_003E8__locals14.data = new BHJKFCLIGPC(IOGFBKLIEBA.GPNEDNDNELJ, IOGFBKLIEBA.BHHDFGNPJGE.GPNEDNDNELJ, null);
		CS_0024_003C_003E8__locals14.data.FGEFFEPEOPC(() =>
		{
			if (CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD == CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this)
			{
				Singleton<OGNDAJIEOHA>.Instance.HDJBLLMJFGP = CS_0024_003C_003E8__locals14.data;
				if (CS_0024_003C_003E8__locals14.data.BPICINGCFAP(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA.GPNEDNDNELJ, out var GJDBMFBMHBB))
				{
					if (!GJDBMFBMHBB.BPILEHJOEJO)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(101204u, CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA.GPNEDNDNELJ, CS_0024_003C_003E8__locals14.data);
						Singleton<MessageSystemEx>.Instance.SendMessage(101166u, CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.targetGrid.GPNEDNDNELJ, CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(101212u, CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.targetGrid.GPNEDNDNELJ, CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.IOGFBKLIEBA);
					}
				}
			}
		});
	}

	protected override void NADJLGBDPEA()
	{
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, OFGNKHJOEGG, OGAHJJLDFAI.HFFOFCMHGFD.FMGMHBBEBEN);
		DLABKOKAJFO(LFIFFNBAGPJ.LeftStick, EEKJOGPGJKA, EEKJOGPGJKA, null, OHAMIDKEPBF.KFEPNBEHGIC);
		LLEMICGKENB();
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, GCCEGALNOJC, OGAHJJLDFAI.HFFOFCMHGFD.HPPMBBODHHI, true);
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, APDNCMIHOPG, OGAHJJLDFAI.HFFOFCMHGFD.EEHJIJJPPFG);
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, LKLPABHHLLM, OGAHJJLDFAI.GNOIKLMHKHD.CICFIDPHPJN.MMAJLGKFDCO);
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, OJAJCFAFDHK, OGAHJJLDFAI.HFFOFCMHGFD.BKKGLMJACOF);
	}

	protected override void HFDGBLJPNLO(NCNLJOAEJGK AHPBDLGGLLM)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > 98)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: ldloca 31 (out-of-bounds)*/;
		/*Error: End of method reached without returning.*/;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(5001203u, IBMCOMEDLOB);
	}

	public bool GFJOFAGGKLH(KeyCode ENOPGNALLNL)
	{
		if (ENOPGNALLNL == KeyCode.Mouse1)
		{
			OBOONDNMPED<FAEAPMFPLHK>();
			return true;
		}
		return false;
	}

	private void CBMEHAFJMCH()
	{
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.BHHDFGNPJGE;
		if (nCNLJOAEJGK == null)
		{
			return;
		}
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		List<DGBHFPIMCAC> list = global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.BPNNBLKPKGL();
		list.Clear();
		mLGCBFDMNPA.HCLHDBKIEJN.HAAKBDOIDJP(nCNLJOAEJGK.GPNEDNDNELJ, list);
		foreach (DGBHFPIMCAC item in list)
		{
			if (item.FNPEKDGCHHJ)
			{
				continue;
			}
			LJDMKEIMDCM lJDMKEIMDCM = item.GNMPEMELNBJ;
			if (lJDMKEIMDCM == null || lJDMKEIMDCM.ONFJGBJDNOF == 0)
			{
				continue;
			}
			string text = lJDMKEIMDCM.BKKGNJFELDE;
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			int[] array = text.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
			foreach (int num in array)
			{
				JJKJIGBIKBG CS_0024_003C_003E8__locals15 = new JJKJIGBIKBG();
				CS_0024_003C_003E8__locals15._003C_003E4__this = this;
				CS_0024_003C_003E8__locals15.skillData = LKPKEOCIFAI.FHDAGNCLMFK(num);
				if (CS_0024_003C_003E8__locals15.skillData == null)
				{
					continue;
				}
				HKGPJAKNMDP pAICNDDONKG = new HKGPJAKNMDP((int)CS_0024_003C_003E8__locals15.skillData.BJHIGAPDGBP);
				CS_0024_003C_003E8__locals15.data = new BHJKFCLIGPC(item.GPNEDNDNELJ, item.BHHDFGNPJGE.GPNEDNDNELJ, pAICNDDONKG);
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
				KJJGJOKJEMG pAPJDGEPNMB = NLBEPDOOAID.HGMNMKINKCG(gEDOJPFMCMG);
				CS_0024_003C_003E8__locals15.battleTarget = new HBLOAPNMMHD(gEDOJPFMCMG.GPNEDNDNELJ, pAPJDGEPNMB);
				CS_0024_003C_003E8__locals15.data.MLCBIPNBJLE(CS_0024_003C_003E8__locals15.battleTarget);
				CS_0024_003C_003E8__locals15.data.PPHILCJANAB(() =>
				{
					if (CS_0024_003C_003E8__locals15._003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD == CS_0024_003C_003E8__locals15._003C_003E4__this)
					{
						CS_0024_003C_003E8__locals15._003C_003E4__this.OGAHJJLDFAI.BNDCHBCLCDI(CS_0024_003C_003E8__locals15.data, CS_0024_003C_003E8__locals15.battleTarget, CS_0024_003C_003E8__locals15.skillData);
					}
				});
			}
		}
		global::CBJBMMNFNCJ<List<DGBHFPIMCAC>>.ReleaseGlobal(list);
	}

	protected override bool ENKPPBOPDPI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
	{
		BIGJNAILOBD bIGJNAILOBD = PHPAOEICILE(CDNBFBNDOAL);
		if (bIGJNAILOBD == null || bIGJNAILOBD.AGHNAALGNHN != 1)
		{
			PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(NKKIJGDCLGA.NKAPEHMHMDB, mCFCFONAKIL, CDNBFBNDOAL.x, CDNBFBNDOAL.y, out var _);
			if (nCNLJOAEJGK != null && IOGFBKLIEBA.BHHDFGNPJGE.GPNEDNDNELJ == nCNLJOAEJGK.GPNEDNDNELJ)
			{
				CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB, GCKPICGHAPN: true);
				return true;
			}
			GEDOJPFMCMG gEDOJPFMCMG = IDGHBMPFMMN(nCNLJOAEJGK, CDNBFBNDOAL);
			if (gEDOJPFMCMG != null)
			{
				if (gEDOJPFMCMG == IMGJCKONECM.JONCJHGAKLE)
				{
					CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB, GCKPICGHAPN: true);
				}
				HELCBHNOENN(gEDOJPFMCMG, gEDOJPFMCMG.HCPKAHOHHNO);
				return true;
			}
			if (!GKFFAPOOCAE(nCNLJOAEJGK, CDNBFBNDOAL) && EOAOECNMBGA(nCNLJOAEJGK, IMGJCKONECM.JONCJHGAKLE) && ECHJFAECAOC(IMGJCKONECM.JONCJHGAKLE))
			{
				HDFOBHCJJOI(nCNLJOAEJGK);
				CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.IIFMBBNKOKF, GCKPICGHAPN: true);
				OBOONDNMPED<BKGPBKFHIBE>(nCNLJOAEJGK);
				return true;
			}
		}
		CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.HBBMLBNBLFA, GCKPICGHAPN: true);
		OBOONDNMPED<FAEAPMFPLHK>();
		return base.ENKPPBOPDPI(CDNBFBNDOAL, CBGFDCIAHJH);
	}
}
