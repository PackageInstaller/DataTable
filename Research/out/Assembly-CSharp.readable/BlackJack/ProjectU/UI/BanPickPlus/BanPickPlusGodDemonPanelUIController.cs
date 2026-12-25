using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class BanPickPlusGodDemonPanelUIController : UIControllerBase
{
	public Action ActionOnFoldBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./HunLianGroup/Self", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selfLinkState;

	[AutoBind("./HunLianGroup/Self/PropertyIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selfGodPropertyState;

	[AutoBind("./HunLianGroup/Self/PropertyIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selfGodPropertyIcon;

	[AutoBind("./HunLianGroup/Self/PropertyIcon2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selfDemonPropertyState;

	[AutoBind("./HunLianGroup/Self/PropertyIcon2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selfDemonPropertyIcon;

	[AutoBind("./HunLianGroup/CloseArrow", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_foldBtn;

	[AutoBind("./HunLianGroup/Enemy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enemyLinkState;

	[AutoBind("./HunLianGroup/Enemy/PropertyIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enemyGodPropertyState;

	[AutoBind("./HunLianGroup/Enemy/PropertyIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_enemyGodPropertyIcon;

	[AutoBind("./HunLianGroup/Enemy/PropertyIcon2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enemyDemonPropertyState;

	[AutoBind("./HunLianGroup/Enemy/PropertyIcon2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_enemyDemonPropertyIcon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_foldBtn.AddClickListener(OnFoldBtnClick);
	}

	public void FillInfo(UTuple<ActorSign, ActorSign> p1, UTuple<ActorSign, ActorSign> p2)
	{
		if (p1 == null)
		{
			m_selfLinkState.SetToUIStateExtra("None");
		}
		else
		{
			if (p1.Item1 == ActorSign.ActorSign_Unknow)
			{
				m_selfGodPropertyState.SetToUIStateExtra("Empty");
			}
			else
			{
				m_selfGodPropertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p1.Item1));
				m_selfGodPropertyState.SetToUIStateExtra("Normal");
			}
			if (p1.Item2 == ActorSign.ActorSign_Unknow)
			{
				m_selfDemonPropertyState.SetToUIStateExtra("Empty");
			}
			else
			{
				m_selfDemonPropertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p1.Item2));
				m_selfDemonPropertyState.SetToUIStateExtra("Normal");
			}
			m_selfLinkState.SetToUIStateExtra("Normal");
		}
		if (p2 == null)
		{
			m_enemyLinkState.SetToUIStateExtra("None");
			return;
		}
		if (p2.Item1 == ActorSign.ActorSign_Unknow)
		{
			m_enemyGodPropertyState.SetToUIStateExtra("Empty");
		}
		else
		{
			m_enemyGodPropertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p2.Item1));
			m_enemyGodPropertyState.SetToUIStateExtra("Normal");
		}
		if (p2.Item2 == ActorSign.ActorSign_Unknow)
		{
			m_enemyDemonPropertyState.SetToUIStateExtra("Empty");
		}
		else
		{
			m_enemyDemonPropertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p2.Item2));
			m_enemyDemonPropertyState.SetToUIStateExtra("Normal");
		}
		m_enemyLinkState.SetToUIStateExtra("Normal");
	}

	private void OnFoldBtnClick()
	{
		m_mainState.SetToUIStateExtra("Close");
		if (ActionOnFoldBtnClick != null)
		{
			ActionOnFoldBtnClick();
		}
	}
}
