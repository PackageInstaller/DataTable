using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMoneyPanelInfo : UIBaseWindow
{
	protected class UIB_UIMoneyPanelInfo
	{
		public ExText text_Name { get; protected set; }

		public ExText text_Des { get; protected set; }

		public GameObject time { get; protected set; }

		public GameObject time_Panel { get; protected set; }

		public GameObject time_MaxPanel { get; protected set; }

		public ExText text_Time { get; protected set; }

		public ExText text_TimeMax { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public RectTransform panel_Info { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Name", out var value);
			text_Name = value;
			__binding.TryGetVariableValue<ExText>("text_Des", out var value2);
			text_Des = value2;
			__binding.TryGetVariableValue<GameObject>("time", out var value3);
			time = value3;
			__binding.TryGetVariableValue<GameObject>("time_Panel", out var value4);
			time_Panel = value4;
			__binding.TryGetVariableValue<GameObject>("time_MaxPanel", out var value5);
			time_MaxPanel = value5;
			__binding.TryGetVariableValue<ExText>("text_Time", out var value6);
			text_Time = value6;
			__binding.TryGetVariableValue<ExText>("text_TimeMax", out var value7);
			text_TimeMax = value7;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value8);
			button_Close = value8;
			__binding.TryGetVariableValue<RectTransform>("panel_Info", out var value9);
			panel_Info = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMoneyPanelInfo",
		layer = EUILayer.Pop
	};

	public override IUICreateConfig createConfig => _createConfig;

	private UD_MoneyPanelInfo ud_MoneyPanelInfo => _data as UD_MoneyPanelInfo;

	private float _lastUpdateTime { get; set; }

	private bool _isUpdate { get; set; }

	private int _deMaxFullCd { get; set; }

	protected UIB_UIMoneyPanelInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMoneyPanelInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshUI();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_isUpdate && !(Time.time - _lastUpdateTime < 1f))
		{
			_lastUpdateTime = Time.time;
			RefreshEnergyCD();
		}
	}

	protected override void OnDispose()
	{
	}

	private void OnBtnClose()
	{
		Close();
	}

	private void RefreshUI()
	{
		int cid = ud_MoneyPanelInfo.cid;
		CfgItem cfgItem = TableCenter.item.Get(cid);
		ui.text_Name.text = cfgItem.Name;
		ui.text_Des.text = cfgItem.Describe;
		bool flag = cid == 4;
		ui.time.SetActive(flag);
		_isUpdate = flag;
		if (flag)
		{
			RefreshEnergyCD();
		}
		RefreshPanelPosition();
	}

	private void RefreshEnergyCD()
	{
		int num = 0;
		if (Singleton<ItemModule>.Instance.TryGetItem(4L, out var item))
		{
			num = item.num;
		}
		CfgPlayerLevel cfgPlayerLevel = TableCenter.playerLevel.Get(GameDataCenter.PlayerData.level);
		if (num >= cfgPlayerLevel.EnergyMax)
		{
			ui.text_Time.text = APIUIMoneyPanelInfo.GetEnergyFullString();
			ui.text_TimeMax.text = APIUIMoneyPanelInfo.GetEnergyFullString();
			ui.time.SetActive(value: false);
			return;
		}
		ui.time.SetActive(value: true);
		long serverTimeMillis = Singleton<GameServerModule>.Instance.ServerTimeMillis;
		DateTime dateTime = Singleton<GameServerModule>.Instance.GetDateTime(serverTimeMillis);
		long timeMillis = GameDataCenter.PlayerData.nextRecoveryEnergyTime.SecToMilliTimestamp();
		TimeSpan timeSpan = Singleton<GameServerModule>.Instance.GetDateTime(timeMillis) - dateTime;
		if (timeSpan.TotalSeconds > 0.0)
		{
			ui.text_Time.text = timeSpan.ToString("hh\\:mm\\:ss");
		}
		int deFullEnergyCd = GetDeFullEnergyCd();
		long timeMillis2 = (GameDataCenter.PlayerData.nextRecoveryEnergyTime + deFullEnergyCd).SecToMilliTimestamp();
		TimeSpan timeSpan2 = Singleton<GameServerModule>.Instance.GetDateTime(timeMillis2) - dateTime;
		if (timeSpan2.TotalSeconds > 0.0)
		{
			ui.text_TimeMax.text = timeSpan2.ToString("hh\\:mm\\:ss");
		}
	}

	private void RefreshPanelPosition()
	{
		RectTransform targetAlignedTransform = ud_MoneyPanelInfo.targetAlignedTransform;
		Vector3 screenPosition = RectTransformUtility.WorldToScreenPoint(null, targetAlignedTransform.position);
		Vector2 localPosition = ConvertScreenPointToLocalPosition(screenPosition, transform);
		localPosition = AdjustLocalPosition(localPosition, targetAlignedTransform);
		localPosition = EnsurePanelWithinParent(localPosition, targetAlignedTransform);
		ui.panel_Info.localPosition = localPosition;
	}

	private Vector2 EnsurePanelWithinParent(Vector2 localPosition, RectTransform targetTransform)
	{
		Rect rect = ui.panel_Info.rect;
		Rect rect2 = transform.rect;
		if (rect.height == 0f)
		{
			rect.height = 264f;
		}
		float max = rect2.width / 2f - rect.width;
		float min = (0f - rect2.width) / 2f;
		float height = rect2.height;
		float num = (0f - rect2.height) / 2f + rect.height;
		localPosition.x = Mathf.Clamp(localPosition.x, min, max);
		if (localPosition.y > height)
		{
			localPosition.y = height;
		}
		if (localPosition.y < num)
		{
			localPosition.y += rect.height + targetTransform.rect.height;
		}
		return localPosition;
	}

	private Vector2 ConvertScreenPointToLocalPosition(Vector3 screenPosition, RectTransform parentRectTransform)
	{
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRectTransform, screenPosition, null, out var localPoint))
		{
			LogGame.LogWarning("无法将屏幕坐标转换为本地坐标");
		}
		return localPoint;
	}

	private Vector2 AdjustLocalPosition(Vector2 localPosition, RectTransform targetTransform)
	{
		Rect rect = targetTransform.rect;
		Vector2 vector = new Vector2(rect.width * targetTransform.pivot.x, rect.height * targetTransform.pivot.y);
		return localPosition - vector - new Vector2(0f, 5f);
	}

	private int GetDeFullEnergyCd()
	{
		int result = 0;
		CfgPlayerLevel cfgPlayerLevel = TableCenter.playerLevel.Get(GameDataCenter.PlayerData.level);
		int energyMax = cfgPlayerLevel.EnergyMax;
		int energyRecovery = cfgPlayerLevel.EnergyRecovery;
		int num = 0;
		if (Singleton<ItemModule>.Instance.TryGetItem(4L, out var item))
		{
			num = item.num;
		}
		if (num < energyMax)
		{
			result = (energyMax - num - 1) * energyRecovery * 60;
		}
		return result;
	}
}
