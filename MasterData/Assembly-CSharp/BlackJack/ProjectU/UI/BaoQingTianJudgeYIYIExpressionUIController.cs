using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianJudgeYIYIExpressionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIStateController;

	public void SetPosition(Vector2 _1)
	{
		Camera componentInParent = GetComponentInParent<Camera>();
		if ((bool)componentInParent)
		{
			Vector3 vector = componentInParent.ScreenToWorldPoint(_1);
			gameObject.transform.position = new Vector3(vector.x, vector.y, 3f);
		}
	}

	public void SetYIYIExpression(BaoQingTianJudgeUIController.YIYIPlayState _1)
	{
		string text;
		switch (_1)
		{
		case BaoQingTianJudgeUIController.YIYIPlayState.Failed:
			text = "Defeat";
			break;
		case BaoQingTianJudgeUIController.YIYIPlayState.Filled:
			text = " Filled";
			break;
		default:
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		m_commonUIStateController.SetToUIStateExtra(text);
	}
}
