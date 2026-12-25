using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulStonePackUIController : UIControllerBase
{
	private SoulStonePackViewInfo m_soulStonePackViewInfo;

	private readonly SoulStoneUIController[] m_soulStoneUICtrls = new SoulStoneUIController[3];

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_soulStonePackNameText;

	[AutoBind("./OnBoardGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_isInFormationObj;

	[AutoBind("./TriImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_isInUseObj;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selectedObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_selectBtn;

	[AutoBind("./SearchButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_inspectBtn;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_soulStoneRoot;

	public event Action<int> EventOnSoulStonePackClick;

	public event Action<int> EventOnInspectSoulStonePack;

	public event Action<SoulStoneUIController> EventOnSoulStoneClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_selectBtn", OnSoulStonePackClick);
		SetButtonClickListener("m_inspectBtn", OnInspectSoulStonePack);
		for (int i = 0; i < 3; i++)
		{
			GameObject p = m_soulStoneRoot.GetChild(i).GetChild(1).gameObject;
			m_soulStoneUICtrls[i] = GameObjectUtility.AddControllerToGameObject<SoulStoneUIController>(p);
			m_soulStoneUICtrls[i].Init();
			int idx = i;
			m_soulStoneUICtrls[i].RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
			{
				OnSoulStoneClick(idx);
			});
		}
	}

	public void UpdateSoulStonePackInfo(SoulStonePackViewInfo p1, bool p2)
	{
		m_soulStonePackViewInfo = p1;
		m_selectedObj.SetActiveSafely(p2);
		m_soulStonePackNameText.text = p1.m_soulStonePackName;
		m_isInFormationObj.SetActiveSafely(p1.m_isInFormation);
		m_isInUseObj.SetActiveSafely(p1.m_isInUse);
		for (int i = 0; i < m_soulStoneUICtrls.Length; i++)
		{
			SoulStoneUIController obj = m_soulStoneUICtrls[i];
			SoulItemInfo p3 = p1.m_soulStones[i];
			obj.UpdateSoulStoneInfo(p3);
		}
	}

	public void UpdateSelectedState(int p1)
	{
		bool p2 = p1 == m_soulStonePackViewInfo.m_soulStonePackInsId;
		m_selectedObj.SetActiveSafely(p2);
	}

	private void OnSoulStonePackClick(UIControllerBase p1)
	{
		if (EventOnSoulStonePackClick != null)
		{
			EventOnSoulStonePackClick(m_soulStonePackViewInfo.m_soulStonePackInsId);
		}
	}

	private void OnInspectSoulStonePack(UIControllerBase p1)
	{
		if (EventOnInspectSoulStonePack != null)
		{
			EventOnInspectSoulStonePack(m_soulStonePackViewInfo.m_soulStonePackInsId);
		}
	}

	private void OnSoulStoneClick(int p1)
	{
		if (EventOnSoulStoneClick != null)
		{
			EventOnSoulStoneClick(m_soulStoneUICtrls[p1]);
		}
	}
}
