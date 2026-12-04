using CSnap.Framework.PrefabPool;
using Entitas;

namespace CSnap.Client;

public class VfxTask : IResetable
{
	public IRecycleObject AssetTask;

	public int VfxID;

	public long VfxIndex;

	private VFXBase _vfxBase;

	public bool ResultState;

	public VFXBase VFXBase
	{
		get
		{
			return _vfxBase;
		}
		set
		{
			ResultState = true;
			_vfxBase = value;
		}
	}

	public void Init(IRecycleObject assetTask, VFXBase vfxBase, int vfxID, long vfxIndex)
	{
		AssetTask = assetTask;
		_vfxBase = vfxBase;
		VfxID = vfxID;
		VfxIndex = vfxIndex;
		ResultState = false;
	}

	public void Reset()
	{
		ResultState = false;
		_vfxBase = null;
		AssetTask = null;
		VfxID = 0;
		VfxIndex = 0L;
	}
}
