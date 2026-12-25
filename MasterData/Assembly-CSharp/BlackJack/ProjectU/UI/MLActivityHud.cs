using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.MLActivity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MLActivityHud : UIControllerBase
{
	public MLCharacterSlotSetting m_owner;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGo;

	[AutoBind("./ChapterButton/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnGo.onClick.AddListener(OnClick);
	}

	public void ShowHud(MLCharacterSlotSetting p1)
	{
		m_owner = p1;
		m_owner.Hud = this;
	}

	public void StartShow()
	{
		gameObject.SetActiveSafely(p2: true);
		if (m_owner.Node != null)
		{
			m_txtName.text = m_owner.Node.Cfg.Name;
			int p = 0;
			if (m_owner.Node.IsComplete())
			{
				m_uiState.SetToUIStateExtra("Done");
			}
			else if (m_owner.Node.IsUnlock(ref p))
			{
				m_uiState.SetToUIStateExtra("New");
			}
			else
			{
				m_uiState.SetToUIStateExtra("Lock");
			}
		}
		else
		{
			m_uiState.SetToUIStateExtra("Lock");
		}
		UpdateRectTransform(0f);
	}

	private void UpdateRectTransform(float p1)
	{
		if (MLSceneCamera.Instance == null || MLSceneCamera.Instance.MainCamera == null)
		{
			return;
		}
		Vector3 position = m_owner.HudRoot.position;
		Vector3 position2 = MLSceneCamera.Instance.MainCamera.WorldToViewportPoint(position);
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector = componentInParent.ViewportToWorldPoint(position2);
			if (Vector3.SqrMagnitude(gameObject.transform.position - vector) > 1E-05f)
			{
				gameObject.transform.position = vector;
			}
			gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, Vector3.one, 0.1f);
		}
	}

	protected void LateUpdate()
	{
		if (!(m_owner == null))
		{
			UpdateRectTransform(Time.smoothDeltaTime);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	public void OnClick()
	{
		Debug.Log("OnClickHud");
		if (m_owner != null)
		{
			m_owner.OnClick();
		}
	}
}
