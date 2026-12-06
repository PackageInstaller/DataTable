using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Model;

[Serializable]
public class CompoundAnimRangeData
{
	public uint id;

	public CompoundAnimRangeType rangeType;

	public Vector3 centerPoint;

	public Vector3 rotate;

	public Vector3 size;

	public string tweenPathId;

	public List<uint> conflictIds;

	public CompoundAnimRangeData()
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

	public GameObject CKFBPICHJPB()
	{
		if (rangeType != CompoundAnimRangeType.Path)
		{
			return null;
		}
		string lJOKKHADJFE = AOIIOEGJAAK.FJNGAHNEHLN + tweenPathId + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}
}
