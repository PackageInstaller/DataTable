using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class GlobalTab : MonoBehaviour
{
	[CompilerGenerated]
	private uint JGNFPJMOIKF__BackingField;

	private uint ACLCIKLAFPD;

	private static readonly HashSet<GlobalTab> IENPFKOAIFO = new HashSet<GlobalTab>();

	public uint BNGIJKJJHPO
	{
		[CompilerGenerated]
		get
		{
			return JGNFPJMOIKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGNFPJMOIKF__BackingField = value;
		}
	}

	public int KFGBJPBHPHN
	{
		get
		{
			if (BNGIJKJJHPO == 0)
			{
				return 0;
			}
			return (int)(LKPKEOCIFAI.KEGBGEJCEME.GetDataById(BNGIJKJJHPO, ignoreEmpty: true)?.PKEGLMIMGBJ ?? 0);
		}
	}

	public static GlobalTab BNMGLCDJFAD(uint HNDJFLMBJMI)
	{
		foreach (GlobalTab item in IENPFKOAIFO)
		{
			if (item.BNGIJKJJHPO == HNDJFLMBJMI)
			{
				return item;
			}
		}
		return null;
	}

	public void LMHPHFOAOAJ(uint HNDJFLMBJMI, PIMBOIHDNAI PLKCHEDGIHO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 20;
		/*Error near IL_0004: Unknown opcode: 0xB1*/;
	}

	private void Awake()
	{
		IENPFKOAIFO.Add(this);
	}

	public override string ToString()
	{
		return $"TabId:{BNGIJKJJHPO}    UnlockId:{ACLCIKLAFPD}";
	}

	public void LMHPHFOAOAJ(uint HNDJFLMBJMI)
	{
		BNGIJKJJHPO = HNDJFLMBJMI;
	}

	private void OnDestroy()
	{
		IENPFKOAIFO.Remove(this);
	}

	public static GlobalTab MHDFFEDEDNF()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF == null)
		{
			return null;
		}
		foreach (GlobalTab item in IENPFKOAIFO)
		{
			if (item.KFGBJPBHPHN == mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG)
			{
				Button component = item.gameObject.GetComponent<Button>();
				if ((bool)component && !component.interactable)
				{
					return item;
				}
			}
		}
		return null;
	}

	public GlobalTab()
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

	public void LMHPHFOAOAJ(uint HNDJFLMBJMI, uint PLKCHEDGIHO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 20;
		/*Error near IL_0004: Unknown opcode: 0xB1*/;
	}
}
