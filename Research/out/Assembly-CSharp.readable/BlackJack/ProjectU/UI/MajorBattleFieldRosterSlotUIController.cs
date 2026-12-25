using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldRosterSlotUIController : UIControllerBase
{
	private bool m_commander;

	private int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectButton;

	[AutoBind("./MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_removeButton;

	[AutoBind("./HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentState;

	[AutoBind("./PlayState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectState;

	public event Action<bool, int> EventOnSelect;

	public event Action<bool, int> EventOnRemove;

	public void Refresh(bool p1, int p2, StaticActor p3, bool p4)
	{
		m_commander = p1;
		m_index = p2;
		if (m_contentState != null)
		{
			m_contentState.SetToUIStateExtra((p3 == null) ? "Empty" : "Normal");
		}
		if (m_selectState != null)
		{
			m_selectState.SetToUIStateExtra(p4 ? "Select" : "Unselect");
		}
		m_levelText.SetTextSafely((p3 == null) ? string.Empty : p3._0024WgC().ToString());
		m_portrait.SetSpriteSafely((p3 == null) ? string.Empty : ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3._0024IJC()).GetCharacterCircleHeadIconPath(p3._0024JJC()));
		if (p3 != null && m_propertyDummy != null)
		{
			ActorSignCareerCtrl.SetInfo(p3, m_propertyDummy);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_selectButton", OnSelect);
		SetButtonClickListener("m_removeButton", OnRemove);
	}

	private void OnSelect(UIControllerBase p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(m_commander, m_index);
		}
	}

	private void OnRemove(UIControllerBase p1)
	{
		if (EventOnRemove != null)
		{
			EventOnRemove(m_commander, m_index);
		}
	}

	public override void Clear()
	{
		EventOnSelect = null;
		EventOnRemove = null;
		base.Clear();
	}
}
