using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public static class DKMCCFDAGOM
{
	internal sealed class NMGOLIJGIIO
	{
		private Vector3 GLDJCELJMLC;

		private bool HOGGKIJNGDC;

		private bool NBBGEKKACHA;

		private float BGKCIEALPAO;

		private float BJJLJEKNGPI;

		private readonly Dictionary<string, (float next, int skipped)> MAAAHABDKOL = new Dictionary<string, (float, int)>();

		public Vector3? CKODOHIKMIF;

		public string FOGGPDJOKBP;

		public string APDEAGJFCDI;

		public float OHOAKDKFICO;

		public float JBDLDCBPIIL;

		public float CLKONLIIBML;

		public int LPBPFJDLBHN(float NPCCFMGCDCI, Vector3 OPADFCOKLIM, bool OOIFALAMCHM)
		{
			if (!OOIFALAMCHM)
			{
				HOGGKIJNGDC = false;
				NBBGEKKACHA = false;
				CLKONLIIBML = 0f;
				return 0;
			}
			if (!HOGGKIJNGDC || NPCCFMGCDCI < BGKCIEALPAO)
			{
				HOGGKIJNGDC = true;
				GLDJCELJMLC = OPADFCOKLIM;
				BGKCIEALPAO = NPCCFMGCDCI;
				BJJLJEKNGPI = NPCCFMGCDCI;
			}
			if ((OPADFCOKLIM - GLDJCELJMLC).sqrMagnitude >= 0.010000001f)
			{
				GLDJCELJMLC = OPADFCOKLIM;
				BGKCIEALPAO = NPCCFMGCDCI;
				CLKONLIIBML = 0f;
				if (NBBGEKKACHA)
				{
					NBBGEKKACHA = false;
					return 2;
				}
			}
			CLKONLIIBML = NPCCFMGCDCI - BGKCIEALPAO;
			if (CLKONLIIBML < 2f || NPCCFMGCDCI < BJJLJEKNGPI)
			{
				return 0;
			}
			NBBGEKKACHA = true;
			BJJLJEKNGPI = NPCCFMGCDCI + 5f;
			return 1;
		}

		public bool GGMCNPMEAMF(string AJNPHCGIAKE, float NPCCFMGCDCI, out int OIFFJLEFHOP)
		{
			OIFFJLEFHOP = 0;
			if (MAAAHABDKOL.TryGetValue(AJNPHCGIAKE, out (float, int) value))
			{
				if (NPCCFMGCDCI < value.Item1 && NPCCFMGCDCI >= value.Item1 - 5f)
				{
					MAAAHABDKOL.set_Item(AJNPHCGIAKE, (value.Item1, value.Item2 + 1));
					return false;
				}
				OIFFJLEFHOP = value.Item2;
			}
			MAAAHABDKOL.set_Item(AJNPHCGIAKE, (NPCCFMGCDCI + 5f, 0));
			return true;
		}
	}

	public static bool JEKKLONAJKK = true;

	public static bool PFEMNEKFEBF = false;

	private const string OBMPCABEPHF = "[TurnMoveProbe]";

	private const float KGOEIODKMGO = 0.5f;

	private const float LDHENOGOIJJ = 3f;

	private const float BHMLOGBEMGD = 5f;

	private static string NFGMCLFCKGI;

	private static string HDICJDHJEKI;

	private static uint AOOAGJBKMOD;

	private static string HAFIGOODOEP;

	private static Vector3? JFGBJENAONB;

	private static Vector3 HPOCHBEBCED;

	private static JEBJGKIKIBA PDOEEOMDMMF;

	private static readonly Dictionary<uint, (string reason, float time)> OHMKBFBJBFJ = new Dictionary<uint, (string, float)>();

	private static readonly Dictionary<uint, (int rej, float time)> EPNNDDHJPEE = new Dictionary<uint, (int, float)>();

	private static readonly Dictionary<uint, (string phase, float time)> GHKMCMLMGMD = new Dictionary<uint, (string, float)>();

	private static readonly Dictionary<uint, bool> DLGNHHEKKKO = new Dictionary<uint, bool>();

	private static readonly Dictionary<uint, float> LNLPDEHPDLF = new Dictionary<uint, float>();

	private static readonly Dictionary<long, float> IAGIANMIMJD = new Dictionary<long, float>();

	private static readonly Dictionary<uint, (Vector3 pos, float time)> GAOPDDANJBN = new Dictionary<uint, (Vector3, float)>();

	private static readonly Dictionary<uint, (bool val, float time)> GAFAMDNLJLO = new Dictionary<uint, (bool, float)>();

	private static readonly Dictionary<uint, (bool val, float time)> GLCPHAIKIEP = new Dictionary<uint, (bool, float)>();

	private static readonly Dictionary<long, (bool val, float time)> MBDEBCEPFLJ = new Dictionary<long, (bool, float)>();

	private static readonly Dictionary<uint, NMGOLIJGIIO> JMJNHPHFAIC = new Dictionary<uint, NMGOLIJGIIO>();

	public static string DBPIDFDOAOI => HDICJDHJEKI;

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void IAAPJLCNCAI(NOIBENINIII AGFOOEIJDHF, Vector3? JAHKKHCNIIK)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			NMGOLIJGIIO nMGOLIJGIIO = DDFIANPAJDA(AGFOOEIJDHF);
			nMGOLIJGIIO.CKODOHIKMIF = JAHKKHCNIIK;
			switch (nMGOLIJGIIO.LPBPFJDLBHN(Time.time, AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI, JAHKKHCNIIK.HasValue))
			{
			case 1:
				EGIPPINICBN(AGFOOEIJDHF, "move.blocked", POLMAPNHBDI(AGFOOEIJDHF, nMGOLIJGIIO, JAHKKHCNIIK, "no_progress"));
				break;
			case 2:
				EGIPPINICBN(AGFOOEIJDHF, "move.recovery", POLMAPNHBDI(AGFOOEIJDHF, nMGOLIJGIIO, JAHKKHCNIIK, "progress_resumed"));
				break;
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void PDNJMDKBCEI(NOIBENINIII AGFOOEIJDHF, string KIEJJIILIIG, string LCHEENAAGGA, float NLEPJEHDPIN)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			EGIPPINICBN(AGFOOEIJDHF, "move.anim", KIEJJIILIIG + " tag=" + LCHEENAAGGA + " scale=" + NLEPJEHDPIN.ToString("F2"));
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void DMHMODHDACN(NOIBENINIII AGFOOEIJDHF, string CKNFLAKJNKG, string PKHOMOMJEAN)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			EGIPPINICBN(AGFOOEIJDHF, "fsm.state", CKNFLAKJNKG + "->" + PKHOMOMJEAN);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void JICPLLJBGNP(NOIBENINIII AGFOOEIJDHF, object FAAHPBHDGBB)
	{
		if (!JEKKLONAJKK || AGFOOEIJDHF == null)
		{
			return;
		}
		List<LPNPEIINLJM> list = null;
		if (FAAHPBHDGBB is MJFLLNHJKED mJFLLNHJKED)
		{
			list = mJFLLNHJKED.JLFONNACCLH;
		}
		else if (FAAHPBHDGBB is FCFNHEEFPGL fCFNHEEFPGL)
		{
			list = fCFNHEEFPGL.JLFONNACCLH;
		}
		if (list == null)
		{
			return;
		}
		foreach (LPNPEIINLJM item in list)
		{
			item.DNDBKIGAABC = (Action<string, string>)Delegate.Combine(item.DNDBKIGAABC, (Action<string, string>)((string from, string to) =>
			{
			}));
		}
	}

	private static float NDNFAOLKGEG(NOIBENINIII AGFOOEIJDHF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	private static NMGOLIJGIIO DDFIANPAJDA(NOIBENINIII AGFOOEIJDHF)
	{
		uint key = AGFOOEIJDHF.DECAHODEMEC;
		if (!JMJNHPHFAIC.TryGetValue(key, out var value))
		{
			value = new NMGOLIJGIIO();
			JMJNHPHFAIC.Add(key, value);
		}
		return value;
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void AFPJNLJILHA(NOIBENINIII AGFOOEIJDHF, string IKFIGPANENK, bool EMKEKBECIGD)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			float num = NDNFAOLKGEG(AGFOOEIJDHF);
			EGIPPINICBN(AGFOOEIJDHF, "turn.segEnd", IKFIGPANENK + " natural=" + (EMKEKBECIGD ? 1 : 0) + " yaw=" + num.ToString("F1"));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void IMGNLIIGALH(NOIBENINIII AGFOOEIJDHF, float NLEPJEHDPIN, float HFMBJJFPGFD)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			EGIPPINICBN(AGFOOEIJDHF, "turn.speedSet", "scale=" + NLEPJEHDPIN.ToString("F2") + " applied=" + HFMBJJFPGFD.ToString("F2"), GPELKOHMLCG: true);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void IMJIEMCIIIM(NOIBENINIII AGFOOEIJDHF, string LPGLJLFKGKP, int MOOIAKONNFG, float GMLNMKJCLGK, float MCDAKDBJJPP, bool EHMJFKPEKBO, bool AOLNEFGJNHH)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF) && (!(GMLNMKJCLGK > 0f) || (AOLNEFGJNHH && !EHMJFKPEKBO && MCDAKDBJJPP <= 0f)))
		{
			EGIPPINICBN(AGFOOEIJDHF, "ani.decl", "clip=" + LPGLJLFKGKP + " layer=" + MOOIAKONNFG + " spd=" + GMLNMKJCLGK.ToString("F3") + " len=" + MCDAKDBJJPP.ToString("F2") + " loop=" + (EHMJFKPEKBO ? 1 : 0) + " cb=" + (AOLNEFGJNHH ? 1 : 0), GPELKOHMLCG: true);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void HEEPDKBFODM(NOIBENINIII AGFOOEIJDHF, string GDEHMIIDNPP)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			EGIPPINICBN(AGFOOEIJDHF, "bt.load", "tree=" + (GDEHMIIDNPP ?? "null") + " moveDiagRev=1");
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void AFPJNLJILHA(NOIBENINIII AGFOOEIJDHF, string IKFIGPANENK, float OOJCBFLJFOH, bool EMKEKBECIGD)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			float num = NDNFAOLKGEG(AGFOOEIJDHF);
			EGIPPINICBN(AGFOOEIJDHF, "turn.segEnd", IKFIGPANENK + " rot=" + OOJCBFLJFOH.ToString("F1") + " natural=" + (EMKEKBECIGD ? 1 : 0) + " yaw=" + num.ToString("F1"));
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void KCKBFGPJEMA(NOIBENINIII AGFOOEIJDHF, float LJHGFNLKFAC, float MFFPMCGLOIO, bool IJJIJIMOLDM, bool IIBFFCEHKMO, bool HHPODBOIGHF)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			float time = Time.time;
			if (!GLCPHAIKIEP.TryGetValue(key, out (bool, float) value) || value.Item1 != HHPODBOIGHF || !(time - value.Item2 < 3f))
			{
				GLCPHAIKIEP.set_Item(key, (HHPODBOIGHF, time));
				EGIPPINICBN(AGFOOEIJDHF, "facing", "ok=" + (HHPODBOIGHF ? 1 : 0) + " dYaw=" + LJHGFNLKFAC.ToString("F1") + " tol=" + MFFPMCGLOIO.ToString("F1") + " turning=" + (IJJIJIMOLDM ? 1 : 0) + " stalled=" + (IIBFFCEHKMO ? 1 : 0));
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void KAPKEKEJOMH(NOIBENINIII AGFOOEIJDHF, string GEGHENLENEF, float BCOOEJIGOLE = 0f, float CMHONNMBBJL = 0f)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			DDFIANPAJDA(AGFOOEIJDHF).APDEAGJFCDI = GEGHENLENEF;
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			float time = Time.time;
			if (!GHKMCMLMGMD.TryGetValue(key, out (string, float) value) || !(value.Item1 == GEGHENLENEF) || !(time - value.Item2 < 3f))
			{
				GHKMCMLMGMD.set_Item(key, (GEGHENLENEF, time));
				EGIPPINICBN(AGFOOEIJDHF, "move.phase", GEGHENLENEF + ((BCOOEJIGOLE != 0f || CMHONNMBBJL != 0f) ? (" delta=" + BCOOEJIGOLE.ToString("F3") + " deltaY=" + CMHONNMBBJL.ToString("F3")) : string.Empty));
			}
		}
	}

	private static void JEJGFGKDKNE(string ODKPJDPIGOE)
	{
		LoggerHelper.Info(ODKPJDPIGOE);
		try
		{
			if (NFGMCLFCKGI == null)
			{
				string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "LocalCache", "Log"));
				Directory.CreateDirectory(fullPath);
				NFGMCLFCKGI = Path.Combine(fullPath, "TurnMoveProbe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
				File.AppendAllText(NFGMCLFCKGI, NGEEFOEHGFF());
			}
			File.AppendAllText(NFGMCLFCKGI, ODKPJDPIGOE + "\n");
		}
		catch (Exception)
		{
		}
	}

	private static void EGIPPINICBN(NOIBENINIII AGFOOEIJDHF, string AJNPHCGIAKE, string DMLAAAJAFLL, bool GPELKOHMLCG = false)
	{
		JOFBCPPKIEF.IMEHFOJFKKB.FJCLBCNJKKF(AGFOOEIJDHF.DECAHODEMEC, AJNPHCGIAKE, DMLAAAJAFLL, GPELKOHMLCG);
		GPELKOHMLCG = GPELKOHMLCG && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.TurnMoveProbe);
		string text = null;
		if (GPELKOHMLCG || PFEMNEKFEBF)
		{
			text = "[TurnMoveProbe] 帧=" + Time.frameCount + " 实例=" + AGFOOEIJDHF.DECAHODEMEC + " [" + AJNPHCGIAKE + "] " + MMIEBNJJKLJ.IMEHFOJFKKB.BIPKKPNHPEL(AJNPHCGIAKE, DMLAAAJAFLL) + ((HDICJDHJEKI != null) ? (" BT节点=" + HDICJDHJEKI) : string.Empty);
		}
		if (GPELKOHMLCG)
		{
			UnityEngine.Debug.LogWarning(text);
		}
		if (PFEMNEKFEBF)
		{
			JEJGFGKDKNE(text);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LHBIDDIBODJ(NOIBENINIII AGFOOEIJDHF, string KIEJJIILIIG, Vector3 JAHKKHCNIIK, float BNGMCPJOAFE)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			NMGOLIJGIIO nMGOLIJGIIO = DDFIANPAJDA(AGFOOEIJDHF);
			nMGOLIJGIIO.CKODOHIKMIF = JAHKKHCNIIK;
			nMGOLIJGIIO.FOGGPDJOKBP = HDICJDHJEKI;
			nMGOLIJGIIO.JBDLDCBPIIL = Time.time;
			EGIPPINICBN(AGFOOEIJDHF, "move.cmd", KIEJJIILIIG + " goal=" + JAHKKHCNIIK.ToString("F2") + " dist=" + BNGMCPJOAFE.ToString("F1") + " bt=" + (HDICJDHJEKI ?? "none"));
		}
	}

	private static bool KEKMGHHKDDM(NOIBENINIII AGFOOEIJDHF)
	{
		if (JEKKLONAJKK && AGFOOEIJDHF != null)
		{
			return AGFOOEIJDHF.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity;
		}
		return false;
	}

	private static string POLMAPNHBDI(NOIBENINIII AGFOOEIJDHF, NMGOLIJGIIO GMCJGMBIKIP, Vector3? JAHKKHCNIIK, string MOCNOCHBIGD)
	{
		EEPFACLAADJ eEPFACLAADJ = AGFOOEIJDHF.DIMLPEDMIBI?.KCIBLBOIOAI;
		JEBJGKIKIBA jEBJGKIKIBA = eEPFACLAADJ?.MCHLOJKMMPI() ?? default(JEBJGKIKIBA);
		Vector3 vector = AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 vector2 = (jEBJGKIKIBA.AFFJPPPMDLD ? (jEBJGKIKIBA.FDFBPKHMIEE - vector) : Vector3.zero);
		bool flag = AGFOOEIJDHF.MNBPAODDDJG?.LFFLNGGDAKH(GEGICPNHHCL.ActionTranslation) ?? false;
		bool flag2 = AGFOOEIJDHF.LJLGPNJMHOH?.EGGGHJBPPBC(MBEJKDHHKPO.ForbiddenMove) ?? false;
		IKGIAKKDHIC iKGIAKKDHIC = AGFOOEIJDHF.HPMHAMDGPII?.JMPFMEIHELG;
		string value;
		if (flag2)
		{
			value = "movement_forbidden";
		}
		else if (AGFOOEIJDHF.COAJIAIFHLN.FJNNLOIDOAN)
		{
			value = "carrier";
		}
		else if (flag)
		{
			value = "action_root_motion";
		}
		else if (eEPFACLAADJ == null)
		{
			value = "direct_without_navmesh";
		}
		else if (jEBJGKIKIBA.AFFJPPPMDLD)
		{
			if (jEBJGKIKIBA.NIGONFFMMMO)
			{
				if (jEBJGKIKIBA.INKCPKMKAPI)
				{
					value = "path_pending";
				}
				else if (jEBJGKIKIBA.FINMAHLPGID)
				{
					value = "path_stale";
				}
				else if (jEBJGKIKIBA.NBBCEBBBOCP)
				{
					value = "agent_stopped";
				}
				else if (jEBJGKIKIBA.BBOLBCGGAHP)
				{
					if (GMCJGMBIKIP.OHOAKDKFICO <= 0.01f)
					{
						value = "speed_near_zero";
					}
					else if (jEBJGKIKIBA.IGHIKDPJHMO.sqrMagnitude < 0.0025f)
					{
						value = "desired_velocity_zero";
					}
					else
					{
						value = ((jEBJGKIKIBA.HKFIPCBELCF.sqrMagnitude < 0.0025f) ? "simulation_stationary" : "position_not_advancing");
					}
				}
				else
				{
					value = "path_missing";
				}
			}
			else
			{
				value = "off_mesh";
			}
		}
		else
		{
			value = "frame_invalid";
		}
		StringBuilder stringBuilder = new StringBuilder(768);
		stringBuilder.Append("v=1 reason=").Append(MOCNOCHBIGD).Append(" hint=")
			.Append(value)
			.Append(" phase=")
			.Append(GMCJGMBIKIP.APDEAGJFCDI ?? "none")
			.Append(" bt=")
			.Append(HDICJDHJEKI ?? "none")
			.Append(" source=")
			.Append(GMCJGMBIKIP.FOGGPDJOKBP ?? "none")
			.Append(" goal=")
			.Append(JAHKKHCNIIK.HasValue ? JAHKKHCNIIK.Value.ToString("F2") : "none")
			.Append(" pos=")
			.Append(vector.ToString("F2"))
			.Append(" goalAge=")
			.Append((Time.time - GMCJGMBIKIP.JBDLDCBPIIL).ToString("F2"))
			.Append(" stillFor=")
			.Append(GMCJGMBIKIP.CLKONLIIBML.ToString("F2"))
			.Append(" distance3D=")
			.Append(JAHKKHCNIIK.HasValue ? Vector3.Distance(vector, JAHKKHCNIIK.Value).ToString("F2") : "none")
			.Append(" agentPos=")
			.Append(jEBJGKIKIBA.AFFJPPPMDLD ? jEBJGKIKIBA.FDFBPKHMIEE.ToString("F2") : "none")
			.Append(" gapXZ=")
			.Append(Mathf.Sqrt(vector2.x * vector2.x + vector2.z * vector2.z).ToString("F3"))
			.Append(" gapY=")
			.Append(vector2.y.ToString("F3"))
			.Append(" valid=")
			.Append(jEBJGKIKIBA.AFFJPPPMDLD)
			.Append(" onMesh=")
			.Append(jEBJGKIKIBA.NIGONFFMMMO)
			.Append(" pending=")
			.Append(jEBJGKIKIBA.INKCPKMKAPI)
			.Append(" stale=")
			.Append(jEBJGKIKIBA.FINMAHLPGID)
			.Append(" hasPath=")
			.Append(jEBJGKIKIBA.BBOLBCGGAHP)
			.Append(" stopped=")
			.Append(jEBJGKIKIBA.NBBCEBBBOCP)
			.Append(" path=")
			.Append(jEBJGKIKIBA.AFFJPPPMDLD ? jEBJGKIKIBA.EJOEPBPIHMF.ToString() : "none")
			.Append(" remain=")
			.Append(jEBJGKIKIBA.GMNJGBGEKGP.ToString("F2"))
			.Append(" stoppingDistance=")
			.Append(jEBJGKIKIBA.KNNBCEHFMCE.ToString("F2"))
			.Append(" navSpeed=")
			.Append(GMCJGMBIKIP.OHOAKDKFICO.ToString("F2"))
			.Append(" cfgSpeed=")
			.Append((AGFOOEIJDHF.JOHAFKBDFPB?.OFBFKJNBMNL(OKFKHHKNNLK: false) ?? (-1f)).ToString("F2"))
			.Append(" moveScale=")
			.Append((AGFOOEIJDHF.JOHAFKBDFPB?.OACGCJKMEEC ?? (-1f)).ToString("F3"))
			.Append(" desiredSpeed=")
			.Append(jEBJGKIKIBA.IGHIKDPJHMO.magnitude.ToString("F2"))
			.Append(" simSpeed=")
			.Append(jEBJGKIKIBA.HKFIPCBELCF.magnitude.ToString("F2"))
			.Append(" actionRootMotion=")
			.Append(flag)
			.Append(" forbidden=")
			.Append(flag2)
			.Append(" moveForbiddenAttribute=")
			.Append((AGFOOEIJDHF.MFIOGNJJLCB != null) ? ((float)AGFOOEIJDHF.MFIOGNJJLCB.JOKJKBCBJAG(8004)) : (-1f))
			.Append(" locomotionRootMotion=")
			.Append(AGFOOEIJDHF.MNBPAODDDJG?.LFFLNGGDAKH(GEGICPNHHCL.LocomotionTranslation) ?? false)
			.Append(" animVelocity=")
			.Append((AGFOOEIJDHF.DIMLPEDMIBI?.KEKHHLLMHOM?.IBKIFNCOMPP().magnitude ?? (-1f)).ToString("F2"))
			.Append(" animSpeed=")
			.Append((AGFOOEIJDHF.DIMLPEDMIBI?.KEKHHLLMHOM?.BNGCFAFKDNI() ?? (-1f)).ToString("F2"))
			.Append(" isMove=")
			.Append(iKGIAKKDHIC?.HMJGALHBBFB("IsMove") ?? false)
			.Append(" isRun=")
			.Append(iKGIAKKDHIC?.HMJGALHBBFB("IsRun") ?? false)
			.Append(" isSkill=")
			.Append(iKGIAKKDHIC?.HMJGALHBBFB("IsSkill") ?? false)
			.Append(' ')
			.Append((!jEBJGKIKIBA.NIGONFFMMMO) ? "avoid=unbound" : (eEPFACLAADJ?.NDDPDDMLFPG() ?? "avoid=none"))
			.Append(' ')
			.Append(AGFOOEIJDHF.FLOFFJEJKGL?.LPPLJCOBIOE() ?? "separation=none");
		return stringBuilder.ToString();
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void INAKDDEFCED(NOIBENINIII AGFOOEIJDHF, float NLEPJEHDPIN)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			if (!LNLPDEHPDLF.TryGetValue(key, out var value) || !(Mathf.Abs(value - NLEPJEHDPIN) < 0.01f))
			{
				LNLPDEHPDLF.set_Item(key, NLEPJEHDPIN);
				EGIPPINICBN(AGFOOEIJDHF, "move.scale", "scale=" + NLEPJEHDPIN.ToString("F3"), NLEPJEHDPIN <= 0f);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void HKLEPIJEBBK(NOIBENINIII AGFOOEIJDHF, string MOCNOCHBIGD, Vector3? GCFCLEFECKI)
	{
		if (AGFOOEIJDHF != null && HDICJDHJEKI == "MoveToTargetNode" && HIIGJCANFIE.JEKKLONAJKK && HIIGJCANFIE.GGIBHGKOILK(typeof(AENIOIEDGNJ)))
		{
			AOOAGJBKMOD = AGFOOEIJDHF.DECAHODEMEC;
			HAFIGOODOEP = MOCNOCHBIGD;
			JFGBJENAONB = GCFCLEFECKI;
			HPOCHBEBCED = AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
			PDOEEOMDMMF = (AGFOOEIJDHF.DIMLPEDMIBI?.KCIBLBOIOAI)?.MCHLOJKMMPI() ?? default(JEBJGKIKIBA);
		}
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			NMGOLIJGIIO nMGOLIJGIIO = DDFIANPAJDA(AGFOOEIJDHF);
			if (nMGOLIJGIIO.GGMCNPMEAMF("failure", Time.time, out var OIFFJLEFHOP))
			{
				EGIPPINICBN(AGFOOEIJDHF, "move.failure", POLMAPNHBDI(AGFOOEIJDHF, nMGOLIJGIIO, GCFCLEFECKI, MOCNOCHBIGD) + " suppressed=" + OIFFJLEFHOP);
			}
		}
	}

	private static byte OOMIKAEPDCG(string IKFIGPANENK)
	{
		if (IKFIGPANENK == "idle")
		{
			return 1;
		}
		if (!(IKFIGPANENK == "unified"))
		{
			return 3;
		}
		return 2;
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void IABNLAMNIIF(string DOBJFKIKNLP)
	{
		HDICJDHJEKI = DOBJFKIKNLP;
		HAFIGOODOEP = null;
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void FKHAEFHNNKB(NOIBENINIII AGFOOEIJDHF, string MOCNOCHBIGD, float LJHGFNLKFAC, bool IJJIJIMOLDM, float IGGJIGCDGHA)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			float time = Time.time;
			if (!OHMKBFBJBFJ.TryGetValue(key, out (string, float) value) || !(value.Item1 == MOCNOCHBIGD) || !(time - value.Item2 < 3f))
			{
				OHMKBFBJBFJ.set_Item(key, (MOCNOCHBIGD, time));
				EGIPPINICBN(AGFOOEIJDHF, "turn.gate", MOCNOCHBIGD + " dYaw=" + LJHGFNLKFAC.ToString("F1") + " turning=" + (IJJIJIMOLDM ? 1 : 0) + " timer=" + IGGJIGCDGHA.ToString("F2") + " rotScale=" + (AGFOOEIJDHF.JOHAFKBDFPB?.HPHKPDEPOGL ?? (-1f)).ToString("F1"));
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void PDGBIHKFMNK(NOIBENINIII AGFOOEIJDHF, string MOCNOCHBIGD, Vector3? JAHKKHCNIIK, int EFNFENKPPCP = 0)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			NMGOLIJGIIO nMGOLIJGIIO = DDFIANPAJDA(AGFOOEIJDHF);
			if (nMGOLIJGIIO.GGMCNPMEAMF("recovery", Time.time, out var OIFFJLEFHOP))
			{
				EGIPPINICBN(AGFOOEIJDHF, "move.recovery", POLMAPNHBDI(AGFOOEIJDHF, nMGOLIJGIIO, JAHKKHCNIIK, MOCNOCHBIGD) + " attempt=" + EFNFENKPPCP + " suppressed=" + OIFFJLEFHOP);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LHBIDDIBODJ(NOIBENINIII AGFOOEIJDHF, string KIEJJIILIIG, string GLGNFCLLIKL = null)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			if (!(KIEJJIILIIG == "reached"))
			{
				_ = KIEJJIILIIG == "stop";
			}
			NMGOLIJGIIO nMGOLIJGIIO = DDFIANPAJDA(AGFOOEIJDHF);
			Vector3? cKODOHIKMIF = nMGOLIJGIIO.CKODOHIKMIF;
			if (KIEJJIILIIG == "reached" || KIEJJIILIIG == "stop")
			{
				nMGOLIJGIIO.CKODOHIKMIF = null;
				nMGOLIJGIIO.LPBPFJDLBHN(Time.time, AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI, OOIFALAMCHM: false);
			}
			if (nMGOLIJGIIO.GGMCNPMEAMF("cmd." + KIEJJIILIIG, Time.time, out var OIFFJLEFHOP))
			{
				EGIPPINICBN(AGFOOEIJDHF, "move.cmd", ((GLGNFCLLIKL == null) ? KIEJJIILIIG : (KIEJJIILIIG + " " + GLGNFCLLIKL)) + " bt=" + (HDICJDHJEKI ?? "none") + " source=" + (nMGOLIJGIIO.FOGGPDJOKBP ?? "none") + " pos=" + AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI.ToString("F2") + " goal=" + (cKODOHIKMIF.HasValue ? cKODOHIKMIF.Value.ToString("F2") : "none") + " forbidden=" + (AGFOOEIJDHF.LJLGPNJMHOH?.EGGGHJBPPBC(MBEJKDHHKPO.ForbiddenMove) ?? false).ToString() + " suppressed=" + OIFFJLEFHOP);
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void OFAODOEEJBP(NOIBENINIII AGFOOEIJDHF, string KIEJJIILIIG, float AANCOLACKNB)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			EGIPPINICBN(AGFOOEIJDHF, "run.evt", KIEJJIILIIG + " val=" + AANCOLACKNB.ToString("F2"));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void KFKMAJDCHNJ(StringBuilder NLPHAFMBOPM, uint BELEJMIPJMO)
	{
		if (HAFIGOODOEP != null && AOOAGJBKMOD == BELEJMIPJMO)
		{
			JEBJGKIKIBA pDOEEOMDMMF = PDOEEOMDMMF;
			NLPHAFMBOPM.Append(" | moveFailure=\"").Append(HAFIGOODOEP).Append('"')
				.Append(" navGoal=")
				.Append(JFGBJENAONB.HasValue ? JFGBJENAONB.Value.ToString("F3") : "none")
				.Append(" selfPos=")
				.Append(HPOCHBEBCED.ToString("F3"))
				.Append(" agentPos=")
				.Append(pDOEEOMDMMF.AFFJPPPMDLD ? pDOEEOMDMMF.FDFBPKHMIEE.ToString("F3") : "none")
				.Append(" agentValid=")
				.Append(pDOEEOMDMMF.AFFJPPPMDLD)
				.Append(" onMesh=")
				.Append(pDOEEOMDMMF.NIGONFFMMMO)
				.Append(" stopped=")
				.Append(pDOEEOMDMMF.NBBCEBBBOCP)
				.Append(" pending=")
				.Append(pDOEEOMDMMF.INKCPKMKAPI)
				.Append(" hasPath=")
				.Append(pDOEEOMDMMF.BBOLBCGGAHP)
				.Append(" stale=")
				.Append(pDOEEOMDMMF.FINMAHLPGID)
				.Append(" agentPath=")
				.Append(pDOEEOMDMMF.AFFJPPPMDLD ? pDOEEOMDMMF.EJOEPBPIHMF.ToString() : "none");
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void AMCJFMEOGGM(NOIBENINIII AGFOOEIJDHF, string LPGLJLFKGKP, int MOOIAKONNFG, float DOKPCFIJHEH, float MCDAKDBJJPP, float HKBKMKOIBMD, float ADMNLHCIEIB, bool LAHEIFJCANF)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF) && LAHEIFJCANF && !(MCDAKDBJJPP > 0f) && !(DOKPCFIJHEH < 2f))
		{
			long key = ((long)MOOIAKONNFG << 32) | AGFOOEIJDHF.DECAHODEMEC;
			float time = Time.time;
			if (!IAGIANMIMJD.TryGetValue(key, out var value) || !(time - value < 5f))
			{
				IAGIANMIMJD.set_Item(key, time);
				EGIPPINICBN(AGFOOEIJDHF, "ani.zombie", "clip=" + LPGLJLFKGKP + " layer=" + MOOIAKONNFG + " elapsed=" + DOKPCFIJHEH.ToString("F1") + " len=" + MCDAKDBJJPP.ToString("F2") + " w=" + HKBKMKOIBMD.ToString("F2") + " nt=" + ADMNLHCIEIB.ToString("F2"), GPELKOHMLCG: true);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void GHCLAFBMIHG(NOIBENINIII AGFOOEIJDHF, int HMPHEPOAIDO, float LJHGFNLKFAC)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			float time = Time.time;
			if (!EPNNDDHJPEE.TryGetValue(key, out (int, float) value) || value.Item1 != HMPHEPOAIDO || !(time - value.Item2 < 3f))
			{
				EPNNDDHJPEE.set_Item(key, (HMPHEPOAIDO, time));
				EGIPPINICBN(AGFOOEIJDHF, "precise.gate", "rej=" + HMPHEPOAIDO + " dYaw=" + LJHGFNLKFAC.ToString("F1"));
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void GLGMAPHIOJD(NOIBENINIII AGFOOEIJDHF, uint CMIJCFHPPEM, string KAAFGNGLFGL, bool PLDNADKNAIA, Vector3? HMCEODMHIEE = null)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		float num = 0f;
		bool flag = false;
		if (HMCEODMHIEE.HasValue)
		{
			GEGBEOJGOOD gEGBEOJGOOD = AGFOOEIJDHF.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
			Vector3 vector = HMCEODMHIEE.Value - gEGBEOJGOOD.NNIKPDKALCI;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.0001f)
			{
				num = LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, HMCEODMHIEE.Value);
				flag = true;
			}
		}
		long key = (long)(((ulong)CMIJCFHPPEM << 8) ^ (ulong)((long)KAAFGNGLFGL.Length << 33) ^ AGFOOEIJDHF.DECAHODEMEC);
		float time = Time.time;
		if (!MBDEBCEPFLJ.TryGetValue(key, out (bool, float) value) || value.Item1 != PLDNADKNAIA || !(time - value.Item2 < 1f))
		{
			MBDEBCEPFLJ.set_Item(key, (PLDNADKNAIA, time));
			EGIPPINICBN(AGFOOEIJDHF, "skill.cast", KAAFGNGLFGL + " skillId=" + CMIJCFHPPEM + " ok=" + (PLDNADKNAIA ? 1 : 0) + (flag ? (" dYaw=" + num.ToString("F1")) : string.Empty), !PLDNADKNAIA);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void GMODMMHHFML(NOIBENINIII AGFOOEIJDHF, bool NEACGLMBKLM)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			if (!DLGNHHEKKKO.TryGetValue(key, out var value) || value != NEACGLMBKLM)
			{
				DLGNHHEKKKO.set_Item(key, NEACGLMBKLM);
				EGIPPINICBN(AGFOOEIJDHF, "move.branch", "forward=" + (NEACGLMBKLM ? 1 : 0));
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void EPFFKDPPBAJ(NOIBENINIII AGFOOEIJDHF, uint LALELIDADFL, IICMEALJOAC FCCLKAPJDNH, long NPCCFMGCDCI, long FFBGDDEKOBN)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF) || !DDFIANPAJDA(AGFOOEIJDHF).GGMCNPMEAMF("target_lost", Time.time, out var OIFFJLEFHOP))
		{
			return;
		}
		float num = AGFOOEIJDHF.PJFDLBJENCE?.PPJOCEJLFON ?? 0f;
		string text = " reason=target_removed";
		if (FCCLKAPJDNH != null && FCCLKAPJDNH.POILCJBCFOC(LALELIDADFL, out var CBJNHMPKKCN))
		{
			Vector3 b = new Vector3(fix64.KPIDMNAKHIJ(CBJNHMPKKCN.BEGGJMADLDC.x), fix64.KPIDMNAKHIJ(CBJNHMPKKCN.BEGGJMADLDC.y), fix64.KPIDMNAKHIJ(CBJNHMPKKCN.BEGGJMADLDC.z));
			float num2 = Vector3.Distance(AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI, b);
			string text2;
			if (CBJNHMPKKCN.ELNGANCCGEM)
			{
				if (NPCCFMGCDCI <= CBJNHMPKKCN.GCHNNENGMBC)
				{
					text2 = "no_selectable_target";
				}
				else if (num <= 0f)
				{
					text2 = "expired_chase_range_disabled";
				}
				else
				{
					text2 = ((num2 > num) ? "expired_outside_chase_range" : "expired_inside_chase_range_not_selected");
				}
			}
			else
			{
				text2 = "position_evidence_invalid";
			}
			text = " reason=" + text2 + " selectable=" + CBJNHMPKKCN.ELNGANCCGEM.ToString() + " till=" + CBJNHMPKKCN.GCHNNENGMBC + " expiredMs=" + ((FFBGDDEKOBN > 0) ? ((double)(NPCCFMGCDCI - CBJNHMPKKCN.GCHNNENGMBC) * 1000.0 / (double)FFBGDDEKOBN) : (-1.0)).ToString("F0") + " evidenceAgeMs=" + ((FFBGDDEKOBN > 0) ? ((double)(NPCCFMGCDCI - CBJNHMPKKCN.LHHNLIMKJJO) * 1000.0 / (double)FFBGDDEKOBN) : (-1.0)).ToString("F0") + " lkp=" + b.ToString("F2") + " distance3D=" + num2.ToString("F2");
		}
		EGIPPINICBN(AGFOOEIJDHF, "bt.target_lost", "v=1 target=" + LALELIDADFL + " now=" + NPCCFMGCDCI + " frequency=" + FFBGDDEKOBN + " chaseRange=" + num.ToString("F2") + " pos=" + AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI.ToString("F2") + " candidates=" + (FCCLKAPJDNH?.PLOJGEPEHHL ?? 0) + text + " suppressed=" + OIFFJLEFHOP);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void GGKJGOLMHCO(NOIBENINIII AGFOOEIJDHF, float FNHGIBAHLJM, float OKCHLJHBNIK, float CGIHGHAFAFH, float FOAHCCMACGD, float LNBBNNEMFMB, int PNOBDELEFLA)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		NMGOLIJGIIO nMGOLIJGIIO = DDFIANPAJDA(AGFOOEIJDHF);
		nMGOLIJGIIO.APDEAGJFCDI = "drive";
		nMGOLIJGIIO.OHOAKDKFICO = FNHGIBAHLJM;
		uint key = AGFOOEIJDHF.DECAHODEMEC;
		float time = Time.time;
		if (!GHKMCMLMGMD.TryGetValue(key, out (string, float) value) || !(value.Item1 == "drive") || !(time - value.Item2 < 0.5f))
		{
			GHKMCMLMGMD.set_Item(key, ("drive", time));
			Vector3 vector = AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
			float num = 0f;
			if (GAOPDDANJBN.TryGetValue(key, out (Vector3, float) value2) && time > value2.Item2)
			{
				num = Vector3.Distance(vector, value2.Item1) / (time - value2.Item2);
			}
			GAOPDDANJBN.set_Item(key, (vector, time));
			float num2 = ((AGFOOEIJDHF.JOHAFKBDFPB != null) ? AGFOOEIJDHF.JOHAFKBDFPB.OFBFKJNBMNL(OKFKHHKNNLK: false) : (-1f));
			float num3 = ((AGFOOEIJDHF.JOHAFKBDFPB != null) ? AGFOOEIJDHF.JOHAFKBDFPB.OACGCJKMEEC : (-1f));
			bool flag = AGFOOEIJDHF.MNBPAODDDJG.LFFLNGGDAKH(GEGICPNHHCL.LocomotionTranslation);
			float num4 = AGFOOEIJDHF.DIMLPEDMIBI?.KEKHHLLMHOM?.IBKIFNCOMPP().magnitude ?? (-1f);
			float num5 = AGFOOEIJDHF.DIMLPEDMIBI?.KEKHHLLMHOM?.BNGCFAFKDNI() ?? (-1f);
			IKGIAKKDHIC iKGIAKKDHIC = AGFOOEIJDHF.HPMHAMDGPII?.JMPFMEIHELG;
			bool flag2 = iKGIAKKDHIC?.HMJGALHBBFB("IsMove") ?? false;
			bool flag3 = iKGIAKKDHIC?.HMJGALHBBFB("IsRun") ?? false;
			if (PFEMNEKFEBF)
			{
				string text = AGFOOEIJDHF.DIMLPEDMIBI?.NNGDJJABHDA?.LEPJIOBAONH(0) ?? "slot=none";
				string text2 = AGFOOEIJDHF.DIMLPEDMIBI?.KCIBLBOIOAI?.NDDPDDMLFPG() ?? "avoid=none";
				bool gPELKOHMLCG = FOAHCCMACGD > LNBBNNEMFMB + 0.1f && OKCHLJHBNIK < 0.05f;
				EGIPPINICBN(AGFOOEIJDHF, "move.drive", "nav=" + FNHGIBAHLJM.ToString("F2") + " cfg=" + num2.ToString("F2") + " scale=" + num3.ToString("F2") + " measured=" + num.ToString("F2") + " rootM=" + (flag ? 1 : 0) + " animVel=" + num4.ToString("F2") + " aniSpd=" + num5.ToString("F2") + " desire=" + OKCHLJHBNIK.ToString("F2") + " simVel=" + CGIHGHAFAFH.ToString("F2") + " remain=" + FOAHCCMACGD.ToString("F2") + " stop=" + LNBBNNEMFMB.ToString("F2") + " path=" + PNOBDELEFLA + " move=" + (flag2 ? 1 : 0) + " run=" + (flag3 ? 1 : 0) + " " + text2 + " " + text, gPELKOHMLCG);
			}
		}
	}

	private static string NGEEFOEHGFF()
	{
		return "# TurnMoveProbe 判读图例(行尾 bt=xxx=该行发生在哪个BT叶子节点的tick内)\n# bt.load: uid→行为树映射; fsm.state: FSM状态迁移(定位谁杀了转身段)\n# face.call: FaceTarget实调 compNull=1=精准转组件未挂静默不转; facing: 释放门判定(dYaw/tol/段中/停滞)\n# skill.cast: 技能施放尝试 on/at/at.busy ok=0失败 dYaw=施放瞬间与目标夹角(>90=背身)\n# turn.gate: idle转身机决策 precise.seg=精准段中 forbid.turn=禁转flag suppress.lease=面向租约让权 no.target=无注视点 flow.turning=段进行中 flow.below=夹角<阈值 flow.start=本帧开段\n# precise.gate: rej -1=视图未就绪 0=放行 1=禁转 2=停滞 3=段进行中 4=非站立 5=无目标 6=容差内 7=追角截止\n# turn.seg/segEnd: 开收段 natural=0=段被状态切换杀掉; speed<=0.05=量纲嫌疑 timer>5=段卡死嫌疑\n# ani.decl: Play异常声明 spd<=0=动画冻结; len=0且cb=1=回调死路; ani.miss: 句柄SetSpeed/SetParam落空\n# ani.zombie: 回调挂起且len<=0(兜底巡检盲区)=AI卡死嫌疑\n# move.drive: nav=寻路速度 cfg=属性速度 scale=MoveSpeedScale measured=实测位移速度 animVel=根运动速度 aniSpd=图速度 desire=路径期望速度 simVel=agent仿真实速 radius/avoid/stopped=crowd中和读数 clip/spd=Base层槽\n# aim.sample: 主控准星逐帧(开关=精准转身追踪面板「主控准星逐帧采样」) mode=准星状态 src=瞄准点来源(head/body/search/miss/noray) dir=水平朝向取值路径(proj=投影有效/tiny=过短或非有限) mouse=输入屏幕位 r=投影点距根水平米 p=投影点 yaw/pitch=本帧请求 atkYaw/atkPitch=上一帧仲裁结果 dYaw/dPitch=两者之差 body=身体yaw dBody=请求yaw-身体yaw(右正,站立转身机下一帧看到的夹角) anchorD=身体与当前IK锚点夹角 rot=站立转身段根运动flag tac=据枪态 ikW=瞄准IK权重 anchor=IK锚点 delay=战术延迟目标/输出yaw\n# aim.sample 判级: mouse不动而p在动=相机/根; p不动而dYaw大=检查投影有效性(dir=tiny)与延迟目标/输出(delay); dYaw≈0而body往复=转身机(rot翻转=段起止,body一帧跳=硬扭); |dBody|过90即触发段; ikW翻转=转身禁IK\n# 判死法: clip=Running且spd>0但animVel≈0=根运动未产出; spd≈0=Play声明0速; nav正常measured≈0=落位层; desire≈0且remain>stop=路径层(未就绪/已进停距); desire>0但simVel≈0=模拟未推进\n";
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void JDJPPLFCFHI(NOIBENINIII AGFOOEIJDHF, bool CNLFBBOIJDH)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			float time = Time.time;
			if (!GAFAMDNLJLO.TryGetValue(key, out (bool, float) value) || value.Item1 != CNLFBBOIJDH || !(time - value.Item2 < 1f))
			{
				GAFAMDNLJLO.set_Item(key, (CNLFBBOIJDH, time));
				EGIPPINICBN(AGFOOEIJDHF, "face.call", "compNull=" + (CNLFBBOIJDH ? 1 : 0), CNLFBBOIJDH);
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void PNMKFKLFEKA(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			uint key = AGFOOEIJDHF.DECAHODEMEC;
			JMJNHPHFAIC.Remove(key);
			GHKMCMLMGMD.Remove(key);
			GAOPDDANJBN.Remove(key);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void KBEPCHJDKJD(NOIBENINIII AGFOOEIJDHF, string IMFLEMKBNJJ, string KAAFGNGLFGL, float IMBDBDFDNLH, string HFIPJIAOIKF)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			EGIPPINICBN(AGFOOEIJDHF, "ani.miss", IMFLEMKBNJJ + " kind=" + KAAFGNGLFGL + " val=" + IMBDBDFDNLH.ToString("F2") + " baseClip=" + (HFIPJIAOIKF ?? "none"), GPELKOHMLCG: true);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void OBBAEJNFLBJ(NOIBENINIII AGFOOEIJDHF, string LPGLJLFKGKP, int MOOIAKONNFG, string LOBDEBNLIMD, bool IDEMLDOOOBJ)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF) && IDEMLDOOOBJ)
		{
			EGIPPINICBN(AGFOOEIJDHF, "ani.onEnd", "clip=" + LPGLJLFKGKP + " layer=" + MOOIAKONNFG + " action=" + (LOBDEBNLIMD ?? "none"));
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void GHENKDEGAGN()
	{
		HDICJDHJEKI = null;
		HAFIGOODOEP = null;
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void EAPDMKNJHFN(NOIBENINIII AGFOOEIJDHF, string IKFIGPANENK, float FPNDPJKLOFN, float CLENKDACOHN, float GMLNMKJCLGK, bool LAJPAADFDFP, float MCDAKDBJJPP, float IGGJIGCDGHA)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			float num = NDNFAOLKGEG(AGFOOEIJDHF);
			bool gPELKOHMLCG = (GMLNMKJCLGK <= 0.05f || IGGJIGCDGHA > 5f) | LAJPAADFDFP;
			EGIPPINICBN(AGFOOEIJDHF, "turn.seg", IKFIGPANENK + " step=" + FPNDPJKLOFN.ToString("F1") + " scale=" + CLENKDACOHN.ToString("F1") + " speed=" + GMLNMKJCLGK.ToString("F3") + " stateNull=" + (LAJPAADFDFP ? 1 : 0) + " len=" + MCDAKDBJJPP.ToString("F2") + " timer=" + IGGJIGCDGHA.ToString("F2") + " yaw=" + num.ToString("F1"), gPELKOHMLCG);
		}
	}
}
