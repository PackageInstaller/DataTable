using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpiritLightTabItemUIController : LockableToggleUIController
{
	public enum EState
	{
		On,
		Off,
		Select
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_redMark;

	private SpiritLightGroupInfo m_groupInfo;

	public SpiritLightGroupInfo groupInfo => m_groupInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(SpiritLightGroupInfo p1)
	{
		m_groupInfo = p1;
	}

	public void RefreshLockState()
	{
		isLocked = !m_groupInfo.isOpened;
	}

	public void UpdateRedMark()
	{
		m_redMark.SetActiveSafely(m_groupInfo != null && UnchartedUIUtility.NeedShowEntrustRedMark(m_groupInfo.secretsType, m_groupInfo.id));
	}

	protected override void OnViewChanged(bool p1, bool p2)
	{
		EState p3 = (p2 ? EState.Off : (p1 ? EState.Select : EState.On));
		string stateName = GetStateName(p3);
		m_mainStateCtrl.SetToUIStateExtra(stateName, p2: false, p3: false);
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.On => "On", 
			EState.Off => "Off", 
			EState.Select => "OnSelect", 
			_ => string.Empty, 
		};
	}
}
