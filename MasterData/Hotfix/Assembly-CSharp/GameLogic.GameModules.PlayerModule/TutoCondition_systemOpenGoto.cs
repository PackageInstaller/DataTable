using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TutoCondition_systemOpenGoto : TutoCondition
{
	private int _cond;

	private bool _fulfill;

	public TutoCondition_systemOpenGoto()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial__systemOpenGoto>(sig_Tutorial__systemOpenGoto);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial__systemOpenGoto>(sig_Tutorial__systemOpenGoto);
	}

	public override void Init(string in_conditionStr)
	{
		if (!in_conditionStr.IsNullOrEmpty())
		{
			List<VecInt2> listOfProgressType_IntInt = getListOfProgressType_IntInt(in_conditionStr, _type);
			if (listOfProgressType_IntInt.Count > 0)
			{
				_cond = listOfProgressType_IntInt.get_Item(0).x;
			}
			_fulfill = false;
		}
	}

	public override bool IsConditionFit()
	{
		return _fulfill;
	}

	private void sig_Tutorial__systemOpenGoto(int in_systemOpenId)
	{
		_fulfill = _cond == in_systemOpenId;
	}
}
