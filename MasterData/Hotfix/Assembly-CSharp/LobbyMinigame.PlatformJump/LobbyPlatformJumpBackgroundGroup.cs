using System.Collections.Generic;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpBackgroundGroup : MonoBehaviour
{
	public GameObject fan;

	public GameObject bg;

	public GameObject fg;

	public List<GameObject> backGroundObjects;

	public List<GameObject> foreGroundObjectsLeft;

	public List<GameObject> foreGroundObjectsRight;

	private float AEDDCGCIKFB;

	private float NMECADMBFPN;

	private float BOBDCLIFACM = 20.48f;

	public int rotateTimeBG;

	public int rotateTimeFG;

	public float OFIELCIJGDO()
	{
		NMECADMBFPN = foreGroundObjectsLeft.get_Item(0).transform.position.y;
		return NMECADMBFPN;
	}

	private void CBCKLDNCLLC()
	{
		backGroundObjects.get_Item(0).transform.localPosition = backGroundObjects.get_Item(backGroundObjects.Count - 1).transform.localPosition + new Vector3(0f, BOBDCLIFACM, 0f);
		backGroundObjects.Add(backGroundObjects.get_Item(0));
		backGroundObjects.RemoveAt(0);
		AEDDCGCIKFB = backGroundObjects.get_Item(0).transform.position.y;
		rotateTimeBG++;
		if (rotateTimeBG == backGroundObjects.Count)
		{
			rotateTimeBG = 0;
		}
	}

	public unsafe void BNMIMODLHDJ()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void GMBOFEDBOPI(LobbyPlatformJumpBackgroundGroup DIIACNDBBAD)
	{
		for (int i = 0; i < DIIACNDBBAD.rotateTimeBG - rotateTimeBG; i++)
		{
			CBCKLDNCLLC();
		}
		for (int j = 0; j < DIIACNDBBAD.rotateTimeFG - rotateTimeFG; j++)
		{
			BKIKCFCENHO();
		}
		bg.transform.position = DIIACNDBBAD.bg.transform.position;
		fg.transform.position = DIIACNDBBAD.fg.transform.position;
		for (int k = 0; k < backGroundObjects.Count; k++)
		{
			backGroundObjects.get_Item(k).transform.localPosition = DIIACNDBBAD.backGroundObjects.get_Item(k).transform.localPosition;
		}
		for (int l = 0; l < foreGroundObjectsLeft.Count; l++)
		{
			foreGroundObjectsLeft.get_Item(l).transform.localPosition = DIIACNDBBAD.foreGroundObjectsLeft.get_Item(l).transform.localPosition;
			foreGroundObjectsRight.get_Item(l).transform.localPosition = DIIACNDBBAD.foreGroundObjectsRight.get_Item(l).transform.localPosition;
		}
		gameObject.SetActive(value: true);
	}

	public void FJDIEKHEMBL(float IOLBDOAABNK, bool JKGDNKAHFFM, bool ENOIKPHAMPL)
	{
		if (ENOIKPHAMPL | JKGDNKAHFFM)
		{
			if (IOLBDOAABNK - 0.05f <= NMECADMBFPN)
			{
				foreGroundObjectsLeft.get_Item(foreGroundObjectsLeft.Count - 1).transform.localPosition = foreGroundObjectsLeft.get_Item(0).transform.localPosition - new Vector3(0f, BOBDCLIFACM, 0f);
				foreGroundObjectsLeft.Insert(0, foreGroundObjectsLeft.get_Item(foreGroundObjectsLeft.Count - 1));
				foreGroundObjectsLeft.RemoveAt(foreGroundObjectsLeft.Count - 1);
				foreGroundObjectsRight.get_Item(foreGroundObjectsRight.Count - 1).transform.localPosition = foreGroundObjectsRight.get_Item(0).transform.localPosition - new Vector3(0f, BOBDCLIFACM, 0f);
				foreGroundObjectsRight.Insert(0, foreGroundObjectsRight.get_Item(foreGroundObjectsRight.Count - 1));
				foreGroundObjectsRight.RemoveAt(foreGroundObjectsRight.Count - 1);
				NMECADMBFPN = foreGroundObjectsLeft.get_Item(0).transform.position.y;
			}
			if (IOLBDOAABNK - 0.05f <= AEDDCGCIKFB)
			{
				backGroundObjects.get_Item(backGroundObjects.Count - 1).transform.localPosition = backGroundObjects.get_Item(0).transform.localPosition - new Vector3(0f, BOBDCLIFACM, 0f);
				backGroundObjects.Insert(0, backGroundObjects.get_Item(backGroundObjects.Count - 1));
				backGroundObjects.RemoveAt(backGroundObjects.Count - 1);
				AEDDCGCIKFB = backGroundObjects.get_Item(0).transform.position.y;
			}
		}
		if (IOLBDOAABNK + 0.2f >= NMECADMBFPN + BOBDCLIFACM)
		{
			BKIKCFCENHO();
		}
		if (IOLBDOAABNK + 0.2f >= AEDDCGCIKFB + BOBDCLIFACM)
		{
			CBCKLDNCLLC();
		}
	}

	private void BKIKCFCENHO()
	{
		foreGroundObjectsLeft.get_Item(0).transform.localPosition = foreGroundObjectsLeft.get_Item(foreGroundObjectsLeft.Count - 1).transform.localPosition + new Vector3(0f, BOBDCLIFACM, 0f);
		foreGroundObjectsLeft.Add(foreGroundObjectsLeft.get_Item(0));
		foreGroundObjectsLeft.RemoveAt(0);
		foreGroundObjectsRight.get_Item(0).transform.localPosition = foreGroundObjectsRight.get_Item(foreGroundObjectsRight.Count - 1).transform.localPosition + new Vector3(0f, BOBDCLIFACM, 0f);
		foreGroundObjectsRight.Add(foreGroundObjectsRight.get_Item(0));
		foreGroundObjectsRight.RemoveAt(0);
		NMECADMBFPN = foreGroundObjectsLeft.get_Item(0).transform.position.y;
		rotateTimeFG++;
		if (rotateTimeFG == foreGroundObjectsLeft.Count)
		{
			rotateTimeFG = 0;
		}
	}

	public float EILENGLONBK()
	{
		AEDDCGCIKFB = backGroundObjects.get_Item(0).transform.position.y;
		return AEDDCGCIKFB;
	}
}
