using System;
using System.Collections;
using UnityEngine;

namespace IWanna;

[Serializable]
public abstract class StageBase
{
	protected DEOIBHBBLMJ mStageDB;

	private int progress = 1;

	public DEOIBHBBLMJ StageDB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public int Progress => progress;

	public abstract void KAGOHILGKCA();

	public abstract void IEONIJGJMNH();

	public StageBase()
	{
	}

	public void EFNODPDPDBH(int FOALHDPIPGH)
	{
		progress = FOALHDPIPGH;
	}

	public virtual void FNIOKFFFLFH()
	{
	}

	public virtual void GKEEEMCJHEG(object LCHDHKPOFMB)
	{
		mStageDB = BFBOFABHFJK.KIOMHMGBHLJ<DEOIBHBBLMJ>();
		mStageDB.JHAGODECEDK("STAGE_USERDATA", LCHDHKPOFMB);
	}

	public virtual void KNAGPCLLBGH()
	{
		object iMBDBDFDNLH = mStageDB.FFIDBACBGBP<object>("STAGE_USERDATA");
		IWannaPlayerActor iMBDBDFDNLH2 = mStageDB.FFIDBACBGBP<IWannaPlayerActor>("STAGE_PLAYER_ACTOR");
		PolygonCollider2D iMBDBDFDNLH3 = mStageDB.FFIDBACBGBP<PolygonCollider2D>("STAGE_BOUNDARY_COLLIDER");
		mStageDB.FBPJAHNEDMG();
		mStageDB.JHAGODECEDK("STAGE_USERDATA", iMBDBDFDNLH);
		mStageDB.JHAGODECEDK("STAGE_PLAYER_ACTOR", iMBDBDFDNLH2);
		mStageDB.JHAGODECEDK("STAGE_BOUNDARY_COLLIDER", iMBDBDFDNLH3);
	}

	public abstract IEnumerator ICGJEAKGOKI();

	public abstract void OKLKJLAPMGP();

	public abstract void EJLNKDONNKI();
}
