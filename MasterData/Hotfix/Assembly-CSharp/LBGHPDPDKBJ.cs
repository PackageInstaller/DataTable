using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine.Rendering;

public class LBGHPDPDKBJ : Singleton<LBGHPDPDKBJ>
{
	private Dictionary<uint, ObjectPool<FDAPNGJEHHM>> DNDOKCJECJF;

	private ObjectPool<FDAPNGJEHHM> EKIFDOHFGPC(uint IHCHOJFOAAJ)
	{
		if (!DNDOKCJECJF.ContainsKey(IHCHOJFOAAJ))
		{
			ObjectPool<FDAPNGJEHHM> value = new ObjectPool<FDAPNGJEHHM>(null, (FDAPNGJEHHM x) =>
			{
				x.NALMLFBHNBK();
			}, collectionCheck: true, (FDAPNGJEHHM x) =>
			{
				x.GCOIBHGFMOC();
			});
			DNDOKCJECJF.set_Item(IHCHOJFOAAJ, value);
		}
		return DNDOKCJECJF.get_Item(IHCHOJFOAAJ);
	}

	public FDAPNGJEHHM KIOMHMGBHLJ(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return null;
		}
		FDAPNGJEHHM fDAPNGJEHHM = EKIFDOHFGPC(IHCHOJFOAAJ).Get();
		if (fDAPNGJEHHM != null)
		{
			fDAPNGJEHHM.HPABHDCNFIK = IHCHOJFOAAJ;
		}
		return fDAPNGJEHHM;
	}

	public void NALMLFBHNBK(FDAPNGJEHHM BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && DNDOKCJECJF.TryGetValue(BPNAMLNEDMJ.HPABHDCNFIK, out var value))
		{
			value.Release(BPNAMLNEDMJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (ObjectPool<FDAPNGJEHHM> value in DNDOKCJECJF.Values)
		{
			value.Destroy();
		}
		DNDOKCJECJF.Clear();
		HHDHEEPJKHB();
	}

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		DNDOKCJECJF = new Dictionary<uint, ObjectPool<FDAPNGJEHHM>>();
	}
}
