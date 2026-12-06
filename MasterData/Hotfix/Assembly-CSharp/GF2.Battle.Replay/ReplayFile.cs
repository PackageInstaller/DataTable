using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Battle.Replay;

[Serializable]
[AKKEFECJKHH]
public sealed class ReplayFile
{
	public int ReplayFileVersion = 4;

	public string Uid;

	public long StageId;

	[HideInInspector]
	public long CreationTime;

	public ReplayEnvironment Environment;

	public bool IsTest;

	public List<DEACNKANDJN> RecordList = new List<DEACNKANDJN>();

	public long SnapshotSchemaHash { get; set; }

	public bool IsReplay { get; set; }

	public string FilePath { get; set; }

	public bool IsCorrupted { get; set; }

	private string EMICHCDOLMK()
	{
		return new DateTime(CreationTime).ToLocalTime().ToString("HH:mm:ss MM/dd/yyyy");
	}

	public static ReplayFile LFEJBIAGOFG()
	{
		return new ReplayFile();
	}

	private ReplayFile()
	{
	}

	public override string ToString()
	{
		return string.Join(", ", Uid, StageId, EMICHCDOLMK());
	}

	public static ReplayFile EPBGECLOGCC(long PAPNJOHELJJ, KAOFLFGGEPF KGDHMOCDEHJ)
	{
		return new ReplayFile
		{
			Uid = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK,
			StageId = PAPNJOHELJJ,
			IsTest = (KGDHMOCDEHJ != null && (((bool?)((OEOEHHODOMN)KGDHMOCDEHJ).JOKJKBCBJAG("TestMode")) ?? false)),
			CreationTime = DateTime.Now.ToUniversalTime().Ticks,
			Environment = ReplayEnvironment.MLKMGOPCDNO(),
			SnapshotSchemaHash = -8057612845397855340L,
			IsReplay = (KGDHMOCDEHJ != null && (((bool?)((OEOEHHODOMN)KGDHMOCDEHJ).JOKJKBCBJAG("BattleReplay")) ?? false))
		};
	}
}
