using System;
using System.Collections.Generic;
using UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;
using UnityEngine;

public class NOKEEPBGACP : NDJHGLCBJBB
{
	public Action<float> FLCPEOIGPIP;

	public Action<Vector2, Vector2> DDOMDGNEIAD;

	public Action<Vector2, Vector2> JCODFFEKMNA;

	public Action JDEKECOFHGG;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF AGKHBAEPFPE;

	public void HKDDEMNHEKJ(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BKMIBLCAJDA)
	{
		AGKHBAEPFPE = BKMIBLCAJDA;
	}

	private void BGOGNCDNFDL(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	private void FPKEKPPCHOD(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
		_ = Camera.main;
		FacilityBarrackModelInteract[] array = UnityEngine.Object.FindObjectsOfType<FacilityBarrackModelInteract>();
		List<FacilityBarrackModelInteract> list = new List<FacilityBarrackModelInteract>();
		if (array != null)
		{
			foreach (FacilityBarrackModelInteract facilityBarrackModelInteract in array)
			{
				if (facilityBarrackModelInteract.gameObject.activeInHierarchy && facilityBarrackModelInteract.isActiveAndEnabled)
				{
					list.Add(facilityBarrackModelInteract);
				}
			}
		}
		int num = UnityEngine.Random.Range(0, list.Count);
		if (list.Count > num)
		{
			list.get_Item(num).KNADEHHDPEF();
		}
	}

	protected override void OnUpdate()
	{
		Vector2 vector = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick);
		DDOMDGNEIAD?.Invoke(Vector2.zero, new Vector2(0f - vector.x, 0f - vector.y));
		JCODFFEKMNA?.Invoke(Vector2.zero, new Vector2(0f - vector.x, 0f - vector.y));
		if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT))
		{
			FLCPEOIGPIP(-0.1f);
		}
		else if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT))
		{
			FLCPEOIGPIP(0.1f);
		}
		if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit))
		{
			FPKEKPPCHOD(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, null);
		}
	}

	public void MANDOPDKCMK(bool OLNJLCGMCGL)
	{
		if (AGKHBAEPFPE != null)
		{
			AGKHBAEPFPE.JFPNILIKICL(OLNJLCGMCGL);
		}
	}

	private void ILOIOJLPIJE(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	public NOKEEPBGACP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}

	public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
	}

	private void FJAEFMEMIPI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	private void GABMLCANIFB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	public override void Init()
	{
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick, FJAEFMEMIPI);
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, GABMLCANIFB);
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, ILOIOJLPIJE);
	}
}
