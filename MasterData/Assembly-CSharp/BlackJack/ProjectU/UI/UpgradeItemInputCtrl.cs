using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UpgradeItemInputCtrl : UIControllerBase
{
	private bool bLockCount;

	public int m_remianexp;

	private int m_perexp;

	private int m_maxcount;

	private int m_curCount;

	private BagItem m_curItem;

	private CommonItemIconUIController itemCtrl;

	public Action<BagItem, int> onConfirm;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Detail/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slideCount;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/FullButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnFull;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./Detail/CountValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countTxt;

	[AutoBind("./Detail/UseValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_usecountTxt;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slideCount.onValueChanged.AddListener(OnSlideChange);
		m_btnConfirm.onClick.AddListener(OnConfirm);
		m_btnFull.onClick.AddListener(OnFull);
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemRoot.transform);
		PrefabControllerCreater.CreateAllControllers(p);
		itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p);
		m_btnBack.onClick.AddListener(OnClose);
	}

	public void Show(BagItem p1, int p2, int p3, int p4)
	{
		itemCtrl.SetItemInfo(p1, p2: false);
		itemCtrl.RegisterDefaultItemClick();
		m_panelState.SetToUIStateExtra("Show");
		m_curItem = p1;
		m_countTxt.text = p1.m_count.ToString();
		m_txtName.text = ConfigDataUtils._0024Shb(p1.ItemConfig.ItemNameStrKey);
		m_curCount = p2;
		m_perexp = p3;
		m_maxcount = p4;
		bLockCount = true;
		m_slideCount.value = (float)p2 / (float)p1.m_count;
		bLockCount = false;
		m_valueTxt.text = m_perexp.ToString();
		m_usecountTxt.text = $"{p2}/{p1.m_count}";
	}

	private void OnSlideChange(float p1)
	{
		if (bLockCount)
		{
			return;
		}
		int curCount = m_curCount;
		m_curCount = (int)Math.Ceiling(p1 * (float)m_curItem.m_count);
		if (m_curCount > m_maxcount)
		{
			m_curCount = m_maxcount;
			if (m_curCount != curCount)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulExpFull);
			}
			bLockCount = true;
			m_slideCount.value = (float)m_curCount / (float)m_curItem.m_count;
			bLockCount = false;
		}
		if (m_curCount != curCount)
		{
			m_usecountTxt.text = $"{m_curCount}/{m_curItem.m_count}";
			onConfirm(m_curItem, m_curCount);
		}
	}

	private void OnConfirm()
	{
		m_panelState.SetToUIStateExtra("Close");
		onConfirm(m_curItem, m_curCount);
	}

	private void OnClose()
	{
		m_panelState.SetToUIStateExtra("Close");
	}

	private void OnFull()
	{
		int num = (int)Math.Ceiling((float)m_remianexp / (float)m_perexp);
		if (num == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLimitFull);
			return;
		}
		m_curCount = Math.Min(m_curItem.m_count, m_curCount + num);
		m_usecountTxt.text = $"{m_curCount}/{m_curItem.m_count}";
		bLockCount = true;
		m_slideCount.value = (float)m_curCount / (float)m_curItem.m_count;
		bLockCount = false;
		onConfirm(m_curItem, m_curCount);
	}
}
