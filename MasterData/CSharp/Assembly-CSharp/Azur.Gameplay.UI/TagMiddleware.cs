using Gameplay.Manager.UIManager;

namespace Azur.Gameplay.UI;

public class TagMiddleware : IMiddleware
{
	public TagState openState;

	public TagStateExecutor<UIOpenData> executor;

	public void Initialize()
	{
		openState = TagStateManager.CreateState("Page/pageLogicOpen");
		executor = openState.GetExecutor<UIOpenData>();
	}

	public void Execute(UIOpenData data)
	{
		if (UIDefine.isOpenWhite(data.config.name))
		{
			executor.Execute(data);
		}
		else
		{
			executor.TryExecute(data);
		}
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
	}
}
