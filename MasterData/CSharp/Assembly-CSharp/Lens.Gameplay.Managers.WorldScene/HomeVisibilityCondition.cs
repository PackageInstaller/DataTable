namespace Lens.Gameplay.Managers.WorldScene;

public class HomeVisibilityCondition(PrefabControlBitOffset bitOffset_) : PrefabVisibilityConditionBase<int>(bitOffset_, 8)
{
	private bool[] levelVisible = new bool[16];

	public override bool CheckVisible(int controlId)
	{
		int levelId = GetLevelId(controlId);
		if (levelId == 0)
		{
			return false;
		}
		return levelVisible[levelId];
	}

	public override int WriteControlId(int controlId, int level)
	{
		return (controlId & IdMask) | (level << bitOffset);
	}

	public override void OnVisibilityChanged(int level, bool visible)
	{
		levelVisible[level] = visible;
	}

	public int GetLevelId(int controlId)
	{
		return (controlId & TypeMask) >> bitOffset;
	}

	public bool[] GetLevelVisibleArray()
	{
		return levelVisible;
	}

	public void Clear()
	{
		for (int i = 0; i < 16; i++)
		{
			levelVisible[i] = false;
		}
	}
}
