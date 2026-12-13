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

	public void RefreshView(ushort _1, int _1, YunShanHeroInfoUIController.HuJiaUIData _1)
	{
		m_itemIndex = _1;
		m_entryId = _1;
		m_data = _1;
		if (_1 == null || _1.guardInfo == null)
		{
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
			m_deleteBtn.SetActiveSafely(_1: false);
			if ((bool)m_huJiaCtrl)
			{
				m_huJiaCtrl.SetEmpty();
			}
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
			m_deleteBtn.SetActiveSafely(_1: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.huJiaId);
			ConfigDataYunShanGuardInfo configDataYunShanGuardInfo = ConfigDataLoader.Instance.GetConfigDataYunShanGuardInfo(_1.huJiaId);
			m_huJiaNameTxt.text = ((configDataItemInfo != null) ? configDataItemInfo.ItemName : "");
			m_huJiaDescTxt.text = ((configDataYunShanGuardInfo != null) ? configDataYunShanGuardInfo.BuffDesc : "");
			m_huJiaDescScrollRect.verticalNormalizedPosition = 1f;
			if ((bool)m_huJiaCtrl)
			{
				m_huJiaCtrl.RefreshView(_1.guardInfo.ItemId, _1.guardInfo.CharId, _1.guardInfo.InstanceId);
			}
		}
		m_redPointObj.SetActiveSafely((_1 == null || _1.guardInfo == null) && YunShanUIUtility.HasFreeEscort(_1));
	}

	public void SetSelect(bool _1)
	{
		if ((bool)m_huJiaCtrl)
		{
			m_huJiaCtrl.SetSelect(_1);
		}
	}

	private void OnItemClick(YunShanHeroInfoHuJiaItemUIController _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnUnequipBtnClick(UIControllerBase _1)
	{
		if (EventOnUnequipBtnClick != null)
		{
			EventOnUnequipBtnClick(this);
		}
	}
}
