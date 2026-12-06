using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

namespace GF.DarKov;

public class DarKovSceneOcclusionCulling : MonoBehaviour
{
	public enum CEHMEFCKDFE
	{
		HideOverallOnEnter,
		DisableFadeOnEnter
	}

	private static readonly HashSet<DarKovSceneOcclusionCulling> MFIFLGLJOLG = new HashSet<DarKovSceneOcclusionCulling>();

	[SerializeField]
	[Header("消隐")]
	private CEHMEFCKDFE fadeRequestType;

	[SerializeField]
	private DarKovOverallDitherFade fadeTarget;

	[SerializeField]
	[Header("触发")]
	private bool includeInactiveColliders = true;

	[SerializeField]
	private bool disableAreaCollidersOnInit = true;

	[SerializeField]
	private List<BoxCollider> boxColliders = new List<BoxCollider>();

	private readonly List<BoxCollider> CCCEKGNKPOG = new List<BoxCollider>();

	private bool JFMKKANCHCG;

	private bool GHMCPFANAGC;

	private int MPKPAIHGJDI;

	[CompilerGenerated]
	private bool GHJKLOAKLIM__BackingField;

	private bool GGPCNLGBNII;

	private ONFNHEHGBGG NMGCEOBLEML;

	private uint GEIKEIGHMNE;

	private DarKovOverallDitherFade MIEOMFMCODH;

	public static bool PEEHEEDFCGI => MFIFLGLJOLG.Count > 0;

	public IReadOnlyList<BoxCollider> JAABINEEHBK
	{
		get
		{
			NJIAFBEBOEE();
			return CCCEKGNKPOG;
		}
	}

	public CEHMEFCKDFE AMEHEDHJENI => fadeRequestType;

	public bool DNDOBEEJKNA
	{
		[CompilerGenerated]
		get
		{
			return GHJKLOAKLIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHJKLOAKLIM__BackingField = value;
		}
	}

	public bool AJMIHABBPJO => DarKovBuildingOcclusion.EFFPLEHAMNJ(this);

	public DarKovBuildingOcclusion PNPBFEKGLOE => DarKovBuildingOcclusion.IPDNKGEFHAN(this);

	private string HIFKHHLJHGB => DarKovBuildingOcclusion.EOIFGIDIHBN(this);

	private string PFKNLKDKCAN => ((boxColliders == null || boxColliders.Count == 0) ? "自动收集" : "显式指定") + "；有效 BoxCollider: " + JAABINEEHBK.Count;

	private bool JCKDBHPADGL
	{
		get
		{
			if (JAABINEEHBK.Count != 0)
			{
				return MPKPAIHGJDI > 0;
			}
			return true;
		}
	}

	private string OFPGOKHMKCD
	{
		get
		{
			NJIAFBEBOEE();
			if (boxColliders == null || boxColliders.Count == 0)
			{
				return "当前节点及子节点中无 BoxCollider，请手动指定。";
			}
			return "Collider 列表中有 missing 引用，请重新指定。";
		}
	}

	public static event Action<bool> BMBEOOEOHLB;

	public void EOPHPIACGKM()
	{
		MCAIMGLIMBJ();
		DarKovBuildingOcclusion.OPPANLFBBAN();
		if (!Application.isPlaying)
		{
			return;
		}
		JEHMOHLNOCD();
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
			return;
		}
		KDOFLFGNICE();
		if (NMGCEOBLEML != null && GEIKEIGHMNE != 0)
		{
			NMGCEOBLEML.DPAAJMBPODL(GEIKEIGHMNE);
		}
	}

	private void ANLGMAOBOFL(bool ECACABAAFDJ)
	{
		if (DNDOBEEJKNA != ECACABAAFDJ)
		{
			DNDOBEEJKNA = ECACABAAFDJ;
			DarKovBuildingOcclusion.CGGKICLGEPE(this);
		}
		bool flag = PEEHEEDFCGI;
		if (ECACABAAFDJ)
		{
			MFIFLGLJOLG.Add(this);
		}
		else
		{
			MFIFLGLJOLG.Remove(this);
		}
		bool flag2 = PEEHEEDFCGI;
		if (flag != flag2)
		{
			BMBEOOEOHLB?.Invoke(flag2);
		}
	}

	private void OnEnable()
	{
		EOPHPIACGKM();
		if (GGPCNLGBNII)
		{
			NMGCEOBLEML.HFMGBHELBHL(GEIKEIGHMNE);
		}
	}

	public void FAHBAIGEDHJ()
	{
		ANLGMAOBOFL(ECACABAAFDJ: false);
		JEHMOHLNOCD();
	}

	internal void JEHMOHLNOCD()
	{
		DarKovOverallDitherFade darKovOverallDitherFade = GNCGGKLLICA();
		if (MIEOMFMCODH != null && MIEOMFMCODH != darKovOverallDitherFade)
		{
			MIEOMFMCODH.IIGFJFOKPIL(this, NBFLLOOIEMA: false, PPHIDOPBEJG: false);
		}
		MIEOMFMCODH = darKovOverallDitherFade;
		if (!(MIEOMFMCODH == null))
		{
			bool flag = DNDOBEEJKNA && isActiveAndEnabled && !AJMIHABBPJO;
			MIEOMFMCODH.IIGFJFOKPIL(this, flag && fadeRequestType == CEHMEFCKDFE.HideOverallOnEnter, flag && fadeRequestType == CEHMEFCKDFE.DisableFadeOnEnter);
		}
	}

	private void Update()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((float[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)];
		/*Error near IL_0004: Invalid branch target*/;
	}

	private void KDOFLFGNICE()
	{
		if (!disableAreaCollidersOnInit)
		{
			return;
		}
		for (int i = 0; i < CCCEKGNKPOG.Count; i++)
		{
			if (CCCEKGNKPOG.get_Item(i) != null)
			{
				CCCEKGNKPOG.get_Item(i).enabled = false;
			}
		}
	}

	internal void NCCMLIIEFHG()
	{
		GGPCNLGBNII = false;
		GEIKEIGHMNE = 0u;
		NMGCEOBLEML = null;
		FAHBAIGEDHJ();
	}

	private void Start()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		if (GGPCNLGBNII)
		{
			EOPHPIACGKM();
		}
	}

	public void NNIOGBNCIAP()
	{
		if (boxColliders == null)
		{
			boxColliders = new List<BoxCollider>();
		}
		boxColliders.Clear();
		GetComponentsInChildren(includeInactiveColliders, boxColliders);
		EOPHPIACGKM();
	}

	public void MCAIMGLIMBJ()
	{
		CCCEKGNKPOG.Clear();
		MPKPAIHGJDI = 0;
		if (boxColliders == null || boxColliders.Count == 0)
		{
			GetComponentsInChildren(includeInactiveColliders, CCCEKGNKPOG);
		}
		else
		{
			for (int i = 0; i < boxColliders.Count; i++)
			{
				BoxCollider boxCollider = boxColliders.get_Item(i);
				if (boxCollider == null)
				{
					MPKPAIHGJDI++;
				}
				else if (!CCCEKGNKPOG.Contains(boxCollider))
				{
					CCCEKGNKPOG.Add(boxCollider);
				}
			}
		}
		JFMKKANCHCG = true;
		if (CCCEKGNKPOG.Count > 0)
		{
			GHMCPFANAGC = false;
		}
	}

	private void OnDisable()
	{
		if (GGPCNLGBNII)
		{
			NMGCEOBLEML.BANGKHGCNEC(GEIKEIGHMNE);
		}
		ANLGMAOBOFL(ECACABAAFDJ: false);
		JEHMOHLNOCD();
	}

	private void OnDestroy()
	{
		ANLGMAOBOFL(ECACABAAFDJ: false);
		MIEOMFMCODH?.IIGFJFOKPIL(this, NBFLLOOIEMA: false, PPHIDOPBEJG: false);
		DarKovBuildingOcclusion.OPPANLFBBAN();
		if (GGPCNLGBNII && GEIKEIGHMNE != 0 && NMGCEOBLEML != null)
		{
			NMGCEOBLEML.NFJBOHDMJGP(GEIKEIGHMNE);
		}
	}

	private void NJIAFBEBOEE()
	{
		if (!JFMKKANCHCG)
		{
			MCAIMGLIMBJ();
		}
	}

	public DarKovOverallDitherFade GNCGGKLLICA()
	{
		if (!(fadeTarget != null))
		{
			return GetComponent<DarKovOverallDitherFade>();
		}
		return fadeTarget;
	}

	internal static void NFPEJIPGPKO()
	{
		bool flag = PEEHEEDFCGI;
		foreach (DarKovSceneOcclusionCulling item in MFIFLGLJOLG)
		{
			if (!(item == null))
			{
				item.DNDOBEEJKNA = false;
				item.MIEOMFMCODH?.IIGFJFOKPIL(item, NBFLLOOIEMA: false, PPHIDOPBEJG: false);
			}
		}
		MFIFLGLJOLG.Clear();
		DarKovBuildingOcclusion.OPPANLFBBAN();
		if (flag)
		{
			BMBEOOEOHLB?.Invoke(obj: false);
		}
	}

	public void GDFIIIIBNKO()
	{
		ANLGMAOBOFL(ECACABAAFDJ: true);
		JEHMOHLNOCD();
	}

	internal static void DIJCDDDCIFC(DarKovOverallDitherFade IEELGIJIDAL)
	{
		foreach (DarKovSceneOcclusionCulling item in MFIFLGLJOLG)
		{
			if (item != null && item.GNCGGKLLICA() == IEELGIJIDAL)
			{
				item.JEHMOHLNOCD();
			}
		}
	}

	private void Awake()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((float[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)];
		/*Error near IL_0004: Invalid branch target*/;
	}

	private void LPGHBBNLIFA()
	{
		if (GGPCNLGBNII)
		{
			return;
		}
		if (NMGCEOBLEML == null)
		{
			NMGCEOBLEML = DMAIBPDOCDD.PCBKKMKBAAI;
		}
		if (NMGCEOBLEML == null)
		{
			return;
		}
		NJIAFBEBOEE();
		if (CCCEKGNKPOG.Count == 0)
		{
			if (!GHMCPFANAGC)
			{
				Debug.LogWarning("[DarKovSceneOcclusionCulling] No valid BoxCollider found on " + name + ".", this);
			}
			GHMCPFANAGC = true;
			return;
		}
		KDOFLFGNICE();
		MIEOMFMCODH = GNCGGKLLICA();
		GEIKEIGHMNE = NMGCEOBLEML.CCKGCAOLPEL(this);
		GGPCNLGBNII = true;
		if (isActiveAndEnabled)
		{
			NMGCEOBLEML.HFMGBHELBHL(GEIKEIGHMNE);
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetAggregateTriggerState()
	{
		MFIFLGLJOLG.Clear();
		BMBEOOEOHLB = null;
	}
}
