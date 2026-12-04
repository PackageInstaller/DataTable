namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandVirtualWallConnection
{
	public HomeLandWallConnectionKey Key { get; }

	public HomeLandWallPortRuntime PortA { get; }

	public HomeLandWallPortRuntime PortB { get; }

	internal HomeLandVirtualWallConnection(HomeLandWallPortRuntime portA, HomeLandWallPortRuntime portB)
	{
		PortA = portA;
		PortB = portB;
		Key = new HomeLandWallConnectionKey(portA.Id, portB.Id);
	}
}
