using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DMessageWindowManager : MonoBehaviour
{
	public static string defaultWindowName = "AVG3DPanel";

	public static bool OpenDefaultWindowName = false;

	public static bool OpenNoTextWindowName = false;

	public static float ChangeDefaultWindowSec = 0.4f;

	public static float ChangeWindowSec = 0.5f;

	[SerializeField]
	private MonoBehaviour uiMessageWindowManager;

	private AVG3DEngine KABEFJGNOMD;

	[NonSerialized]
	private bool PKMOINEKCNC;

	private Dictionary<string, PJKAAPKBLLK> EDJGKCGNAHD = new Dictionary<string, PJKAAPKBLLK>();

	private List<string> JGNGMFKBIJI = new List<string>();

	private Dictionary<string, PJKAAPKBLLK> BNECIACLCFA = new Dictionary<string, PJKAAPKBLLK>();

	[CompilerGenerated]
	private PJKAAPKBLLK EJAIMFBADEH__BackingField;

	[CompilerGenerated]
	private IIHAPHKNLBJ PGEJNFBFOKA__BackingField;

	[CompilerGenerated]
	private PJKAAPKBLLK ENHONFAEPBI__BackingField;

	public AVG3DUguiMessageWindowManager MMGNBJNAAKL
	{
		get
		{
			if (uiMessageWindowManager == null)
			{
				uiMessageWindowManager = GetComponentInChildren<AVG3DUguiMessageWindowManager>(includeInactive: true);
			}
			return uiMessageWindowManager as AVG3DUguiMessageWindowManager;
		}
	}

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref KABEFJGNOMD);

	public Dictionary<string, PJKAAPKBLLK> PJOHOJLIPML
	{
		get
		{
			if (!PKMOINEKCNC)
			{
				AIJKHJDLJNA();
			}
			return EDJGKCGNAHD;
		}
	}

	private List<string> EINOHAMJHPI
	{
		get
		{
			if (!PKMOINEKCNC)
			{
				AIJKHJDLJNA();
			}
			return JGNGMFKBIJI;
		}
	}

	public Dictionary<string, PJKAAPKBLLK> JDFFLIGOJCH => BNECIACLCFA;

	public PJKAAPKBLLK EBHJKJACFCB
	{
		[CompilerGenerated]
		get
		{
			return EJAIMFBADEH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EJAIMFBADEH__BackingField = value;
		}
	}

	public IIHAPHKNLBJ IPBIAMDJGJB
	{
		[CompilerGenerated]
		get
		{
			return PGEJNFBFOKA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PGEJNFBFOKA__BackingField = value;
		}
	}

	public PJKAAPKBLLK AADIHPEJIPN
	{
		[CompilerGenerated]
		get
		{
			return ENHONFAEPBI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENHONFAEPBI__BackingField = value;
		}
	}

	private void AIJKHJDLJNA()
	{
		EDJGKCGNAHD.Clear();
		foreach (KeyValuePair<string, AVG3DUguiMessageWindow> item in MMGNBJNAAKL.PJOHOJLIPML)
		{
			DAPGAGKHOLL(item.Value);
		}
		if (EDJGKCGNAHD.Count <= 0)
		{
			LoggerHelper.Error("No windows were found in the scene..");
		}
		foreach (KeyValuePair<string, PJKAAPKBLLK> item2 in EDJGKCGNAHD)
		{
			AVG3DUguiMessageWindow aVG3DUguiMessageWindow = item2.Value.DMDCACPDDHA;
			if (aVG3DUguiMessageWindow.gameObject.activeSelf)
			{
				JGNGMFKBIJI.Add(aVG3DUguiMessageWindow.gameObject.name);
			}
		}
		PKMOINEKCNC = true;
		foreach (KeyValuePair<string, PJKAAPKBLLK> item3 in EDJGKCGNAHD)
		{
			if (Application.isPlaying)
			{
				item3.Value.DMDCACPDDHA.FAGHHFMMNLH(this);
			}
		}
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<string, PJKAAPKBLLK> item in EDJGKCGNAHD)
		{
			item.Value.BGEOHDGJPOC();
		}
		EDJGKCGNAHD.Clear();
	}

	public virtual void BOOANDLFHCI()
	{
		if (EINOHAMJHPI.Count <= 0)
		{
			return;
		}
		MODMDEEDHKF(EINOHAMJHPI.get_Item(0));
		foreach (PJKAAPKBLLK value in PJOHOJLIPML.Values)
		{
			value.BOOANDLFHCI();
		}
	}

	public void PLEIGDECMKF()
	{
		foreach (PJKAAPKBLLK value in PJOHOJLIPML.Values)
		{
			value.BKNEIBPLGMK(JLDANEKNAAH: false);
		}
	}

	public bool GMEMLMNAEIC(string LOFOELMBDBM)
	{
		return JDFFLIGOJCH.ContainsKey(LOFOELMBDBM);
	}

	private void DAPGAGKHOLL(AVG3DUguiMessageWindow CMGLDOCGDEA)
	{
		string text = CMGLDOCGDEA.gameObject.name;
		if (EDJGKCGNAHD.ContainsKey(text))
		{
			LoggerHelper.Error(text + ". The same name already exists. Please change to a different name.");
		}
		else
		{
			EDJGKCGNAHD.Add(text, new PJKAAPKBLLK(CMGLDOCGDEA));
		}
	}

	public bool DOGHIDEMFJP(string LOFOELMBDBM)
	{
		return EBHJKJACFCB.MOLMKCBPIAH == LOFOELMBDBM;
	}

	internal void MODMDEEDHKF(string LOFOELMBDBM, IIHAPHKNLBJ NEJIDECLNML = IIHAPHKNLBJ.Default)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return;
		}
		if (EBHJKJACFCB != null && EBHJKJACFCB.MOLMKCBPIAH == LOFOELMBDBM && IPBIAMDJGJB == NEJIDECLNML)
		{
			DPIAAPMPMKB();
			return;
		}
		if (!JDFFLIGOJCH.TryGetValue(LOFOELMBDBM, out var value) || IPBIAMDJGJB != NEJIDECLNML)
		{
			if (!PJOHOJLIPML.TryGetValue(LOFOELMBDBM, out value))
			{
				LOFOELMBDBM = EINOHAMJHPI.get_Item(0);
				value = PJOHOJLIPML.get_Item(LOFOELMBDBM);
			}
			if (EBHJKJACFCB != null)
			{
				JDFFLIGOJCH.Remove(EBHJKJACFCB.MOLMKCBPIAH);
			}
			IPBIAMDJGJB = NEJIDECLNML;
			JDFFLIGOJCH.Add(LOFOELMBDBM, value);
			DPIAAPMPMKB();
		}
		AADIHPEJIPN = EBHJKJACFCB;
		EBHJKJACFCB = value;
		if (AADIHPEJIPN != null)
		{
			AADIHPEJIPN.OCDHFDPLJFN(FJMLGHGOJAE: false);
		}
		EBHJKJACFCB.OCDHFDPLJFN(FJMLGHGOJAE: true);
	}

	internal void GLOCFAOFDDN(AVG3DPage LHKIBIICEFP, float FBCEBIKDDKE)
	{
		EBHJKJACFCB.BHHKHIABGMI(LHKIBIICEFP, FBCEBIKDDKE);
	}

	private void DPIAAPMPMKB()
	{
		foreach (PJKAAPKBLLK value in PJOHOJLIPML.Values)
		{
			value.BKNEIBPLGMK(GMEMLMNAEIC(value.MOLMKCBPIAH));
		}
	}

	internal PJKAAPKBLLK GGHCFLCCIMN(string LOFOELMBDBM)
	{
		PJKAAPKBLLK value = EBHJKJACFCB;
		if (!string.IsNullOrEmpty(LOFOELMBDBM) && !PJOHOJLIPML.TryGetValue(LOFOELMBDBM, out value))
		{
			LoggerHelper.Error(LOFOELMBDBM + "is not found in all message windows");
		}
		return value;
	}
}
