using System.Xml;
using UnityEngine;

public class LTE_S2M_SpawnWarning : LTESpawnWarning
{
	public uint BindSpawnEnemy2MainFieldEventId;

	[HideInInspector]
	public uint Init_BindSpawnEnemy2MainFieldEventId;

	public uint GridSchemeId;

	public uint HintId;

	public uint BindSpawnEventId;

	[HideInInspector]
	public uint Init_BindSpawnEventId;

	public LTE_S2M_SpawnEnemy spawnEvent;

	public LTESpawnEnemy associatedComp;

	public override void MBAAKFBMNON()
	{
		base.MBAAKFBMNON();
		LNPONAMKNPO();
		NHNJOFNIMIO();
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("func", ((int)CHHGPAADHMN()).ToString());
		string text = string.Empty;
		foreach (PEHOEJELMKM gridId in gridIds)
		{
			if (gridId == null)
			{
				Debug.LogError("仅提示：事件Grid - " + gameObject.name + " 存在空配置!");
			}
			int num = (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + gridId.BGNGHDPGLFL.GroupID;
			text += $"{gridId.IHCHOJFOAAJ}|{num}|{gridId.MICLJJNHJEA.x},{gridId.MICLJJNHJEA.y};";
		}
		text = text.Trim(';') + ":";
		text += $"{Countdown}|{ReFlushCountdownStageSide.ToString()}";
		text = text + $":{((associatedComp != null) ? associatedComp.NGLEMGIDJMF : ((int)BindSpawnEnemy2MainFieldEventId))}," + $"{GridSchemeId},{HintId},{((spawnEvent != null) ? spawnEvent.NGLEMGIDJMF : ((int)BindSpawnEventId))}";
		JJFCCPGGFEN.SetAttribute("args", text);
		return true;
	}

	protected override void NPAGOCJANEN(XmlElement PBMIOFBFMIF, XmlElement PLDPOFHAAMB)
	{
		base.NPAGOCJANEN(PBMIOFBFMIF, PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("bind_spawn_enemy_2_main_field_event_id", (associatedComp != null) ? associatedComp.NGLEMGIDJMF.ToString() : BindSpawnEnemy2MainFieldEventId.ToString());
		PLDPOFHAAMB.SetAttribute("grid_scheme_id", GridSchemeId.ToString());
		PLDPOFHAAMB.SetAttribute("hint_id", HintId.ToString());
		PLDPOFHAAMB.SetAttribute("bind_spawn_id", (spawnEvent != null) ? spawnEvent.NGLEMGIDJMF.ToString() : BindSpawnEventId.ToString());
	}

	protected override FNPCDMBDLHL DACLEAEPDKJ()
	{
		return FNPCDMBDLHL.eEnemyBirthWarningGuildwar;
	}

	protected override void PIGAJNHJFFN(XmlElement BCKMLOCPKMD)
	{
		base.PIGAJNHJFFN(BCKMLOCPKMD);
		if (BCKMLOCPKMD.HasAttribute("bind_spawn_enemy_2_main_field_event_id"))
		{
			BindSpawnEnemy2MainFieldEventId = (uint)BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "bind_spawn_enemy_2_main_field_event_id");
			Init_BindSpawnEnemy2MainFieldEventId = BindSpawnEnemy2MainFieldEventId;
			NHNJOFNIMIO();
		}
		if (BCKMLOCPKMD.HasAttribute("grid_scheme_id"))
		{
			GridSchemeId = (uint)BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "grid_scheme_id");
		}
		if (BCKMLOCPKMD.HasAttribute("hint_id"))
		{
			HintId = (uint)BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "hint_id");
		}
		if (BCKMLOCPKMD.HasAttribute("bind_spawn_id"))
		{
			BindSpawnEventId = (uint)BKMHGHJGIKD.MPLIAOHHMHE(BCKMLOCPKMD, "bind_spawn_id");
			Init_BindSpawnEventId = BindSpawnEventId;
			LNPONAMKNPO();
		}
	}

	protected override KLIANLLDGJL CHHGPAADHMN()
	{
		return KLIANLLDGJL.EnemyBirthWarningGuildwar;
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

	private void LNPONAMKNPO()
	{
		if (!(spawnEvent == null))
		{
			return;
		}
		LTE_S2M_SpawnEnemy[] array = Object.FindObjectsOfType<LTE_S2M_SpawnEnemy>();
		foreach (LTE_S2M_SpawnEnemy lTE_S2M_SpawnEnemy in array)
		{
			if (lTE_S2M_SpawnEnemy.NGLEMGIDJMF == BindSpawnEventId)
			{
				spawnEvent = lTE_S2M_SpawnEnemy;
				break;
			}
		}
	}
}
