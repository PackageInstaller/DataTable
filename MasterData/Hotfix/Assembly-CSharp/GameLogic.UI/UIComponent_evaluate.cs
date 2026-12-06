using Framework.Data;
using Framework.Helper;
using GameLogic.Data;

namespace GameLogic.UI;

public class UIComponent_evaluate : UIComponentBase
{
	public UIWidget uiWidget;

	public UI2DSprite uiSprite_portrait;

	public UILabel uiLabel_relation;

	public UI2DSprite uiSprite_relation;

	public UILabel uiLabel_name;

	public UILabel uiLabel_content;

	public override void Reset()
	{
		uiSprite_portrait.sprite2D = null;
		uiLabel_relation.text = string.Empty;
		uiLabel_name.text = string.Empty;
		uiLabel_content.text = string.Empty;
	}

	public void RefreshData(GameData_CharacterEvaluate evaluateData)
	{
		if (evaluateData != null)
		{
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(evaluateData.evaluator);
			if (data != null)
			{
				uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(data.icon);
				uiLabel_name.text = data.name;
				UILabel uILabel = uiLabel_relation;
				CharacterRelation relation = (CharacterRelation)evaluateData.relation;
				uILabel.text = Localization.Get("UI_Archive_" + relation);
				uiLabel_relation.color = CommonColor.GetRelation(evaluateData.relation);
				uiSprite_relation.color = CommonColor.GetRelation(evaluateData.relation);
				uiLabel_content.text = evaluateData.context;
			}
		}
	}

	public void Play(float delay)
	{
		TweenAlpha.Begin(uiWidget.gameObject, 0.3f, 1f, delay);
	}

	public void Hide()
	{
		uiWidget.alpha = 0f;
	}
}
