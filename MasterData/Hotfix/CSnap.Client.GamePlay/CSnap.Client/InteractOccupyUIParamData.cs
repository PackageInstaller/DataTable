using CSnap.UIFramework;

namespace CSnap.Client;

public class InteractOccupyUIParamData : IParameterData
{
	public uint InteractId;

	public int ProxyType = 1;

	public InteractOccupyUIParamData(uint _interactId, int _proxyType)
	{
		InteractId = _interactId;
		ProxyType = _proxyType;
	}
}
