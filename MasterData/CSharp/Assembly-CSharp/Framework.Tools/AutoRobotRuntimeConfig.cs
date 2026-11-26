namespace Framework.Tools;

public class AutoRobotRuntimeConfig
{
	public MapConfigData mapConfigData;

	public AutoRobotConfig robotConfig;

	public AutoRobotRuntimeConfig(MapConfigData mapConfigData, AutoRobotConfig robotConfig)
	{
		this.mapConfigData = mapConfigData;
		this.robotConfig = robotConfig;
	}
}
