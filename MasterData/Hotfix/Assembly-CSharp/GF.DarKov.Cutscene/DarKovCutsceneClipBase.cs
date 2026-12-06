using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace GF.DarKov.Cutscene;

public abstract class DarKovCutsceneClipBase : PlayableAsset, CEEJCDAPIPN
{
	public abstract string TaskKey { get; }

	public abstract FPHHMNIFGGA UpdateType { get; }

	public abstract string DisplayTitle { get; }

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		_ = 3;
		/*Error near IL_0001: stloc 3 (out-of-bounds)*/;
		if ((int)/*Error near IL_0005: Stack underflow*/ > 48)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	protected DarKovCutsceneClipBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected static void FJCOOAOCCFF(List<int> NMAPONJLMBF, int PPOBNPLCMNF)
	{
		if (NMAPONJLMBF != null && PPOBNPLCMNF != 0)
		{
			NMAPONJLMBF.Add(PPOBNPLCMNF);
		}
	}

	public virtual void FJCAJIGDLOP(List<int> NMAPONJLMBF)
	{
	}

	public virtual void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
	}

	public virtual void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
	}

	public virtual bool PFOKMMGMFHF(DarKovCutsceneCastEntry CPKFOMPAIPO, out string MOCNOCHBIGD)
	{
		if (UpdateType != FPHHMNIFGGA.Keep)
		{
			MOCNOCHBIGD = string.Empty;
			return true;
		}
		MOCNOCHBIGD = "不定长型片段未声明终止路径";
		return false;
	}
}
