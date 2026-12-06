using System;
using System.Collections.Generic;
using UnityEngine;

internal static class FOHDAFKDBMM
{
	private const string PGFJBIKJMCC = "DarKov.PlayerDetails.Map.CustomMarkers.";

	public static readonly global::CPFGEBAMIBM<ulong, uint> DHDLAENLEHO = new global::CPFGEBAMIBM<ulong, uint>();

	private static string MDMDEEPPIJM(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		return string.Format("{0}{1}.{2}", "DarKov.PlayerDetails.Map.CustomMarkers.", OOBKKGPNJOK, PAPNJOHELJJ);
	}

	private static string FBNFCOIOELL(uint PAPNJOHELJJ)
	{
		return string.Format("{0}{1}", "DarKov.PlayerDetails.Map.CustomMarkers.", PAPNJOHELJJ);
	}

	public static uint EIKKMJIAOMI(List<PlayerDetailsCustomMapMarkerData> BMBLLMALKOE)
	{
		uint num = 0u;
		if (BMBLLMALKOE != null)
		{
			for (int i = 0; i < BMBLLMALKOE.Count; i++)
			{
				if (BMBLLMALKOE.get_Item(i) != null && BMBLLMALKOE.get_Item(i).Id > num)
				{
					num = BMBLLMALKOE.get_Item(i).Id;
				}
			}
		}
		return num + 1;
	}

	private static PlayerDetailsCustomMapMarkerSaveData HKHPJICOAFO(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		string text = MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ);
		ACJHBFHJGML(text, PAPNJOHELJJ);
		string text2 = PlayerPrefs.GetString(text, string.Empty);
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		try
		{
			return JsonUtility.FromJson<PlayerDetailsCustomMapMarkerSaveData>(text2);
		}
		catch (Exception)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[PlayerDetailsMap] invalid custom marker save ignored: stage={PAPNJOHELJJ}");
			return null;
		}
	}

	public static bool AGBGCFBOJFF(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, uint PFFMPCEFEEN, out PlayerDetailsCustomMapMarkerData GKDMIBHGCOH)
	{
		GKDMIBHGCOH = null;
		if (OOBKKGPNJOK == 0L || PAPNJOHELJJ == 0 || PFFMPCEFEEN == 0)
		{
			return false;
		}
		PlayerDetailsCustomMapMarkerSaveData playerDetailsCustomMapMarkerSaveData = HKHPJICOAFO(OOBKKGPNJOK, PAPNJOHELJJ);
		if (playerDetailsCustomMapMarkerSaveData?.Markers == null)
		{
			return false;
		}
		for (int i = 0; i < playerDetailsCustomMapMarkerSaveData.Markers.Count; i++)
		{
			PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = playerDetailsCustomMapMarkerSaveData.Markers.get_Item(i);
			if (playerDetailsCustomMapMarkerData != null && playerDetailsCustomMapMarkerData.StageId == PAPNJOHELJJ && playerDetailsCustomMapMarkerData.Id == PFFMPCEFEEN)
			{
				if (GKDMIBHGCOH != null)
				{
					GKDMIBHGCOH = null;
					return false;
				}
				GKDMIBHGCOH = playerDetailsCustomMapMarkerData;
			}
		}
		return GKDMIBHGCOH != null;
	}

	private static void ACJHBFHJGML(string JJHIEGJDPCP, uint PAPNJOHELJJ)
	{
		if (!PlayerPrefs.HasKey(JJHIEGJDPCP))
		{
			string key = FBNFCOIOELL(PAPNJOHELJJ);
			if (PlayerPrefs.HasKey(key))
			{
				PlayerPrefs.SetString(JJHIEGJDPCP, PlayerPrefs.GetString(key, string.Empty));
				PlayerPrefs.DeleteKey(key);
				PlayerPrefs.Save();
			}
		}
	}

	public static void HCNACLAIJAB(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, List<PlayerDetailsCustomMapMarkerData> JNPKKNPHAOK)
	{
		JNPKKNPHAOK?.Clear();
		if (JNPKKNPHAOK == null || OOBKKGPNJOK == 0L || PAPNJOHELJJ == 0)
		{
			return;
		}
		PlayerDetailsCustomMapMarkerSaveData playerDetailsCustomMapMarkerSaveData = HKHPJICOAFO(OOBKKGPNJOK, PAPNJOHELJJ);
		if (playerDetailsCustomMapMarkerSaveData?.Markers == null)
		{
			return;
		}
		for (int i = 0; i < playerDetailsCustomMapMarkerSaveData.Markers.Count; i++)
		{
			PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = playerDetailsCustomMapMarkerSaveData.Markers.get_Item(i);
			if (playerDetailsCustomMapMarkerData != null && playerDetailsCustomMapMarkerData.StageId == PAPNJOHELJJ && playerDetailsCustomMapMarkerData.Id != 0)
			{
				JNPKKNPHAOK.Add(playerDetailsCustomMapMarkerData);
			}
		}
	}

	public static void MLDPJLNNEDI(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[PlayerDetailsMap] map marker settlement skipped: stageId=0.");
			return;
		}
		try
		{
			MFLDFBBNBIN.IMEHFOJFKKB.BEDENGGFJEE(OOBKKGPNJOK, PAPNJOHELJJ);
		}
		finally
		{
			DHDLAENLEHO.KPOBJBNKLJP(OOBKKGPNJOK, PAPNJOHELJJ);
		}
	}

	public static void EMIPHNEDBMN(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, List<PlayerDetailsCustomMapMarkerData> BMBLLMALKOE)
	{
		if (OOBKKGPNJOK == 0L || PAPNJOHELJJ == 0 || BMBLLMALKOE == null)
		{
			return;
		}
		PlayerDetailsCustomMapMarkerSaveData playerDetailsCustomMapMarkerSaveData = new PlayerDetailsCustomMapMarkerSaveData();
		for (int i = 0; i < BMBLLMALKOE.Count; i++)
		{
			PlayerDetailsCustomMapMarkerData playerDetailsCustomMapMarkerData = BMBLLMALKOE.get_Item(i);
			if (playerDetailsCustomMapMarkerData != null && playerDetailsCustomMapMarkerData.StageId == PAPNJOHELJJ && playerDetailsCustomMapMarkerData.Id != 0)
			{
				playerDetailsCustomMapMarkerSaveData.Markers.Add(playerDetailsCustomMapMarkerData);
			}
		}
		PlayerPrefs.SetString(MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ), JsonUtility.ToJson(playerDetailsCustomMapMarkerSaveData));
		PlayerPrefs.Save();
	}
}
