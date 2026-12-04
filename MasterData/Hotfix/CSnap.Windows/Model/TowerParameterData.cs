using CSnap.UIFramework;

namespace Model;

public class TowerParameterData : IParameterData
{
	public int modelId;

	public int towerId;

	public int layerId;

	public TowerParameterData(int _modelId = 1001, int _towerId = 0, int _layerId = 0)
	{
		modelId = ((_modelId != 0) ? _modelId : modelId);
		towerId = ((_towerId != 0) ? _towerId : towerId);
		layerId = ((_layerId != 0) ? _layerId : layerId);
	}
}
