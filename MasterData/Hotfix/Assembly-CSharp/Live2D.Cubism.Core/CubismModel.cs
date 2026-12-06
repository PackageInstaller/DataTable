using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Framework;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Live2D.Cubism.Core;

[NLAINGLDMNF]
[ExecuteInEditMode]
public sealed class CubismModel : MonoBehaviour
{
	public delegate void OOFDMLEGEDO(CubismModel KLEKEKBHFIK, LGCOOONLEED[] DMLAAAJAFLL);

	[JDIMOFDFJIA]
	[SerializeField]
	private CubismMoc _moc;

	[CompilerGenerated]
	private CHMOFEOKKFJ HCGCBAAIIBB__BackingField;

	[NonSerialized]
	private CubismParameter[] FCBPBFMBPGL;

	[NonSerialized]
	private CubismPart[] JGAFHOEAMNM;

	[NonSerialized]
	private CubismDrawable[] ANCKJMIDEKO;

	[NonSerialized]
	private MGKJKKINGBG CHPEIEKBLMM;

	private CubismParameterStore GHMKDMEBLHP;

	[NonSerialized]
	private static Action HCEEMAFANOO;

	[CompilerGenerated]
	private bool FNCGDMJAFLJ__BackingField;

	[CompilerGenerated]
	private bool JACBCMBEICO__BackingField;

	[CompilerGenerated]
	private int DHDBKFICCHG__BackingField;

	public CubismMoc MAKGJEKONKP
	{
		get
		{
			return _moc;
		}
		private set
		{
			_moc = value;
		}
	}

	private CHMOFEOKKFJ PLFCLEKOOOD
	{
		[CompilerGenerated]
		get
		{
			return HCGCBAAIIBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HCGCBAAIIBB__BackingField = value;
		}
	}

	public CubismParameter[] BJMDHBMDEPI
	{
		get
		{
			if (FCBPBFMBPGL == null)
			{
				CFJCDKOALEN();
			}
			return FCBPBFMBPGL;
		}
		private set
		{
			FCBPBFMBPGL = value;
		}
	}

	public CubismPart[] PCKGGIMNNOC
	{
		get
		{
			if (JGAFHOEAMNM == null)
			{
				CFJCDKOALEN();
			}
			return JGAFHOEAMNM;
		}
		private set
		{
			JGAFHOEAMNM = value;
		}
	}

	public CubismDrawable[] IEDCKKJPOEK
	{
		get
		{
			if (ANCKJMIDEKO == null)
			{
				CFJCDKOALEN();
			}
			return ANCKJMIDEKO;
		}
		private set
		{
			ANCKJMIDEKO = value;
		}
	}

	public MGKJKKINGBG BKKHEHABGDE
	{
		get
		{
			if (CHPEIEKBLMM == null)
			{
				CFJCDKOALEN();
			}
			return CHPEIEKBLMM;
		}
		private set
		{
			CHPEIEKBLMM = value;
		}
	}

	public bool BDGLKBMEJDB => PLFCLEKOOOD != null;

	private bool GFEBPBFLEJH => MAKGJEKONKP != null;

	private bool BFHCBAOAEGC
	{
		[CompilerGenerated]
		get
		{
			return FNCGDMJAFLJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FNCGDMJAFLJ__BackingField = value;
		}
	}

	private bool NHMFBLJLEFC
	{
		[CompilerGenerated]
		get
		{
			return JACBCMBEICO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JACBCMBEICO__BackingField = value;
		}
	}

	private int HGLHPNGNCIK
	{
		[CompilerGenerated]
		get
		{
			return DHDBKFICCHG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DHDBKFICCHG__BackingField = value;
		}
	}

	public event OOFDMLEGEDO NLKBAKOHHAL;

	private void OnValidate()
	{
		OnEnable();
	}

	private void OnDisable()
	{
		if (BFHCBAOAEGC)
		{
			HCEEMAFANOO = (Action)Delegate.Remove(HCEEMAFANOO, new Action(JHPAKCDFFOF));
			BFHCBAOAEGC = false;
		}
	}

	[RuntimeInitializeOnLoadMethod]
	public static void RegisterCallbackFunction()
	{
		PlayerLoopSystem playerLoopSystem = new PlayerLoopSystem
		{
			type = typeof(CubismModel),
			updateDelegate = HANGEKFFFNN
		};
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		int num = -1;
		for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
		{
			if (!(currentPlayerLoop.subSystemList[i].type != typeof(PreLateUpdate)))
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			Debug.LogError("CubismModel : Failed to add processing to PlayerLoop.");
			return;
		}
		PlayerLoopSystem playerLoopSystem2 = currentPlayerLoop.subSystemList[num];
		PlayerLoopSystem[] array = playerLoopSystem2.subSystemList;
		Array.Resize(ref array, array.Length + 1);
		array[array.Length - 1] = playerLoopSystem;
		playerLoopSystem2.subSystemList = array;
		currentPlayerLoop.subSystemList[num] = playerLoopSystem2;
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}

	public void Update()
	{
		if (IGAJMMDJDLK.MAKMDPJLIOB())
		{
			return;
		}
		if (!BFHCBAOAEGC)
		{
			HCEEMAFANOO = (Action)Delegate.Combine(HCEEMAFANOO, new Action(JHPAKCDFFOF));
			BFHCBAOAEGC = true;
		}
		if (!NHMFBLJLEFC && BDGLKBMEJDB && PLFCLEKOOOD.CIIEEMHHHKF)
		{
			PLFCLEKOOOD.BKHFKJOLMEB(BJMDHBMDEPI);
			if (GHMKDMEBLHP != null)
			{
				GHMKDMEBLHP.GIPHDGJIDEC();
			}
			if (NLKBAKOHHAL != null)
			{
				NLKBAKOHHAL(this, PLFCLEKOOOD.OFINJOPBLHM);
			}
		}
	}

	public void CFLKNLHFMAK()
	{
		NHMFBLJLEFC = true;
		HGLHPNGNCIK = -1;
		CFJCDKOALEN();
		JHPAKCDFFOF();
	}

	public void BPHKHLIPFPP()
	{
		OJDDCFJBKPP();
		OKLKJLAPMGP();
	}

	public static void HOBHPAKFMHL(CubismModel FPGEFLMBLHH, CubismMoc CGLGEMCCIJM)
	{
		FPGEFLMBLHH.MAKGJEKONKP = CGLGEMCCIJM;
	}

	public void JHPAKCDFFOF()
	{
		if (IGAJMMDJDLK.MAKMDPJLIOB() || !BDGLKBMEJDB || (HGLHPNGNCIK == Time.frameCount && Application.isPlaying))
		{
			return;
		}
		HGLHPNGNCIK = Time.frameCount;
		PLFCLEKOOOD.EOKIEEBFFHO(BJMDHBMDEPI, PCKGGIMNNOC);
		if (!PLFCLEKOOOD.LEODJPDDNKK)
		{
			if (NHMFBLJLEFC)
			{
				PLFCLEKOOOD.DHKGJHLHBBP();
				NHMFBLJLEFC = false;
				Update();
			}
			else
			{
				PLFCLEKOOOD.Update();
			}
		}
	}

	private void Reset(CubismMoc CGLGEMCCIJM)
	{
		MAKGJEKONKP = CGLGEMCCIJM;
		name = CGLGEMCCIJM.name;
		PLFCLEKOOOD = new CHMOFEOKKFJ(CGLGEMCCIJM);
		GameObject gameObject = CubismParameter.CLENDNKEDHP(PLFCLEKOOOD.NJEGDDHJMFF);
		GameObject gameObject2 = CubismPart.BDLNFDDKMNG(PLFCLEKOOOD.NJEGDDHJMFF);
		GameObject gameObject3 = CubismDrawable.JEGMBBLAHFC(PLFCLEKOOOD.NJEGDDHJMFF);
		gameObject.transform.SetParent(transform);
		gameObject2.transform.SetParent(transform);
		gameObject3.transform.SetParent(transform);
		BJMDHBMDEPI = gameObject.GetComponentsInChildren<CubismParameter>();
		PCKGGIMNNOC = gameObject2.GetComponentsInChildren<CubismPart>();
		IEDCKKJPOEK = gameObject3.GetComponentsInChildren<CubismDrawable>();
		BKKHEHABGDE = new MGKJKKINGBG(PLFCLEKOOOD.NJEGDDHJMFF);
	}

	private void CFJCDKOALEN()
	{
		if (!BDGLKBMEJDB && GFEBPBFLEJH)
		{
			PLFCLEKOOOD = new CHMOFEOKKFJ(MAKGJEKONKP);
			BJMDHBMDEPI = GetComponentsInChildren<CubismParameter>();
			PCKGGIMNNOC = GetComponentsInChildren<CubismPart>();
			IEDCKKJPOEK = GetComponentsInChildren<CubismDrawable>();
			BJMDHBMDEPI.CFJCDKOALEN(PLFCLEKOOOD.NJEGDDHJMFF);
			PCKGGIMNNOC.CFJCDKOALEN(PLFCLEKOOOD.NJEGDDHJMFF);
			IEDCKKJPOEK.CFJCDKOALEN(PLFCLEKOOOD.NJEGDDHJMFF);
			BKKHEHABGDE = new MGKJKKINGBG(PLFCLEKOOOD.NJEGDDHJMFF);
			GHMKDMEBLHP = GetComponent<CubismParameterStore>();
			CFLKNLHFMAK();
		}
	}

	private void OnRenderObject()
	{
	}

	private void OJDDCFJBKPP()
	{
		if (!BDGLKBMEJDB)
		{
			return;
		}
		PLFCLEKOOOD.EOKIEEBFFHO(BJMDHBMDEPI, PCKGGIMNNOC);
		if (!PLFCLEKOOOD.LEODJPDDNKK)
		{
			if (NHMFBLJLEFC)
			{
				PLFCLEKOOOD.DHKGJHLHBBP();
				NHMFBLJLEFC = false;
				OKLKJLAPMGP();
			}
			else
			{
				PLFCLEKOOOD.Update();
			}
		}
	}

	public CubismModel()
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

	private void OnDestroy()
	{
		if (BDGLKBMEJDB)
		{
			PLFCLEKOOOD.MPFFCNGBJBH();
			PLFCLEKOOOD = null;
		}
	}

	private void OnEnable()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB())
		{
			CFLKNLHFMAK();
			NHMFBLJLEFC = false;
		}
	}

	public void OAGPFHBGKLJ()
	{
		NHMFBLJLEFC = true;
		HGLHPNGNCIK = -1;
		CFJCDKOALEN();
		OJDDCFJBKPP();
		NHMFBLJLEFC = false;
	}

	private void OKLKJLAPMGP()
	{
		if (!NHMFBLJLEFC && BDGLKBMEJDB && PLFCLEKOOOD.CIIEEMHHHKF)
		{
			PLFCLEKOOOD.BKHFKJOLMEB(BJMDHBMDEPI);
			if (GHMKDMEBLHP != null)
			{
				GHMKDMEBLHP.GIPHDGJIDEC();
			}
			if (NLKBAKOHHAL != null)
			{
				NLKBAKOHHAL(this, PLFCLEKOOOD.OFINJOPBLHM);
			}
		}
	}

	public static void HANGEKFFFNN()
	{
		if (HCEEMAFANOO != null)
		{
			HCEEMAFANOO();
		}
	}

	public static CubismModel DFFBAAGHBAC(CubismMoc CGLGEMCCIJM)
	{
		if (CGLGEMCCIJM == null)
		{
			return null;
		}
		CubismModel cubismModel = new GameObject(CGLGEMCCIJM.name).AddComponent<CubismModel>();
		cubismModel.Reset(CGLGEMCCIJM);
		return cubismModel;
	}
}
