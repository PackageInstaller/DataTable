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

	public void UpdateItemInfo(int p1, string p2, int p3)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		m_image.SetActiveSafely(p2: false);
		m_skillIconImg.SetActiveSafely(p2: false);
		m_skillFireTag.SetActiveSafely(p2: false);
		m_skillFireNumText.SetActiveSafely(p2: false);
		m_cardGroupNameText.text = p2;
		m_cardGroupNameText2.text = p2;
		string format = "{0}/{1}";
		m_cardCountText.text = string.Format(format, p3, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
		m_cardCountText1.text = string.Format(format, p3, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
		SetTextColorState(p3 < ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum, m_cardCountText.gameObject);
		SetTextColorState(p3 < ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum, m_cardCountText1.gameObject);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			m_image.SetActiveSafely(p2: true);
			m_skillIconImg.SetActiveSafely(p2: true);
			m_image.sprite = UIUtility.GetHeadIconWithSkin((configDataSouShenMonsterRefinerInfo.CharacterId != 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			m_skillIconImg.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
			m_skillFireTag.SetActiveSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost > 0);
			m_skillFireNumText.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
			m_skillFireNumText.SetActiveSafely(configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost > 0);
		}
	}

	private void SetTextColorState(bool p1, GameObject p2)
	{
		p2.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Red" : "Common");
	}
}
