using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouSignGroupUIController : UIControllerBase
{
	[AutoBind("./Fire", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fireRoot;

	[AutoBind("./Fire/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fireImg;

	[AutoBind("./Fire/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fireValueTxt;

	[AutoBind("./Electric", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_electricRoot;

	[AutoBind("./Electric/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_electricImg;

	[AutoBind("./Electric/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_electricValueTxt;

	[AutoBind("./Ice", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iceRoot;

	[AutoBind("./Ice/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iceImg;

	[AutoBind("./Ice/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iceValueTxt;

	[AutoBind("./Light", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lightRoot;

	[AutoBind("./Light/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lightImg;

	[AutoBind("./Light/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lightValueTxt;

	[AutoBind("./Dark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shadowRoot;

	[AutoBind("./Dark/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_shadowImg;

	[AutoBind("./Dark/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shadowValueTxt;

	[AutoBind("./Shadow", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_darkRoot;

	[AutoBind("./Shadow/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_darkImg;

	[AutoBind("./Shadow/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_darkValueTxt;

	public static HuanShouSignGroupUIController Create(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<HuanShouSignGroupUIController>(p1);
	}

	public void Refresh(long p1)
	{
		Refresh(GameStaticVar.gamePlayer._0024yee(p1));
	}

	public void Refresh(ISBSectHuanShouCrystalInstance p1)
	{
		if (p1 != null)
		{
			m_fireValueTxt.text = p1._0024DNe(ActorSign.ActorSign_Fire).ToString();
			m_electricValueTxt.text = p1._0024DNe(ActorSign.ActorSign_Electricity).ToString();
			m_iceValueTxt.text = p1._0024DNe(ActorSign.ActorSign_Ice).ToString();
			m_lightValueTxt.text = p1._0024DNe(ActorSign.ActorSign_Light).ToString();
			m_shadowValueTxt.text = p1._0024DNe(ActorSign.ActorSign_Shadow).ToString();
			m_darkValueTxt.text = p1._0024DNe(ActorSign.ActorSign_Dusk).ToString();
		}
		else
		{
			m_fireValueTxt.text = "0";
			m_electricValueTxt.text = "0";
			m_iceValueTxt.text = "0";
			m_lightValueTxt.text = "0";
			m_shadowValueTxt.text = "0";
			m_darkValueTxt.text = "0";
		}
	}

	public void Refresh(ActorSign p1, int p2)
	{
		switch (p1)
		{
		case ActorSign.ActorSign_Fire:
			m_fireValueTxt.text = p2.ToString();
			break;
		case ActorSign.ActorSign_Electricity:
			m_electricValueTxt.text = p2.ToString();
			break;
		case ActorSign.ActorSign_Ice:
			m_iceValueTxt.text = p2.ToString();
			break;
		case ActorSign.ActorSign_Light:
			m_lightValueTxt.text = p2.ToString();
			break;
		case ActorSign.ActorSign_Shadow:
			m_shadowValueTxt.text = p2.ToString();
			break;
		case ActorSign.ActorSign_Dusk:
			m_darkValueTxt.text = p2.ToString();
			break;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ColorWeaknessComp component = m_fireImg.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
		component = m_electricImg.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
		component = m_iceImg.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
		component = m_lightImg.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
		component = m_shadowImg.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
		component = m_darkImg.GetComponent<ColorWeaknessComp>();
		if (component != null)
		{
			component.ChangeSprite();
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}
