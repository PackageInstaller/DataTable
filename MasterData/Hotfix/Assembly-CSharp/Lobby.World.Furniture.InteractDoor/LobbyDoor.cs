using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace Lobby.World.Furniture.InteractDoor;

public class LobbyDoor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class ECONFGIJMAC
	{
		public int comNum;

		public TweenCallback onComplete;

		public TweenCallback _003C_003E9__0;

		internal void ANJFGCOACAN()
		{
			comNum--;
			if (comNum <= 0)
			{
				onComplete?.Invoke();
			}
		}

		public ECONFGIJMAC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class KJCODNNIAKG
	{
		public int comNum;

		public TweenCallback onComplete;

		public TweenCallback _003C_003E9__0;

		public KJCODNNIAKG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void BIDDCFPJBJC()
		{
			comNum--;
			if (comNum <= 0)
			{
				onComplete?.Invoke();
			}
		}
	}

	[SerializeField]
	public List<TweenDoorAnim> tweenDoorAnims = new List<TweenDoorAnim>();

	public void JDBONNOJLGD(TweenCallback NBMEINEPCOJ = null)
	{
		ECONFGIJMAC CS_0024_003C_003E8__locals5 = new ECONFGIJMAC();
		CS_0024_003C_003E8__locals5.onComplete = NBMEINEPCOJ;
		CS_0024_003C_003E8__locals5.comNum = tweenDoorAnims.Count;
		foreach (TweenDoorAnim tweenDoorAnim in tweenDoorAnims)
		{
			tweenDoorAnim.JDBONNOJLGD(() =>
			{
				CS_0024_003C_003E8__locals5.comNum--;
				if (CS_0024_003C_003E8__locals5.comNum <= 0)
				{
					CS_0024_003C_003E8__locals5.onComplete?.Invoke();
				}
			});
		}
		CGBMGEDJEOK.GIHGGCIHBLK(1020711, gameObject);
	}

	public void JGKLGBBEHLE(TweenCallback NBMEINEPCOJ = null)
	{
		KJCODNNIAKG CS_0024_003C_003E8__locals5 = new KJCODNNIAKG();
		CS_0024_003C_003E8__locals5.onComplete = NBMEINEPCOJ;
		CS_0024_003C_003E8__locals5.comNum = tweenDoorAnims.Count;
		foreach (TweenDoorAnim tweenDoorAnim in tweenDoorAnims)
		{
			tweenDoorAnim.JGKLGBBEHLE(() =>
			{
				CS_0024_003C_003E8__locals5.comNum--;
				if (CS_0024_003C_003E8__locals5.comNum <= 0)
				{
					CS_0024_003C_003E8__locals5.onComplete?.Invoke();
				}
			});
		}
		CGBMGEDJEOK.GIHGGCIHBLK(1020712, gameObject);
	}
}
