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

	public void UpdateChar(int p1, int p2)
	{
		m_entryId = p1;
		bool flag = p2 == CharId;
		CharId = p2;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		ConfigDataCharacterInfo configDataCharacterInfo = ((p2 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2));
		CommonUIStateController mainStateController = m_mainStateController;
		string p3;
		if (p2 != 0)
		{
			p3 = ((staticActor != null) ? "Normal" : "Lock");
		}
		else
		{
			p3 = "Unknow";
		}
		mainStateController.SetToUIStateExtra(p3);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		UpdateNew();
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
		m_propertyImage.sprite = AssetUtility.GetAsset<Sprite>((configDataActorSignInfo != null) ? configDataActorSignInfo.RectIconPath : "");
		m_jobImage.sprite = AssetUtility.GetAsset<Sprite>((configDataCareerInfo != null) ? configDataCareerInfo.RectIconPath : "");
		m_currencyBtn.SetActiveSafely(p2: true);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataGDTribulationEntryInfo.ESType);
		bool p4 = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorKongFuModuleInfo(configDataEquipSeparatorTypeInfo.CharKongFu)?.CharacterIds.Contains(p2) ?? false;
		m_chuangongTrans.SetActiveSafely(p4);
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
		m_txtName.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		m_currencyTxt.SetTextSafely(GDTribulationSpUtil.GetSPCharacterCostPoint(p1, p2).ToString());
	}

	public void UpdateNew()
	{
		bool p = GDTribulationSpUtil.GetNewCharacterIds(m_entryId).Contains(CharId);
		m_newTrans.SetActiveSafely(p);
	}

	public void DestroyPainting()
	{
		Object.Destroy(m_lastPaintingObj);
	}
}
