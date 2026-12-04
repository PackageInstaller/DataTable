using CSnap.Core;

namespace CustomGamePlay;

public class PlayerBDDataRepComponent
{
	[DontSerialize]
	private PlayerBDDataRepComponent_CurBossBdSelectableList_OnRepNotify _OnRep_CurBossBdSelectableList;

	public PlayerBDDataRepComponent_CurBossBdSelectableList_OnRepNotify OnRep_CurBossBdSelectableList
	{
		get
		{
			if (_OnRep_CurBossBdSelectableList == null)
			{
				_OnRep_CurBossBdSelectableList = new PlayerBDDataRepComponent_CurBossBdSelectableList_OnRepNotify();
			}
			return _OnRep_CurBossBdSelectableList;
		}
	}

	public bool Has_OnRep_CurBossBdSelectableList => _OnRep_CurBossBdSelectableList != null;
}
