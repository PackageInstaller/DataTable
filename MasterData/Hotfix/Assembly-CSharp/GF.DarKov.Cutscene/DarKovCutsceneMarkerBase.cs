using System.Collections.Generic;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

public abstract class DarKovCutsceneMarkerBase : Marker, CEEJCDAPIPN
{
	public abstract string TaskKey { get; }

	public virtual FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public abstract string DisplayTitle { get; }

	public virtual LJEDEACNLEH RequiredCap
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
	}

	public virtual void FJCAJIGDLOP(List<int> NMAPONJLMBF)
	{
	}

	public virtual void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
	}

	public virtual bool PFOKMMGMFHF(DarKovCutsceneCastEntry CPKFOMPAIPO, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = string.Empty;
		return true;
	}
}
