using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellCountCloud : UIModule
{
	protected const string GO_SUCCESS = "go_success";

	protected const string GO_FAIL = "go_fail";

	protected const string GO_SETTLE = "go_settle";

	protected const string GO_DEDUCTPOINTS = "go_deductpoints";

	protected GameObjectBinderWrapBool m_goSuccess;

	protected GameObjectBinderWrapBool m_goFail;

	protected GameObjectBinderWrapBool m_goSettle;

	protected GameObjectBinderWrapBool m_goDeductpoints;

	public int EntityId { get; private set; }

	public CountCloudClick State { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_goSuccess = new GameObjectBinderWrapBool("go_success", bind);
		m_goFail = new GameObjectBinderWrapBool("go_fail", bind);
		m_goSettle = new GameObjectBinderWrapBool("go_settle", bind);
		m_goDeductpoints = new GameObjectBinderWrapBool("go_deductpoints", bind);
	}

	public void SetState(int paramEntityId, CountCloudClick state)
	{
		EntityId = paramEntityId;
		State = state;
		m_goSuccess.Value = state == CountCloudClick.Success;
		m_goFail.Value = state == CountCloudClick.Fail;
		m_goSettle.Value = state == CountCloudClick.Settle;
		m_goDeductpoints.Value = state == CountCloudClick.Fail;
	}

	public void SetClose()
	{
		m_goSuccess.Value = false;
		m_goFail.Value = false;
		m_goSettle.Value = false;
		m_goDeductpoints.Value = false;
		gameObject.SetActive(value: false);
	}

	public void UpdatePosition(Vector2 localPos)
	{
		RectTransform rectTransform = gameObject.transform as RectTransform;
		if ((bool)rectTransform)
		{
			rectTransform.anchoredPosition = localPos;
		}
	}

	public override void Created()
	{
	}
}
