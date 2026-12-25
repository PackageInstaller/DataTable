using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ImmediateDetailUIController : UIControllerBase
{
	private StaticActor m_actor;

	private BagItem m_item;

	private ConfigDataShenlinjindanInfo m_configDataSJInfo;

	public List<FuncItemInfo> m_funList = new List<FuncItemInfo>();

	private GameObjectPool<ImmediateDetailFuncItemUIController> m_funPool = new GameObjectPool<ImmediateDetailFuncItemUIController>();

	private GameObjectPool<ImmediateDetailItemUIController> m_pool = new GameObjectPool<ImmediateDetailItemUIController>();

	private List<ItemInfo> m_costItemLst = new List<ItemInfo>();

	private GameObject m_namePrefabObj;

	private Color m_remindTxtColor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DetailGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./DetailGroup/Detail2/LeftInfo/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_leftScrollRect;

	[AutoBind("./DetailGroup/Detail2/LeftInfo/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftcontent;

	[AutoBind("./DetailGroup/Detail2/LeftInfo/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftItem;

	[AutoBind("./DetailGroup/Detail2/RightInfo/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_matContent;

	[AutoBind("./DetailGroup/Detail2/RightInfo/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_matScrollRect;

	[AutoBind("./DetailGroup/Detail2/RightInfo/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_matItem;

	[AutoBind("./DetailGroup/Detail2/BottomGroup/IconConsumerGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_consumeImage;

	[AutoBind("./DetailGroup/Detail2/BottomGroup/IconConsumerGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_consumeNumText;

	[AutoBind("./DetailGroup/Detail2/BottomGroup/PurchaseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_purchaseButton;

	[AutoBind("./DetailGroup/Detail2/BottomGroup/PurchaseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_purchaseText;

	[AutoBind("./DetailGroup/Detail2/BottomGroup/PurchaseButton/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_useText;

	[AutoBind("./DetailGroup/Detail2/TopGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./DetailGroup/Detail2/TopGroup/NameGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameDummy;

	[AutoBind("./DetailGroup/Detail2/TopGroup/LevelGroup/LevelTextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTextNum;

	[AutoBind("./DetailGroup/Detail2/TopGroup/LevelGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./DetailGroup/Detail2/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	[AutoBind("./DetailGroup/Detail2/BottomGroup/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	public UIProcess CreateUIState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(StaticActor p1, BagItem p2)
	{
		m_actor = p1;
		m_item = p2;
		m_configDataSJInfo = ((p2 != null) ? ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p2.m_itemId) : null);
		ShowDetail();
		ShowCost();
		ShowPlayerInfo();
		ShowCostInfo();
	}

	public void CleanCache()
	{
		m_actor = null;
		m_item = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_matItem.gameObject, m_matContent);
		m_funPool.Setup(m_leftItem.gameObject, m_leftcontent);
		m_leftItem.SetActiveSafely(p2: false);
		m_matItem.SetActiveSafely(p2: false);
		m_remindTxtColor = m_remindText.color;
	}

	private void ShowDetail()
	{
		if (m_configDataSJInfo == null)
		{
			Debug.LogError("In ShowDetail, get conf error !");
			return;
		}
		m_funList.Clear();
		ImmediateGradeUtils.GetFunItemInfos(m_actor, m_configDataSJInfo, m_funList);
		m_funPool.Deactive();
		foreach (FuncItemInfo fun in m_funList)
		{
			m_funPool.Allocate(out var _).ShowItem(fun);
		}
	}

	private void ShowCost()
	{
		CalCostMat();
		m_pool.Deactive();
		foreach (ItemInfo item in m_costItemLst)
		{
			m_pool.Allocate(out var _).ShowItem(item);
		}
	}

	private void CalCostMat()
	{
		m_costItemLst.Clear();
		List<ItemInfo> list = new List<ItemInfo>();
		if (m_configDataSJInfo == null)
		{
			Debug.LogError("in CalCostMat, conf is error !!!");
			return;
		}
		ImmediateGradeUtils.CalculateExpMat(m_actor, m_configDataSJInfo.CharLevel, list);
		ImmediateGradeUtils.CalculateWeaponMat(m_actor, m_configDataSJInfo.WeaponEnhanceLevel, list);
		ImmediateGradeUtils.CalculateEquipMat(m_actor, m_configDataSJInfo.EquipEnhanceLevel, CharacterEquipType.CharacterEquipType_Cuirass, list);
		ImmediateGradeUtils.CalculateEquipMat(m_actor, m_configDataSJInfo.EquipEnhanceLevel, CharacterEquipType.CharacterEquipType_Helmet, list);
		ImmediateGradeUtils.CalculateEquipMat(m_actor, m_configDataSJInfo.EquipEnhanceLevel, CharacterEquipType.CharacterEquipType_Hangings, list);
		ImmediateGradeUtils.CalculateEquipMat(m_actor, m_configDataSJInfo.EquipEnhanceLevel, CharacterEquipType.CharacterEquipType_Utensil, list);
		ImmediateGradeUtils.CalculateInnerMat(m_actor, m_configDataSJInfo.InnerPowerMainLevel, list);
		ImmediateGradeUtils.CalculateDestinyMat(m_actor, m_configDataSJInfo, list);
		m_costItemLst = BagItemHelper._0024XmB(list);
	}

	private void ShowPlayerInfo()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_actor._0024IJC());
		m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(m_actor._0024JJC()));
		m_levelTextNum.text = m_actor._0024WgC().ToString();
		ActorSignCareerCtrl.SetInfo(m_actor, m_propertyDummy);
		if (!string.IsNullOrEmpty(configDataCharacterInfo.GetCharacterNameImgPath()))
		{
			if (m_namePrefabObj != null)
			{
				Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_nameDummy.transform, worldPositionStays: false);
			}
		}
	}

	private void ShowCostInfo()
	{
		if (m_item != null)
		{
			m_consumeImage.sprite = AssetUtility.GetSprite(m_item.ItemConfig.ItemIcon);
			m_consumeNumText.text = m_item.m_count.ToString();
			Color color = new Color(224f / 255f, 84f / 255f, 66f / 255f, 1f);
			string text = UIUtility.AddColorTag(1.ToString(), (m_item.m_count > 0) ? Color.white : color);
			m_consumeNumText.text = text;
			m_purchaseText.SetActiveSafely(m_item.m_count == 0);
			m_useText.SetActiveSafely(m_item.m_count > 0);
			m_remindText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip8), m_configDataSJInfo.NeedPlayerLevel);
			m_remindText.color = ((GameStaticVar.gamePlayer._0024wjD() >= m_configDataSJInfo.NeedPlayerLevel) ? m_remindTxtColor : Color.red);
			bool flag = GameStaticVar.gamePlayer._0024cND(m_actor._0024IJC(), m_item.m_itemId, out var _);
			m_purchaseButton.enabled = true;
			CommonUIStateController component = m_purchaseButton.GetComponent<CommonUIStateController>();
			if (m_item.m_count == 0)
			{
				component.SetToUIStateExtra("NormalBuy");
				return;
			}
			m_purchaseButton.enabled = flag;
			component.SetToUIStateExtra(flag ? "NormalRemind" : "GreyRemind");
		}
	}

	public void ResetZero()
	{
		m_leftScrollRect.normalizedPosition = Vector2.one;
		m_matScrollRect.normalizedPosition = Vector2.one;
	}
}
