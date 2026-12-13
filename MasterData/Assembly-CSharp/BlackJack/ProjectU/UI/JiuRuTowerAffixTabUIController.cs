using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerAffixTabUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public int AffixId { get; set; }

	public event Action<int> EventOnDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void InitItem()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1, JiuruTowerType _1)
	{
		AffixId = _1;
		ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(_1);
		m_nameText.text = ConfigDataUtils._0024kGb(configDataJiuruAffixInfo.NameStrKey);
		string text = ((configDataJiuruAffixInfo.EffectType != JiuruAffixEffectType.JiuruAffixEffectType_Property) ? "Common" : (_1 switch
		{
			JiuruTowerType.JiuruTowerType_Light => "Light", 
			JiuruTowerType.JiuruTowerType_Shadow => "Dark", 
			JiuruTowerType.JiuruTowerType_Fire => "Fire", 
			JiuruTowerType.JiuruTowerType_Electricity => "Ele", 
			JiuruTowerType.JiuruTowerType_Ice => "Ice", 
			_ => "Common", 
		}));
		m_stateCtrl.SetToUIStateExtra(text);
	}

	public void UpdateCompanionItem(int _1)
	{
		AffixId = _1;
		ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(_1);
		m_nameText.text = ConfigDataUtils._0024kGb(configDataJiuruCompanionAffixInfo.NameStrKey);
		string text = null;
		text = configDataJiuruCompanionAffixInfo.EnterType switch
		{
			JiuruCompanionEnterType.JiuruCompanionEnterType_Light => "Light", 
			JiuruCompanionEnterType.JiuruCompanionEnterType_Shadow => "Dark", 
			JiuruCompanionEnterType.JiuruCompanionEnterType_Fire => "Fire", 
			JiuruCompanionEnterType.JiuruCompanionEnterType_Electricity => "Ele", 
			JiuruCompanionEnterType.JiuruCompanionEnterType_Ice => "Ice", 
			JiuruCompanionEnterType.JiuruCompanionEnterType_Dusk => "You", 
			_ => "Common", 
		};
		m_stateCtrl.SetToUIStateExtra(text);
	}

	public void UpdateJiuRuPro(int _1, string _1)
	{
		AffixId = _1;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		m_nameText.SetTextSafely(configDataBattleAssistInfo.AssistName);
		m_stateCtrl.SetToUIStateExtra(_1);
	}

	private void OnButtonClick()
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(AffixId);
		}
	}
}
