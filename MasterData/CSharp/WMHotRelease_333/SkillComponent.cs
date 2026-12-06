public class SkillComponent : IBattleDataClear, IUndo
{
	public int Id { get; private set; } = -1;

	public void SetId(int id)
	{
		Id = id;
		UndoCtrl.inst.Add(this);
	}

	public virtual void Clear()
	{
		Id = -1;
		this.RemoveUndo();
	}

	public virtual void Undo(PerformData performData)
	{
	}

	public virtual void Record()
	{
	}
}
