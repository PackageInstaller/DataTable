using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalUIItemBaseController : ActivityEntrySceneItemBaseController
{
	public Action<FestivalUIItemBaseController> OnClickCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public FestivalSubEntryParam EntryParam { get; private set; }

	public void ShowStandByState()
	{
		m_panelState.SetToUIStateExtra("Standby");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnSendCb);
		EntryParam = transform.GetComponent<FestivalSubEntryParam>();
	}

	private void OnSendCb()
	{
		if (OnClickCb != null)
		{
			OnClickCb(this);
		}
	}
}
