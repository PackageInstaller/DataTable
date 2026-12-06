using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.Darkov.BadgeDisplay;

[DisallowMultipleComponent]
public sealed class DarkovBadgeDisplayBinding : MonoBehaviour
{
	private const string FPEIONHIEJF = "Assets/_UI/Lobby/LobbyOrnamentInterSItem_Medal.prefab";

	private Transform OJMAGIOPDOD;

	private Transform CJOBEJGHBFN;

	private Collider GMNBNKCNNKK;

	private readonly List<DarkovBadgeSlotBinding> NFKHNKCGMMP = new List<DarkovBadgeSlotBinding>();

	private readonly Dictionary<uint, DarkovBadgeSlotBinding> JGOIIAFBHOF = new Dictionary<uint, DarkovBadgeSlotBinding>();

	private readonly List<uint> PEBHGNIHGHJ = new List<uint>();

	private GameObject MAIIHBEMLAA;

	[CompilerGenerated]
	private bool OOAHFKDNDAH__BackingField;

	[CompilerGenerated]
	private LobbyOutlineEffectController GDAOGOCKMPM__BackingField;

	[CompilerGenerated]
	private bool GBMCKFGDHKI__BackingField;

	public Transform CEKJJBLDMDB => OJMAGIOPDOD;

	public Transform AODCKHADIAE => CJOBEJGHBFN;

	public Collider AMHIOPNELOF => GMNBNKCNNKK;

	public IReadOnlyList<uint> ACMKDNJAOPM => PEBHGNIHGHJ;

	public bool IIIIEDEGGIB
	{
		[CompilerGenerated]
		get
		{
			return OOAHFKDNDAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOAHFKDNDAH__BackingField = value;
		}
	}

	public LobbyOutlineEffectController CBGGFLJDPEM
	{
		[CompilerGenerated]
		get
		{
			return GDAOGOCKMPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GDAOGOCKMPM__BackingField = value;
		}
	}

	public bool OKNGHGBOJFD
	{
		[CompilerGenerated]
		get
		{
			return GBMCKFGDHKI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GBMCKFGDHKI__BackingField = value;
		}
	}

	public void DLIJGDDBLJC(POCCCDAJGKG MJCKAFAFJCH)
	{
		foreach (uint item in PEBHGNIHGHJ)
		{
			JGOIIAFBHOF.get_Item(item).DLIPLDLNNPG((MJCKAFAFJCH.OIONPMGFGGK != 0) ? MJCKAFAFJCH.DINABJJDKJM(item) : 0u);
		}
	}

	public void IFOJEBBCDIM(uint CBJNDIILHBB)
	{
		if (JGOIIAFBHOF.TryGetValue(CBJNDIILHBB, out var value))
		{
			value.IFOJEBBCDIM(CBGGFLJDPEM);
		}
	}

	public bool KGBHEOFHLAO(Collider HMLBDIMCBAK, out DarkovBadgeSlotBinding LIIAEDJDEMG)
	{
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			if (NFKHNKCGMMP.get_Item(i).GEKBBEJJKGN == HMLBDIMCBAK)
			{
				LIIAEDJDEMG = NFKHNKCGMMP.get_Item(i);
				return true;
			}
		}
		LIIAEDJDEMG = null;
		return false;
	}

	public bool NGHAKBKGOLE(uint CBJNDIILHBB, out DarkovBadgeSlotBinding LIIAEDJDEMG)
	{
		return JGOIIAFBHOF.TryGetValue(CBJNDIILHBB, out LIIAEDJDEMG);
	}

	public void HLMJIIBNJIL(bool KGLHBNLBMMA)
	{
		foreach (DarkovBadgeSlotBinding value in JGOIIAFBHOF.Values)
		{
			value.CFHMEDLOEGO(KGLHBNLBMMA);
		}
	}

	private void OnDestroy()
	{
		if (MAIIHBEMLAA != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MAIIHBEMLAA);
		}
	}

	public bool AODPJCLNLKF(IEnumerable<uint> CLIAGOFGOCO, out string PGJKIKKCAPJ)
	{
		if (IIIIEDEGGIB)
		{
			PGJKIKKCAPJ = null;
			return true;
		}
		JGOIIAFBHOF.Clear();
		PEBHGNIHGHJ.Clear();
		NFKHNKCGMMP.Clear();
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			if (collider.name == "Lobby_EcoGarden_Medal")
			{
				GMNBNKCNNKK = collider;
				break;
			}
		}
		if (GMNBNKCNNKK == null)
		{
			PGJKIKKCAPJ = name + " is missing Lobby_EcoGarden_Medal collider.";
			return false;
		}
		if (!(GMNBNKCNNKK is BoxCollider dGLBHPNJJFF))
		{
			PGJKIKKCAPJ = name + " Lobby_EcoGarden_Medal collider must be a BoxCollider.";
			return false;
		}
		Transform transform = GMNBNKCNNKK.transform;
		OJMAGIOPDOD = base.transform.Find("CameraPoint");
		CJOBEJGHBFN = transform.Find("CameraPoint");
		foreach (uint item in CLIAGOFGOCO)
		{
			Transform transform2 = transform.Find($"Slot/Slot{item:D2}");
			if (transform2 == null)
			{
				PGJKIKKCAPJ = $"{name} is missing Slot/Slot{item:D2}.";
				return false;
			}
			DarkovBadgeSlotBinding darkovBadgeSlotBinding = transform2.GGIKAPJFCNL<DarkovBadgeSlotBinding>();
			darkovBadgeSlotBinding.NPDMGKJOMDO(item);
			NFKHNKCGMMP.Add(darkovBadgeSlotBinding);
		}
		GMNBNKCNNKK.gameObject.layer = LayerMask.NameToLayer("Cover");
		if (OJMAGIOPDOD == null)
		{
			PGJKIKKCAPJ = name + " is missing previewCameraAnchor.";
			return false;
		}
		if (CJOBEJGHBFN == null)
		{
			PGJKIKKCAPJ = name + " is missing Lobby_EcoGarden_Medal/CameraPoint.";
			return false;
		}
		if (MAIIHBEMLAA == null)
		{
			MAIIHBEMLAA = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/_UI/Lobby/LobbyOrnamentInterSItem_Medal.prefab");
		}
		if (MAIIHBEMLAA == null)
		{
			PGJKIKKCAPJ = "Missing badge selector prefab Assets/_UI/Lobby/LobbyOrnamentInterSItem_Medal.prefab.";
			return false;
		}
		for (int j = 0; j < NFKHNKCGMMP.Count; j++)
		{
			DarkovBadgeSlotBinding darkovBadgeSlotBinding2 = NFKHNKCGMMP.get_Item(j);
			if (darkovBadgeSlotBinding2 == null)
			{
				PGJKIKKCAPJ = $"{name} contains a null slot at list index {j}.";
				return false;
			}
			darkovBadgeSlotBinding2.IKFLJMHFNIH(MAIIHBEMLAA, dGLBHPNJJFF);
			if (!darkovBadgeSlotBinding2.PMHNADPCLIN(out PGJKIKKCAPJ))
			{
				return false;
			}
			if (JGOIIAFBHOF.ContainsKey(darkovBadgeSlotBinding2.DCPIPPLDOFG))
			{
				PGJKIKKCAPJ = $"{name} contains duplicate slot id {darkovBadgeSlotBinding2.DCPIPPLDOFG}.";
				return false;
			}
			JGOIIAFBHOF.Add(darkovBadgeSlotBinding2.DCPIPPLDOFG, darkovBadgeSlotBinding2);
			PEBHGNIHGHJ.Add(darkovBadgeSlotBinding2.DCPIPPLDOFG);
		}
		if (JGOIIAFBHOF.Count == 0)
		{
			PGJKIKKCAPJ = name + " has no slots.";
			return false;
		}
		IIIIEDEGGIB = true;
		PGJKIKKCAPJ = null;
		return true;
	}

	public bool DJLILDFCBMB(Collider HMLBDIMCBAK, out DarkovBadgeSlotBinding LIIAEDJDEMG)
	{
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			if (NFKHNKCGMMP.get_Item(i).JKCANDGHPGP == HMLBDIMCBAK)
			{
				LIIAEDJDEMG = NFKHNKCGMMP.get_Item(i);
				return true;
			}
		}
		LIIAEDJDEMG = null;
		return false;
	}

	public void HOAMBMPKFCK()
	{
		foreach (DarkovBadgeSlotBinding value in JGOIIAFBHOF.Values)
		{
			value.CDMFBMOHKDM(PBKIFHNHAEO: false, CFACBHFGIJJ: false);
		}
	}

	private void Awake()
	{
		CBGGFLJDPEM = gameObject.GGIKAPJFCNL<LobbyOutlineEffectController>();
	}

	public void EEGBGOHJHHB(bool DOPNDNCHIAB)
	{
		foreach (DarkovBadgeSlotBinding value in JGOIIAFBHOF.Values)
		{
			value.EEGBGOHJHHB(DOPNDNCHIAB);
		}
	}
}
