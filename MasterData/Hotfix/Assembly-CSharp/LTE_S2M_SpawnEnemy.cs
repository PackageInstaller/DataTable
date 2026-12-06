using System.Xml;
using UnityEngine;

public class LTE_S2M_SpawnEnemy : LTESpawnEnemy
{
	public int BindSpawnEnemy2MainFieldEventId;

	[HideInInspector]
	public int Init_BindSpawnId;

	public int GridSchemeId;

	public int BindSpawnShow2MainFieldEventId;

	[HideInInspector]
	public int Init_BindShowId;

	public int[] KillStageEnemyIds;

	public uint TimelineShow;

	public LTESpawnEnemy associatedComp;

	public LTE_S2M_SpawnWarning associatedCompShow;

	protected override void PIGAJNHJFFN(XmlElement BCKMLOCPKMD)
	{
		base.PIGAJNHJFFN(BCKMLOCPKMD);
		if (BCKMLOCPKMD.HasAttribute("bind_spawn_enemy_2_mainfield_event_id"))
		{
			BindSpawnEnemy2MainFieldEventId = BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "bind_spawn_enemy_2_mainfield_event_id");
			Init_BindSpawnId = BindSpawnEnemy2MainFieldEventId;
			NHNJOFNIMIO();
		}
		if (BCKMLOCPKMD.HasAttribute("bind_spawn_show_2_mainfield_event_id"))
		{
			BindSpawnShow2MainFieldEventId = BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "bind_spawn_show_2_mainfield_event_id");
			Init_BindShowId = BindSpawnShow2MainFieldEventId;
			ABHCHDLGAOF();
		}
		if (BCKMLOCPKMD.HasAttribute("grid_scheme_id"))
		{
			GridSchemeId = BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "grid_scheme_id");
		}
		if (BCKMLOCPKMD.HasAttribute("kill_stage_enemy_indexs"))
		{
			string[] array = BCKMLOCPKMD.GetAttribute("kill_stage_enemy_indexs").Split('-');
			KillStageEnemyIds = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					KillStageEnemyIds[i] = result;
				}
			}
		}
		if (BCKMLOCPKMD.HasAttribute("timeline_show"))
		{
			TimelineShow = BKMHGHJGIKD.ANLAFJGPLMP(BCKMLOCPKMD, "timeline_show");
		}
	}

	private void NHNJOFNIMIO()
	{
		if (!(associatedComp == null))
		{
			return;
		}
		LTESpawnEnemy[] array = Object.FindObjectsOfType<LTESpawnEnemy>();
		foreach (LTESpawnEnemy lTESpawnEnemy in array)
		{
			if (lTESpawnEnemy.NGLEMGIDJMF == BindSpawnEnemy2MainFieldEventId)
			{
				associatedComp = lTESpawnEnemy;
				break;
			}
		}
	}

	protected override KLIANLLDGJL CHHGPAADHMN()
	{
		return KLIANLLDGJL.EnemyBirthGuildwar;
	}

	public override void MBAAKFBMNON()
	{
		base.MBAAKFBMNON();
		NHNJOFNIMIO();
		ABHCHDLGAOF();
	}

	private string JLEEAHCBGHD()
	{
		string text = "";
		if (KillStageEnemyIds != null)
		{
			int[] killStageEnemyIds = KillStageEnemyIds;
			foreach (int num in killStageEnemyIds)
			{
				text = text + num + "-";
			}
			return text.TrimEnd('-');
		}
		return text;
	}

	protected override void NPAGOCJANEN(XmlElement PBMIOFBFMIF, XmlElement PLDPOFHAAMB)
	{
		base.NPAGOCJANEN(PBMIOFBFMIF, PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("bind_spawn_enemy_2_mainfield_event_id", (associatedComp != null) ? associatedComp.NGLEMGIDJMF.ToString() : (GCLANFKAMEE((uint)BindSpawnEnemy2MainFieldEventId) ? BindSpawnEnemy2MainFieldEventId : 0).ToString());
		PLDPOFHAAMB.SetAttribute("bind_spawn_show_2_mainfield_event_id", (associatedCompShow != null) ? associatedCompShow.NGLEMGIDJMF.ToString() : (GCLANFKAMEE((uint)BindSpawnShow2MainFieldEventId) ? BindSpawnShow2MainFieldEventId : 0).ToString());
		PLDPOFHAAMB.SetAttribute("grid_scheme_id", GridSchemeId.ToString());
		PLDPOFHAAMB.SetAttribute("kill_stage_enemy_indexs", JLEEAHCBGHD());
		PLDPOFHAAMB.SetAttribute("timeline_show", TimelineShow.ToString());
	}

	protected override FNPCDMBDLHL DACLEAEPDKJ()
	{
		return FNPCDMBDLHL.eEnemyBirthGuildwar;
	}

	protected override void AGNDKJCNIFL(ref string FJOHFBDLKDH)
	{
		base.AGNDKJCNIFL(ref FJOHFBDLKDH);
		FJOHFBDLKDH = FJOHFBDLKDH + "|" + ((associatedComp != null) ? associatedComp.NGLEMGIDJMF.ToString() : BindSpawnEnemy2MainFieldEventId.ToString());
		FJOHFBDLKDH = FJOHFBDLKDH + "," + ((associatedCompShow != null) ? associatedCompShow.NGLEMGIDJMF.ToString() : BindSpawnShow2MainFieldEventId.ToString());
		FJOHFBDLKDH = FJOHFBDLKDH + "," + GridSchemeId;
		FJOHFBDLKDH = FJOHFBDLKDH + "," + JLEEAHCBGHD();
		FJOHFBDLKDH = FJOHFBDLKDH + "," + TimelineShow;
	}

	private void ABHCHDLGAOF()
	{
		if (!(associatedCompShow == null))
		{
			return;
		}
		LTE_S2M_SpawnWarning[] array = Object.FindObjectsOfType<LTE_S2M_SpawnWarning>();
		foreach (LTE_S2M_SpawnWarning lTE_S2M_SpawnWarning in array)
		{
			if (lTE_S2M_SpawnWarning.NGLEMGIDJMF == BindSpawnEnemy2MainFieldEventId)
			{
				associatedCompShow = lTE_S2M_SpawnWarning;
				break;
			}
		}
	}
}
