using System.Collections.Generic;
using CSnap.Core;
using CSnapCheat;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class WeaponParamLocalComponent : BaseComponent
{
	internal List<BaseFireLogicComponent> AllFireLogics = new List<BaseFireLogicComponent>();

	internal List<WeaponAdditionFireLogicComponent> AllAdditionFireLogics = new List<WeaponAdditionFireLogicComponent>();

	public uint fireTraceCount;

	public uint simulateFireCount;

	public bool changeClipFinshTP;

	[DontSerialize]
	public ObscuredFloat mCurFireInterval;

	public bool EnergyBuffShot;

	public bool CachedScopeState;

	public List<BaseFireLogicComponent> AllFireLogics_read => AllFireLogics;

	public override void OnReset()
	{
		changeClipFinshTP = false;
		mCurFireInterval = 0f;
		fireTraceCount = 0u;
		AllFireLogics.Clear();
		AllAdditionFireLogics.Clear();
		CachedScopeState = false;
	}

	public override void ResetInConnected()
	{
		changeClipFinshTP = false;
		fireTraceCount = 0u;
	}
}
