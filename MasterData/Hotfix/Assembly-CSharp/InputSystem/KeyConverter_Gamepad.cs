using System;
using System.Collections.Generic;
using UnityEngine;

namespace InputSystem;

[Serializable]
[CreateAssetMenu(fileName = "KeyConverter_Gamepad", menuName = "ScriptableObject/手柄按键映射")]
public class KeyConverter_Gamepad : ScriptableObject, MKNPJGMILJF
{
	[Serializable]
	public struct KeyMapping
	{
		public MHFMELJNKHH key;

		public MBLCMOGAAFA target;
	}

	public enum MBLCMOGAAFA
	{
		None,
		Menu,
		Option,
		Home,
		Snapshot,
		LT,
		LB,
		RT,
		RB,
		Up,
		Down,
		Left,
		Right,
		LS_Up,
		LS_Down,
		LS_Left,
		LS_Right,
		RS_Up,
		RS_Down,
		RS_Left,
		RS_Right,
		X,
		Y,
		A,
		B
	}

	[SerializeField]
	private List<KeyMapping> mappings = new List<KeyMapping>();

	public Dictionary<int, int> KeyMappings { get; private set; } = new Dictionary<int, int>();

	public HashSet<int> Keys { get; private set; } = new HashSet<int>();

	public bool LDDOGLDHDKO(int INHGEPGMLOB)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void KFEPNBEHGIC()
	{
		mappings.Clear();
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Menu,
			target = MBLCMOGAAFA.Menu
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Exit,
			target = MBLCMOGAAFA.B
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Up,
			target = MBLCMOGAAFA.Up
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Down,
			target = MBLCMOGAAFA.Down
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Left,
			target = MBLCMOGAAFA.Left
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Right,
			target = MBLCMOGAAFA.Right
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.TabLeft,
			target = MBLCMOGAAFA.LT
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.TabRight,
			target = MBLCMOGAAFA.RT
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Confirm,
			target = MBLCMOGAAFA.A
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Cancel,
			target = MBLCMOGAAFA.B
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveForward,
			target = MBLCMOGAAFA.LS_Up
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveBack,
			target = MBLCMOGAAFA.LS_Down
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveLeft,
			target = MBLCMOGAAFA.LS_Left
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveRight,
			target = MBLCMOGAAFA.LS_Right
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Num1,
			target = MBLCMOGAAFA.Up
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Num2,
			target = MBLCMOGAAFA.Left
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Num3,
			target = MBLCMOGAAFA.Down
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Num4,
			target = MBLCMOGAAFA.Right
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Attack,
			target = MBLCMOGAAFA.A
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Operate,
			target = MBLCMOGAAFA.B
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Cover,
			target = MBLCMOGAAFA.Y
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.CarForward,
			target = MBLCMOGAAFA.X
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.CarBack,
			target = MBLCMOGAAFA.Y
		});
		if (Application.isPlaying)
		{
			HCNACLAIJAB();
		}
	}

	public void HCNACLAIJAB()
	{
		foreach (KeyMapping mapping in mappings)
		{
			FLPJGEBEKOJ((int)mapping.key, (int)mapping.target);
		}
	}

	public void BPHECINOEEH(int JJHIEGJDPCP)
	{
		if (Keys.Contains(JJHIEGJDPCP))
		{
			KeyMappings.Remove(JJHIEGJDPCP);
		}
	}

	public bool NGOAAOOHPEI(int INHGEPGMLOB)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public string CAKMEOCKGCG(int JJHIEGJDPCP)
	{
		if (KeyMappings.TryGetValue(JJHIEGJDPCP, out var value))
		{
			MBLCMOGAAFA mBLCMOGAAFA = (MBLCMOGAAFA)value;
			return mBLCMOGAAFA.ToString();
		}
		return "";
	}

	public void FLPJGEBEKOJ(int JJHIEGJDPCP, int IEELGIJIDAL)
	{
		if (Keys.Contains(JJHIEGJDPCP))
		{
			KeyMappings.set_Item(JJHIEGJDPCP, IEELGIJIDAL);
		}
		else
		{
			LDLOOKIHCMO(JJHIEGJDPCP, IEELGIJIDAL);
		}
	}

	public bool NGNLNBANIBH(int INHGEPGMLOB)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LDLOOKIHCMO(int JJHIEGJDPCP, int IEELGIJIDAL)
	{
		if (!Keys.Contains(JJHIEGJDPCP))
		{
			Keys.Add(JJHIEGJDPCP);
			KeyMappings.Add(JJHIEGJDPCP, IEELGIJIDAL);
		}
	}
}
