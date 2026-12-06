using System;
using LitJson;

internal static class PPKGBGNGKPG
{
	private static int EHHLGNAGEJE(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_face_moving_target_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.EMNDFIBKDBE(p, "prediction_distance", 0f, out var IMBDBDFDNLH, "es_face_moving_target_action");
			HFCNKDNKFHF.JIEGBJCGBEH(p, "max_wait_ms", 12000L, out var IMBDBDFDNLH2, "es_face_moving_target_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "skip_failed_target", ILCDJPJKMIA: false, out var IMBDBDFDNLH3, "es_face_moving_target_action");
			if (IMBDBDFDNLH2 <= 0)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[es_face_moving_target_action] max_wait_ms must be positive; using default");
				IMBDBDFDNLH2 = 12000L;
			}
			return new EHBDPPLLBLJ(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("es_clear_alert_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new OOMCAAHICDM(sp.PHKGIKAOOCM())));
		return 0;
	}

	private unsafe static int DHPPBLBKEJF(PHEEPCOGGGB FAPBHCGKGLH)
	{
		FAPBHCGKGLH.MLGBPJDKCCH("es_stop_move_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new IBAGHEMIDJA(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("alert_target_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new DONGFDACJLO(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("clear_enemy_spotted_urgent_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new BIOMBNGNHLA(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("destroy_self_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new DCPPABHJPDM(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("dk_claim_interact_obj_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new DGCOGHOEAPM(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("dk_use_interact_obj_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new JCKEIDMNMGP(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("dk_release_interact_obj_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new CPAONCEOCFK(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("es_shoot_end_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new KFOKAJMCOAO(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("es_team_share_dubious_point", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new MGKPPFHBAHK(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("mark_bt_exit_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new KIPCGKNFIDO()));
		FAPBHCGKGLH.MLGBPJDKCCH("npc_stand_hold_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new JKIEIKMMDMN(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("npc_update_perception_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new HCMPIJEJLDF(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("prepare_encounter_runtime_context_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new BHMBCFMCFMB(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("reload_bullet_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new MGJEABHPKKD(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("remove_memory_target_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new GANDELKAOPK(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("set_destination_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new GKHCBLNGPAF(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("try_exit_bt_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new OEKFLNDHKCK()));
		FAPBHCGKGLH.MLGBPJDKCCH("unit_ui_set_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new GFHJNLBINKC(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("update_detect_player_pos_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new LFMLKHIHLOH(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("es_team_share_alert", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new FDOMLBFMAEK(sp.PHKGIKAOOCM(), 1L)));
		FAPBHCGKGLH.MLGBPJDKCCH("evade_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "body_part", "full_body", out var _, "evade_action");
			HFCNKDNKFHF.IEHPKLPNECJ(p, "duration", "short", out var _, "evade_action");
			return new DKAPFHPOFAF(sp.PHKGIKAOOCM());
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("out_of_combat_checker_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.JIEGBJCGBEH(p, "out_combat_grace_time_ms", 5000L, out var IMBDBDFDNLH, "out_of_combat_checker_action");
			return new HFCFKHMLKOI(IMBDBDFDNLH);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("set_stop_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new BHJKCBKJJJF(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("call_support_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "body_part", "upper_body", out var _, "call_support_action");
			return new GIDOGFENLEL(sp.PHKGIKAOOCM());
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("pistol_fire_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "body_part", "upper_body", out var _, "pistol_fire_action");
			return new AIJMBANJNPF(sp.PHKGIKAOOCM());
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("run_forward_with_pistol_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "body_part", "full_body", out var _, "run_forward_with_pistol_action");
			return new GBJEPBFPGIJ(sp.PHKGIKAOOCM());
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("throw_smoke_and_consume_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "body_part", "upper_body", out var _, "throw_smoke_and_consume_action");
			return new HEMKBGMBFMG(sp.PHKGIKAOOCM());
		}));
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
			HFCNKDNKFHF.EMNDFIBKDBE(p, "prediction_distance", 0f, out var IMBDBDFDNLH15, "es_skill_action");
			return new AMJFJJPAOLI(sp.PHKGIKAOOCM(), (uint)IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3, (int)IMBDBDFDNLH4, IMBDBDFDNLH5, IMBDBDFDNLH6, IMBDBDFDNLH7, IMBDBDFDNLH8, IMBDBDFDNLH9, IMBDBDFDNLH10, IMBDBDFDNLH11, IMBDBDFDNLH12, IMBDBDFDNLH13, IMBDBDFDNLH14, IMBDBDFDNLH15);
		}));
		JDCBCKBGIGI.BJLCPPIHDDB(FAPBHCGKGLH);
		JDCBCKBGIGI.IAAINMJDIAJ(FAPBHCGKGLH);
		JDCBCKBGIGI.GEDCJPOKHHI(FAPBHCGKGLH);
		JDCBCKBGIGI.HBIOFOIFGPD(FAPBHCGKGLH);
		JDCBCKBGIGI.JOKIPCDALCB(FAPBHCGKGLH);
		JDCBCKBGIGI.CIBFDHGAMIG(FAPBHCGKGLH);
		JDCBCKBGIGI.KKNAAPCCBDG(FAPBHCGKGLH);
		JDCBCKBGIGI.GMIACJCLLIJ(FAPBHCGKGLH);
		JDCBCKBGIGI.JFCFACIEEHH(FAPBHCGKGLH);
		FAPBHCGKGLH.MLGBPJDKCCH("dk_random_move_pos_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new GBJKLDOPNJF(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("es_relax_move_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new OPFPDLLPMBJ(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("es_relax_wait_move_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new JGIMJICHDKC(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("set_patrol_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new MFLOIIGLBDP(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("prepare_combat_runtime_context_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.JIEGBJCGBEH(p, "omniscience_duration_add_ms", 5000L, out var IMBDBDFDNLH, "prepare_combat_runtime_context_action");
			HFCNKDNKFHF.JIEGBJCGBEH(p, "threat_switch_ratio_add", 100L, out var IMBDBDFDNLH2, "prepare_combat_runtime_context_action");
			return new BDKJGELKDOK(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("es_keep_distance_battle_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.EMNDFIBKDBE(p, "random_min_angle", 0f, out var IMBDBDFDNLH, "es_keep_distance_battle_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "random_max_angle", 45f, out var IMBDBDFDNLH2, "es_keep_distance_battle_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "random_interval", 5f, out var IMBDBDFDNLH3, "es_keep_distance_battle_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "is_back_off", ILCDJPJKMIA: true, out var IMBDBDFDNLH4, "es_keep_distance_battle_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "random_min_range", 2f, out var IMBDBDFDNLH5, "es_keep_distance_battle_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "random_max_range", 4f, out var IMBDBDFDNLH6, "es_keep_distance_battle_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "max_move_distance", 0f, out var IMBDBDFDNLH7, "es_keep_distance_battle_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "wait_reach_target", ILCDJPJKMIA: false, out var IMBDBDFDNLH8, "es_keep_distance_battle_action");
			return new FFAHEDFNJEO(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3, IMBDBDFDNLH4, IMBDBDFDNLH5, IMBDBDFDNLH6, IMBDBDFDNLH7, IMBDBDFDNLH8);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("es_entity_hud_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.OOCOIBFDPPE(p, "emoji_type", 0, out var IMBDBDFDNLH, "es_entity_hud_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "emoji_time", 2f, out var IMBDBDFDNLH2, "es_entity_hud_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "cooldown", 0f, out var IMBDBDFDNLH3, "es_entity_hud_action");
			return new JOJIFDGPKCC(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH(GECKBBCGPJK.FGKBDPGEDFA, new JDMLKMOMHNP(new GECKBBCGPJK().CPHAJOBJLKL));
		FAPBHCGKGLH.MLGBPJDKCCH(OMIOPPNLOAL.FGKBDPGEDFA, new JDMLKMOMHNP(new OMIOPPNLOAL().CPHAJOBJLKL));
		FAPBHCGKGLH.MLGBPJDKCCH("es_sprint_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.EMNDFIBKDBE(p, "maxRot", 0f, out var IMBDBDFDNLH, "es_sprint_action");
			HFCNKDNKFHF.EMNDFIBKDBE(p, "minRot", 0f, out var IMBDBDFDNLH2, "es_sprint_action");
			return new IGOOMOGIHOD(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("es_turn_speed_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.EMNDFIBKDBE(p, "Scale", 100f, out var IMBDBDFDNLH, "es_turn_speed_action");
			return new CCLDLOIGJJF(sp.PHKGIKAOOCM(), IMBDBDFDNLH);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("es_enity_ani_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.IEHPKLPNECJ(p, "DarKovSkillAniType", "DarKovSkillAniType.NormalSkill", out var IMBDBDFDNLH, "es_enity_ani_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "IsFullBody", ILCDJPJKMIA: true, out var IMBDBDFDNLH2, "es_enity_ani_action");
			HFCNKDNKFHF.HMJGALHBBFB(p, "IsEntityAniPlaying", ILCDJPJKMIA: false, out var IMBDBDFDNLH3, "es_enity_ani_action");
			return new KODGALAKOCA(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("es_set_lock_state_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.HMJGALHBBFB(p, "IsLockState", ILCDJPJKMIA: true, out var IMBDBDFDNLH, "es_set_lock_state_action");
			return new BKGMDHEPDGJ(sp.PHKGIKAOOCM(), IMBDBDFDNLH);
		}));
		JDCBCKBGIGI.PGHDNNFCHMC(FAPBHCGKGLH);
		JDCBCKBGIGI.DMIAACBMANM(FAPBHCGKGLH);
		JDCBCKBGIGI.IHNMHHEGCLG(FAPBHCGKGLH);
		FAPBHCGKGLH.MLGBPJDKCCH("set_combat_entry_point_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new EMICMFPIIIP(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("clear_combat_entry_point_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) => new MMGHHDIHMIG(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.MLGBPJDKCCH("clear_combat_threat_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.HMJGALHBBFB(p, "squad_scope", ILCDJPJKMIA: false, out var IMBDBDFDNLH, "clear_combat_threat_action");
			HFCNKDNKFHF.JIEGBJCGBEH(p, "return_timeout_ms", 15000L, out var IMBDBDFDNLH2, "clear_combat_threat_action");
			return new DGJMCPJEAGH(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2);
		}));
		FAPBHCGKGLH.MLGBPJDKCCH("suppress_vision_action", new JDMLKMOMHNP((IServiceProvider sp, JsonData p) =>
		{
			HFCNKDNKFHF.HMJGALHBBFB(p, "squad_scope", ILCDJPJKMIA: false, out var IMBDBDFDNLH, "suppress_vision_action");
			HFCNKDNKFHF.JIEGBJCGBEH(p, "duration_ms", 0L, out var IMBDBDFDNLH2, "suppress_vision_action");
			return new DIHJCJLAAEH(sp.PHKGIKAOOCM(), IMBDBDFDNLH, IMBDBDFDNLH2);
		}));
		FAPBHCGKGLH.IIHDKEOFGGI("es_have_target", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new DCCMMCDFOKN(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("can_attack_target_action", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new DDOOPOHJEAC(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("CanChaseTarget", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new PKCENPKMBGJ(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("CanDetectedTarget", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new LPHEADLPMBI(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("es_have_dubious_point", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new IEILMBJMIFP(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("es_squad_other_have_dubious_point", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new CJMIHLFHMPP(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("es_is_leader", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new ICPJOJMJLHM(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("es_is_team", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new FOCKCHHFKHG(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("is_in_squad_condition", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new BJMKDMNNFME(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("es_is_patrol_or_wander", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new KIGHDFJDBBI(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.IIHDKEOFGGI("is_squad_leader_condition", new BBCOJODONEI((IServiceProvider sp, JsonData p) => new PLNEFENOMOJ(sp.PHKGIKAOOCM())));
		JDCBCKBGIGI.AOOEHMCCOJJ(FAPBHCGKGLH);
		FAPBHCGKGLH.IIHDKEOFGGI(CAKPOMOKMLD.FGKBDPGEDFA, new BBCOJODONEI(new CAKPOMOKMLD().CPHAJOBJLKL));
		FAPBHCGKGLH.IIHDKEOFGGI(FGEICOCPHME.FGKBDPGEDFA, new BBCOJODONEI(new FGEICOCPHME().CPHAJOBJLKL));
		FAPBHCGKGLH.IIHDKEOFGGI(DKPDNFLBLGI.FGKBDPGEDFA, new BBCOJODONEI(new DKPDNFLBLGI().CPHAJOBJLKL));
		FAPBHCGKGLH.IIHDKEOFGGI(ODMOPFKNNHH.FGKBDPGEDFA, new BBCOJODONEI(new ODMOPFKNNHH().CPHAJOBJLKL));
		FAPBHCGKGLH.ODMBGDJNCFO("target_fire_score", new OIFDEKGBHBD((IServiceProvider sp, JsonData p) => new ODKBNOACIAM(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.ODMBGDJNCFO("reload_score", new OIFDEKGBHBD((IServiceProvider sp, JsonData p) => new JHKADNNLKOM(sp.PHKGIKAOOCM())));
		FAPBHCGKGLH.ODMBGDJNCFO(BPLNCBIJIMJ.FGKBDPGEDFA, new OIFDEKGBHBD(new BPLNCBIJIMJ().CPHAJOBJLKL));
		FAPBHCGKGLH.ODMBGDJNCFO(FOHDCPBDIIP.FGKBDPGEDFA, new OIFDEKGBHBD(new FOHDCPBDIIP().CPHAJOBJLKL));
		FAPBHCGKGLH.ODMBGDJNCFO(CNLEGMOLGFF.FGKBDPGEDFA, new OIFDEKGBHBD(new CNLEGMOLGFF().CPHAJOBJLKL));
		FAPBHCGKGLH.ODMBGDJNCFO(NGCHAGJBHGO.FGKBDPGEDFA, new OIFDEKGBHBD(new NGCHAGJBHGO().CPHAJOBJLKL));
		return 0;
	}

	public static int CCMIHKDCKPG(PHEEPCOGGGB FAPBHCGKGLH)
	{
		if (FAPBHCGKGLH == null)
		{
			throw new ArgumentNullException("reg");
		}
		DHPPBLBKEJF(FAPBHCGKGLH);
		return EHHLGNAGEJE(FAPBHCGKGLH);
	}
}
