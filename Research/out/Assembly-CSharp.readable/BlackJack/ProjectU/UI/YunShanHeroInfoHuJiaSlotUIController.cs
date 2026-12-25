using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanHeroInfoHuJiaSlotUIController : UIControllerBase
{
	private ushort m_itemIndex;

	private int m_entryId;

	private YunShanHeroInfoUIController.HuJiaUIData m_data;

	public YunShanHeroInfoHuJiaItemUIController m_huJiaCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huJiaObj;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_huJiaNameTxt;

	[AutoBind("./TitleGroup/UnselectedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_huJiaNameTxtEmpty;

	[AutoBind("./TitleGroup/DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deleteBtn;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_huJiaDescScrollRect;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_huJiaDescTxt;

	[AutoBind("./ScrollView/Viewport/Content/UnselectedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_huJiaDescTxtEmpty;

	[AutoBind("./RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public ushort itemIndex
	{
		get
		{
			return m_itemIndex;
		}
		set
		{
			m_itemIndex = value;
		}
	}

	public YunShanHeroInfoUIController.HuJiaUIData Data => m_data;

	public event Action<YunShanHeroInfoHuJiaSlotUIController> EventOnItemClick;

	public event Action<YunShanHeroInfoHuJiaSlotUIController> EventOnUnequipBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_deleteBtn", OnUnequipBtnClick);
		m_huJiaCtrl = GameObjectUtility.AddControllerToGameObject<YunShanHeroInfoHuJiaItemUIController>(m_huJiaObj);
		m_huJiaCtrl.EventOnItemClick += OnItemClick;
	}

	public override void Clear()
	{
		base.Clear();
		m_data = null;
		EventOnItemClick = null;
		EventOnUnequipBtnClick = null;
		if ((bool)m_huJiaCtrl)
		{
			m_huJiaCtrl.Clear();
		}
	}

	public void RefreshView(ushort p1, int p2, YunShanHeroInfoUIController.HuJiaUIData p3)
	{
		m_itemIndex = p1;
		m_entryId = p2;
		m_data = p3;
		if (p3 == null || p3.guardInfo == null)
		{
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
			m_deleteBtn.SetActiveSafely(p2: false);
			if ((bool)m_huJiaCtrl)
			{
				m_huJiaCtrl.SetEmpty();
			}
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_deleteBtn.SetActiveSafely(p2: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3.huJiaId);
			ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(p3.huJiaId);
			m_huJiaNameTxt.text = ((configDataItemInfo != null) ? configDataItemInfo.ItemName : "");
			m_huJiaDescTxt.text = ((configDataYunShanGuardInfo != null) ? configDataYunShanGuardInfo.BuffDesc : "");
			m_huJiaDescScrollRect.verticalNormalizedPosition = 1f;
			if ((bool)m_huJiaCtrl)
			{
				m_huJiaCtrl.RefreshView(p3.guardInfo.ItemId, p3.guardInfo.CharId, p3.guardInfo.InstanceId);
			}
		}
		m_redPointObj.SetActiveSafely((p3 == null || p3.guardInfo == null) && YunShanUIUtility.HasFreeEscort(p2));
	}

	public void SetSelect(bool p1)
	{
		if ((bool)m_huJiaCtrl)
		{
			m_huJiaCtrl.SetSelect(p1);
		}
	}

	private void OnItemClick(YunShanHeroInfoHuJiaItemUIController p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnUnequipBtnClick(UIControllerBase p1)
	{
		if (EventOnUnequipBtnClick != null)
		{
			EventOnUnequipBtnClick(this);
		}
	}
}
