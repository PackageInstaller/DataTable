using Lens.Framework;

namespace Azur.Gameplay.UI;

public abstract class UIOptions : IClass
{
	public EUITransition? transition;

	public EUIMode? mode;

	public EUIDisplay? displayMode;

	public bool? controlMove;

	protected bool _clearStackOnGoToNextStack;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual bool clearStackOnGoToNextStack
	{
		get
		{
			return _clearStackOnGoToNextStack;
		}
		set
		{
			_clearStackOnGoToNextStack = value;
		}
	}

	public virtual void OnReset()
	{
		transition = null;
		mode = null;
		clearStackOnGoToNextStack = false;
	}
}
