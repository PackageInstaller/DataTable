using Framework.Helper;
using Naninovel;
using UnityEngine;

public class cuScreenShot : Command
{
	public BooleanParameter blur;

	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		string scriptText = "@back";
		await new ScriptPlaylist(Script.FromScriptText("cuScreenShot", scriptText)).ExecuteAsync();
		GameObject gameObject = GameObject.Find("MainBackground");
		if (gameObject != null)
		{
			TransitionalSpriteRenderer component = gameObject.GetComponent<TransitionalSpriteRenderer>();
			if (component != null)
			{
				component.MainTexture = Singleton<ScenarioManager>.Get().ScreenShot;
			}
		}
	}
}
