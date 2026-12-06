using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public sealed class JIMEJFOMINN
{
	private readonly MMIEBNJJKLJ ABOAKLJDOPA;

	public JIMEJFOMINN(MMIEBNJJKLJ CPPJBKGJNLE)
	{
		ABOAKLJDOPA = CPPJBKGJNLE ?? MMIEBNJJKLJ.IMEHFOJFKKB;
	}

	public string GIEEHAKHJHP(OFJDAIFPGKK LHKIBIICEFP, IList<NEBHGIIIPAJ> ENJBHIMCLOE)
	{
		string text = Path.Combine(Application.persistentDataPath, "AiLog");
		Directory.CreateDirectory(text);
		string path = "AI日志_EnemyId" + LHKIBIICEFP.OMLJOLDNBOE.JMMBCAFFMFE + "_配置" + LHKIBIICEFP.OMLJOLDNBOE.EEIHHPDOLBF + "_实例" + LHKIBIICEFP.OMLJOLDNBOE.DECAHODEMEC + "_会话" + LHKIBIICEFP.OMLJOLDNBOE.FELIKKDCHBJ + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
		string text2 = Path.Combine(text, path);
		StringBuilder stringBuilder = new StringBuilder(4096);
		OAFOOFIIFKC(stringBuilder, LHKIBIICEFP.OMLJOLDNBOE.EEIHHPDOLBF);
		stringBuilder.Append(ABOAKLJDOPA.KMNGABNNAEK(LHKIBIICEFP, ENJBHIMCLOE, LNMPNOJOAPK: false));
		File.WriteAllText(text2, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		return text2;
	}

	public string LOOIPEAKDJC(uint MHNEDBJJAJC, IList<OFJDAIFPGKK> CALELGLPLBN, COOLCLKCIHO AOEIKJKPOFL)
	{
		if (MHNEDBJJAJC == 0)
		{
			throw new ArgumentException("EnemyId must not be zero.", "enemyId");
		}
		if (CALELGLPLBN == null || CALELGLPLBN.Count == 0)
		{
			throw new ArgumentException("No log pages to export.", "pages");
		}
		string text = Path.Combine(Application.persistentDataPath, "AiLog");
		Directory.CreateDirectory(text);
		string path = "AI日志_EnemyId" + MHNEDBJJAJC + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
		string text2 = Path.Combine(text, path);
		StringBuilder stringBuilder = new StringBuilder(4096);
		stringBuilder.Append("# EnemyId=").Append(MHNEDBJJAJC).Append("，页签数=")
			.Append(CALELGLPLBN.Count)
			.AppendLine();
		for (int i = 0; i < CALELGLPLBN.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.AppendLine().AppendLine("============================================================");
			}
			OFJDAIFPGKK lHKIBIICEFP = CALELGLPLBN.get_Item(i);
			OAFOOFIIFKC(stringBuilder, lHKIBIICEFP.OMLJOLDNBOE.EEIHHPDOLBF);
			stringBuilder.Append(ABOAKLJDOPA.KMNGABNNAEK(lHKIBIICEFP, AOEIKJKPOFL.AOKHNOKFMIC(lHKIBIICEFP.OMLJOLDNBOE), LNMPNOJOAPK: false));
		}
		File.WriteAllText(text2, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		return text2;
	}

	private static void OAFOOFIIFKC(StringBuilder EFAOABPGIJN, uint IMMJDDPMPDO)
	{
		FHCOGMKFCOD fHCOGMKFCOD = LKPKEOCIFAI.KBIPJHOOKDL?.GetDataById(IMMJDDPMPDO);
		string text = fHCOGMKFCOD?.LOFOELMBDBM?.EFBNCCHMFCE;
		EFAOABPGIJN.Append("# ConfigId=").Append(IMMJDDPMPDO).Append("，es_enemy.name=")
			.Append(string.IsNullOrEmpty(text) ? "Unknown" : text)
			.AppendLine();
		uint num = fHCOGMKFCOD?.ONICFCCNGLN ?? 0;
		string text2 = ((fHCOGMKFCOD == null) ? null : LKPKEOCIFAI.LKGAHANIDKG?.GetDataById(num)?.BGEBAJOHELK);
		string text3 = fHCOGMKFCOD?.NNCMGOEMLFN;
		string text4 = (string.IsNullOrEmpty(text3) ? null : FFHMEDHDOCG.HMIGGDPECIN(text3));
		EFAOABPGIJN.Append("# AiProfileId=").Append(num).Append("，AiTemplateName=")
			.Append(string.IsNullOrEmpty(text3) ? "Unknown" : text3)
			.AppendLine();
		EFAOABPGIJN.Append("# AiTaskStack config path=").Append(string.IsNullOrEmpty(text4) ? "Unknown" : text4).AppendLine();
		EFAOABPGIJN.Append("# AiBt config BtPath=").Append(string.IsNullOrEmpty(text2) ? "Unknown" : text2).AppendLine();
	}
}
