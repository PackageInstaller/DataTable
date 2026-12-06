using UnityEngine;

namespace Utage;

internal class AdvCommandLipSync : AdvCommand
{
	private readonly string targetName;

	public AdvCommandLipSync(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		targetName = ParseCell<string>(AdvColumnName.Arg1);
	}

	public override void DoCommand(AdvEngine engine)
	{
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(targetName);
		if (advGraphicObject == null)
		{
			Debug.LogError(targetName + " is not found");
			return;
		}
		AdvGraphicObjectLive2D componentInChildren = advGraphicObject.TargetObject.GetComponentInChildren<AdvGraphicObjectLive2D>();
		if (componentInChildren == null)
		{
			Debug.LogError("Live2D component is not found in  " + targetName + "'s children");
		}
		else
		{
			componentInChildren.LipSynch.Play();
		}
	}
}
