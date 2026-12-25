using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorUIController : UIControllerBase
{
	private BattleActorInfo m_actorInfo;

	private readonly List<Buf> m_buffs = new List<Buf>();

	private readonly List<BattleBuffItemUIController> m_bufItems = new List<BattleBuffItemUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BasicInfo", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_actorHeadButton;

	[AutoBind("./BasicInfo/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_headGroupState;

	[AutoBind("./BasicInfo/HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headIcon;

	[AutoBind("./BasicInfo/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodBar;

	[AutoBind("./BasicInfo/BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodText;

	[AutoBind("./BasicInfo/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBar;

	[AutoBind("./BasicInfo/ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldTextValue;

	[AutoBind("./BasicInfo/ShieldBar/Shield_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./BasicInfo/ShieldBar/Shield_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./BasicInfo/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./BasicInfo/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./BasicInfo/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./BasicInfo/GMButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_gmButton;

	[AutoBind("./BasicInfo/BeastPoint", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_beastActionPointBar;

	[AutoBind("./BasicInfo/BeastPoint/PointText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_beastActionPointText;

	[AutoBind("./BasicInfo/BuffIconGroup/BuffDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_buffDetailButton;

	[AutoBind("./BasicInfo/BuffIconGroup/BuffContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent;

	[AutoBind("./BasicInfo/BuffIconGroup/BuffContent/BuffIcon", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_buffPrefab;

	[AutoBind("./BasicInfo/RiderBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_shiBar;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetCommonUIState(m_mainUIState, p2: false, p3: true, p4: false);
		m_buffDetailButton.onClick.AddListener(OnBufDetailClick);
	}

	public void HideActorBaseUI()
	{
		SetCommonUIState(m_mainUIState, p2: false, p3: false, p4: false);
	}

	public void UpdateAndShowActorBaseUI(BattleActorInfo p1)
	{
		if (BattleStaticVar.mainBattle._0024OWA() <= 0)
		{
			m_actorInfo = p1;
			if (m_actorInfo == null)
			{
				SetCommonUIState(m_mainUIState, p2: false, p3: false, p4: false);
				return;
			}
			SetCommonUIState(m_mainUIState, p2: true, p3: false, p4: false);
			UpdateInfo(m_actorInfo);
			UpdateBufView();
		}
	}

	private void SetCommonUIState(CommonUIStateController p1, bool p2, bool p3, bool p4)
	{
		if (!((BattleStaticVar.mainBattle._0024OWA() > 0) & p2))
		{
			m_actorHeadButton.interactable = p2;
			p1.SetToUIStateExtra(p2 ? "Show" : "Close", p3, p4, (bool flag) =>
			{
				p1.SetActiveSafely(p2);
			});
		}
	}

	private void UpdateInfo(BattleActorInfo p1)
	{
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(p1.CharacterShowInfo.Head) as Sprite;
		m_name.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		string p2;
		if (CharacterUtil.IsURLCollectionChr(p1.CharacterId))
		{
			p2 = "DianCang";
		}
		else if (TeamUtility.IsHostTeamActorId(p1.ActorId))
		{
			p2 = "We";
		}
		else
		{
			p2 = (TeamUtility.IsFriendTeamActorId(p1.ActorId) ? "Friend" : "Enemy");
		}
		m_headGroupState.SetToUIStateExtra(p2);
		m_bloodBar.value = (float)p1.Hp * 1f / (float)p1.MaxHp;
		m_bloodText.text = $"{p1.Hp}/{p1.MaxHp}";
		m_shieldBar.SetActiveSafely(p1._0024zTb());
		m_shieldBar.value = ((p1.MaxShield == 0) ? 0f : ((float)p1.Shield * 1f / (float)p1.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, p1.Shield, p1.ShieldLifeTime);
		m_shieldTextValue.text = $"{p1.Shield}/{p1.MaxShield}";
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		if (m_shiBar != null)
		{
			m_shiBar.SetActiveSafely(p1.CareerType == CareerType.CareerType_Rider);
			if (m_shiBar.gameObject.activeSelf)
			{
				m_shiBar.value = (float)p1.RiderShi * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(p1.CharacterId);
			}
		}
		if (!p1._0024hub())
		{
			m_beastActionPointBar.SetActiveSafely(p2: false);
			return;
		}
		m_beastActionPointBar.SetActiveSafely(p2: true);
		m_beastActionPointBar.value = (float)p1._0024GUb() * 1f / (float)p1._0024hUb();
		m_beastActionPointText.text = $"{p1._0024GUb()}/{p1._0024hUb()}";
	}

	private void OnBufDetailClick()
	{
		if (m_buffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_buffs, p2: false);
		}
	}

	private void UpdateBufView()
	{
		m_buffs.Clear();
		foreach (BattleBuffItemUIController bufItem in m_bufItems)
		{
			bufItem.SetActiveSafely(p2: false);
		}
		if (m_actorInfo.Bufs == null || m_actorInfo.Bufs.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (Buf buf in m_actorInfo.Bufs)
		{
			if (buf == null)
			{
				continue;
			}
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
			if (configDataActorBufInfo != null && configDataActorBufInfo.Visible == BuffShowType.BuffShowType_Normal)
			{
				if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special)
				{
					m_buffs.Insert(num++, buf);
				}
				else
				{
					m_buffs.Insert(BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime) ? m_buffs.Count : num, buf);
				}
			}
		}
		for (int i = 0; i < m_buffs.Count && i < 10; i++)
		{
			BattleBuffItemUIController battleBuffItemUIController;
			if (i >= m_bufItems.Count)
			{
				battleBuffItemUIController = GameObjectUtility.AddControllerToGameObject<BattleBuffItemUIController>(GameObjectInstanteUtil.Instantiate(m_buffPrefab, m_buffContent));
				m_bufItems.Add(battleBuffItemUIController);
			}
			else
			{
				battleBuffItemUIController = m_bufItems.get_Item(i);
			}
			battleBuffItemUIController.SetInfo(m_buffs.get_Item(i));
			battleBuffItemUIController.SetActiveSafely(p2: true);
		}
	}
}
