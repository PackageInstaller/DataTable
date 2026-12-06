using System;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Furniture;

[Serializable]
public class SpotItemData
{
	public uint SpotId;

	public Vector3 SpotLocation;

	public Vector3 SpotRotation;

	public double InterFov;

	public double InterDistance;

	public Vector3 CharacterOffsetA;

	public Vector3 CharacterOffsetB;

	public Vector3 CharacterOffsetC;

	public Vector3 CharacterOffsetD;

	public void NOPNAPJJLEC()
	{
		OCLFFAMLFHI(1037u);
	}

	public Vector3 BMJJHIJBMPN(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		return LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).HNFCEGMCAJB switch
		{
			1u => CharacterOffsetA, 
			2u => CharacterOffsetB, 
			3u => CharacterOffsetC, 
			4u => CharacterOffsetD, 
			_ => Vector3.one, 
		};
	}

	private void OCLFFAMLFHI(uint GLMHFKJLMDP)
	{
		FurnitureSpot.ChangingSpotId = SpotId;
		FurnitureSpot.ChangingGunId = GLMHFKJLMDP;
		Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(GLMHFKJLMDP, SpotId);
	}

	public void JBNMDKNHJLL()
	{
		OCLFFAMLFHI(1066u);
	}

	public void FNEHFELFBKD()
	{
		OCLFFAMLFHI(1025u);
	}

	public void GJIFCJEGALB()
	{
		OCLFFAMLFHI(1039u);
	}

	public SpotItemData()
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
