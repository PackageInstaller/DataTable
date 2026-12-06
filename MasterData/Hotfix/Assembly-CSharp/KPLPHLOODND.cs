using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using CommonFrameWork;

public static class KPLPHLOODND
{
	public static long KCOKAOCELHO;

	public static long MFPJNGCFPMA;

	public static long BILELEMKBFO;

	public static long APKEKEDDGKP;

	public static long KCFKNNAAAPL;

	public static long HMFGMPOGBHB;

	public static long FFKOOEKAAIE;

	public static long DPFHLILKJED;

	public static long NAJPPFGKNCF;

	public static long FHEAEDBCBPD;

	public static long NCCBBNMMBMI;

	public static long OBBEAFEFFJJ;

	public static string[] GMAFIKLOKMI;

	public static string[] IFCECNBDDFE;

	public static string[] EOOIEBLCAEH;

	public static string[] HGEOGIGNDIM;

	public static string[] PDNFEKLDFKG;

	public static string[] JHCCOKMMFEJ;

	public static string[] ODEHLIHNLFC;

	private static Dictionary<string, long> IICBMILGDFC;

	private static Dictionary<string, long> EKCBDNDAKFK;

	private static Dictionary<long, string> BHLPGAGELLO;

	private static StringBuilder AKOADFODKHH;

	private static void GLDGNBDEDDG(string[] JPDBIPELKJK, long PAPJDGEPNMB)
	{
		foreach (string text in JPDBIPELKJK)
		{
			if (text.Contains("(.*)"))
			{
				if (!EKCBDNDAKFK.ContainsKey(text))
				{
					EKCBDNDAKFK.Add(text, PAPJDGEPNMB);
				}
				if (EKCBDNDAKFK.get_Item(text) == KCOKAOCELHO)
				{
					EKCBDNDAKFK.set_Item(text, PAPJDGEPNMB);
				}
				else
				{
					EKCBDNDAKFK.get_Item(text) |= PAPJDGEPNMB;
				}
			}
			else
			{
				if (!IICBMILGDFC.ContainsKey(text))
				{
					IICBMILGDFC.Add(text, PAPJDGEPNMB);
				}
				if (IICBMILGDFC.get_Item(text) == KCOKAOCELHO)
				{
					IICBMILGDFC.set_Item(text, PAPJDGEPNMB);
				}
				else
				{
					IICBMILGDFC.get_Item(text) |= PAPJDGEPNMB;
				}
			}
		}
	}

	public static long BOBGHFFKMCI(string EHFIHEGKPPF)
	{
		if (!IICBMILGDFC.TryGetValue(EHFIHEGKPPF, out var value))
		{
			value = OBBEAFEFFJJ;
			foreach (KeyValuePair<string, long> item in EKCBDNDAKFK)
			{
				if (Regex.Matches(EHFIHEGKPPF, item.Key).Count != 0)
				{
					value = item.Value;
					break;
				}
			}
			IICBMILGDFC.Add(EHFIHEGKPPF, value);
		}
		return value;
	}

	public static string HBPFGOPLFCH(long LMBHOHNMDID)
	{
		AKOADFODKHH.Clear();
		foreach (KeyValuePair<long, string> item in BHLPGAGELLO)
		{
			if ((item.Key & LMBHOHNMDID) != 0L)
			{
				AKOADFODKHH.Append(item.Value);
				AKOADFODKHH.Append("&");
			}
		}
		return AKOADFODKHH.ToString().TrimEnd('&');
	}

	static KPLPHLOODND()
	{
		KCOKAOCELHO = 1L;
		MFPJNGCFPMA = 2L;
		BILELEMKBFO = 4L;
		APKEKEDDGKP = 8L;
		KCFKNNAAAPL = 16L;
		HMFGMPOGBHB = 32L;
		FFKOOEKAAIE = 64L;
		DPFHLILKJED = 128L;
		NAJPPFGKNCF = 256L;
		FHEAEDBCBPD = 512L;
		NCCBBNMMBMI = 1024L;
		OBBEAFEFFJJ = 1073741824L;
		IICBMILGDFC = new Dictionary<string, long>();
		EKCBDNDAKFK = new Dictionary<string, long>();
		BHLPGAGELLO = new Dictionary<long, string>();
		AKOADFODKHH = new StringBuilder();
		BHLPGAGELLO.Add(KCOKAOCELHO, "CommonResource");
		BHLPGAGELLO.Add(MFPJNGCFPMA, "BattleResource");
		BHLPGAGELLO.Add(BILELEMKBFO, "InternalCommonResource");
		BHLPGAGELLO.Add(APKEKEDDGKP, "CommandCenterResource");
		BHLPGAGELLO.Add(KCFKNNAAAPL, "DormSceneResource");
		BHLPGAGELLO.Add(HMFGMPOGBHB, "GarageSceneResource");
		BHLPGAGELLO.Add(FFKOOEKAAIE, "LoginSceneResource");
		BHLPGAGELLO.Add(OBBEAFEFFJJ, "UnDefineResource");
		BHLPGAGELLO.Add(FHEAEDBCBPD, "CommonResource");
		IFCECNBDDFE = new string[1] { "assets-artsresource-effect-effect_sub-(.*).ab" };
		GMAFIKLOKMI = new string[19]
		{
			"atlas_common.ab", "atlas_icon.ab", "atlas_item.ab", "assets-cpugrade-.ab", "assets-_ui-characterres-(.*).ab", "assets-_ui-icon-(.*).ab", "assets-artsresource-fonts.ab", "assets-shaderlab.ab", "assets-_ui-avg.ab", "assets-config-avgcfg.ab",
			"assets-configprefab-avg-(.*).ab", "assets-config-lua.ab", "assets-artsresource-effect-avg.ab", "assets-cutscene-(.*).ab", "assets-procore-(.*).ab", "assets-proflares.ab", "assets-_ui-uiloadings.ab", "assets-_ui-netsyncs.ab", "assets-artsresource-commonres.ab"
		};
		EOOIEBLCAEH = new string[19]
		{
			"assets-_ui-combat.ab", "assets-_ui-combatlauncher.ab", "assets-_ui-combatpreparation.ab", "assets-level-(.*).ab", "atlas_combat.ab", "assets-configprefab-character-(.*).ab", "assets-configprefab-tokens.ab", "assets-artsresource-weapon-(.*).ab", "assets-artsresource-player-(.*).ab", "assets-artsresource-enemy-(.*).ab",
			"assets-configprefab-weapon-player.ab", "assets-artsresource-scene-main-(.*).ab", "assets-artsresource-scene-sim-(.*).ab", "assets-artsresource-scene-slg_01.ab", "assets-artsresource-scene-slg_01-(.*).ab", "assets-artsresource-scene-slg.ab", "assets-artsresource-commonres-materials.ab", "assets-artsresource-effect-effect_sum-(.*).ab", "assets-artsresource-effect-effect_sum.ab"
		};
		HGEOGIGNDIM = new string[57]
		{
			"atlas_battleindex.ab", "atlas_character.ab", "atlas_chat.ab", "atlas_combatlauncher.ab", "atlas_commandcenter.ab", "atlas_currency.ab", "atlas_dailycheckin.ab", "atlas_emoji.ab", "atlas_friend.ab", "atlas_guild.ab",
			"atlas_mail.ab", "atlas_post.ab", "atlas_pvp.ab", "atlas_quest.ab", "atlas_readme.ab", "atlas_repository.ab", "atlas_simcombat.ab", "atlas_skillupgrade.ab", "atlas_store.ab", "atlas_story.ab",
			"atlas_weapon.ab", "assets-_ui-achievementpanel.ab", "assets-_ui-adjustant.ab", "assets-_ui-battleindex.ab", "assets-_ui-character.ab", "assets-_ui-chat.ab", "assets-_ui-checkin.ab", "assets-_ui-combatlauncher.ab", "assets-_ui-dailyquest.ab", "assets-_ui-equipbuild.ab",
			"assets-_ui-equipdetail.ab", "assets-_ui-equipmentenhancepanels.ab", "assets-_ui-friend.ab", "assets-_ui-guild.ab", "assets-_ui-itemdetailpanel.ab", "assets-_ui-levelselect.ab", "assets-_ui-levelupreward.ab", "assets-_ui-mail.ab", "assets-_ui-mentalcircuit.ab", "assets-_ui-picture-chapterstory.ab",
			"assets-_ui-post.ab", "assets-_ui-pvp.ab", "assets-_ui-readme.ab", "assets-_ui-repository.ab", "assets-_ui-simcombat.ab", "assets-_ui-store.ab", "assets-_ui-storeexchange.ab", "assets-_ui-story.ab", "assets-_ui-weapon.ab", "assets-_ui-currency.ab",
			"assets-_ui-achievementpanel.ab", "assets-_ui-commandcenter.ab", "assets-configprefab-barrackmodel-(.*).ab", "assets-artsresource-player-(.*).ab", "assets-scene-commandcenter.unity.ab", "assets-_ui-commonres.ab", "assets-_ui-uicommonframework.ab"
		};
		PDNFEKLDFKG = new string[6] { "assets-_ui-dorm.ab", "assets-artsresource-dormres.ab", "assets-configprefab-dorm.ab", "assets-config-dormdata.ab", "assets-artsresource-player-(.*).ab", "assets-scene-dorm.unity.ab" };
		JHCCOKMMFEJ = new string[3] { "atlas_gacha.ab", "assets-_ui-gashapon.ab", "assets-scene-gacha.unity.ab" };
		ODEHLIHNLFC = new string[2] { "assets-_ui-login.ab", "assets-scene-login.unity.ab" };
	}

	public static void GGMBBFPLMHH()
	{
		GLDGNBDEDDG(GMAFIKLOKMI, KCOKAOCELHO);
		GLDGNBDEDDG(IFCECNBDDFE, BILELEMKBFO);
		GLDGNBDEDDG(HGEOGIGNDIM, APKEKEDDGKP);
		GLDGNBDEDDG(PDNFEKLDFKG, KCFKNNAAAPL);
		GLDGNBDEDDG(JHCCOKMMFEJ, HMFGMPOGBHB);
		GLDGNBDEDDG(EOOIEBLCAEH, MFPJNGCFPMA);
		GLDGNBDEDDG(ODEHLIHNLFC, FFKOOEKAAIE);
	}

	public static bool JKACDGFDBCG(out string ILNNHDBMNMF, out long EPKAPFGDHLC)
	{
		ILNNHDBMNMF = null;
		EPKAPFGDHLC = OBBEAFEFFJJ;
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (lOADBBADNNB == null)
		{
			return false;
		}
		ILNNHDBMNMF = lOADBBADNNB.GetType().ToString();
		EPKAPFGDHLC = lOADBBADNNB.JFMDIEFNDGG;
		return true;
	}
}
