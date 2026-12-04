namespace IQIGame.Onigao.GamePlay;

public static class HomeLandNpcFactory
{
	private static int _genId = 1;

	private static readonly object _lock = new object();

	public static int genId
	{
		get
		{
			return _genId;
		}
		set
		{
			lock (_lock)
			{
				_genId = value;
			}
		}
	}

	public static int GenerateNewId()
	{
		lock (_lock)
		{
			return _genId++;
		}
	}

	public static int GenerateNewId(int count)
	{
		lock (_lock)
		{
			int result = _genId;
			_genId += count;
			return result;
		}
	}

	public static HomeLandNpcEntity CreateNpc(HomeLandNpcData npcData)
	{
		return HomeLandNpcEntity.Create(npcData);
	}
}
