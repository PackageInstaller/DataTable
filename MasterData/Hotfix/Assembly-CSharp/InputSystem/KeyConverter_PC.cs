using System;
using System.Collections.Generic;
using UnityEngine;

namespace InputSystem;

[Serializable]
[CreateAssetMenu(fileName = "KeyConverter_PC", menuName = "ScriptableObject/PC按键映射")]
public class KeyConverter_PC : ScriptableObject, MKNPJGMILJF
{
	[Serializable]
	public struct KeyMapping
	{
		public MHFMELJNKHH key;

		public KeyCode target;
	}

	[SerializeField]
	private List<KeyMapping> mappings = new List<KeyMapping>();

	public Dictionary<int, int> KeyMappings { get; private set; } = new Dictionary<int, int>();

	public HashSet<int> Keys { get; private set; } = new HashSet<int>();

	public void KFEPNBEHGIC()
	{
		mappings.Clear();
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Setting,
			target = KeyCode.Escape
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Bag,
			target = KeyCode.B
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Map,
			target = KeyCode.M
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Exit,
			target = KeyCode.Escape
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.ChangeLeader1,
			target = KeyCode.Alpha1
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.ChangeLeader2,
			target = KeyCode.Alpha2
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.ChangeLeader3,
			target = KeyCode.Alpha3
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.ChangeLeader4,
			target = KeyCode.Alpha4
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.ChangeLeader5,
			target = KeyCode.Alpha5
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Aim,
			target = KeyCode.Q
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.CancelAim,
			target = KeyCode.Escape
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Attack,
			target = KeyCode.Space
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Cover,
			target = KeyCode.E
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.Operate,
			target = KeyCode.F
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveForward,
			target = KeyCode.W
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveBack,
			target = KeyCode.S
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveLeft,
			target = KeyCode.A
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.MoveRight,
			target = KeyCode.D
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.CarForward,
			target = KeyCode.Space
		});
		mappings.Add(new KeyMapping
		{
			key = MHFMELJNKHH.CarBack,
			target = KeyCode.R
		});
		if (Application.isPlaying)
		{
			HCNACLAIJAB();
		}
	}

	public void LDLOOKIHCMO(int JJHIEGJDPCP, int IEELGIJIDAL)
	{
		if (!Keys.Contains(JJHIEGJDPCP))
		{
			Keys.Add(JJHIEGJDPCP);
			KeyMappings.Add(JJHIEGJDPCP, IEELGIJIDAL);
		}
	}

	public bool NGNLNBANIBH(int INHGEPGMLOB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	public string CAKMEOCKGCG(int JJHIEGJDPCP)
	{
		if (KeyMappings.TryGetValue(JJHIEGJDPCP, out var value))
		{
			KeyCode keyCode = (KeyCode)value;
			return keyCode.ToString();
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

	public bool LDDOGLDHDKO(int INHGEPGMLOB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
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
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFB*/;
	}

	public void HCNACLAIJAB()
	{
		foreach (KeyMapping mapping in mappings)
		{
			FLPJGEBEKOJ((int)mapping.key, (int)mapping.target);
		}
	}
}
