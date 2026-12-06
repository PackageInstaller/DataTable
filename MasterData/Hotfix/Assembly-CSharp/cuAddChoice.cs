using Framework.Helper;
using Framework.Resource;
using GameLogic.Helper;
using Naninovel;
using Naninovel.Commands;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

[CommandAlias("choice")]
public class cuAddChoice : AddChoice
{
	public StringParameter role;

	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (Command.Assigned(ButtonPath) && !ButtonPath.DynamicValue && HandlerManager.Configuration.ChoiceButtonLoader.PathPrefix == "" && !ButtonPath.Value.StartsWith("CustomRes/Choice/"))
		{
			ButtonPath = "CustomRes/Choice/" + ButtonPath;
			await HandlerManager.ChoiceButtonLoader.LoadAndHoldAsync(ButtonPath, this);
		}
		await base.ExecuteAsync(asyncToken);
		ChoiceHandlerPanel uI = Engine.GetService<UIManager>().GetUI<ChoiceHandlerPanel>();
		if (uI == null || uI.transform.parent == null)
		{
			return;
		}
		Transform transform = uI.transform.parent.Find("ButtonList/Player/Image");
		if (transform == null)
		{
			return;
		}
		transform.gameObject.SetActive(value: false);
		string text = role;
		bool flag = true;
		if (string.IsNullOrEmpty(text))
		{
			text = GLMisc.GetPlayerSex().ToString();
			BackgroundState backgroundState = Engine.GetService<BackgroundManager>()?.GetActorState("CG");
			flag = backgroundState == null || !backgroundState.Visible || backgroundState.Appearance == "CGespecial/透明";
		}
		if (flag)
		{
			Image component = transform.GetComponent<Image>();
			if (!(component == null))
			{
				string text2 = "Naninovel/CustomRes/PIcture/ChoiceRole/";
				AssetsManager assetsManager = Singleton<AssetsManager>.Get();
				Sprite sprite = assetsManager.Load<Sprite>(text2 + text);
				component.sprite = ((sprite != null) ? sprite : assetsManager.Load<Sprite>(text2 + GLMisc.GetPlayerSex()));
				transform.gameObject.SetActive(value: true);
			}
		}
	}
}
