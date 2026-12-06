using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

[Serializable]
public class PlatformJumpLevelData : IComparable<PlatformJumpLevelData>
{
	[CompilerGenerated]
	private sealed class EJBCPCDFOPN
	{
		public int id;

		internal bool HOEFKHLNKJP(PlatformJumpPlatformGenerateData t)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		internal bool BKCCEEPOPLL(PlatformJumpPlatformGenerateData t)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		public EJBCPCDFOPN()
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
	private sealed class JOKDAAHNODP
	{
		public int id;

		internal bool JEPFEANFKMA(PlatformJumpEnemyGenerateData t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = /*Error near IL_0004: Stack underflow*/+ (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Invalid branch target*/;
			}
		}

		public JOKDAAHNODP()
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

		internal bool POBDDPNGOND(PlatformJumpEnemyGenerateData t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = /*Error near IL_0004: Stack underflow*/+ (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Invalid branch target*/;
			}
		}
	}

	public int id;

	public int phaseHeight;

	public bool isBossPhase;

	public int phaseCount;

	public string boss_level_string;

	public uint level_environment;

	public float baseScore;

	public int boardLength;

	public float platformGapMin;

	public float platformGapMax;

	public int platformOffsetMin;

	public int platformOffsetMax;

	public List<int> platformOffsetWeight;

	public List<PlatformJumpPlatformGenerateData> platformIDList;

	public int platformMoveChance = 10;

	public int platformMoveMinHeight = 18;

	public float platformMoveSpeed = 1f;

	public float platformMoveRange;

	public int itemGenerateChance = 10;

	public int itemGenerateMinHeight = 10;

	public List<PlatformJumpItemGenerateData> itemIDList;

	public int itemGenerateDuplicateProtect = 10;

	public int enemyGenerateChance = 10;

	public int enemyGenerateMinHeight = 10;

	public List<PlatformJumpEnemyGenerateData> enemyIDList;

	public int enemyMoveChance = 10;

	public float enemyMoveRange;

	public float heightScoreCoef = 1.5f;

	public float playerJumpHeight = 4f;

	public int backGroundNum;

	public PlatformJumpLevelData(MGADJOFNCLE DMLAAAJAFLL, int EHKAFKNKJII)
	{
		id = (int)DMLAAAJAFLL.IHCHOJFOAAJ;
		phaseHeight = EHKAFKNKJII;
		phaseCount = (int)DMLAAAJAFLL.ODMAPFKNDAO;
		baseScore = (float)DMLAAAJAFLL.OOPCDMFNNIE;
		if (DMLAAAJAFLL.JFMIDEKFGIG > 0.0)
		{
			playerJumpHeight = (float)DMLAAAJAFLL.JFMIDEKFGIG;
		}
		if (DMLAAAJAFLL.JOFKANPGNHN == 2)
		{
			isBossPhase = true;
			if (LKPKEOCIFAI.GNKAOBGKKPJ.GetDataById((int)DMLAAAJAFLL.AGFPAILHKKA) != null)
			{
				boss_level_string = LKPKEOCIFAI.GNKAOBGKKPJ.GetDataById((int)DMLAAAJAFLL.AGFPAILHKKA).NFEPAPOLJLN;
			}
		}
		else
		{
			isBossPhase = false;
		}
		isBossPhase = false;
		level_environment = DMLAAAJAFLL.LNLGLIFGALN;
		platformOffsetWeight = new List<int>();
		platformIDList = new List<PlatformJumpPlatformGenerateData>();
		string[] array = DMLAAAJAFLL.MBPNCKMENFP.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2)
			{
				int result = 0;
				int result2 = 0;
				int.TryParse(array2[0], out result);
				int.TryParse(array2[1], out result2);
				platformIDList.Add(new PlatformJumpPlatformGenerateData(result, result2));
			}
		}
		string[] array3 = DMLAAAJAFLL.OFBPMFKPCBF.Split(',');
		for (int j = 0; j < array3.Length; j++)
		{
			string[] array4 = array3[j].Split(':');
			if (array4.Length != 2)
			{
				continue;
			}
			EJBCPCDFOPN CS_0024_003C_003E8__locals2 = new EJBCPCDFOPN();
			CS_0024_003C_003E8__locals2.id = 0;
			int result3 = 0;
			int.TryParse(array4[0], out CS_0024_003C_003E8__locals2.id);
			int.TryParse(array4[1], out result3);
			if (!platformIDList.Exists((PlatformJumpPlatformGenerateData t) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid field token*/;
			}))
			{
				continue;
			}
			platformIDList.Find((PlatformJumpPlatformGenerateData t) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid field token*/;
			}).maxCount = result3;
		}
		boardLength = (int)DMLAAAJAFLL.OBIBFPGKPPN;
		string[] array5 = DMLAAAJAFLL.GJFCCKJCOGO.Split(',');
		if (array5.Length == 2)
		{
			float.TryParse(array5[0], out platformGapMin);
			float.TryParse(array5[1], out platformGapMax);
		}
		string[] array6 = DMLAAAJAFLL.KLIIMFMIIKC.Split(',');
		if (array6.Length == 2)
		{
			int.TryParse(array6[0], out platformOffsetMin);
			int.TryParse(array6[1], out platformOffsetMax);
		}
		string[] array7 = DMLAAAJAFLL.MIINHFLMKEG.Split(':');
		int num = 0;
		if (array7.Length == 2)
		{
			int result4 = 0;
			int.TryParse(array7[1], out result4);
			platformOffsetWeight.Add(result4);
		}
		else
		{
			for (int num2 = 0; num2 < array7.Length; num2++)
			{
				string[] array8 = array7[num2].Split(',');
				if (array8.Length == 2)
				{
					int result5 = 0;
					int.TryParse(array8[1], out result5);
					num += result5;
					platformOffsetWeight.Add(num);
				}
			}
		}
		platformMoveChance = (int)DMLAAAJAFLL.LFABOENJMDO;
		platformMoveMinHeight = (int)DMLAAAJAFLL.FBIJNLCKDDB;
		platformMoveSpeed = (float)DMLAAAJAFLL.IJNKMELAMPO;
		platformMoveRange = DMLAAAJAFLL.GPFEIIGJBON;
		itemGenerateChance = (int)DMLAAAJAFLL.LHIAFFMNLIJ;
		itemGenerateMinHeight = (int)DMLAAAJAFLL.MBCCJFEJLLE;
		itemGenerateDuplicateProtect = (int)DMLAAAJAFLL.OJKACOJCGKM;
		itemIDList = new List<PlatformJumpItemGenerateData>();
		string[] array9 = DMLAAAJAFLL.PBMKBBAGLGF.Split(',');
		for (int num3 = 0; num3 < array9.Length; num3++)
		{
			string[] array10 = array9[num3].Split(':');
			if (array10.Length == 2)
			{
				itemIDList.Add(new PlatformJumpItemGenerateData(int.Parse(array10[0]), int.Parse(array10[1])));
			}
		}
		enemyGenerateChance = (int)DMLAAAJAFLL.EOKGMFHHBEI;
		enemyGenerateMinHeight = (int)DMLAAAJAFLL.MCMLDIOCCNN;
		enemyMoveRange = (float)DMLAAAJAFLL.JJFCILIIBHB;
		enemyMoveChance = (int)DMLAAAJAFLL.NEEIDJNAPOE;
		enemyIDList = new List<PlatformJumpEnemyGenerateData>();
		string[] array11 = DMLAAAJAFLL.JKPPLBMLKPH.Split(',');
		for (int num4 = 0; num4 < array11.Length; num4++)
		{
			string[] array12 = array11[num4].Split(':');
			if (array12.Length == 2)
			{
				int result6 = 0;
				int result7 = 0;
				int.TryParse(array12[0], out result6);
				int.TryParse(array12[1], out result7);
				enemyIDList.Add(new PlatformJumpEnemyGenerateData(result6, result7));
			}
		}
		string[] array13 = DMLAAAJAFLL.OJOOOJIGPCJ.Split(',');
		for (int num5 = 0; num5 < array13.Length; num5++)
		{
			string[] array14 = array13[num5].Split(':');
			if (array14.Length != 2)
			{
				continue;
			}
			JOKDAAHNODP CS_0024_003C_003E8__locals5 = new JOKDAAHNODP();
			CS_0024_003C_003E8__locals5.id = 0;
			int result8 = 0;
			int.TryParse(array14[0], out CS_0024_003C_003E8__locals5.id);
			int.TryParse(array14[1], out result8);
			checked
			{
				if (!enemyIDList.Exists((PlatformJumpEnemyGenerateData t) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0003: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0004: Stack underflow*/+ (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/);
					/*Error near IL_0004: Invalid branch target*/;
				}))
				{
					continue;
				}
				enemyIDList.Find((PlatformJumpEnemyGenerateData t) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0003: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0004: Stack underflow*/+ (/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/);
					/*Error near IL_0004: Invalid branch target*/;
				}).maxCount = result8;
			}
		}
		switch (DMLAAAJAFLL.IENFAKKIPEM)
		{
		case "Red":
			backGroundNum = 0;
			break;
		case "Yellow":
			backGroundNum = 1;
			break;
		case "Blue":
			backGroundNum = 2;
			break;
		default:
			backGroundNum = -1;
			break;
		}
	}

	public int CompareTo(PlatformJumpLevelData FAGMGGJEEDO)
	{
		if (id > FAGMGGJEEDO.id)
		{
			return 1;
		}
		if (id == FAGMGGJEEDO.id)
		{
			return 0;
		}
		return -1;
	}
}
