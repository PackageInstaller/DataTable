using System;
using LitJson;

internal static class JDCBCKBGIGI
{
	public unsafe static void BJLCPPIHDDB(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("attack_target_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
			{
				throw new ArithmeticException();
			}
			((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (double)/*Error near IL_0004: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (sbyte)(*(byte*)(nint)/*Error near IL_0007: Stack underflow*/);
			/*Error near IL_0008: Unknown opcode: 0xC4*/;
		}));
	}

	public static void PGHDNNFCHMC(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_wait_time_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.OOCOIBFDPPE(p, "wait_time_min_ms", 0, out var IMBDBDFDNLH, "es_wait_time_action");
			HFCNKDNKFHF.OOCOIBFDPPE(p, "wait_time_max_ms", 0, out var IMBDBDFDNLH2, "es_wait_time_action");
			return new HEONCPCPCJH(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2);
		}));
	}

	public static void AOOEHMCCOJJ(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.IIHDKEOFGGI("es_can_attack_target", new BBCOJODONEI((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.HMJGALHBBFB(p, "IsIgnoreObstacle", ILCDJPJKMIA: false, out var IMBDBDFDNLH, "es_can_attack_target");
			HFCNKDNKFHF.HMJGALHBBFB(p, "is_ignore_obstacle", ILCDJPJKMIA: false, out var IMBDBDFDNLH2, "es_can_attack_target");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "MinAngle", 0f, out var IMBDBDFDNLH3, "es_can_attack_target");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "min_angle", 0f, out var IMBDBDFDNLH4, "es_can_attack_target");
			float fFCLNGOPBKB = ((IMBDBDFDNLH3 != 0f) ? IMBDBDFDNLH3 : IMBDBDFDNLH4);
			return new MCJKFEFGNLG(sp.PHKGIKAOOCM(), IMBDBDFDNLH | IMBDBDFDNLH2, fFCLNGOPBKB);
		}));
	}

	public static void IAAINMJDIAJ(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("move_to_target_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_004e: Stack underflow*/ > /*Error near IL_004e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (2u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0056: Stack underflow*/ > /*Error near IL_0056: Stack underflow*/)
			{
				/*Error near IL_0056: Unknown opcode: 0xAF*/;
			}
			do
			{
				if (/*Error near IL_00a2: Stack underflow*/ > /*Error near IL_00a2: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			while (/*Error near IL_00a6: Stack underflow*/ >= /*Error near IL_00a2: ldloca 50 (out-of-bounds)*/);
			/*Error near IL_00a6: Invalid metadata token*/;
		}));
	}

	public static void JFCFACIEEHH(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("get_next_path_pos_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new BNKGECGCKCN(sp)));
	}

	public static void JOKIPCDALCB(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_look_forward_target", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			JIHLENIFKBL.DFILLMJBEMK dFILLMJBEMK = JIHLENIFKBL.DFILLMJBEMK.Target;
			JIHLENIFKBL.DFILLMJBEMK IMBDBDFDNLH2;
			JIHLENIFKBL.DFILLMJBEMK IMBDBDFDNLH3;
			if (HFCNKDNKFHF.ACMNDLPPGCA(p, "TargetType", dFILLMJBEMK, out var IMBDBDFDNLH, "es_look_forward_target") == 0)
			{
				dFILLMJBEMK = IMBDBDFDNLH;
			}
			else if (HFCNKDNKFHF.ACMNDLPPGCA(p, "target_type", dFILLMJBEMK, out IMBDBDFDNLH2, "es_look_forward_target") == 0)
			{
				dFILLMJBEMK = IMBDBDFDNLH2;
			}
			else if (HFCNKDNKFHF.ACMNDLPPGCA(p, "LookTargetType", dFILLMJBEMK, out IMBDBDFDNLH3, "es_look_forward_target") == 0)
			{
				dFILLMJBEMK = IMBDBDFDNLH3;
			}
			return new CJDHLPFPNLC(sp.PHKGIKAOOCM(), dFILLMJBEMK);
		}));
	}

	public static void GMIACJCLLIJ(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("idle_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new MJNFEMIMEPJ(sp)));
	}

	public static void IHNMHHEGCLG(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_share_target_to_friendly_in_range", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.EMNDFIBKDBE(p, "share_radius", 0f, out var IMBDBDFDNLH, "es_share_target_to_friendly_in_range");
			HFCNKDNKFHF.JIEGBJCGBEH(p, "cooldown_ms", 1000L, out var IMBDBDFDNLH2, "es_share_target_to_friendly_in_range");
			HFCNKDNKFHF.JIEGBJCGBEH(p, "omniscience_duration_add_ms", 5000L, out var IMBDBDFDNLH3, "es_share_target_to_friendly_in_range");
			return new NGDIGFNMAAH(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3);
		}));
	}

	public static void CIBFDHGAMIG(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_locomotion_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "type", KPBEJAOPBFC.PEDBPGNIOPH(DEBFDIKGINP.Run), out var IMBDBDFDNLH, "es_locomotion_action");
			HFCNKDNKFHF.IEHPKLPNECJ(p, "action", KPBEJAOPBFC.GGLIBEAOFFD(BNPDONAFMPI.Start), out var IMBDBDFDNLH2, "es_locomotion_action");
			if (!KPBEJAOPBFC.IDOLBKCPADO(IMBDBDFDNLH, out var PAPJDGEPNMB))
			{
				throw new ArgumentException("[EsLocomotionAction] 非法的 type='" + IMBDBDFDNLH + "'，仅支持 move/run/sprint");
			}
			if (!KPBEJAOPBFC.FGELHNIMALH(IMBDBDFDNLH2, out var EKKHGACDHMG))
			{
				throw new ArgumentException("[EsLocomotionAction] 非法的 action='" + IMBDBDFDNLH2 + "'，仅支持 start/end");
			}
			return new ABLDJNFECOA(sp.PHKGIKAOOCM(), PAPJDGEPNMB, EKKHGACDHMG);
		}));
	}

	private static KJACHEJHFFE BOONDDEOPFM(IServiceProvider HPAFDLBKJEA, JsonData PDHMIFOADMN)
	{
		HFCNKDNKFHF.ACMNDLPPGCA(PDHMIFOADMN, "blackboard_type", OECHKHOLHHL.OAGHKLKMBOI.Self, out var IMBDBDFDNLH, "es_set_blackboard_value");
		HFCNKDNKFHF.ACMNDLPPGCA(PDHMIFOADMN, "key", BCAMCNEKLDB.AlertStage0, out var IMBDBDFDNLH2, "es_set_blackboard_value");
		HFCNKDNKFHF.JIEGBJCGBEH(PDHMIFOADMN, "value", 0L, out var IMBDBDFDNLH3, "es_set_blackboard_value");
		HFCNKDNKFHF.EMNDFIBKDBE(PDHMIFOADMN, "max_random_value", 0f, out var IMBDBDFDNLH4, "es_set_blackboard_value");
		HFCNKDNKFHF.EMNDFIBKDBE(PDHMIFOADMN, "min_random_value", 0f, out var IMBDBDFDNLH5, "es_set_blackboard_value");
		HFCNKDNKFHF.ACMNDLPPGCA(PDHMIFOADMN, "operate_type", NIFBKKPBNJD.Set, out var IMBDBDFDNLH6, "es_set_blackboard_value");
		HFCNKDNKFHF.EMNDFIBKDBE(PDHMIFOADMN, "delay_time", 0f, out var IMBDBDFDNLH7, "es_set_blackboard_value");
		PHKIDNIIPKM pHKIDNIIPKM = (HPAFDLBKJEA?.GetService(typeof(PHKIDNIIPKM)) as PHKIDNIIPKM) ?? FKDKHAPECOI.IMEHFOJFKKB;
		AMEKGOKDMFO BKLOHHFDLFL = null;
		object obj = null;
		if (PDHMIFOADMN != null && PDHMIFOADMN.Keys.Contains("value_expression") && (PDHMIFOADMN.get_Item("value_expression") == null || !PDHMIFOADMN.get_Item("value_expression").IsString))
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Expr] compile failed. site=es_set_blackboard_value, value_expression must be a string.");
			return null;
		}
		HFCNKDNKFHF.IEHPKLPNECJ(PDHMIFOADMN, "value_expression", "", out var IMBDBDFDNLH8, "es_set_blackboard_value");
		if (!string.IsNullOrWhiteSpace(IMBDBDFDNLH8))
		{
			FHMLOLGIBEK fHMLOLGIBEK = HPAFDLBKJEA?.GetService(typeof(FHMLOLGIBEK)) as FHMLOLGIBEK;
			obj = (HPAFDLBKJEA?.GetService(typeof(DOLLHDOAGFN)) as DOLLHDOAGFN)?.FMADHOMLJFA();
			if (fHMLOLGIBEK == null || obj == null)
			{
				pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Expr] compile failed. site=es_set_blackboard_value, missing resolver or runtime context.");
				return null;
			}
			int num = AMEKGOKDMFO.KIEJAKPPPOK(IMBDBDFDNLH8, fHMLOLGIBEK, out BKLOHHFDLFL, out var PGJKIKKCAPJ);
			if (num != 0)
			{
				pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[Expr] compile failed. site=es_set_blackboard_value, expr='{IMBDBDFDNLH8}', rc={num}({BELEAJNGHMK.LOBBEKICANH(num)}), detail={PGJKIKKCAPJ}");
				return null;
			}
		}
		return new OPCIELKCIJM(HPAFDLBKJEA.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3, IMBDBDFDNLH4, IMBDBDFDNLH5, IMBDBDFDNLH7, IMBDBDFDNLH6, BKLOHHFDLFL, obj, pHKIDNIIPKM);
	}

	public static void GEDCJPOKHHI(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_skill_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.JIEGBJCGBEH(p, "skillId", 0L, out var IMBDBDFDNLH, "es_skill_action");
			HFCNKDNKFHF.OOCOIBFDPPE(p, "skillIndex", -1, out var IMBDBDFDNLH2, "es_skill_action");
			HFCNKDNKFHF.OOCOIBFDPPE(p, "choose_pos_type", 0, out var IMBDBDFDNLH3, "es_skill_action");
			HFCNKDNKFHF.ACMNDLPPGCA(p, "es_skill_target_type", DNIKDODAFLL.Default, out var IMBDBDFDNLH4, "es_skill_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "is_skill_playing", ILCDJPJKMIA: false, out var IMBDBDFDNLH5, "es_skill_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "min_angle", 0f, out var IMBDBDFDNLH6, "es_skill_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "max_angle", 0f, out var IMBDBDFDNLH7, "es_skill_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "min_distance", 0f, out var IMBDBDFDNLH8, "es_skill_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "max_distance", 0f, out var IMBDBDFDNLH9, "es_skill_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "facing_skill", ILCDJPJKMIA: true, out var IMBDBDFDNLH10, "es_skill_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "is_facing_skill_target", ILCDJPJKMIA: false, out var IMBDBDFDNLH11, "es_skill_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "skill_is_return_idle", ILCDJPJKMIA: true, out var IMBDBDFDNLH12, "es_skill_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "skill_min_angle", 90f, out var IMBDBDFDNLH13, "es_skill_action");
			HFCNKDNKFHF.ACMNDLPPGCA(p, "es_target_select_ruler", IKBICKFLCMK.Default, out var IMBDBDFDNLH14, "es_skill_action");
			return new AMJFJJPAOLI(sp.PHKGIKAOOCM(), (uint)IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3, (int)IMBDBDFDNLH4, IMBDBDFDNLH5, IMBDBDFDNLH6, IMBDBDFDNLH7, IMBDBDFDNLH8, IMBDBDFDNLH9, IMBDBDFDNLH10, IMBDBDFDNLH11, IMBDBDFDNLH12, IMBDBDFDNLH13, IMBDBDFDNLH14);
		}));
	}

	public static void HBIOFOIFGPD(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_set_blackboard_value", new JDMLKMOMHNP(BOONDDEOPFM));
	}

	public static void KKNAAPCCBDG(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("try_enter_combat_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			if (HFCNKDNKFHF.IEHPKLPNECJ(p, "combatFullName", null, out var IMBDBDFDNLH, "try_enter_combat_action") != 0)
			{
				HFCNKDNKFHF.IEHPKLPNECJ(p, "bt_key", null, out IMBDBDFDNLH, "try_enter_combat_action");
			}
			if (string.IsNullOrEmpty(IMBDBDFDNLH))
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] try_enter_combat_action 缺少 bt_key 或 combatFullName，无法创建战斗 BT Action");
			}
			return new CFELPHFHKKN(sp.PHKGIKAOOCM(), IMBDBDFDNLH);
		}));
	}

	public static void DMIAACBMANM(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_play_enemy_sound_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.ACMNDLPPGCA(p, "sound_type", KHLBDCGIDLB.AlertSound, out var IMBDBDFDNLH, "es_play_enemy_sound_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "cooldown", 0f, out var IMBDBDFDNLH2, "es_play_enemy_sound_action");
			return new EFAPBNMOFAL(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2);
		}));
	}
}
