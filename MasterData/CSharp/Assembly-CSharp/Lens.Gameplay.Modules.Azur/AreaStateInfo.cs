namespace Lens.Gameplay.Modules.Azur;

public class AreaStateInfo
{
	private int _sceneId = -1;

	private int _curAreaId = -1;

	private int _curMapAreaId = -1;

	private int _curSubAreaId = -1;

	private int _curSubSubAreaId = -1;

	public int CurAreaId
	{
		get
		{
			return _curAreaId;
		}
		set
		{
			_curAreaId = value;
		}
	}

	public int CurMapAreaId
	{
		get
		{
			return _curMapAreaId;
		}
		set
		{
			_curMapAreaId = value;
		}
	}

	public int CurSubAreaId
	{
		get
		{
			return _curSubAreaId;
		}
		set
		{
			_curSubAreaId = value;
		}
	}

	public int CurSubSubAreaId
	{
		get
		{
			return _curSubSubAreaId;
		}
		set
		{
			_curSubSubAreaId = value;
		}
	}

	public int SceneId
	{
		get
		{
			return _sceneId;
		}
		set
		{
			_sceneId = value;
		}
	}

	public bool BMapAreaIdValid()
	{
		return _curMapAreaId != -1;
	}
}
