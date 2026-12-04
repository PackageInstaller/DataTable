using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UILevelBuff : UIEntityWindow
{
	protected class UIB_UIBuffTips
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExText buffName { get; protected set; }

		public ExText buffTime { get; protected set; }

		public ExText buffCountDown { get; protected set; }

		public ExText buffDes { get; protected set; }

		public ExButtonBack btnClose2 { get; protected set; }

		public ExLoopVerticalScrollRect buffList { get; protected set; }

		public ExImage image_Buff_Icon { get; protected set; }

		public ExText buffNum { get; protected set; }

		public GameObject buffNumObj { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExText>("buffName", out var value2);
			buffName = value2;
			__binding.TryGetVariableValue<ExText>("buffTime", out var value3);
			buffTime = value3;
			__binding.TryGetVariableValue<ExText>("buffCountDown", out var value4);
			buffCountDown = value4;
			__binding.TryGetVariableValue<ExText>("buffDes", out var value5);
			buffDes = value5;
			__binding.TryGetVariableValue<ExButtonBack>("btnClose2", out var value6);
			btnClose2 = value6;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("buffList", out var value7);
			buffList = value7;
			__binding.TryGetVariableValue<ExImage>("image_Buff_Icon", out var value8);
			image_Buff_Icon = value8;
			__binding.TryGetVariableValue<ExText>("buffNum", out var value9);
			buffNum = value9;
			__binding.TryGetVariableValue<GameObject>("buffNumObj", out var value10);
			buffNumObj = value10;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILevelBuff",
		layer = EUILayer.Normal
	};

	private List<LevelBuffData> _levelBuff;

	private LevelBuffData _curBuffData;

	private int _endTime;

	private LoopScrollAdapter<UIN_LevelBuffToggle> _buffItems;

	private ExText _buffName;

	private ExText _timeDescription;

	private ExText _leftTime;

	private ExText _buffDescription;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBuffTips ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBuffTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_levelBuff = new List<LevelBuffData>();
		_buffName = ui.buffName;
		_timeDescription = ui.buffTime;
		_leftTime = ui.buffCountDown;
		_buffDescription = ui.buffDes;
		_buffItems = InitLoopScroll<UIN_LevelBuffToggle>(ui.buffList, RefreshBuffItem);
		_buffItems.InitSelector(UnitSelectType.ByExToggle, OnBuffItemClicked);
		isUpdate = true;
	}

	protected override void OnHide()
	{
		_levelBuff.Clear();
		_curBuffData = null;
		_endTime = 0;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
		ui.btnClose2.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<LevelBuffData, bool, LevelBuffHostType, long>(MsgEventType.Level_UpdateBuff, OnLevelBuffUpdate);
		currMsgDispatcher.AddListener<LevelBuffData, LevelBuffHostType, long>(MsgEventType.Level_RemoveBuff, OnLevelBuffRemove);
		currMsgDispatcher.AddListener<long, long, bool>(MsgEventType.Level_ClearBuff, OnLevelBuffClear);
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (_curBuffData != null && _curBuffData.endTime >= Singleton<GameServerModule>.Instance.ServerTimestampSec)
		{
			_leftTime.text = APICommon.SecondsToHMS(_endTime - Singleton<GameServerModule>.Instance.ServerTimestampSec);
		}
	}

	protected override void OnDispose()
	{
	}

	private void OnBuffItemClicked(int index, UIN_LevelBuffToggle item, bool isOn)
	{
		if (isOn && index < _levelBuff.Count)
		{
			RefreshBuffDetail(_levelBuff.get_Item(index));
		}
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshBuffList();
	}

	private void RefreshBuffItem(UIN_LevelBuffToggle item, int index)
	{
		item.ShowByData(_levelBuff.get_Item(index));
	}

	private void RefreshBuffDetail(LevelBuffData buffData)
	{
		_curBuffData = buffData;
		_endTime = buffData.endTime;
		_buffName.text = buffData.cfgBuff.Name;
		_timeDescription.text = APICommon.GetBuffTimeDescription();
		if (_endTime <= 0)
		{
			_leftTime.text = "∞";
		}
		else
		{
			_leftTime.text = APICommon.SecondsToHMS(_endTime - Singleton<GameServerModule>.Instance.ServerTimestampSec);
		}
		_buffDescription.text = buffData.cfgBuff.Describe + "\n" + buffData.cfgBuff.InterestDescribe;
		SetImageSprite(ui.image_Buff_Icon, buffData.cfgBuff.Icon_fullPath);
		if (buffData.stack > 1)
		{
			ui.buffNum.text = $"x{buffData.stack}";
			ui.buffNumObj.SetActive(value: true);
		}
		else
		{
			ui.buffNumObj.SetActive(value: false);
		}
	}

	private void UpdateBuffData()
	{
		_levelBuff.Clear();
		foreach (LevelBuffData buff in LevelPlayUtil.GetDynLevelPlayer().buffs)
		{
			if (buff.IsVisibleInUI)
			{
				_levelBuff.Add(buff);
			}
		}
	}

	private void RefreshBuffList(int selectIndex = 0)
	{
		UpdateBuffData();
		if (_levelBuff.Count == 0)
		{
			Close();
		}
		else
		{
			_buffItems.RefillCells(_levelBuff.Count, Mathf.Clamp(selectIndex, 0, _levelBuff.Count - 1));
		}
	}

	private void OnLevelBuffRemove(LevelBuffData buffData, LevelBuffHostType hostType, long hostId)
	{
		int num = _buffItems.singleSelectedIndex;
		int num2 = _levelBuff.IndexOf(buffData);
		if (num2 >= 0 && num2 <= num)
		{
			num--;
		}
		RefreshBuffList(num);
	}

	private void OnLevelBuffUpdate(LevelBuffData buffData, bool isNew, LevelBuffHostType hostType, long hostId)
	{
		RefreshBuffList();
	}

	private void OnLevelBuffClear(long pid, long heroId, bool isForceClearAll)
	{
		RefreshBuffList();
	}
}
