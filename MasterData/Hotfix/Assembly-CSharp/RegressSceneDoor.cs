using System;
using System.Runtime.CompilerServices;
using Lobby.World.Furniture.InteractDoor;
using UnityEngine;

public class RegressSceneDoor : MonoBehaviour
{
	public LobbyDoor LobbyDoor;

	[Tooltip("初始是否开门")]
	public bool StartOpen;

	private bool KGJFJDLGFMH;

	private bool HAGKCNBOHNH;

	private Action EIIAEDPEJIH;

	public bool CPFDFBDLDFF => KGJFJDLGFMH;

	public void ENGADFKMDHK(Action NBMEINEPCOJ = null)
	{
		if (LobbyDoor == null || !KGJFJDLGFMH || HAGKCNBOHNH)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		HAGKCNBOHNH = true;
		EIIAEDPEJIH = NBMEINEPCOJ;
		LobbyDoor.JGKLGBBEHLE(() =>
		{
			HAGKCNBOHNH = false;
			KGJFJDLGFMH = false;
			EIIAEDPEJIH?.Invoke();
			EIIAEDPEJIH = null;
		});
	}

	private void Awake()
	{
		LobbyDoor = GetComponent<LobbyDoor>();
	}

	[CompilerGenerated]
	private void PGIOEBFLPOK()
	{
		HAGKCNBOHNH = false;
		KGJFJDLGFMH = true;
		EIIAEDPEJIH?.Invoke();
		EIIAEDPEJIH = null;
	}

	public void PGGIPMNNIKI(Action NBMEINEPCOJ = null)
	{
		if (LobbyDoor == null || KGJFJDLGFMH || HAGKCNBOHNH)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		HAGKCNBOHNH = true;
		EIIAEDPEJIH = NBMEINEPCOJ;
		LobbyDoor.JDBONNOJLGD(() =>
		{
			HAGKCNBOHNH = false;
			KGJFJDLGFMH = true;
			EIIAEDPEJIH?.Invoke();
			EIIAEDPEJIH = null;
		});
	}

	public void IBPDCPJCJML(Action NBMEINEPCOJ = null)
	{
		if (KGJFJDLGFMH)
		{
			ENGADFKMDHK(NBMEINEPCOJ);
		}
		else
		{
			PGGIPMNNIKI(NBMEINEPCOJ);
		}
	}

	public RegressSceneDoor()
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

	[CompilerGenerated]
	private void JLMDPDDGOLE()
	{
		HAGKCNBOHNH = false;
		KGJFJDLGFMH = false;
		EIIAEDPEJIH?.Invoke();
		EIIAEDPEJIH = null;
	}

	private void Start()
	{
		if (StartOpen)
		{
			LobbyDoor?.JDBONNOJLGD();
			KGJFJDLGFMH = true;
		}
	}
}
