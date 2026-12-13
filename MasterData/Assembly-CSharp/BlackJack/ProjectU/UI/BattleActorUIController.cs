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
		SetCommonUIState(m_mainUIState, false, true, false);
		m_buffDetailButton.onClick.AddListener(OnBufDetailClick);
	}

	public void HideActorBaseUI()
	{
		SetCommonUIState(m_mainUIState, false, false, false);
	}

	public void UpdateAndShowActorBaseUI(BattleActorInfo _1)
	{
		if (BattleStaticVar.mainBattle._0024twA() <= 0)
		{
			m_actorInfo = _1;
			if (m_actorInfo == null)
			{
				SetCommonUIState(m_mainUIState, false, false, false);
				return;
			}
			SetCommonUIState(m_mainUIState, true, false, false);
			UpdateInfo(m_actorInfo);
			UpdateBufView();
		}
	}

	private void SetCommonUIState(CommonUIStateController _1, bool _1, bool _1, bool _1)
	{
		if (!((BattleStaticVar.mainBattle._0024twA() > 0) & _1))
		{
			m_actorHeadButton.interactable = _1;
			_1.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1, delegate
			{
				_1.SetActiveSafely(_1);
			});
		}
	}

	private void UpdateInfo(BattleActorInfo _1)
	{
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(_1.CharacterShowInfo.Head) as Sprite;
		m_name.text = _1.Name;
		m_levelText.text = _1.Level.ToString();
		string text;
		if (CharacterUtil.IsURLCollectionChr(_1.CharacterId))
		{
			text = "DianCang";
		}
		else if (TeamUtility.IsHostTeamActorId(_1.ActorId))
		{
			text = "We";
		}
		else
		{
			text = (TeamUtility.IsFriendTeamActorId(_1.ActorId) ? "Friend" : "Enemy");
		}
		m_headGroupState.SetToUIStateExtra(text);
		m_bloodBar.value = (float)_1.Hp * 1f / (float)_1.MaxHp;
		m_bloodText.text = $"{_1.Hp}/{_1.MaxHp}";
		m_shieldBar.SetActiveSafely(_1._0024ntb());
		m_shieldBar.value = ((_1.MaxShield == 0) ? 0f : ((float)_1.Shield * 1f / (float)_1.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, _1.Shield, _1.ShieldLifeTime);
		m_shieldTextValue.text = $"{_1.Shield}/{_1.MaxShield}";
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		if (m_shiBar != null)
		{
			m_shiBar.SetActiveSafely(_1.CareerType == CareerType.CareerType_Rider);
			if (m_shiBar.gameObject.activeSelf)
			{
				m_shiBar.value = (float)_1.RiderShi * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(_1.CharacterId);
			}
		}
		if (!_1._0024vtb())
		{
			m_beastActionPointBar.SetActiveSafely(_1: false);
			return;
		}
		m_beastActionPointBar.SetActiveSafely(_1: true);
		m_beastActionPointBar.value = (float)_1._0024UTb() * 1f / (float)_1._0024vTb();
		m_beastActionPointText.text = $"{_1._0024UTb()}/{_1._0024vTb()}";
	}

	private void OnBufDetailClick()
	{
		if (m_buffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_buffs, _1: false);
		}
	}

	private void UpdateBufView()
	{
		m_buffs.Clear();
		foreach (BattleBuffItemUIController bufItem in m_bufItems)
		{
			bufItem.SetActiveSafely(_1: false);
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
			battleBuffItemUIController.SetActiveSafely(_1: true);
		}
	}
}
