using UnityEngine;

public class OCJDOCKBMAA : NDJHGLCBJBB
{
	private bool OJBCHKLNKFN;

	public float GMLNMKJCLGK = 12f;

	public event OMGODOJBKKM IJCBFELFGGC;

	public event GOOHIANAIAM FDMKNGNFHJC;

	public event OMGODOJBKKM NHFANPHGCOD;

	public override void Init()
	{
		OJBCHKLNKFN = false;
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick, FJAEFMEMIPI);
	}

	protected override void OnUpdate()
	{
		if (NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick))
		{
			if (!OJBCHKLNKFN)
			{
				IJCBFELFGGC?.Invoke(default);
			}
			OJBCHKLNKFN = true;
			FDMKNGNFHJC?.Invoke(default, NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick) * GMLNMKJCLGK);
		}
		else
		{
			if (OJBCHKLNKFN)
			{
				NHFANPHGCOD?.Invoke(default);
			}
			OJBCHKLNKFN = false;
		}
	}

	private void FJAEFMEMIPI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
	}
}
