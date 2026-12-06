using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MapRhythmCtrl
{
	private List<IInterruptable> _interruptables = new List<IInterruptable>();

	private List<IRecoverable> _recoverables = new List<IRecoverable>();

	public static MapRhythmCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.mapRhythmCtrl;
		}
	}

	public void RegisterInterruptables(IInterruptable interruptable)
	{
		_interruptables.Add(interruptable);
	}

	public void RegisterRecoverables(IRecoverable recoverable)
	{
		_recoverables.Add(recoverable);
	}

	public void DeregisterInterruptables(IInterruptable interruptable)
	{
		_interruptables.Remove(interruptable);
	}

	public void DeregisterRecoverables(IRecoverable recoverable)
	{
		_recoverables.Remove(recoverable);
	}

	public void Interrupte()
	{
		for (int i = 0; i < _interruptables.Count; i++)
		{
			_interruptables.get_Item(i).Interrupt();
		}
	}

	public void Recovery()
	{
		for (int i = 0; i < _recoverables.Count; i++)
		{
			_recoverables.get_Item(i).Recovery();
		}
	}
}
