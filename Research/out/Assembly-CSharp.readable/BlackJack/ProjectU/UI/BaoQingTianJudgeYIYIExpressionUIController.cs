using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianJudgeYIYIExpressionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIStateController;

	public void SetPosition(Vector2 p1)
	{
		Camera componentInParent = GetComponentInParent<Camera>();
		if ((bool)componentInParent)
		{
			Vector3 vector = componentInParent.ScreenToWorldPoint(p1);
			gameObject.transform.position = new Vector3(vector.x, vector.y, 3f);
		}
	}

	public void SetYIYIExpression(BaoQingTianJudgeUIController.YIYIPlayState p1)
	{
		string p2;
		switch (p1)
		{
		case BaoQingTianJudgeUIController.YIYIPlayState.Failed:
			p2 = "Defeat";
			break;
		case BaoQingTianJudgeUIController.YIYIPlayState.Filled:
			p2 = " Filled";
			break;
		default:
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		m_commonUIStateController.SetToUIStateExtra(p2);
	}
}
