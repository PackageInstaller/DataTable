using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSpListItemUIController : UIControllerBase
{
	private int m_entryId;

	private GameObject m_lastPaintingObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./New", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_newTrans;

	[AutoBind("./TagImage", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chuangongTrans;

	[AutoBind("./Currency", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_currencyBtn;

	[AutoBind("./Currency/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./Currency/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyTxt;

	[AutoBind("./DetailGroup/PatternMask/CharDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	[AutoBind("./DetailGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./PropertyGroup/JobIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobImage;

	[AutoBind("./PropertyGroup/PropertyIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	public int CharId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateChar(int _1, int _1)
	{
		m_entryId = _1;
		bool flag = _1 == CharId;
		CharId = _1;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		ConfigDataCharacterInfo configDataCharacterInfo = ((_1 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1));
		CommonUIStateController mainStateController = m_mainStateController;
		string text;
		if (_1 != 0)
		{
			text = ((staticActor != null) ? "Normal" : "Lock");
		}
		else
		{
			text = "Unknow";
		}
		mainStateController.SetToUIStateExtra(text);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		UpdateNew();
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
		m_propertyImage.sprite = AssetUtility.GetAsset<Sprite>((configDataActorSignInfo != null) ? configDataActorSignInfo.RectIconPath : "");
		m_jobImage.sprite = AssetUtility.GetAsset<Sprite>((configDataCareerInfo != null) ? configDataCareerInfo.RectIconPath : "");
		m_currencyBtn.SetActiveSafely(_1: true);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataGDTribulationEntryInfo.ESType);
		bool flag2 = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorKongFuModuleInfo(configDataEquipSeparatorTypeInfo.CharKongFu)?.CharacterIds.Contains(_1) ?? false;
		m_chuangongTrans.SetActiveSafely(flag2);
		int characterShowId = configDataCharacterInfo.CharacterShowId;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(characterShowId);
		if (null == m_lastPaintingObj || !flag)
		{
			DestroyPainting();
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterShowInfo.HeroPainting);
			if (asset != null)
			{
				m_lastPaintingObj = GameObjectInstanteUtil.Instantiate(asset);
				m_lastPaintingObj.transform.SetParent(m_heroRoot.transform, worldPositionStays: false);
			}
		}
		m_txtName.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
		m_currencyTxt.SetTextSafely(GDTribulationSpUtil.GetSPCharacterCostPoint(_1, _1).ToString());
	}

	public void UpdateNew()
	{
		bool flag = GDTribulationSpUtil.GetNewCharacterIds(m_entryId).Contains(CharId);
		m_newTrans.SetActiveSafely(flag);
	}

	public void DestroyPainting()
	{
		Object.Destroy(m_lastPaintingObj);
	}
}
