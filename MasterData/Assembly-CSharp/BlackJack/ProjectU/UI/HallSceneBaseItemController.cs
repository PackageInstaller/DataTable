using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class HallSceneBaseItemController : ActivityEntrySceneItemBaseController
{
	public HallCharSlotSetting m_slot;

	public CommonUIStateController m_panelState;

	public Text m_nameText;

	public RedPointComponent m_redCmp;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public void RefreshUI()
	{
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if ((bool)m_btn)
		{
			m_btn.onClick.AddListener(OnSendCb);
		}
	}

	protected virtual void ShowInternal()
	{
	}

	public void RefreshRedPoint()
	{
		if (m_redCmp != null)
		{
			m_redCmp._0024Fpb();
		}
	}

	private void OnSendCb()
	{
		OnClick();
	}

	protected virtual void OnClick()
	{
		if (m_slot == null)
		{
			Debug.LogError("In HallSceneBaseItemController, slot is null~~");
		}
		else
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.Hall_MonsterCharClick, m_slot);
		}
	}
}
