using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.Darkov.LootDisplay;
using UnityEngine;

public sealed class OCFKIDEELKB
{
	private readonly Dictionary<uint, DarkovLootSlotBinding> FPPJAJDOIHD;

	[CompilerGenerated]
	private readonly uint DIHJIEFPDLD__BackingField;

	[CompilerGenerated]
	private readonly GameObject DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private Transform PEPNEBEEECH__BackingField;

	public uint FELJPPCKCLO
	{
		[CompilerGenerated]
		get
		{
			return DIHJIEFPDLD__BackingField;
		}
	}

	public GameObject IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
	}

	public Transform LGDNAJAPDHE
	{
		[CompilerGenerated]
		get
		{
			return PEPNEBEEECH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEPNEBEEECH__BackingField = value;
		}
	}

	public int OIONPMGFGGK => FPPJAJDOIHD.Count;

	private OCFKIDEELKB(uint IOFIAEPHKGL, GameObject BJNGHCLFJAL, Dictionary<uint, DarkovLootSlotBinding> JGGPNCBFGGF)
	{
		DIHJIEFPDLD__BackingField = IOFIAEPHKGL;
		DHBKPJJECND__BackingField = BJNGHCLFJAL;
		FPPJAJDOIHD = JGGPNCBFGGF;
	}

	public static bool HLCMLHODOEA(uint IOFIAEPHKGL, GameObject BJNGHCLFJAL, IReadOnlyList<NECCJBFEJEF> MFMINCCMOAF, out OCFKIDEELKB NFOHEPHCHGM, out string PGJKIKKCAPJ)
	{
		NFOHEPHCHGM = null;
		PGJKIKKCAPJ = null;
		if (BJNGHCLFJAL == null || MFMINCCMOAF == null)
		{
			PGJKIKKCAPJ = "Layout instance or loot definitions are missing.";
			return false;
		}
		Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
		HashSet<string> hashSet = new HashSet<string>();
		MAPHAMDEGDN(BJNGHCLFJAL.transform, dictionary, hashSet);
		Dictionary<uint, DarkovLootSlotBinding> dictionary2 = new Dictionary<uint, DarkovLootSlotBinding>(MFMINCCMOAF.Count);
		foreach (NECCJBFEJEF item in MFMINCCMOAF)
		{
			string text = item.FEICOPKBHHI;
			if (hashSet.Contains(text))
			{
				PGJKIKKCAPJ = $"Wall {IOFIAEPHKGL} contains duplicate nodes named {text}.";
				return false;
			}
			if (!dictionary.TryGetValue(text, out var value))
			{
				PGJKIKKCAPJ = $"Wall {IOFIAEPHKGL} is missing node {text}.";
				return false;
			}
			if (value == BJNGHCLFJAL.transform)
			{
				PGJKIKKCAPJ = $"Loot {item.DDJBFOIOGCC} cannot use the layout root as its model node.";
				return false;
			}
			foreach (DarkovLootSlotBinding value3 in dictionary2.Values)
			{
				if (value.IsChildOf(value3.transform) || value3.transform.IsChildOf(value))
				{
					PGJKIKKCAPJ = "Loot nodes " + text + " and " + value3.name + " cannot be nested.";
					return false;
				}
			}
			DarkovLootSlotBinding darkovLootSlotBinding = value.GGIKAPJFCNL<DarkovLootSlotBinding>();
			if (darkovLootSlotBinding == null)
			{
				PGJKIKKCAPJ = $"Loot {item.DDJBFOIOGCC} node {text} is missing DarkovLootSlotBinding.";
				return false;
			}
			if (!darkovLootSlotBinding.AODPJCLNLKF(item, out PGJKIKKCAPJ))
			{
				return false;
			}
			dictionary2.Add(item.DDJBFOIOGCC, darkovLootSlotBinding);
		}
		NFOHEPHCHGM = new OCFKIDEELKB(IOFIAEPHKGL, BJNGHCLFJAL, dictionary2);
		if (!hashSet.Contains("CameraPoint") && dictionary.TryGetValue("CameraPoint", out var value2))
		{
			NFOHEPHCHGM.LGDNAJAPDHE = value2;
		}
		else
		{
			Debug.LogWarning("Darkov loot layout " + BJNGHCLFJAL.name + " requires a unique CameraPoint.", BJNGHCLFJAL);
		}
		return true;
	}

	public void GCOIBHGFMOC()
	{
		if (IMEHFOJFKKB != null)
		{
			IMEHFOJFKKB.SetActive(value: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IMEHFOJFKKB);
		}
		FPPJAJDOIHD.Clear();
	}

	public bool NGHAKBKGOLE(uint PNFFHACFCAO, out DarkovLootSlotBinding LIIAEDJDEMG)
	{
		return FPPJAJDOIHD.TryGetValue(PNFFHACFCAO, out LIIAEDJDEMG);
	}

	private static void MAPHAMDEGDN(Transform IIHMKDNGOAA, Dictionary<string, Transform> BCHOCMALHFF, HashSet<string> NDEILNOJGNH)
	{
		if (BCHOCMALHFF.ContainsKey(IIHMKDNGOAA.name))
		{
			NDEILNOJGNH.Add(IIHMKDNGOAA.name);
		}
		else
		{
			BCHOCMALHFF.Add(IIHMKDNGOAA.name, IIHMKDNGOAA);
		}
		for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
		{
			MAPHAMDEGDN(IIHMKDNGOAA.GetChild(i), BCHOCMALHFF, NDEILNOJGNH);
		}
	}
}
