namespace Lens.Gameplay.Managers.WorldScene;

public abstract class PrefabVisibilityConditionBase<T>
{
	protected int bitOffset;

	protected int bitLength;

	protected int TypeMask => (1 << bitLength) - 1 << bitOffset;

	protected int IdMask => ~TypeMask;

	public PrefabVisibilityConditionBase(PrefabControlBitOffset bitOffset_, int bitLength_)
	{
		bitOffset = (int)bitOffset_;
		bitLength = bitLength_;
	}

	public virtual bool CheckVisible(int controlId)
	{
		return false;
	}

	public virtual int WriteControlId(int controlId, T arg)
	{
		return controlId;
	}

	public virtual void OnVisibilityChanged(T arg, bool visible)
	{
	}
}
