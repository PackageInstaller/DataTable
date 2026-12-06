using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class JIOPDPDJLNI
{
	public class BMOOEHNENHL
	{
		public class JGFEMAKFLDD
		{
			private GameObject OJBADDCFKGM;

			private GameObject AJOMEGFBEIP;

			public MNLCOEFAPKJ JJHLGMKGBHG;

			private Transform[] FPOPMBHAPEJ;

			public KIGIFPPMDJM HIBCKBEGEIM;

			public KIOINEHAAON KDNJPDGFNFE;

			private NCNLJOAEJGK AHPBDLGGLLM;

			private Vector2 MICLJJNHJEA;

			private DCDGFNLILCJ PELPPLCKDFP;

			private int MNAOCKNNLIP;

			public long KKKOOFAJKLH;

			public int FENKHJDMABL;

			public uint MOMEFAKPFBL;

			private bool KOKEKJAEJKP = true;

			public bool JEKKLONAJKK => KOKEKJAEJKP;

			protected static Vector3 KICGFNFLBHF(string GNHCMGKECDM)
			{
				if (GNHCMGKECDM == string.Empty || GNHCMGKECDM == "")
				{
					return Vector3.zero;
				}
				if (GNHCMGKECDM.StartsWith("(") && GNHCMGKECDM.EndsWith(")"))
				{
					GNHCMGKECDM = GNHCMGKECDM.Substring(1, GNHCMGKECDM.Length - 2);
				}
				string[] array = GNHCMGKECDM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length == 3)
				{
					return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				UnityEngine.Debug.LogErrorFormat("Invalid string to convert! got {0},expect x,y,z or (x,y,z)", GNHCMGKECDM);
				return Vector3.zero;
			}

			public void AEBPGIHNDFO(bool JMIBAFKJDJF)
			{
				AJOMEGFBEIP?.SetActive(JMIBAFKJDJF);
				for (int i = 0; i < FPOPMBHAPEJ?.Length; i++)
				{
					bool active = JMIBAFKJDJF && i + 1 == MNAOCKNNLIP;
					FPOPMBHAPEJ[i]?.gameObject.SetActive(active);
				}
			}

			public void OOIDHEDCGJI(int AFBCAAPGAIL)
			{
				if (FPOPMBHAPEJ == null)
				{
					return;
				}
				for (int i = 0; i < FPOPMBHAPEJ.Length; i++)
				{
					bool active = i + 1 == AFBCAAPGAIL;
					if (FPOPMBHAPEJ[i] != null && FPOPMBHAPEJ[i].gameObject != null)
					{
						FPOPMBHAPEJ[i].gameObject.SetActive(active);
					}
				}
				MNAOCKNNLIP = AFBCAAPGAIL;
			}

			public void GCOIBHGFMOC()
			{
				Array.Clear(FPOPMBHAPEJ, 0, FPOPMBHAPEJ.Length);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OJBADDCFKGM);
				PELPPLCKDFP?.CMDIPCEEPHO();
				((BOJFGPGNBNC)JJHLGMKGBHG.JILALONNJLE).DJEOCHIHJOH.DisableAllEvents = false;
				JJHLGMKGBHG.GCOIBHGFMOC();
				if (FENKHJDMABL != 0)
				{
					DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(729u, AHPBDLGGLLM.GPNEDNDNELJ);
					dNJBEJGCEKM.HPBNKJPDKIC("IsShow", (object)false);
					Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
				}
			}

			public void JGGKBCKPODB()
			{
				AJOMEGFBEIP = Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.ONKDMFNPBJA.EEHDNOKMDPB("enemy_spawn_light_pillar");
				if (AJOMEGFBEIP == null)
				{
					AJOMEGFBEIP = Singleton<JIHMNDGPNMF>.Instance.ODLEAPGENCK("enemy_spawn_light_pillar");
				}
				if (AJOMEGFBEIP != null)
				{
					AJOMEGFBEIP.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
				}
				EffectAudioComponent component = AJOMEGFBEIP.GetComponent<EffectAudioComponent>();
				if (component != null)
				{
					component.PADJHECFOCO();
				}
				AJOMEGFBEIP.transform.position = AHPBDLGGLLM.DNDDFBCEICN;
				AJOMEGFBEIP.transform.localScale = new Vector3(MICLJJNHJEA.x, 1f, MICLJJNHJEA.y);
			}

			public void FNOIKKDCHEK()
			{
				KOKEKJAEJKP = false;
				JJHLGMKGBHG.HKCDNOJILOK();
				if (OJBADDCFKGM != null)
				{
					OJBADDCFKGM.SetActive(value: false);
				}
			}

			public void HPDBDPIAAIJ()
			{
				if (OJBADDCFKGM != null && AHPBDLGGLLM != null)
				{
					OJBADDCFKGM.transform.position = AHPBDLGGLLM.DNDDFBCEICN;
				}
				if (JJHLGMKGBHG != null)
				{
					JJHLGMKGBHG.HPDBDPIAAIJ();
				}
			}

			public void MGAFCGNBLHG()
			{
				KOKEKJAEJKP = true;
				JJHLGMKGBHG?.KBJKNDFOAPD();
				if (OJBADDCFKGM != null)
				{
					OJBADDCFKGM.SetActive(value: true);
				}
			}

			public JGFEMAKFLDD(NCNLJOAEJGK AHPBDLGGLLM, Vector2 MICLJJNHJEA, long DONIJOKCEHD, StageSide GIFOENHFMNF, uint CKMIEHPKJPO, int KKGHFGOJGPJ, uint KFHKDLHKMLC)
			{
				MOMEFAKPFBL = KFHKDLHKMLC;
				FENKHJDMABL = KKGHFGOJGPJ;
				HIBCKBEGEIM = null;
				this.AHPBDLGGLLM = AHPBDLGGLLM;
				this.MICLJJNHJEA = MICLJJNHJEA;
				ELCJBMGILCA eLCJBMGILCA = null;
				OCIFEJLGGIK dataById = LKPKEOCIFAI.HCHDPELNDEK.GetDataById(DONIJOKCEHD);
				if (dataById == null)
				{
					return;
				}
				if (CKMIEHPKJPO != 0)
				{
					eLCJBMGILCA = HOMJKCMHFCE.JBPLKBONFMA(CKMIEHPKJPO);
					if (Singleton<OGNDAJIEOHA>.Instance.GKEIOKFAKAH != null)
					{
						CNCNIMPHOAM.DMGPDFIBLNH(Singleton<OGNDAJIEOHA>.Instance.GKEIOKFAKAH.SpBuffChoosen, (int)eLCJBMGILCA.JMMBCAFFMFE, (IPJEBGDPLAL)Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB, out var AHIKPBMOKCN);
						HIBCKBEGEIM = HOMJKCMHFCE.BCAMEMFLENF(AHIKPBMOKCN);
					}
				}
				else
				{
					foreach (uint item in dataById.CJMNKOPNMGO)
					{
						eLCJBMGILCA = HOMJKCMHFCE.JBPLKBONFMA((int)item);
						if (eLCJBMGILCA.OFGOLHHNPDF.Contains(AHPBDLGGLLM.GPNEDNDNELJ))
						{
							int AHIKPBMOKCN2 = (int)eLCJBMGILCA.JMMBCAFFMFE;
							if (Singleton<OGNDAJIEOHA>.Instance.GKEIOKFAKAH != null)
							{
								CNCNIMPHOAM.DMGPDFIBLNH(Singleton<OGNDAJIEOHA>.Instance.GKEIOKFAKAH.SpBuffChoosen, (int)eLCJBMGILCA.JMMBCAFFMFE, (IPJEBGDPLAL)Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB, out AHIKPBMOKCN2);
							}
							HIBCKBEGEIM = HOMJKCMHFCE.BCAMEMFLENF(AHIKPBMOKCN2);
							break;
						}
					}
				}
				if (HIBCKBEGEIM == null)
				{
					UnityEngine.Debug.LogError($"怪物组Id：{DONIJOKCEHD}，不包含Grid点，GridId为：{AHPBDLGGLLM}，请联系策划看看刷怪预警事件的配置错误");
					return;
				}
				JJHLGMKGBHG = MNLCOEFAPKJ.EAJEKGOBDFD(0, HIBCKBEGEIM.IHCHOJFOAAJ, BNAHFCALABP: false, AHPBDLGGLLM.GPNEDNDNELJ, DGFNGDCIDMG: false, EHOBNAJBCIL: false, KHLPPBLHHFP: false, 1);
				JJHLGMKGBHG.KBJKNDFOAPD();
				BOJFGPGNBNC bOJFGPGNBNC = (BOJFGPGNBNC)JJHLGMKGBHG.JILALONNJLE;
				bOJFGPGNBNC.DJEOCHIHJOH.DisableAllEvents = true;
				bOJFGPGNBNC.PPLFOJFOEFD.GBJJDCJBILI = true;
				if (GIFOENHFMNF != StageSide.Player1)
				{
					PELPPLCKDFP = JJHLGMKGBHG.IJOOOINHKPJ();
				}
				((GameObject)JJHLGMKGBHG.JILALONNJLE.JLJJLHALGAD).transform.localEulerAngles = KICGFNFLBHF(eLCJBMGILCA.LLKOLAIIBDB);
				Collider[] componentsInChildren = ((GameObject)JJHLGMKGBHG.JILALONNJLE.JLJJLHALGAD).GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
				KDNJPDGFNFE = KIOINEHAAON.MPENGAFKFIL(JPEBBLBBPFD.HKLKNDGMIDF((GameObject)JJHLGMKGBHG.JILALONNJLE.JLJJLHALGAD, KLFLCLAAAAC.eEnemyWarning, StageSide.Player2, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat));
				OJBADDCFKGM = Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.ONKDMFNPBJA.EEHDNOKMDPB("GridSfx/GridEnemy_01");
				if (OJBADDCFKGM == null)
				{
					OJBADDCFKGM = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridEnemy_01");
				}
				if (OJBADDCFKGM != null)
				{
					OJBADDCFKGM.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
				}
				Transform transform = OJBADDCFKGM.transform;
				transform.gameObject.SetActive(value: true);
				transform.position = AHPBDLGGLLM.DNDDFBCEICN;
				transform.localScale = new Vector3(MICLJJNHJEA.x, 1f, MICLJJNHJEA.y);
				FPOPMBHAPEJ = new Transform[3]
				{
					transform.Find("normal_01"),
					transform.Find("normal_02"),
					transform.Find("normal_03")
				};
			}

			public void DAOCNMIPNGO()
			{
				if (AJOMEGFBEIP != null || this != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AJOMEGFBEIP);
				}
			}

			public void PAGFAABHEIO()
			{
				PELPPLCKDFP?.CMDIPCEEPHO();
				((BOJFGPGNBNC)JJHLGMKGBHG.JILALONNJLE).DJEOCHIHJOH.DisableAllEvents = false;
				JJHLGMKGBHG?.GCOIBHGFMOC();
				if (FENKHJDMABL != 0)
				{
					DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(729u, AHPBDLGGLLM.GPNEDNDNELJ);
					dNJBEJGCEKM.HPBNKJPDKIC("IsShow", (object)false);
					Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
				}
				if (AJOMEGFBEIP != null)
				{
					Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.ONKDMFNPBJA.EDLJJHODPGI("enemy_spawn_light_pillar", AJOMEGFBEIP);
				}
				if (OJBADDCFKGM != null)
				{
					Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.ONKDMFNPBJA.EDLJJHODPGI("GridSfx/GridEnemy_01", OJBADDCFKGM);
				}
			}
		}

		private static global::CBJBMMNFNCJ<Dictionary<long, List<JGFEMAKFLDD>>> NOKJJKHJBED = new global::CBJBMMNFNCJ<Dictionary<long, List<JGFEMAKFLDD>>>(4);

		private static global::CBJBMMNFNCJ<List<JGFEMAKFLDD>> EBGHEKIPDHD = new global::CBJBMMNFNCJ<List<JGFEMAKFLDD>>(4);

		[CompilerGenerated]
		private int KJMAHEJAPCD__BackingField;

		[CompilerGenerated]
		private StageSide HENJPFANFNB__BackingField;

		public Dictionary<long, List<JGFEMAKFLDD>> JCHGGKEGMNB;

		public Dictionary<uint, JGFEMAKFLDD> HNBNCNKNJGN;

		[CompilerGenerated]
		private int EFBDLPDANGF__BackingField;

		[CompilerGenerated]
		private uint GAEPKAHEKPH__BackingField;

		public int PHGBEILDNCE
		{
			[CompilerGenerated]
			get
			{
				return KJMAHEJAPCD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KJMAHEJAPCD__BackingField = value;
			}
		}

		public StageSide GIFOENHFMNF
		{
			[CompilerGenerated]
			get
			{
				return HENJPFANFNB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HENJPFANFNB__BackingField = value;
			}
		}

		public int FENKHJDMABL
		{
			[CompilerGenerated]
			get
			{
				return EFBDLPDANGF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EFBDLPDANGF__BackingField = value;
			}
		}

		public uint MOMEFAKPFBL
		{
			[CompilerGenerated]
			get
			{
				return GAEPKAHEKPH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GAEPKAHEKPH__BackingField = value;
			}
		}

		public BMOOEHNENHL(List<GEHLNJOEFPL> ODGAOLHOFMP, int MFCKKAOJNPK, StageSide GPBLCCJOLGP, int KKGHFGOJGPJ, uint KFHKDLHKMLC)
		{
			PHGBEILDNCE = MFCKKAOJNPK;
			FENKHJDMABL = KKGHFGOJGPJ;
			MOMEFAKPFBL = KFHKDLHKMLC;
			GIFOENHFMNF = GPBLCCJOLGP;
			JCHGGKEGMNB = NOKJJKHJBED.KIOMHMGBHLJ();
			HNBNCNKNJGN = new Dictionary<uint, JGFEMAKFLDD>();
			PJMCJFAEDFP pJMCJFAEDFP = null;
			foreach (GEHLNJOEFPL item in ODGAOLHOFMP)
			{
				uint aDGAEJOCILH = item.ADGAEJOCILH;
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(aDGAEJOCILH);
				}
				long num = item.DONIJOKCEHD;
				JGFEMAKFLDD jGFEMAKFLDD = new JGFEMAKFLDD(MICLJJNHJEA: new Vector2(item.MICLJJNHJEA.x, item.MICLJJNHJEA.y), AHPBDLGGLLM: pJMCJFAEDFP.EFNOKNLJFLE(aDGAEJOCILH), DONIJOKCEHD: num, GIFOENHFMNF: GIFOENHFMNF, CKMIEHPKJPO: item.CKMIEHPKJPO, KKGHFGOJGPJ: KKGHFGOJGPJ, KFHKDLHKMLC: KFHKDLHKMLC);
				if (!JCHGGKEGMNB.TryGetValue(num, out var value))
				{
					value = EBGHEKIPDHD.KIOMHMGBHLJ();
					JCHGGKEGMNB.Add(num, value);
				}
				jGFEMAKFLDD.KKKOOFAJKLH = item.MGHIEECMJPG;
				if (FENKHJDMABL != 0)
				{
					DNJBEJGCEKM message = new DNJBEJGCEKM(729u, aDGAEJOCILH)
					{
						["EnemyActor"] = jGFEMAKFLDD.JJHLGMKGBHG,
						["IsShow"] = true,
						["SubStageIndex"] = KKGHFGOJGPJ,
						["HintId"] = KFHKDLHKMLC
					};
					Singleton<MessageSystemEx>.Instance.SendMessage(message);
				}
				HNBNCNKNJGN.set_Item(aDGAEJOCILH, jGFEMAKFLDD);
				value.Add(jGFEMAKFLDD);
			}
		}

		public void HPDBDPIAAIJ()
		{
			foreach (KeyValuePair<uint, JGFEMAKFLDD> item in HNBNCNKNJGN)
			{
				item.Value.HPDBDPIAAIJ();
			}
		}

		public void AEBPGIHNDFO(bool JMIBAFKJDJF)
		{
			foreach (KeyValuePair<long, List<JGFEMAKFLDD>> item in JCHGGKEGMNB)
			{
				foreach (JGFEMAKFLDD item2 in item.Value)
				{
					item2.AEBPGIHNDFO(JMIBAFKJDJF);
				}
			}
		}

		public void OOIDHEDCGJI(int CLJAGNNBCDP)
		{
			PHGBEILDNCE += CLJAGNNBCDP;
			foreach (KeyValuePair<long, List<JGFEMAKFLDD>> item in JCHGGKEGMNB)
			{
				foreach (JGFEMAKFLDD item2 in item.Value)
				{
					item2.OOIDHEDCGJI(PHGBEILDNCE);
				}
			}
		}

		public void PAGFAABHEIO()
		{
			foreach (KeyValuePair<long, List<JGFEMAKFLDD>> item in JCHGGKEGMNB)
			{
				foreach (JGFEMAKFLDD item2 in item.Value)
				{
					item2.PAGFAABHEIO();
				}
				item.Value.Clear();
			}
			JCHGGKEGMNB.Clear();
			NOKJJKHJBED.GCOIBHGFMOC(JCHGGKEGMNB);
		}

		public void GCOIBHGFMOC()
		{
			foreach (KeyValuePair<long, List<JGFEMAKFLDD>> item in JCHGGKEGMNB)
			{
				foreach (JGFEMAKFLDD item2 in item.Value)
				{
					item2.GCOIBHGFMOC();
				}
				item.Value.Clear();
			}
			JCHGGKEGMNB.Clear();
			NOKJJKHJBED.GCOIBHGFMOC(JCHGGKEGMNB);
		}

		public void CEDCNPPPBOH()
		{
			foreach (KeyValuePair<long, List<JGFEMAKFLDD>> item in JCHGGKEGMNB)
			{
				foreach (JGFEMAKFLDD item2 in item.Value)
				{
					item2.DAOCNMIPNGO();
				}
			}
		}

		public void HDKGIDBMJLI()
		{
			foreach (KeyValuePair<long, List<JGFEMAKFLDD>> item in JCHGGKEGMNB)
			{
				foreach (JGFEMAKFLDD item2 in item.Value)
				{
					item2.JGGKBCKPODB();
				}
			}
		}
	}

	public class HGNHKKBLAIO
	{
		private List<GameObject> IIIJNPMPIGH = new List<GameObject>();

		public void NIJCKENBIHJ()
		{
			foreach (GameObject item in IIIJNPMPIGH)
			{
				if (item != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
				}
			}
		}

		public void JGGKBCKPODB(long[] DIJFMJNGLNI)
		{
			foreach (long bJHIGAPDGBP in DIJFMJNGLNI)
			{
				HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(bJHIGAPDGBP);
				if (hCMEGELGGDA == null)
				{
					continue;
				}
				GameObject gameObject = Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.ONKDMFNPBJA.EEHDNOKMDPB("enemy_spawn_light_pillar");
				if (gameObject == null)
				{
					gameObject = Singleton<JIHMNDGPNMF>.Instance.ODLEAPGENCK("enemy_spawn_light_pillar");
					if (gameObject != null)
					{
						gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
					}
				}
				EffectAudioComponent component = gameObject.GetComponent<EffectAudioComponent>();
				if (component != null)
				{
					component.PADJHECFOCO();
				}
				gameObject.transform.position = hCMEGELGGDA.BHHDFGNPJGE.DNDDFBCEICN;
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				IIIJNPMPIGH.Add(gameObject);
			}
		}
	}

	public class MJJADGADKHA
	{
		public class LAILINOPNHP
		{
			public GameObject OJBADDCFKGM;

			private GameObject AJOMEGFBEIP;

			public MNLCOEFAPKJ JJHLGMKGBHG;

			private Transform[] FPOPMBHAPEJ;

			public KIGIFPPMDJM HIBCKBEGEIM;

			public KIOINEHAAON KDNJPDGFNFE;

			private NCNLJOAEJGK AHPBDLGGLLM;

			private Vector2 MICLJJNHJEA;

			private DCDGFNLILCJ PELPPLCKDFP;

			private int MNAOCKNNLIP;

			public LAILINOPNHP(NCNLJOAEJGK AHPBDLGGLLM, Vector2 MICLJJNHJEA, long MHNEDBJJAJC, StageSide GIFOENHFMNF)
			{
				HIBCKBEGEIM = null;
				this.AHPBDLGGLLM = AHPBDLGGLLM;
				this.MICLJJNHJEA = MICLJJNHJEA;
				HIBCKBEGEIM = HOMJKCMHFCE.BCAMEMFLENF(MHNEDBJJAJC);
				JJHLGMKGBHG = MNLCOEFAPKJ.EAJEKGOBDFD(0, HIBCKBEGEIM.IHCHOJFOAAJ, BNAHFCALABP: false, AHPBDLGGLLM.GPNEDNDNELJ, DGFNGDCIDMG: false, EHOBNAJBCIL: false, KHLPPBLHHFP: false, 1);
				JJHLGMKGBHG.KBJKNDFOAPD();
				((BOJFGPGNBNC)JJHLGMKGBHG.JILALONNJLE).DJEOCHIHJOH.DisableAllEvents = true;
				if (GIFOENHFMNF != StageSide.Player1)
				{
					PELPPLCKDFP = JJHLGMKGBHG.IJOOOINHKPJ();
				}
				((GameObject)JJHLGMKGBHG.JILALONNJLE.JLJJLHALGAD).transform.localEulerAngles = KICGFNFLBHF(string.Empty);
				Collider[] componentsInChildren = ((GameObject)JJHLGMKGBHG.JILALONNJLE.JLJJLHALGAD).GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
				KDNJPDGFNFE = KIOINEHAAON.MPENGAFKFIL(JPEBBLBBPFD.HKLKNDGMIDF((GameObject)JJHLGMKGBHG.JILALONNJLE.JLJJLHALGAD, KLFLCLAAAAC.eEnemyWarning, StageSide.Player2, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat));
				OJBADDCFKGM = (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridEnemy_01");
				if (OJBADDCFKGM != null)
				{
					OJBADDCFKGM.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
				}
				Transform transform = OJBADDCFKGM.transform;
				transform.position = AHPBDLGGLLM.DNDDFBCEICN;
				transform.localScale = new Vector3(MICLJJNHJEA.x, 1f, MICLJJNHJEA.y);
				FPOPMBHAPEJ = new Transform[3]
				{
					transform.Find("normal_01"),
					transform.Find("normal_02"),
					transform.Find("normal_03")
				};
			}

			public void JGGKBCKPODB()
			{
				AJOMEGFBEIP = Singleton<JIHMNDGPNMF>.Instance.ODLEAPGENCK("enemy_spawn_light_pillar");
				if (AJOMEGFBEIP != null)
				{
					AJOMEGFBEIP.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
					AJOMEGFBEIP.transform.position = AHPBDLGGLLM.DNDDFBCEICN;
					AJOMEGFBEIP.transform.localScale = new Vector3(MICLJJNHJEA.x, 1f, MICLJJNHJEA.y);
				}
			}

			public void DAOCNMIPNGO()
			{
				if (AJOMEGFBEIP != null || this != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AJOMEGFBEIP);
				}
			}

			protected static Vector3 KICGFNFLBHF(string GNHCMGKECDM)
			{
				if (GNHCMGKECDM == string.Empty || GNHCMGKECDM == "")
				{
					return Vector3.zero;
				}
				if (GNHCMGKECDM.StartsWith("(") && GNHCMGKECDM.EndsWith(")"))
				{
					GNHCMGKECDM = GNHCMGKECDM.Substring(1, GNHCMGKECDM.Length - 2);
				}
				string[] array = GNHCMGKECDM.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array.Length == 3)
				{
					return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				UnityEngine.Debug.LogErrorFormat("Invalid string to convert! got {0},expect x,y,z or (x,y,z)", GNHCMGKECDM);
				return Vector3.zero;
			}

			public void GCOIBHGFMOC()
			{
				Array.Clear(FPOPMBHAPEJ, 0, FPOPMBHAPEJ.Length);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OJBADDCFKGM);
				PELPPLCKDFP?.CMDIPCEEPHO();
				((BOJFGPGNBNC)JJHLGMKGBHG.JILALONNJLE).DJEOCHIHJOH.DisableAllEvents = false;
				JJHLGMKGBHG.GCOIBHGFMOC();
			}

			public void OOIDHEDCGJI(int AFBCAAPGAIL)
			{
				for (int i = 0; i < FPOPMBHAPEJ.Length; i++)
				{
					bool active = i + 1 == AFBCAAPGAIL;
					FPOPMBHAPEJ[i].gameObject.SetActive(active);
				}
				MNAOCKNNLIP = AFBCAAPGAIL;
			}
		}

		private static global::CBJBMMNFNCJ<List<LAILINOPNHP>> EBGHEKIPDHD = new global::CBJBMMNFNCJ<List<LAILINOPNHP>>(4);

		[CompilerGenerated]
		private int KJMAHEJAPCD__BackingField;

		[CompilerGenerated]
		private StageSide HENJPFANFNB__BackingField;

		public Dictionary<uint, LAILINOPNHP> HNBNCNKNJGN;

		public int PHGBEILDNCE
		{
			[CompilerGenerated]
			get
			{
				return KJMAHEJAPCD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KJMAHEJAPCD__BackingField = value;
			}
		}

		public StageSide GIFOENHFMNF
		{
			[CompilerGenerated]
			get
			{
				return HENJPFANFNB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HENJPFANFNB__BackingField = value;
			}
		}

		public void FJGAAMBNJGF()
		{
			foreach (KeyValuePair<uint, LAILINOPNHP> item in HNBNCNKNJGN)
			{
				item.Value.OJBADDCFKGM.GetComponent<GridBattleFadeController>().FJGAAMBNJGF();
			}
		}

		public void OOIDHEDCGJI(int CLJAGNNBCDP)
		{
			PHGBEILDNCE += CLJAGNNBCDP;
			foreach (KeyValuePair<uint, LAILINOPNHP> item in HNBNCNKNJGN)
			{
				item.Value.OOIDHEDCGJI(PHGBEILDNCE);
			}
		}

		public void HDKGIDBMJLI()
		{
			foreach (KeyValuePair<uint, LAILINOPNHP> item in HNBNCNKNJGN)
			{
				item.Value.JGGKBCKPODB();
			}
		}

		public MJJADGADKHA(int MFCKKAOJNPK, StageSide ECPLMNIMDGH, uint HBHJPAJAFIH, long MHNEDBJJAJC)
		{
			PHGBEILDNCE = MFCKKAOJNPK;
			GIFOENHFMNF = ECPLMNIMDGH;
			HNBNCNKNJGN = new Dictionary<uint, LAILINOPNHP>();
			Vector2 one = Vector2.one;
			LAILINOPNHP value = new LAILINOPNHP(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(HBHJPAJAFIH), one, MHNEDBJJAJC, GIFOENHFMNF);
			if (!HNBNCNKNJGN.ContainsKey(HBHJPAJAFIH))
			{
				HNBNCNKNJGN.Add(HBHJPAJAFIH, value);
			}
			else
			{
				HNBNCNKNJGN.set_Item(HBHJPAJAFIH, value);
			}
		}

		public void CEDCNPPPBOH()
		{
			foreach (KeyValuePair<uint, LAILINOPNHP> item in HNBNCNKNJGN)
			{
				item.Value.DAOCNMIPNGO();
			}
		}

		public void GCOIBHGFMOC()
		{
			foreach (KeyValuePair<uint, LAILINOPNHP> item in HNBNCNKNJGN)
			{
				item.Value.GCOIBHGFMOC();
			}
			HNBNCNKNJGN.Clear();
		}
	}

	[CompilerGenerated]
	private sealed class IOBDCFAFKEL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<GAIHEMKBIPI> cmds;

		public JIOPDPDJLNI _003C_003E4__this;

		public Action onFinished;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			}
		}

		[DebuggerHidden]
		public IOBDCFAFKEL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			JIOPDPDJLNI sender = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				cmds.RemoveAll((GAIHEMKBIPI debut) => debut.EJDNGDNKGOK());
				if (cmds.Count <= 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(640u, sender);
					if (Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF || Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG > 1)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
					}
					Singleton<OGNDAJIEOHA>.Instance.GHLLKHOMPEM = false;
					onFinished?.Invoke();
					return false;
				}
			}
			else
			{
				_003C_003E1__state = -1;
			}
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class FKGODNKJNMC
	{
		public JIOPDPDJLNI _003C_003E4__this;

		public string spawnRootName;

		public PDMFIEDJGGJ fadeData;

		public MJDGGFCLNLM boss;

		internal void ICODDMFDGAA()
		{
			_003C_003E4__this.DPKCMOCMNLC(spawnRootName, fadeData, boss);
		}

		public FKGODNKJNMC()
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
	private sealed class ENNPIIGANMF
	{
		public JLHMKBPLDGB multiPartRole;

		public FKGODNKJNMC CS_0024_003C_003E8__locals1;

		public ENNPIIGANMF()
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

		internal void EHMFNNPGBIJ()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.MIBGPPGMJOE(CS_0024_003C_003E8__locals1.spawnRootName, CS_0024_003C_003E8__locals1.fadeData, multiPartRole);
		}
	}

	[CompilerGenerated]
	private sealed class JOCLFBEFPPA
	{
		public MJDGGFCLNLM boss;

		public List<HCMEGELGGDA> roles;

		public DOIAAKIFOEE.JEIFNAKHAIM primeTimeScale;

		public JIOPDPDJLNI _003C_003E4__this;

		public PDMFIEDJGGJ fadeData;

		public bool enabled;

		public JOCLFBEFPPA()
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

		internal void ICJEBCHAKAF(bool isSkip)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = enabled;
			if (Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF || Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG > 1)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("Boss演出后没有显示UI 可能会导致卡死 FirstComeIn:{0} TotalCampTurnIndex:{1}", Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF, Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG);
			}
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (roles != null)
			{
				foreach (HCMEGELGGDA item in roles)
				{
					if (!item.LADOMFNPHAO)
					{
						item.JEMOHMDKCNI.OGBAHCALEMB = false;
						Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item.GPNEDNDNELJ, KGLHBNLBMMA: true);
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(roles);
			}
			boss.JEMOHMDKCNI.FOILKELLMPC(0);
			boss.IILFOCDAFBK();
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(boss.GPNEDNDNELJ, KGLHBNLBMMA: true);
			if (isSkip)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(610u, boss.GPNEDNDNELJ);
				Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(_003C_003E4__this.JJBFCNEGNBM);
				_003C_003E4__this.JJBFCNEGNBM = null;
				_003C_003E4__this.OFCCLCFCLCJ = 0L;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, primeTimeScale);
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: false);
			boss.JEMOHMDKCNI.AOJJHIILIGN(IMBDBDFDNLH: true);
		}

		internal void PPGJNDJMJJG(PlayableDirector director)
		{
			boss.JEMOHMDKCNI.OGBAHCALEMB = false;
			boss.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			boss.JEMOHMDKCNI.AOJJHIILIGN(IMBDBDFDNLH: false);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = roles.get_Item(num);
				if (hCMEGELGGDA != boss)
				{
					if (!hCMEGELGGDA.LADOMFNPHAO && hCMEGELGGDA.JEMOHMDKCNI != null)
					{
						hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
						Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, KGLHBNLBMMA: false);
					}
				}
				else
				{
					Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, KGLHBNLBMMA: false);
					roles.RemoveAt(num);
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(642u, boss);
			if (primeTimeScale != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
			}
			_003C_003E4__this.OFCCLCFCLCJ = boss.GPNEDNDNELJ;
			_003C_003E4__this.JJBFCNEGNBM = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(_003C_003E4__this.ENICFEPPDOI(director, fadeData));
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: true);
		}
	}

	[CompilerGenerated]
	private sealed class FCOGKEDPPMM
	{
		public JLHMKBPLDGB m_ShowRole;

		public JIOPDPDJLNI _003C_003E4__this;

		public PDMFIEDJGGJ fadeData;

		public FCOGKEDPPMM()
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
	private sealed class NNNKDHOECGC
	{
		public DOIAAKIFOEE.JEIFNAKHAIM primeTimeScale;

		public List<HCMEGELGGDA> roles;

		public bool enabled;

		public FCOGKEDPPMM CS_0024_003C_003E8__locals1;

		public NNNKDHOECGC()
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

		internal void OKKIFDBGENJ(PlayableDirector director)
		{
			CS_0024_003C_003E8__locals1.m_ShowRole.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals1.m_ShowRole.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			foreach (GIINKEMJOJA item in CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
			{
				((BOJFGPGNBNC)item.KANGBKKPBOB()).FOILKELLMPC(0, NFLBBPIPLCH: true);
			}
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			if (primeTimeScale != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
			}
			roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = roles.get_Item(num);
				if (hCMEGELGGDA != CS_0024_003C_003E8__locals1.m_ShowRole && hCMEGELGGDA.JEMOHMDKCNI != null)
				{
					hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
				}
				else
				{
					roles.RemoveAt(num);
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(642u, CS_0024_003C_003E8__locals1.m_ShowRole);
			CS_0024_003C_003E8__locals1._003C_003E4__this.OFCCLCFCLCJ = CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ;
			CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CS_0024_003C_003E8__locals1._003C_003E4__this.ENICFEPPDOI(director, CS_0024_003C_003E8__locals1.fadeData));
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: true);
		}

		internal void BJBLKNCGLPC(bool isSkip)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = enabled;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (roles != null)
			{
				foreach (HCMEGELGGDA item in roles)
				{
					if (item.JEMOHMDKCNI != null)
					{
						item.JEMOHMDKCNI.OGBAHCALEMB = false;
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(roles);
			}
			CS_0024_003C_003E8__locals1.m_ShowRole.JEMOHMDKCNI.FOILKELLMPC(0);
			foreach (GIINKEMJOJA item2 in CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
			{
				((BOJFGPGNBNC)item2.KANGBKKPBOB()).FOILKELLMPC(0);
			}
			CS_0024_003C_003E8__locals1.m_ShowRole.IILFOCDAFBK();
			if (isSkip)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(610u, CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ);
				Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM);
				CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = null;
				CS_0024_003C_003E8__locals1._003C_003E4__this.OFCCLCFCLCJ = 0L;
			}
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ, KGLHBNLBMMA: true);
			foreach (GIINKEMJOJA item3 in CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
			{
				Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item3.GPNEDNDNELJ, KGLHBNLBMMA: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, primeTimeScale);
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: false);
		}
	}

	[CompilerGenerated]
	private sealed class FOLJFJNPOIJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayableDirector director;

		public PDMFIEDJGGJ fadeData;

		public JIOPDPDJLNI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public FOLJFJNPOIJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			JIOPDPDJLNI jIOPDPDJLNI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!director.Equals(null) && director != null && director.duration - director.time > 0.30000001192092896)
			{
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			if (!fadeData.ECJLFMNOMJF)
			{
				jIOPDPDJLNI.FPPHHOMGMML(DODIOJALIDM: true, fadeData.NFGAFNGCBHL, jIOPDPDJLNI.LMPFCMFHNCN);
				jIOPDPDJLNI.JJBFCNEGNBM = null;
			}
			else
			{
				jIOPDPDJLNI.LMPFCMFHNCN();
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class NNCFNADHGEM
	{
		public List<HCMEGELGGDA> roles;

		public AnimatorCullingMode[] modes;

		public NNCFNADHGEM()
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

		internal void APHKAJONKBN(PlayableDirector d)
		{
			for (int i = 0; i < roles.Count; i++)
			{
				HCMEGELGGDA hCMEGELGGDA = roles.get_Item(i);
				hCMEGELGGDA.JEMOHMDKCNI.PPLFOJFOEFD.GPAGHEJDHEE = modes[i];
				hCMEGELGGDA.JEMOHMDKCNI.CDGBJPIFIIN(HIBMDGKDHCL.NDKNCMHFEBN(hCMEGELGGDA.JEMOHMDKCNI.JLJJLHALGAD.name).transform);
				hCMEGELGGDA.IILFOCDAFBK();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(d.gameObject);
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
		}
	}

	[CompilerGenerated]
	private sealed class LAOKEPDPELI
	{
		public Action fadeInEndCallBack;

		public JIOPDPDJLNI _003C_003E4__this;

		public float fadeoutDelayTime;

		public Action<object> _003C_003E9__1;

		public LAOKEPDPELI()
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

		internal void CLJJIDGAGKD(object data)
		{
			fadeInEndCallBack?.Invoke();
			_003C_003E4__this.KEMJCIKNCGF = null;
			_003C_003E4__this.FOFEOPALOIJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(fadeoutDelayTime, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false, 0.5f);
				_003C_003E4__this.FOFEOPALOIJ = null;
			});
		}

		internal void JJFEPMOEMMN(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false, 0.5f);
			_003C_003E4__this.FOFEOPALOIJ = null;
		}
	}

	private const string HEIEOGBHGFC = "GridSfx/GridEnemy_01";

	private const string AIKJFAGBOEI = "enemy_spawn_light_pillar";

	private static readonly int GOAAAPAJNML = Shader.PropertyToID("_AdditionalAlpha");

	private List<GEDOJPFMCMG> KLIBBKCJBEO;

	public ONKDMFNPBJA ONKDMFNPBJA = new ONKDMFNPBJA();

	private AJKNCHEJGEA KEMJCIKNCGF;

	private AJKNCHEJGEA FOFEOPALOIJ;

	private Coroutine JJBFCNEGNBM;

	private long OFCCLCFCLCJ;

	public List<BMOOEHNENHL> FKEGFKEEFIJ = new List<BMOOEHNENHL>();

	public List<MJJADGADKHA> FMBIKJJHJFA = new List<MJJADGADKHA>();

	private HGNHKKBLAIO LDILBFMBMEK = new HGNHKKBLAIO();

	private bool NGJONJKCEHL;

	private bool GJHHCBNGOAH;

	private void DPKCMOCMNLC(string IKEMFEHONCK, PDMFIEDJGGJ JHKCLBLMLAK, MJDGGFCLNLM GGFMEGFCAKG)
	{
		JOCLFBEFPPA CS_0024_003C_003E8__locals37 = new JOCLFBEFPPA();
		CS_0024_003C_003E8__locals37.boss = GGFMEGFCAKG;
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		CS_0024_003C_003E8__locals37.fadeData = JHKCLBLMLAK;
		CS_0024_003C_003E8__locals37.primeTimeScale = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
		CS_0024_003C_003E8__locals37.enabled = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM;
		CS_0024_003C_003E8__locals37.roles = null;
		GameObject gameObject = CS_0024_003C_003E8__locals37.boss.JEMOHMDKCNI.JLJJLHALGAD as GameObject;
		JJIHCAPFEHO.DPKCMOCMNLC(gameObject, IKEMFEHONCK, CS_0024_003C_003E8__locals37.boss.LCJGEJKPIFD, (PlayableDirector director) =>
		{
			CS_0024_003C_003E8__locals37.boss.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals37.boss.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			CS_0024_003C_003E8__locals37.boss.JEMOHMDKCNI.AOJJHIILIGN(IMBDBDFDNLH: false);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			CS_0024_003C_003E8__locals37.roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(CS_0024_003C_003E8__locals37.roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = CS_0024_003C_003E8__locals37.roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = CS_0024_003C_003E8__locals37.roles.get_Item(num);
				if (hCMEGELGGDA != CS_0024_003C_003E8__locals37.boss)
				{
					if (!hCMEGELGGDA.LADOMFNPHAO && hCMEGELGGDA.JEMOHMDKCNI != null)
					{
						hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
						Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, KGLHBNLBMMA: false);
					}
				}
				else
				{
					Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(hCMEGELGGDA.GPNEDNDNELJ, KGLHBNLBMMA: false);
					CS_0024_003C_003E8__locals37.roles.RemoveAt(num);
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(642u, CS_0024_003C_003E8__locals37.boss);
			if (CS_0024_003C_003E8__locals37.primeTimeScale != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
			}
			CS_0024_003C_003E8__locals37._003C_003E4__this.OFCCLCFCLCJ = CS_0024_003C_003E8__locals37.boss.GPNEDNDNELJ;
			CS_0024_003C_003E8__locals37._003C_003E4__this.JJBFCNEGNBM = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CS_0024_003C_003E8__locals37._003C_003E4__this.ENICFEPPDOI(director, CS_0024_003C_003E8__locals37.fadeData));
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: true);
		}, (bool isSkip) =>
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = CS_0024_003C_003E8__locals37.enabled;
			if (Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF || Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG > 1)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("Boss演出后没有显示UI 可能会导致卡死 FirstComeIn:{0} TotalCampTurnIndex:{1}", Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF, Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG);
			}
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (CS_0024_003C_003E8__locals37.roles != null)
			{
				foreach (HCMEGELGGDA item in CS_0024_003C_003E8__locals37.roles)
				{
					if (!item.LADOMFNPHAO)
					{
						item.JEMOHMDKCNI.OGBAHCALEMB = false;
						Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item.GPNEDNDNELJ, KGLHBNLBMMA: true);
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(CS_0024_003C_003E8__locals37.roles);
			}
			CS_0024_003C_003E8__locals37.boss.JEMOHMDKCNI.FOILKELLMPC(0);
			CS_0024_003C_003E8__locals37.boss.IILFOCDAFBK();
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(CS_0024_003C_003E8__locals37.boss.GPNEDNDNELJ, KGLHBNLBMMA: true);
			if (isSkip)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(610u, CS_0024_003C_003E8__locals37.boss.GPNEDNDNELJ);
				Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(CS_0024_003C_003E8__locals37._003C_003E4__this.JJBFCNEGNBM);
				CS_0024_003C_003E8__locals37._003C_003E4__this.JJBFCNEGNBM = null;
				CS_0024_003C_003E8__locals37._003C_003E4__this.OFCCLCFCLCJ = 0L;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, CS_0024_003C_003E8__locals37.primeTimeScale);
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: false);
			CS_0024_003C_003E8__locals37.boss.JEMOHMDKCNI.AOJJHIILIGN(IMBDBDFDNLH: true);
		}, OIDKCNNNIPI: true, gameObject.transform.parent);
	}

	private void CPJAMHHFLDL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<GEHLNJOEFPL> oDGAOLHOFMP = (List<GEHLNJOEFPL>)IHIJNGMLPPK.PGLIFEADPLM;
		int aFBCAAPGAIL = (int)IHIJNGMLPPK.JOKJKBCBJAG("CountDown");
		StageSide gPBLCCJOLGP = (StageSide)IHIJNGMLPPK.JOKJKBCBJAG("CountDownStageSide");
		uint kKGHFGOJGPJ = ((IHIJNGMLPPK.JOKJKBCBJAG("SubStageIndex") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("SubStageIndex")) : 0u);
		uint kFHKDLHKMLC = ((IHIJNGMLPPK.JOKJKBCBJAG("HintId") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("HintId")) : 0u);
		IDBIBJIHOJG(oDGAOLHOFMP, aFBCAAPGAIL, gPBLCCJOLGP, 0, (int)kKGHFGOJGPJ, kFHKDLHKMLC);
	}

	private void DKMIJGBALEA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (BMOOEHNENHL item in FKEGFKEEFIJ)
		{
			item.HPDBDPIAAIJ();
		}
	}

	private void JNFGDONGJIA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HABGINIGALC hABGINIGALC = (HABGINIGALC)IHIJNGMLPPK.PGLIFEADPLM;
		LLHMOBBMOLB(hABGINIGALC.CIFOEEDKKJG, (StageSide)hABGINIGALC.EBKLHNHBFHJ, hABGINIGALC.IOMLNFKKGBH, hABGINIGALC.PBHLHLOBMAD);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(602u, CPJAMHHFLDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(674u, GOBMLBFEHOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(647u, JNFGDONGJIA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(603u, AKHPEJCILNB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(603u, NCPNMEGNIJD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(648u, IGKGPDJDPHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, KDPHBIDEFIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(664u, CKHFJHDKLBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101157u, HLCEDCHFGDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101185u, CGLLPFDDOIM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(713u, DKMIJGBALEA);
		foreach (BMOOEHNENHL item in FKEGFKEEFIJ)
		{
			item.CEDCNPPPBOH();
			item.GCOIBHGFMOC();
		}
		LDILBFMBMEK?.NIJCKENBIHJ();
		foreach (MJJADGADKHA item2 in FMBIKJJHJFA)
		{
			item2.CEDCNPPPBOH();
			item2.GCOIBHGFMOC();
		}
		FKEGFKEEFIJ.Clear();
		FMBIKJJHJFA.Clear();
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(KLIBBKCJBEO);
	}

	public void BCNCAGOHJEC(Action FDMJBOPBBKA)
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		HHJMIOFNAOC hHJMIOFNAOC = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OPHCNFHPCBI;
		LDKOFHMMLHF lDKOFHMMLHF = (LDKOFHMMLHF)hHJMIOFNAOC.DBDDOHAJMDM;
		if (lDKOFHMMLHF == LDKOFHMMLHF.kRun)
		{
			Vector3[] array = new Vector3[list.Count];
			Dictionary<uint, Vector3> dictionary = NOPNGIBGLHK(hHJMIOFNAOC);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = dictionary.get_Item(list.get_Item(i).BHHDFGNPJGE.GPNEDNDNELJ);
			}
			EABGCGMIGMA(list, array, FDMJBOPBBKA);
		}
		if (lDKOFHMMLHF != LDKOFHMMLHF.kNone)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(641u, lDKOFHMMLHF, list);
		}
	}

	private void AKHPEJCILNB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector3 oPADFCOKLIM = (Vector3)IHIJNGMLPPK.NGKDJOAJPGD;
		_ = (int)IHIJNGMLPPK.PGLIFEADPLM;
		NGJONJKCEHL = false;
		GJHHCBNGOAH = false;
		FHIDFFIPLAC fHIDFFIPLAC = IHIJNGMLPPK.JOKJKBCBJAG("BornPerformance") as FHIDFFIPLAC;
		MKOIOAEECMH mKOIOAEECMH = (MKOIOAEECMH)(fHIDFFIPLAC?.PEHPKKFOKGN ?? 0);
		if (mKOIOAEECMH != MKOIOAEECMH.kNone)
		{
			long[] array = IHIJNGMLPPK.JOKJKBCBJAG("RoleIDs") as long[];
			switch (mKOIOAEECMH)
			{
			case MKOIOAEECMH.kAirborne:
				NPMIHBLNDKB(array, fHIDFFIPLAC.OPHLDGPACDB, oPADFCOKLIM);
				break;
			case MKOIOAEECMH.kBoss:
			{
				PDMFIEDJGGJ jHKCLBLMLAK = (PDMFIEDJGGJ)IHIJNGMLPPK.JOKJKBCBJAG("BossSpawnFadeData");
				jHKCLBLMLAK.DEILIDDKFMJ = (Mathf.Approximately(jHKCLBLMLAK.DEILIDDKFMJ, 0f) ? 1.5f : jHKCLBLMLAK.DEILIDDKFMJ);
				jHKCLBLMLAK.NFGAFNGCBHL = (Mathf.Approximately(jHKCLBLMLAK.NFGAFNGCBHL, 0f) ? 1.5f : jHKCLBLMLAK.NFGAFNGCBHL);
				KLGDFPNGAPB(array, fHIDFFIPLAC.OPHLDGPACDB, jHKCLBLMLAK);
				break;
			}
			case MKOIOAEECMH.kRun:
			{
				Vector3[] iCEOIIDLMPF = IHIJNGMLPPK.JOKJKBCBJAG("BornPoints") as Vector3[];
				EABGCGMIGMA(array, iCEOIIDLMPF);
				NGJONJKCEHL = true;
				break;
			}
			case MKOIOAEECMH.kNoeffect:
				GJHHCBNGOAH = true;
				break;
			}
			if (array != null)
			{
				int num = UnityEngine.Random.Range(0, array.Length);
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(num)?.AMKNLFKIFDO(PEJCAMCAJGM.eBattleStart);
			}
		}
	}

	private void CKHFJHDKLBO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (MJJADGADKHA item in FMBIKJJHJFA)
		{
			item.FJGAAMBNJGF();
		}
	}

	private void IGKGPDJDPHL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		for (int num = FMBIKJJHJFA.Count - 1; num >= 0; num--)
		{
			MJJADGADKHA mJJADGADKHA = FMBIKJJHJFA.get_Item(num);
			if (mJJADGADKHA.PHGBEILDNCE <= 0)
			{
				mJJADGADKHA.HDKGIDBMJLI();
				mJJADGADKHA.GCOIBHGFMOC();
				FMBIKJJHJFA.Remove(mJJADGADKHA);
			}
		}
	}

	private void NPMIHBLNDKB(long[] DIJFMJNGLNI, string HBPNFILBOKA, Vector3 OPADFCOKLIM)
	{
		NNCFNADHGEM CS_0024_003C_003E8__locals10 = new NNCFNADHGEM();
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		CS_0024_003C_003E8__locals10.roles = new List<HCMEGELGGDA>(DIJFMJNGLNI.Length);
		foreach (long bJHIGAPDGBP in DIJFMJNGLNI)
		{
			HCMEGELGGDA hCMEGELGGDA = jPIBEPHOMCD.EPNMLFLMPJF(bJHIGAPDGBP);
			if (hCMEGELGGDA != null)
			{
				CS_0024_003C_003E8__locals10.roles.Add(hCMEGELGGDA);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.MMBIPOOKNNK(HBPNFILBOKA);
		if (gameObject != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
		{
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
		}
		PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
		gameObject.transform.position = OPADFCOKLIM;
		component.transform.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(-180f, 180f), 0f);
		CS_0024_003C_003E8__locals10.modes = new AnimatorCullingMode[CS_0024_003C_003E8__locals10.roles.Count];
		for (int j = 0; j < CS_0024_003C_003E8__locals10.roles.Count; j++)
		{
			Transform pPJGFEAOAKE = gameObject.transform.Find($"DropPoint{j + 1}");
			HCMEGELGGDA hCMEGELGGDA2 = CS_0024_003C_003E8__locals10.roles.get_Item(j);
			hCMEGELGGDA2.JEMOHMDKCNI.OGBAHCALEMB = false;
			hCMEGELGGDA2.JEMOHMDKCNI.CDGBJPIFIIN(pPJGFEAOAKE);
			hCMEGELGGDA2.JEMOHMDKCNI.PPLFOJFOEFD.CIAEDPEJOJI("Born");
			CS_0024_003C_003E8__locals10.modes[j] = hCMEGELGGDA2.JEMOHMDKCNI.PPLFOJFOEFD.GPAGHEJDHEE;
			hCMEGELGGDA2.JEMOHMDKCNI.PPLFOJFOEFD.GPAGHEJDHEE = AnimatorCullingMode.AlwaysAnimate;
		}
		component.stopped += (PlayableDirector d) =>
		{
			for (int k = 0; k < CS_0024_003C_003E8__locals10.roles.Count; k++)
			{
				HCMEGELGGDA hCMEGELGGDA3 = CS_0024_003C_003E8__locals10.roles.get_Item(k);
				hCMEGELGGDA3.JEMOHMDKCNI.PPLFOJFOEFD.GPAGHEJDHEE = CS_0024_003C_003E8__locals10.modes[k];
				hCMEGELGGDA3.JEMOHMDKCNI.CDGBJPIFIIN(HIBMDGKDHCL.NDKNCMHFEBN(hCMEGELGGDA3.JEMOHMDKCNI.JLJJLHALGAD.name).transform);
				hCMEGELGGDA3.IILFOCDAFBK();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(d.gameObject);
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
		};
		component.Play();
	}

	private void CGLLPFDDOIM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FKEGFKEEFIJ != null)
		{
			for (int num = FKEGFKEEFIJ.Count - 1; num >= 0; num--)
			{
				FKEGFKEEFIJ.get_Item(num)?.AEBPGIHNDFO(JMIBAFKJDJF: true);
			}
		}
	}

	[IteratorStateMachine(typeof(IOBDCFAFKEL))]
	private IEnumerator CFODDBCGADG(List<GAIHEMKBIPI> GEKDNBFGHEC, Action FDMJBOPBBKA)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IOBDCFAFKEL(0)
		{
			_003C_003E4__this = this,
			cmds = GEKDNBFGHEC,
			onFinished = FDMJBOPBBKA
		};
	}

	private void LMPFCMFHNCN()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(610u, OFCCLCFCLCJ);
		OFCCLCFCLCJ = 0L;
	}

	private void EABGCGMIGMA(List<HCMEGELGGDA> LAOCNDJGLHF, Vector3[] ICEOIIDLMPF, Action FDMJBOPBBKA = null)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
		Singleton<OGNDAJIEOHA>.Instance.GHLLKHOMPEM = true;
		List<GAIHEMKBIPI> list = new List<GAIHEMKBIPI>(LAOCNDJGLHF.Count);
		for (int i = 0; i < LAOCNDJGLHF.Count; i++)
		{
			HCMEGELGGDA hCMEGELGGDA = LAOCNDJGLHF.get_Item(i);
			hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = false;
			hCMEGELGGDA.JEMOHMDKCNI.BMPKMJAHGJB = ICEOIIDLMPF[i];
			list.Add(hCMEGELGGDA.OAELBGCKNIE());
		}
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CFODDBCGADG(list, FDMJBOPBBKA), PNIGEEBGDNO: true);
	}

	private void KLGDFPNGAPB(long[] DIJFMJNGLNI, string IKEMFEHONCK, PDMFIEDJGGJ JHKCLBLMLAK)
	{
		FKGODNKJNMC CS_0024_003C_003E8__locals16 = new FKGODNKJNMC();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.spawnRootName = IKEMFEHONCK;
		CS_0024_003C_003E8__locals16.fadeData = JHKCLBLMLAK;
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(DIJFMJNGLNI[0]);
		if (DIJFMJNGLNI.Length > 1)
		{
			UnityEngine.Debug.LogError($"检测到配置了Boss出场表演的怪物组中怪物数{DIJFMJNGLNI.Length}，暂不支持多个Boss同组展示，请关卡同学确认是否配置错误！");
		}
		if ((CS_0024_003C_003E8__locals16.boss = hCMEGELGGDA as MJDGGFCLNLM) != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Action action = () =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.DPKCMOCMNLC(CS_0024_003C_003E8__locals16.spawnRootName, CS_0024_003C_003E8__locals16.fadeData, CS_0024_003C_003E8__locals16.boss);
			};
			if (!CS_0024_003C_003E8__locals16.fadeData.EJIJDBJPIGF)
			{
				FPPHHOMGMML(DODIOJALIDM: true, CS_0024_003C_003E8__locals16.fadeData.DEILIDDKFMJ, action);
			}
			else
			{
				action();
			}
			return;
		}
		ENNPIIGANMF CS_0024_003C_003E8__locals20 = new ENNPIIGANMF();
		CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals16;
		if ((CS_0024_003C_003E8__locals20.multiPartRole = hCMEGELGGDA as JLHMKBPLDGB) != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Action action2 = () =>
			{
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.MIBGPPGMJOE(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.spawnRootName, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.fadeData, CS_0024_003C_003E8__locals20.multiPartRole);
			};
			if (!CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.fadeData.EJIJDBJPIGF)
			{
				FPPHHOMGMML(DODIOJALIDM: true, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.fadeData.DEILIDDKFMJ, action2);
			}
			else
			{
				action2();
			}
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(610u, DIJFMJNGLNI[0]);
		}
	}

	public void MDMHEPHHKKG()
	{
		foreach (BMOOEHNENHL item in FKEGFKEEFIJ)
		{
			item.PAGFAABHEIO();
		}
		FKEGFKEEFIJ.Clear();
		foreach (MJJADGADKHA item2 in FMBIKJJHJFA)
		{
			item2.GCOIBHGFMOC();
		}
		FMBIKJJHJFA.Clear();
	}

	private void NCPNMEGNIJD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BIMFFPGHMOD();
		MKOIOAEECMH mKOIOAEECMH = MKOIOAEECMH.kNone;
		if (IHIJNGMLPPK.JOKJKBCBJAG("BornPerformance") is FHIDFFIPLAC fHIDFFIPLAC)
		{
			mKOIOAEECMH = (MKOIOAEECMH)fHIDFFIPLAC.LHDBHFGNLEJ;
		}
		if (mKOIOAEECMH == MKOIOAEECMH.kNone)
		{
			long[] dIJFMJNGLNI = IHIJNGMLPPK.JOKJKBCBJAG("RoleIDs") as long[];
			LDILBFMBMEK?.JGGKBCKPODB(dIJFMJNGLNI);
		}
	}

	private void GOBMLBFEHOJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		for (int num2 = FKEGFKEEFIJ.Count - 1; num2 >= 0; num2--)
		{
			BMOOEHNENHL bMOOEHNENHL = FKEGFKEEFIJ.get_Item(num2);
			if (bMOOEHNENHL.JCHGGKEGMNB != null && bMOOEHNENHL.JCHGGKEGMNB.TryGetValue(num, out var _))
			{
				bMOOEHNENHL.GCOIBHGFMOC();
				FKEGFKEEFIJ.Remove(bMOOEHNENHL);
			}
		}
	}

	private Dictionary<uint, Vector3> NOPNGIBGLHK(HHJMIOFNAOC GGOAFPJADHM)
	{
		Dictionary<uint, Vector3> dictionary = new Dictionary<uint, Vector3>();
		string[] array = GGOAFPJADHM.FHAKNGFCEGG.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length >= 3)
			{
				uint key = uint.Parse(array2[0]);
				Vector3 value = array2[2].DABFGEAIMIC();
				dictionary.Add(key, value);
			}
			else
			{
				UnityEngine.Debug.LogError($"StageConfigData {GGOAFPJADHM.AKLDKDNDKIP} performance_id = {GGOAFPJADHM.PGLPJFJLDIN}, gun_birth_points = {GGOAFPJADHM.FHAKNGFCEGG}");
			}
		}
		return dictionary;
	}

	[IteratorStateMachine(typeof(FOLJFJNPOIJ))]
	private IEnumerator ENICFEPPDOI(PlayableDirector DGHDEHALJAN, PDMFIEDJGGJ JHKCLBLMLAK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FOLJFJNPOIJ(0)
		{
			_003C_003E4__this = this,
			director = DGHDEHALJAN,
			fadeData = JHKCLBLMLAK
		};
	}

	private void BIMFFPGHMOD()
	{
		for (int num = FKEGFKEEFIJ.Count - 1; num >= 0; num--)
		{
			BMOOEHNENHL bMOOEHNENHL = FKEGFKEEFIJ.get_Item(num);
			if (bMOOEHNENHL.PHGBEILDNCE <= 0)
			{
				bMOOEHNENHL.GCOIBHGFMOC();
				FKEGFKEEFIJ.Remove(bMOOEHNENHL);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		KLIBBKCJBEO = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<MessageSystemEx>.Instance.AddListener(602u, CPJAMHHFLDL);
		Singleton<MessageSystemEx>.Instance.AddListener(674u, GOBMLBFEHOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(647u, JNFGDONGJIA);
		Singleton<MessageSystemEx>.Instance.AddListener(603u, AKHPEJCILNB);
		Singleton<MessageSystemEx>.Instance.AddListener(603u, NCPNMEGNIJD);
		Singleton<MessageSystemEx>.Instance.AddListener(648u, IGKGPDJDPHL);
		Singleton<MessageSystemEx>.Instance.AddListener(25u, KDPHBIDEFIL);
		Singleton<MessageSystemEx>.Instance.AddListener(664u, CKHFJHDKLBO);
		Singleton<MessageSystemEx>.Instance.AddListener(101157u, HLCEDCHFGDP);
		Singleton<MessageSystemEx>.Instance.AddListener(101185u, CGLLPFDDOIM);
		Singleton<MessageSystemEx>.Instance.AddListener(713u, DKMIJGBALEA);
	}

	public void IDBIBJIHOJG(List<GEHLNJOEFPL> ODGAOLHOFMP, int AFBCAAPGAIL, StageSide GPBLCCJOLGP, int LLLMEIGCOEF, int KKGHFGOJGPJ = 0, uint KFHKDLHKMLC = 0u)
	{
		BMOOEHNENHL bMOOEHNENHL = new BMOOEHNENHL(ODGAOLHOFMP, AFBCAAPGAIL, GPBLCCJOLGP, KKGHFGOJGPJ, KFHKDLHKMLC);
		bMOOEHNENHL.OOIDHEDCGJI(LLLMEIGCOEF);
		FKEGFKEEFIJ.Add(bMOOEHNENHL);
	}

	private void MIBGPPGMJOE(string IKEMFEHONCK, PDMFIEDJGGJ JHKCLBLMLAK, JLHMKBPLDGB GDCDALOHFHG)
	{
		FCOGKEDPPMM fCOGKEDPPMM = new FCOGKEDPPMM();
		fCOGKEDPPMM.m_ShowRole = GDCDALOHFHG;
		fCOGKEDPPMM._003C_003E4__this = this;
		fCOGKEDPPMM.fadeData = JHKCLBLMLAK;
		if (fCOGKEDPPMM.m_ShowRole == null)
		{
			return;
		}
		NNNKDHOECGC CS_0024_003C_003E8__locals38 = new NNNKDHOECGC();
		CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1 = fCOGKEDPPMM;
		CS_0024_003C_003E8__locals38.primeTimeScale = Singleton<OGNDAJIEOHA>.Instance.AJMJMLOJEIL;
		CKHHAGIJBNH dataById = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.MPFHIJHNEIP);
		string eFGBOBEHCGC = dataById.OIHEGFCFBPG + "_" + IKEMFEHONCK;
		CS_0024_003C_003E8__locals38.enabled = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM;
		Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ, KGLHBNLBMMA: false);
		foreach (GIINKEMJOJA item in CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
		{
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item.GPNEDNDNELJ, KGLHBNLBMMA: false);
		}
		CS_0024_003C_003E8__locals38.roles = null;
		JJIHCAPFEHO.CMLIJGLFKAI(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole, dataById.OIHEGFCFBPG, eFGBOBEHCGC, (PlayableDirector director) =>
		{
			CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.JEMOHMDKCNI.OGBAHCALEMB = false;
			CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.JEMOHMDKCNI.FOILKELLMPC(0, NFLBBPIPLCH: true);
			foreach (GIINKEMJOJA item2 in CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
			{
				((BOJFGPGNBNC)item2.KANGBKKPBOB()).FOILKELLMPC(0, NFLBBPIPLCH: true);
			}
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
			if (CS_0024_003C_003E8__locals38.primeTimeScale != DOIAAKIFOEE.JEIFNAKHAIM.Normal)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101193u, DOIAAKIFOEE.JEIFNAKHAIM.Normal);
			}
			CS_0024_003C_003E8__locals38.roles = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(CS_0024_003C_003E8__locals38.roles, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
			for (int num = CS_0024_003C_003E8__locals38.roles.Count - 1; num >= 0; num--)
			{
				HCMEGELGGDA hCMEGELGGDA = CS_0024_003C_003E8__locals38.roles.get_Item(num);
				if (hCMEGELGGDA != CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole && hCMEGELGGDA.JEMOHMDKCNI != null)
				{
					hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
				}
				else
				{
					CS_0024_003C_003E8__locals38.roles.RemoveAt(num);
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(642u, CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole);
			CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1._003C_003E4__this.OFCCLCFCLCJ = CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ;
			CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1._003C_003E4__this.ENICFEPPDOI(director, CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.fadeData));
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: true);
		}, (bool isSkip) =>
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = CS_0024_003C_003E8__locals38.enabled;
			Singleton<MessageSystemEx>.Instance.SendMessage(101140u, true);
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			if (CS_0024_003C_003E8__locals38.roles != null)
			{
				foreach (HCMEGELGGDA item3 in CS_0024_003C_003E8__locals38.roles)
				{
					if (item3.JEMOHMDKCNI != null)
					{
						item3.JEMOHMDKCNI.OGBAHCALEMB = false;
					}
				}
				global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(CS_0024_003C_003E8__locals38.roles);
			}
			CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.JEMOHMDKCNI.FOILKELLMPC(0);
			foreach (GIINKEMJOJA item4 in CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
			{
				((BOJFGPGNBNC)item4.KANGBKKPBOB()).FOILKELLMPC(0);
			}
			CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.IILFOCDAFBK();
			if (isSkip)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(610u, CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ);
				Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM);
				CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1._003C_003E4__this.JJBFCNEGNBM = null;
				CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1._003C_003E4__this.OFCCLCFCLCJ = 0L;
			}
			Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.GPNEDNDNELJ, KGLHBNLBMMA: true);
			foreach (GIINKEMJOJA item5 in CS_0024_003C_003E8__locals38.CS_0024_003C_003E8__locals1.m_ShowRole.BONNJGHCNBD)
			{
				Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item5.GPNEDNDNELJ, KGLHBNLBMMA: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101193u, CS_0024_003C_003E8__locals38.primeTimeScale);
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.MAAJHBOBOGI(IMBDBDFDNLH: false);
		});
	}

	public void LLHMOBBMOLB(int MFCKKAOJNPK, StageSide ECPLMNIMDGH, uint HBHJPAJAFIH, long MHNEDBJJAJC)
	{
		MJJADGADKHA item = new MJJADGADKHA(MFCKKAOJNPK, ECPLMNIMDGH, HBHJPAJAFIH, MHNEDBJJAJC);
		FMBIKJJHJFA.Add(item);
	}

	public void Update()
	{
		KLIBBKCJBEO?.Clear();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.HDGDKLFKELC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, KLIBBKCJBEO);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.MKHHAIJJNNG(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, KLIBBKCJBEO);
		for (int i = 0; i < FKEGFKEEFIJ.Count; i++)
		{
			foreach (KeyValuePair<uint, BMOOEHNENHL.JGFEMAKFLDD> item in FKEGFKEEFIJ.get_Item(i).HNBNCNKNJGN)
			{
				if (item.Value.JEKKLONAJKK)
				{
					item.Value.JJHLGMKGBHG.KBJKNDFOAPD();
				}
			}
		}
		if (FMBIKJJHJFA != null)
		{
			for (int j = 0; j < FMBIKJJHJFA.Count; j++)
			{
				foreach (KeyValuePair<uint, MJJADGADKHA.LAILINOPNHP> item2 in FMBIKJJHJFA.get_Item(j).HNBNCNKNJGN)
				{
					item2.Value.JJHLGMKGBHG.KBJKNDFOAPD();
				}
			}
		}
		for (int k = 0; k < KLIBBKCJBEO.Count; k++)
		{
			GEDOJPFMCMG gEDOJPFMCMG = KLIBBKCJBEO.get_Item(k);
			if (gEDOJPFMCMG == null || gEDOJPFMCMG.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
			{
				continue;
			}
			uint key = gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ;
			for (int l = 0; l < FKEGFKEEFIJ.Count; l++)
			{
				if (FKEGFKEEFIJ.get_Item(l).HNBNCNKNJGN.ContainsKey(key))
				{
					FKEGFKEEFIJ.get_Item(l).HNBNCNKNJGN.get_Item(key).JJHLGMKGBHG.HKCDNOJILOK();
				}
			}
			if (FMBIKJJHJFA == null)
			{
				continue;
			}
			for (int m = 0; m < FMBIKJJHJFA.Count; m++)
			{
				if (FMBIKJJHJFA.get_Item(m).HNBNCNKNJGN.ContainsKey(key))
				{
					FMBIKJJHJFA.get_Item(m).HNBNCNKNJGN.get_Item(key).JJHLGMKGBHG.HKCDNOJILOK();
				}
			}
		}
	}

	private void HLCEDCHFGDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FKEGFKEEFIJ != null)
		{
			for (int num = FKEGFKEEFIJ.Count - 1; num >= 0; num--)
			{
				FKEGFKEEFIJ.get_Item(num)?.AEBPGIHNDFO(JMIBAFKJDJF: false);
			}
		}
	}

	private void FPPHHOMGMML(bool DODIOJALIDM, float GDAIIIEABGM, Action KBFKFJGBKGK, float CCKHCDELPPB = 0.2f, float JPALGMLNEEC = 0.1f)
	{
		LAOKEPDPELI CS_0024_003C_003E8__locals8 = new LAOKEPDPELI();
		CS_0024_003C_003E8__locals8.fadeInEndCallBack = KBFKFJGBKGK;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.fadeoutDelayTime = JPALGMLNEEC;
		if (KEMJCIKNCGF != null)
		{
			KEMJCIKNCGF.CMDIPCEEPHO();
			KEMJCIKNCGF = null;
		}
		if (FOFEOPALOIJ != null)
		{
			FOFEOPALOIJ.CMDIPCEEPHO();
			FOFEOPALOIJ = null;
		}
		if (!DODIOJALIDM)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: false, CCKHCDELPPB);
		KEMJCIKNCGF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GDAIIIEABGM + CCKHCDELPPB, (object data) =>
		{
			CS_0024_003C_003E8__locals8.fadeInEndCallBack?.Invoke();
			CS_0024_003C_003E8__locals8._003C_003E4__this.KEMJCIKNCGF = null;
			CS_0024_003C_003E8__locals8._003C_003E4__this.FOFEOPALOIJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals8.fadeoutDelayTime, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false, 0.5f);
				CS_0024_003C_003E8__locals8._003C_003E4__this.FOFEOPALOIJ = null;
			});
		});
	}

	private void EABGCGMIGMA(long[] DIJFMJNGLNI, Vector3[] ICEOIIDLMPF)
	{
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>(DIJFMJNGLNI.Length);
		foreach (long bJHIGAPDGBP in DIJFMJNGLNI)
		{
			HCMEGELGGDA hCMEGELGGDA = jPIBEPHOMCD.EPNMLFLMPJF(bJHIGAPDGBP);
			if (hCMEGELGGDA != null)
			{
				list.Add(hCMEGELGGDA);
			}
		}
		EABGCGMIGMA(list, ICEOIIDLMPF);
	}

	public static void GDHNBHAKEJD(GameObject FPGEFLMBLHH)
	{
		if (FPGEFLMBLHH != null && FPGEFLMBLHH.TryGetComponent<LCJDPNJFFDH>(out var component))
		{
			component.PADJHECFOCO();
		}
	}

	private void KDPHBIDEFIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		StageSide stageSide = (StageSide)DKMPBDOFJNA.PGLIFEADPLM;
		if ((int)DKMPBDOFJNA.NGKDJOAJPGD == 1)
		{
			return;
		}
		for (int num = FKEGFKEEFIJ.Count - 1; num >= 0; num--)
		{
			BMOOEHNENHL bMOOEHNENHL = FKEGFKEEFIJ.get_Item(num);
			if (bMOOEHNENHL.GIFOENHFMNF == stageSide)
			{
				bMOOEHNENHL.OOIDHEDCGJI(-1);
			}
		}
		for (int num2 = FMBIKJJHJFA.Count - 1; num2 >= 0; num2--)
		{
			MJJADGADKHA mJJADGADKHA = FMBIKJJHJFA.get_Item(num2);
			if (mJJADGADKHA.GIFOENHFMNF == stageSide)
			{
				mJJADGADKHA.OOIDHEDCGJI(-1);
			}
		}
		BIMFFPGHMOD();
	}
}
