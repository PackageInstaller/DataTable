using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

namespace Lobby.Darkov.LootDisplay;

[DisallowMultipleComponent]
public sealed class DarkovLootSlotBinding : MonoBehaviour
{
	private static DarkovLootSlotBinding BPMGPDBLCBF;

	private static readonly Dictionary<Collider, DarkovLootSlotBinding> MLOBBPGPHHI = new Dictionary<Collider, DarkovLootSlotBinding>();

	private Transform DDDAAHHKGJF;

	private Animator KKLGMHHHNEJ;

	private Collider DJAMFPNJIOF;

	private GameObject CPELIGEHCLP;

	private bool DNPHPBCONED;

	private bool PGAGAEDNHBO;

	private Animator[] OALDDLDNFNP;

	private Animation[] ELHKMANMABA;

	private Transform[] NJDCHCHEFBO;

	private LobbyOutlineEffectController.HDJEOFMOAME CHCBHKBLJEL;

	[CompilerGenerated]
	private NECCJBFEJEF IOCPJFPBANE__BackingField;

	[CompilerGenerated]
	private HHDMCLHLNIG FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private bool AIEKOOKOFGB__BackingField;

	public Transform MEEDMDMIPFM => transform;

	public NECCJBFEJEF DKFNAKMCHAF
	{
		[CompilerGenerated]
		get
		{
			return IOCPJFPBANE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOCPJFPBANE__BackingField = value;
		}
	}

	public HHDMCLHLNIG BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public bool NIHCCDEGHHE
	{
		[CompilerGenerated]
		get
		{
			return AIEKOOKOFGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIEKOOKOFGB__BackingField = value;
		}
	}

	public void BLGHFNOKMDM(bool DPCHOKEKFID)
	{
		if (OALDDLDNFNP != null)
		{
			Animator[] oALDDLDNFNP = OALDDLDNFNP;
			foreach (Animator animator in oALDDLDNFNP)
			{
				if (animator != null)
				{
					animator.enabled = DPCHOKEKFID;
				}
			}
		}
		if (NJDCHCHEFBO != null)
		{
			Transform[] nJDCHCHEFBO = NJDCHCHEFBO;
			foreach (Transform transform in nJDCHCHEFBO)
			{
				if (transform != null)
				{
					transform.gameObject.SetActive(DPCHOKEKFID);
				}
			}
		}
		if (ELHKMANMABA == null)
		{
			return;
		}
		Animation[] eLHKMANMABA = ELHKMANMABA;
		foreach (Animation animation in eLHKMANMABA)
		{
			if (animation != null)
			{
				animation.enabled = DPCHOKEKFID;
			}
		}
	}

	private void OnDisable()
	{
		KPLKHJNOAHG();
		DNIOJKPPCDI(CJKGLABBHBE: false);
	}

	private void EPGNKGIPHBO()
	{
		if (KKLGMHHHNEJ == null)
		{
			return;
		}
		bool flag = NIHCCDEGHHE && PGAGAEDNHBO && isActiveAndEnabled;
		bool flag2 = flag && BPMGPDBLCBF == this;
		bool activeSelf = KKLGMHHHNEJ.gameObject.activeSelf;
		KKLGMHHHNEJ.gameObject.SetActive(flag);
		if (DJAMFPNJIOF != null)
		{
			DJAMFPNJIOF.enabled = flag;
		}
		if (CPELIGEHCLP != null)
		{
			CPELIGEHCLP.SetActive(BFNMHCFDELN == HHDMCLHLNIG.Unlockable);
		}
		if (flag && (!activeSelf || DNPHPBCONED != flag2))
		{
			KKLGMHHHNEJ.ResetTrigger(flag2 ? "Normal" : "HighLight");
			if (!activeSelf)
			{
				KKLGMHHHNEJ.Play(flag2 ? "HighLight" : "Normal", 0, 0f);
			}
			else
			{
				KKLGMHHHNEJ.SetTrigger(flag2 ? "HighLight" : "Normal");
			}
		}
		DNPHPBCONED = flag2;
	}

	public void AHFDAIKGOHE(HHDMCLHLNIG DCNCKLOKFJM, bool PPDKKLPAAIC, bool GPCIGJDHPDM)
	{
		BFNMHCFDELN = DCNCKLOKFJM;
		NIHCCDEGHHE = PPDKKLPAAIC;
		PGAGAEDNHBO = GPCIGJDHPDM && DCNCKLOKFJM != HHDMCLHLNIG.Unlocked;
		MEEDMDMIPFM.gameObject.SetActive(PPDKKLPAAIC || DCNCKLOKFJM == HHDMCLHLNIG.Unlocked);
		if (!PPDKKLPAAIC || DCNCKLOKFJM == HHDMCLHLNIG.Unlocked)
		{
			DNIOJKPPCDI(CJKGLABBHBE: false);
		}
		EPGNKGIPHBO();
	}

	public void KPLKHJNOAHG()
	{
		CHCBHKBLJEL?.OFCHJEBIIKP();
		CHCBHKBLJEL = null;
	}

	public DarkovLootSlotBinding()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void LateUpdate()
	{
		if (NIHCCDEGHHE && KKLGMHHHNEJ != null && DDDAAHHKGJF != null)
		{
			Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE;
			KKLGMHHHNEJ.transform.SetPositionAndRotation(DDDAAHHKGJF.position, (camera != null) ? camera.transform.rotation : DDDAAHHKGJF.rotation);
		}
	}

	public void DNIOJKPPCDI(bool CJKGLABBHBE)
	{
		CJKGLABBHBE = CJKGLABBHBE && NIHCCDEGHHE && isActiveAndEnabled && BFNMHCFDELN != HHDMCLHLNIG.Unlocked;
		if (CJKGLABBHBE)
		{
			if (BPMGPDBLCBF != this)
			{
				if (BPMGPDBLCBF != null)
				{
					BPMGPDBLCBF.DNIOJKPPCDI(CJKGLABBHBE: false);
				}
				BPMGPDBLCBF = this;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.GEEKAHDOMJH(gameObject);
			}
		}
		else if (BPMGPDBLCBF == this)
		{
			BPMGPDBLCBF = null;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.LGDHPDCJOEI(gameObject);
		}
		EPGNKGIPHBO();
	}

	[CompilerGenerated]
	private bool MPFJIIDNGNL(Transform NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE != transform)
		{
			return NMHIDLMLBHE.name == "EcoGarden_Effect";
		}
		return false;
	}

	private void OnDestroy()
	{
		KPLKHJNOAHG();
		DNIOJKPPCDI(CJKGLABBHBE: false);
		if ((object)DJAMFPNJIOF != null)
		{
			MLOBBPGPHHI.Remove(DJAMFPNJIOF);
		}
		if (KKLGMHHHNEJ != null && KKLGMHHHNEJ.transform != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KKLGMHHHNEJ.transform.gameObject);
		}
	}

	public LobbyOutlineEffectController.HDJEOFMOAME IMODNCKJMOI(Action NBMEINEPCOJ)
	{
		KPLKHJNOAHG();
		DNIOJKPPCDI(CJKGLABBHBE: false);
		LobbyOutlineEffectController componentInParent = GetComponentInParent<LobbyOutlineEffectController>();
		if (componentInParent != null)
		{
			CHCBHKBLJEL = componentInParent.IAFGKOCDKNF(transform, NBMEINEPCOJ);
		}
		else
		{
			NBMEINEPCOJ?.Invoke();
		}
		return CHCBHKBLJEL;
	}

	internal bool AODPJCLNLKF(NECCJBFEJEF LPKBAELNKLH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (LPKBAELNKLH == null)
		{
			PGJKIKKCAPJ = name + " is missing its loot definition.";
			return false;
		}
		if (GetComponent<BoxCollider>() == null)
		{
			PGJKIKKCAPJ = $"Loot {LPKBAELNKLH.DDJBFOIOGCC} node {name} requires a BoxCollider.";
			return false;
		}
		DKFNAKMCHAF = LPKBAELNKLH;
		OALDDLDNFNP = GetComponentsInChildren<Animator>(includeInactive: true);
		ELHKMANMABA = GetComponentsInChildren<Animation>(includeInactive: true);
		NJDCHCHEFBO = Array.FindAll(GetComponentsInChildren<Transform>(includeInactive: true), (Transform NMHIDLMLBHE) => NMHIDLMLBHE != base.transform && NMHIDLMLBHE.name == "EcoGarden_Effect");
		DDDAAHHKGJF = base.transform.Find("InteractPoint");
		if (DDDAAHHKGJF != null && KKLGMHHHNEJ == null)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Lobby/LobbyOrnamentInterSItem.prefab");
			gameObject.transform.SetParent(DDDAAHHKGJF, worldPositionStays: false);
			OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.FPNKAKCJJOI, DEGIKJNDPNE: true);
			KKLGMHHHNEJ = gameObject.GetComponent<Animator>();
			DJAMFPNJIOF = gameObject.GetComponent<Collider>();
			if (DJAMFPNJIOF != null)
			{
				MLOBBPGPHHI.set_Item(DJAMFPNJIOF, this);
			}
			Transform transform = Array.Find(gameObject.GetComponentsInChildren<Transform>(includeInactive: true), (Transform node) => node.name == "LoopTips");
			CPELIGEHCLP = ((transform != null) ? transform.gameObject : null);
			KKLGMHHHNEJ.transform.SetParent(base.transform.parent, worldPositionStays: true);
			Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(includeInactive: true);
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				componentsInChildren[num].enabled = false;
			}
			KKLGMHHHNEJ.gameObject.SetActive(value: false);
		}
		else if (DDDAAHHKGJF == null)
		{
			Debug.LogWarning($"Loot {LPKBAELNKLH.DDJBFOIOGCC} is missing InteractPoint.", this);
		}
		return true;
	}

	public static bool ANAOKCALPHG(Collider HMLBDIMCBAK, out DarkovLootSlotBinding LIIAEDJDEMG)
	{
		return MLOBBPGPHHI.TryGetValue(HMLBDIMCBAK, out LIIAEDJDEMG);
	}
}
