using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDeployTeamUIController : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private int m_teamId;

	private readonly GameObjectPool<MajorBattleFieldDeploySlotUIController> m_pool = new GameObjectPool<MajorBattleFieldDeploySlotUIController>();

	private readonly List<MajorBattleFieldDeploySlotUIController> m_slots = new List<MajorBattleFieldDeploySlotUIController>();

	private MajorBattleFieldHeroHealthUIController m_healthView;

	[AutoBind("./TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./MasterHero/HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	[AutoBind("./MasterHero/Job/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./MasterHero/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_check;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttons;

	[AutoBind("./ButtonGroup/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_go;

	[AutoBind("./ButtonGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_back;

	[AutoBind("./DeputyHeroGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_template;

	[AutoBind("./DeputyHeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_root;

	public event Action<int> EventOnEquip;

	public event Action<int, int> EventOnSlot;

	public event Action<int> EventOnGo;

	public event Action<int> EventOnBack;

	public void Refresh(MajorBattleFieldTeamInfo p1, int p2, List<int> p3, int p4, bool p5)
	{
		m_teamId = p1.TeamId;
		m_healthView.Refresh(p1.TeamId, p1);
		ActorSignCareerCtrl.SetInfo(p1.TeamId, m_propertyDummy);
		m_title.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldTeamName), ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.TeamId).Name));
		CommonUIStateController buttons = m_buttons;
		string p6;
		if (p1.IsDeployed)
		{
			p6 = "Back";
		}
		else
		{
			p6 = ((p1.LastReturnDay == p2) ? "Rest" : "Go");
		}
		buttons.SetToUIStateExtra(p6);
		bool p7 = !p1.IsDeployed && p1.LastReturnDay != p2;
		for (int i = 0; i < p4; i++)
		{
			MajorBattleFieldDeploySlotUIController majorBattleFieldDeploySlotUIController = m_pool.Refresh(i, out var p8);
			if (p8)
			{
				majorBattleFieldDeploySlotUIController.EventOnClick += OnSlot;
				m_slots.Add(majorBattleFieldDeploySlotUIController);
			}
			majorBattleFieldDeploySlotUIController.Refresh((i < p3.Count) ? p3.get_Item(i) : 0, p7, p5, p1);
		}
		m_pool.DeactiveFrom(p4);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_healthView = GameObjectUtility.AddControllerToGameObject<MajorBattleFieldHeroHealthUIController>(m_portrait.gameObject.transform.parent.gameObject);
		m_pool.Setup(m_template, m_root);
		m_template.SetActiveSafely(p2: false);
		SetButtonClickListener("m_go", OnGo);
		SetButtonClickListener("m_back", OnBack);
		SetButtonClickListener("m_check", OnEquip);
	}

	public void OnPointerClick(PointerEventData p1)
	{
		OnSlot(0);
	}

	private void OnSlot(int p1)
	{
		if (EventOnSlot != null)
		{
			EventOnSlot(m_teamId, p1);
		}
	}

	private void OnGo(UIControllerBase p1)
	{
		if (EventOnGo != null)
		{
			EventOnGo(m_teamId);
		}
	}

	private void OnBack(UIControllerBase p1)
	{
		if (EventOnBack != null)
		{
			EventOnBack(m_teamId);
		}
	}

	private void OnEquip(UIControllerBase p1)
	{
		if (EventOnEquip != null)
		{
			EventOnEquip(m_teamId);
		}
	}

	public override void Clear()
	{
		foreach (MajorBattleFieldDeploySlotUIController slot in m_slots)
		{
			slot.Clear();
		}
		m_slots.Clear();
		EventOnEquip = null;
		EventOnSlot = null;
		EventOnGo = null;
		EventOnBack = null;
		base.Clear();
	}
}
