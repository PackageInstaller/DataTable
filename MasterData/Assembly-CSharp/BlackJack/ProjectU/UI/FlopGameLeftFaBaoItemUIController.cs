using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameLeftFaBaoItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public int m_costVal;

	public ConfigDataTearlessGateFaBaoFacultyInfo m_faBaoConf;

	public ConfigDataTearlessGateItemInfo m_gateItemInfo;

	public ConfigDataTearlessGateDamageInfo m_gateDamageInfo;

	public ConfigDataItemInfo m_itemConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelCtrl;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillCtrl;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cancelText;

	[AutoBind("./ImageFire", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_imageFire;

	[AutoBind("./ImageFire/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fireTextNum;

	[AutoBind("./Lock", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lock;

	[AutoBind("./ImageFire/FireBeatState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fireBeatState;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public bool IsBan { get; private set; }

	public event Action<FlopGameLeftFaBaoItemUIController> EventOnClick;

	public static FlopGameLeftFaBaoItemUIController CreateItemIcon(Transform _1, GameObject _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1, _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameLeftFaBaoItemUIController>(gameObject);
		flopGameLeftFaBaoItemUIController.Init();
		return flopGameLeftFaBaoItemUIController;
	}

	public void Show(int _1, bool _1 = false)
	{
		m_faBaoConf = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(_1);
		IsBan = GameStaticVar.gamePlayer._0024vyd();
		ShowFrame(_1: false);
		if (m_faBaoConf == null)
		{
			m_selectedImage.SetActiveSafely(_1: false);
			m_skillImage.SetActiveSafely(_1: false);
			m_textNum.SetActiveSafely(_1: false);
			m_imageFire.SetActiveSafely(_1: false);
			m_panelCtrl.SetToUIStateExtra("None2.0", true);
			m_costVal = 0;
			m_gateItemInfo = null;
			m_itemConf = null;
			return;
		}
		m_panelCtrl.SetToUIStateExtra("Normal2.0", true);
		int num = GameStaticVar.gamePlayer._0024SWD(m_faBaoConf.ID);
		m_gateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num);
		m_itemConf = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		if (m_itemConf == null)
		{
			Debug.LogError("in FlopGameLeftFaBaoItemUIController, get conf error !");
			return;
		}
		m_skillImage.sprite = AssetUtility.GetSprite(m_itemConf.ItemIcon);
		m_skillCtrl.SetToUIStateExtra("MagicItem");
		m_textNum.SetActiveSafely(_1: false);
		m_imageFire.SetActiveSafely(_1: true);
		int num2 = GameStaticVar.gamePlayer._0024uyd(_1);
		m_fireTextNum.text = num2.ToString();
		if (num2 == m_faBaoConf.EnergyCost)
		{
			m_imageFire.SetToUIStateExtra("White");
		}
		else if (num2 < m_faBaoConf.EnergyCost)
		{
			m_imageFire.SetToUIStateExtra("Green");
		}
		else
		{
			m_imageFire.SetToUIStateExtra("Red");
		}
		m_lock.SetActiveSafely(IsBan);
		if (IsBan)
		{
			m_lock.SetToUIStateExtra("LockStay");
		}
		int num3 = m_gateItemInfo.Effects.get_Item(0);
		ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num3);
		m_gateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
		if (m_costVal > 0 && m_costVal != num2)
		{
			m_fireBeatState.SetToUIStateExtra("Show");
		}
		m_costVal = num2;
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
			m_scrollItemCtrl.Init(this);
			m_scrollItemCtrl.EnableLongClick();
		}
	}

	public void ShowFrame(bool _1)
	{
		m_cancelText.SetActiveSafely(_1);
		m_selectedImage.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_costVal = 0;
	}

	public void RegisterItemLongClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongClick = _1;
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemLongStartEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongStartClick = _1;
	}

	public void RegisterItemLongEndEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemLongEndClick = _1;
	}
}
