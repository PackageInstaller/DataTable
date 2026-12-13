using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBuildingItemUIController : UIControllerBase
{
	public float m_lerptimer;

	public Vector3 m_lastposition;

	public HomeBuilding m_homeBuilding;

	public ConfigDataHomeBuildingInfo m_homeBuildingCfg;

	private HomeBuildingState m_preState = HomeBuildingState.Normal;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_uiStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_uiBtn;

	[AutoBind("./TimeLeftGroup/TimeLeftText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeLeftText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TimeLeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeLeftGroup;

	[AutoBind("./UpdateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_updateGroup;

	[AutoBind("./LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelUpGroup;

	[AutoBind("./BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bubbleGroup;

	[AutoBind("./BubbleGroup/PointBubble/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_newImage;

	public HomeBuildingType BuildingType { get; private set; }

	public BuildingSlotSetting SlotSetting { get; private set; }

	public event Action<HomeBuildingType> EventOnItemClick;

	public void ShowItem(BuildingSlotSetting _1)
	{
		BuildingType = _1.BuildType;
		SlotSetting = _1;
		m_homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(BuildingType);
		if (m_homeBuilding != null)
		{
			m_homeBuildingCfg = m_homeBuilding.GetConfig();
		}
		else
		{
			m_homeBuildingCfg = HomeUtility.GetHomeBuildingCfgByType(_1.BuildType);
		}
		ShowInternal();
	}

	public void Tick(float _1, Camera _1)
	{
		if (m_homeBuilding != null)
		{
			HomeBuildingState state = m_homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime());
			if (state == HomeBuildingState.InLevelUp)
			{
				SetTimeTxt();
			}
			else if (m_preState != state)
			{
				ShowInternal();
			}
		}
		UpdateItemPos(_1, _1);
	}

	public void UpdateItemPos(float _1, Camera _1)
	{
		if (SlotSetting == null || _1 == null)
		{
			return;
		}
		Vector3 vector = SlotSetting.HudRoot().position + new Vector3(0f, 1.2f, 0f);
		if (SlotSetting.BuildType == HomeBuildingType.HomeBuildingType_SecretsDailySweep)
		{
			vector = SlotSetting.HudRoot().position + new Vector3(0f, 1.78f, 0f);
		}
		Vector3 vector2;
		if (_1 != 0f)
		{
			float num = 0.02f;
			float num2 = 0.001f;
			if (m_lerptimer > 0f)
			{
				float sqrMagnitude = (m_lastposition - vector).sqrMagnitude;
				if (sqrMagnitude > num2)
				{
					if (sqrMagnitude > num)
					{
						m_lerptimer = 0.2f;
					}
					vector2 = Vector3.Lerp(m_lastposition, vector, 0.2f);
					m_lerptimer -= _1;
				}
				else
				{
					m_lerptimer = 0f;
					vector2 = vector;
				}
			}
			else
			{
				vector2 = m_lastposition;
				Vector3 vector3 = m_lastposition - vector;
				vector3.x = (vector3.z = 0f);
				if (vector3.sqrMagnitude > num)
				{
					m_lerptimer = 0.2f;
				}
			}
		}
		else
		{
			vector2 = vector;
		}
		m_lastposition = vector2;
		Vector3 position = _1.WorldToViewportPoint(vector2);
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector4 = componentInParent.ViewportToWorldPoint(position);
			if (Vector3.SqrMagnitude(gameObject.transform.position - vector4) > 1E-05f)
			{
				gameObject.transform.position = vector4;
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_uiBtn.onClick.AddListener(OnItemClick);
	}

	private void ShowInternal()
	{
		m_numText.text = string.Empty;
		m_nameText.text = ConfigDataUtils._0024kGb(m_homeBuildingCfg.BuildingNameStrKey);
		m_bubbleGroup.SetActiveSafely(_1: false);
		m_newImage.SetActiveSafely(_1: false);
		bool flag = HomeUtility.IsEntryBuildingType(BuildingType);
		string text = "Normal";
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		if (m_homeBuilding == null)
		{
			m_uiStateCtrl.SetToUIStateExtra(text);
			return;
		}
		ConfigDataHomeBuildingLevelInfo levelConfInfo = m_homeBuilding.GetConfig().GetLevelConfInfo(m_homeBuilding.GetLevel());
		int  = 0;
		if (!flag)
		{
			int level = m_homeBuilding.Level;
			m_numText.text = UIUtility.GetComplexChineseNumber(level);
			HomeBuildingState state = m_homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime());
			switch (state)
			{
			case HomeBuildingState.InLevelUp:
				text = "TimeLeft";
				SetTimeTxt();
				break;
			case HomeBuildingState.LevelUpTimeEnd:
				text = "LevelUp";
				break;
			default:
			{
				text = "Normal";
				if (level != m_homeBuilding.GetMaxLevel() && levelConfInfo != null && GameStaticVar.gamePlayer._0024IVD(m_homeBuilding.GetId(), out var _))
				{
					text = "Update";
				}
				break;
			}
			}
			m_preState = state;
			if (m_homeBuilding.GetLevel() == 0 && levelConfInfo != null && m_homeBuilding.GetState(dateTime) != HomeBuildingState.LevelUpTimeEnd && GameStaticVar.gamePlayer._0024kkD(levelConfInfo.Conditions, out ))
			{
				m_bubbleGroup.SetToUIStateExtra("Point");
				m_imageIcon.sprite = AssetUtility.GetSprite(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault));
				m_numText.text = "";
			}
		}
		m_uiStateCtrl.SetToUIStateExtra(text, false, false);
		ShowOtherView();
	}

	private void ShowOtherView()
	{
		if (m_homeBuilding.BuildingType == HomeBuildingType.HomeBuildingType_Store && m_homeBuilding.GetLevel() > 0 && StoreUITask.HasNewGood(StoreId.StoreId_HomeJournalStore))
		{
			m_newImage.SetActiveSafely(_1: true);
		}
	}

	private void SetTimeTxt()
	{
		if (m_homeBuilding == null)
		{
			m_timeLeftText.text = string.Empty;
			return;
		}
		TimeSpan timeSpan = m_homeBuilding.LevelUpEndTime - GameStaticVar.playerContext.GetCurrServerTime();
		m_timeLeftText.text = UIUtility.TimeSpanToStringDay2(timeSpan);
	}

	private void OnItemClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(BuildingType);
		}
	}
}
