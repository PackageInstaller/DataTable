using System;
using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public class UTCASpreadProcess : IUTCAModelProcess<UTCASpreadParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	protected UTCAWeaponBaseDataCollection _collection;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCASpreadParam>> monoOperators { get; set; }

	public UTCASpreadParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_collection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
	}

	public void TickProgress()
	{
		UpdateUISpread();
	}

	public void OnUTCAPause()
	{
	}

	public void Reset()
	{
		DisposeProgress();
	}

	public void DisposeProgress()
	{
		_collection = null;
	}

	protected virtual void UpdateUISpread()
	{
		if (_collection.fireLogic == null)
		{
			Param.m_TotalSpread_Final = 0f;
			{
				foreach (IUTCAMonoOperator<UTCASpreadParam> monoOperator in monoOperators)
				{
					monoOperator.OperateMono(Param);
				}
				return;
			}
		}
		Param.m_TotalSpread_Final = _collection.fireLogic.m_TotalSpread_Final;
		foreach (IUTCAMonoOperator<UTCASpreadParam> monoOperator2 in monoOperators)
		{
			monoOperator2.OperateMono(Param);
		}
	}
}
