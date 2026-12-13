using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalItemUIController : UIControllerBase
{
	public SBSectHuanShouCrystalInstance m_huanShouCryStalInfo;

	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_num;

	[AutoBind("./Level", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level;

	[AutoBind("./Resetting", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resetting;

	[AutoBind("./Num/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Num/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_lvBg;

	[AutoBind("./Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public event Action<HuanShouCrystalItemUIController> EventOnClick;

	public static HuanShouCrystalItemUIController CreateItemIcon(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(HuanShouUtils.HuanShouCryItemPreab), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		HuanShouCrystalItemUIController huanShouCrystalItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalItemUIController>(gameObject);
		huanShouCrystalItemUIController.Init();
		return huanShouCrystalItemUIController;
	}

	public void ShowItem(SBSectHuanShouCrystalInstance _1)
	{
		m_huanShouCryStalInfo = _1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = _1;
	}

	public void RegisterItemLongClickStart(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = _1;
		m_scrollItemCtrl.EnableLongClick();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		SetSelect(_1: false);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_huanShouCryStalInfo._0024fme());
		m_monsterImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_levelText.text = m_huanShouCryStalInfo._0024Gme().ToString();
		m_resetting.SetActiveSafely(m_huanShouCryStalInfo._0024jme());
		int num = m_huanShouCryStalInfo._0024hme() + 1;
		m_numText.text = UIUtility.GetComplexChineseNumber(num);
		m_lvBg.sprite = AssetUtility.GetSprite(HuanShouUtils.GetIconBgStr(num));
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
