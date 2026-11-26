namespace Lens.Gameplay.Managers.Avatar;

public class DnaSetter
{
	public string Name;

	public float Value;

	public string Category;

	protected DnaBase Owner;

	public int OwnerIndex { get; private set; }

	public DnaSetter(string name, float value, int ownerIndex, DnaBase owner, string category)
	{
		Name = name;
		Value = value;
		OwnerIndex = ownerIndex;
		Owner = owner;
		Category = category;
	}

	public void Set(float val)
	{
		Value = val;
		Owner.SetValue(OwnerIndex, val);
	}

	public void Set()
	{
		Owner.SetValue(OwnerIndex, Value);
	}

	public float Get()
	{
		return Owner.GetValue(OwnerIndex);
	}
}
