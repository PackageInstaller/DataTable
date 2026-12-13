using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenPvpSelectCardGroupItemInfoUIController : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIconImg;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillFireNumText;

	[AutoBind("./FireImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillFireTag;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardGroupNameText;

	[AutoBind("./NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardGroupNameText2;

	[AutoBind("./QuantityText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardCountText;

	[AutoBind("./QuantityText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardCountText1;

	public void UpdateItemInfo(int _1, string _1, int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		m_image.SetActiveSafely(_1: false);
		m_skillIconImg.SetActiveSafely(_1: false);
		m_skillFireTag.SetActiveSafely(_1: false);
		m_skillFireNumText.SetActiveSafely(_1: false);
		m_cardGroupNameText.text = _1;
		m_cardGroupNameText2.text = _1;
		string format = "{0}/{1}";
		m_cardCountText.text = string.Format(format, _1, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
		m_cardCountText1.text = string.Format(format, _1, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
		SetTextColorState(_1 < ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum, m_cardCountText.gameObject);
		SetTextColorState(_1 < ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum, m_cardCountText1.gameObject);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			m_image.SetActiveSafely(_1: true);
			m_skillIconImg.SetActiveSafely(_1: true);
			m_image.sprite = UIUtility.GetHeadIconWithSkin((configDataSouShenMonsterRefinerInfo.CharacterId != 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			m_skillIconImg.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
			m_skillFireTag.SetActiveSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost > 0);
			m_skillFireNumText.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
			m_skillFireNumText.SetActiveSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost > 0);
		}
	}

	private void SetTextColorState(bool _1, GameObject _1)
	{
		_1.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1 ? "Red" : "Common");
	}
}
