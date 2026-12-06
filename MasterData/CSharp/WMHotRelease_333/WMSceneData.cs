public class WMSceneData
{
	public string cmd;

	public string lastCmd;

	public bool isAppend;

	public WMBaseScene sceneBeforeAppend;

	public object objParam;

	public WMSceneData(string cmd, string lastCmd, WMBaseScene sceneBeforeAppend, object objParam)
	{
		this.cmd = cmd;
		this.lastCmd = lastCmd;
		this.sceneBeforeAppend = sceneBeforeAppend;
		this.objParam = objParam;
	}
}
