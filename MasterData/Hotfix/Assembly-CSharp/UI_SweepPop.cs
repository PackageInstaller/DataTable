using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_SweepPop : UIBase
{
	private static readonly int _MAX_VOICE_LENGTH = 360;

	[Header("所需材料")]
	public GameObject uiObj_costNode;

	public GameObject uiObj_needItem1;

	public UI2DSprite uiSprite_needItem1Icon;

	public UILabel uiLabel_needItem1Before;

	public UILabel uiLabel_needItem1After;

	public GameObject uiObj_needItem2;

	public UI2DSprite uiSprite_needItem2Icon;

	public UILabel uiLabel_needItem2Before;

	public UILabel uiLabel_needItem2After;

	[Header("扫荡次数")]
	public UILabel uiLabel_sweepNumPre;

	public UILabel uiLabel_sweepNumAft;

	public UILabel uiLabel_sweepNum;

	[Header("活动剩余门票")]
	public GameObject uiObj_actCostNode;

	public UILabel uiLabel_ticket;

	private GameData_Dungeon _baseData;

	private GameData_DungeonGeneral _dungeonData;

	private GameData_DungeonGeneralActivity _dungeonDataAct;

	private Ctrl_Sweep _ctrl;

	private int _sweepCount;

	private int _ownStamina;

	private int _perStamina;

	private int _ownItemNum;

	private int _perItemNum;

	private int SweepCount
	{
		get
		{
			return _sweepCount;
		}
		set
		{
			_sweepCount = value;
			Refresh_View();
		}
	}

	private int MaxSweepCount
	{
		get
		{
			if (_dungeonData != null)
			{
				int num = _ownStamina / _perStamina;
				if (_perItemNum != 0)
				{
					num = Math.Min(num, _ownItemNum / _perItemNum);
				}
				return Math.Clamp(num, 1, _dungeonData.maxSweep);
			}
			if (_dungeonDataAct != null)
			{
				int val = _ownStamina / _perStamina;
				if (_perItemNum != 0)
				{
					val = Math.Min(val, _ownItemNum / _perItemNum);
				}
				return Math.Max(val, 1);
			}
			return 0;
		}
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterStaminaChange>(CallBack_StaminaChange);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Sweep>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterStaminaChange>(CallBack_StaminaChange);
	}

	private void CallBack_StaminaChange(int newNum)
	{
		_ownStamina = newNum;
		Refresh_View();
	}

	public void CB_Confirm()
	{
		DoSweep();
	}

	public void CB_IncreasePress()
	{
		InvokeRepeating("CB_SweepIncrease", 1f, 0.2f);
	}

	public void CB_IncreaseRelease()
	{
		CancelInvoke("CB_SweepIncrease");
	}

	public void CB_DecreasePress()
	{
		InvokeRepeating("CB_SweepDecrease", 1f, 0.2f);
	}

	public void CB_DecreaseRelease()
	{
		CancelInvoke("CB_SweepDecrease");
	}

	public void CB_SweepMax()
	{
		SweepCount = MaxSweepCount;
	}

	public void CB_SweepMin()
	{
		SweepCount = 1;
	}

	public void CB_SweepDecrease()
	{
		if (SweepCount == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText93"),
				string.Empty
			});
		}
		else
		{
			SweepCount--;
		}
	}

	public void CB_SweepIncrease()
	{
		if (_dungeonData != null)
		{
			if (SweepCount == _dungeonData.maxSweep)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Localization.Get("CS_AutoExportText94"),
					string.Empty
				});
				return;
			}
		}
		else if (_dungeonDataAct != null && _perStamina * SweepCount >= _ownStamina)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText94"),
				string.Empty
			});
			return;
		}
		SweepCount++;
	}

	private void CallBack_SweepData(GameData_Dungeon baseData, GameData_DungeonGeneral dungeonData)
	{
		_baseData = baseData;
		_dungeonData = dungeonData;
		GLMisc.SetActive(uiObj_costNode, in_enable: true);
		GLMisc.SetActive(uiObj_actCostNode, in_enable: false);
		InitStamina();
		uiLabel_sweepNumAft.text = "/" + _dungeonData.maxSweep;
		if (string.IsNullOrEmpty(_dungeonData.sweepCost))
		{
			GLMisc.SetActive(uiObj_needItem2, in_enable: false);
			uiObj_needItem1.transform.localPosition = Vector3.zero;
		}
		else
		{
			List<List<int>> list = GLMisc.ParseMultiIntFromStr_noCache(_dungeonData.sweepCost);
			if (list.Count > 0)
			{
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(list.get_Item(0).get_Item(0));
				uiLabel_needItem2After.text = "/" + itemNumber;
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(0).get_Item(0));
				uiSprite_needItem2Icon.sprite2D = data.Icon;
				_ownItemNum = itemNumber;
				_perItemNum = list.get_Item(0).get_Item(1);
			}
		}
		SweepCount = 1;
	}

	private void CallBack_SweepData(GameData_Dungeon baseData, GameData_DungeonGeneralActivity dungeonData)
	{
		_baseData = baseData;
		_dungeonDataAct = dungeonData;
		GLMisc.SetActive(uiObj_costNode, in_enable: true);
		GLMisc.SetActive(uiObj_actCostNode, in_enable: false);
		InitActStamina();
		uiLabel_needItem1After.text = "/" + _dungeonDataAct.maxSweep;
		SweepCount = 1;
	}

	private void InitStamina()
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(GlobalConfig.ITEM_CSV_ID_STAMINIA);
		if (data != null)
		{
			uiSprite_needItem1Icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
		}
		int perStamina = 0;
		string[] array = _dungeonData.succUseItems.Split(';');
		if (array.Length >= 2)
		{
			perStamina = Convert.ToInt32(array[1]);
		}
		_perStamina = perStamina;
		_ownStamina = Singleton<PlayerManager>.Get().Master.Stamina;
	}

	private void InitActStamina()
	{
		GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(_dungeonDataAct.activityId).Item1;
		if (item != null)
		{
			uiSprite_needItem1Icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(item.icon);
		}
		GLMisc.SetActive(uiObj_needItem2, in_enable: false);
		uiObj_needItem1.transform.localPosition = Vector3.zero;
		_perStamina = 1;
		_ownStamina = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(item.ID);
		uiLabel_ticket.text = string.Empty;
	}

	private void Refresh_View()
	{
		uiLabel_sweepNum.text = SweepCount.ToString();
		uiLabel_sweepNumPre.text = SweepCount.ToString();
		uiLabel_needItem1After.text = "/" + _ownStamina;
		uiLabel_needItem1Before.text = (SweepCount * _perStamina).ToString();
		uiLabel_needItem1Before.color = ((_ownStamina < SweepCount * _perStamina) ? CommonColor.C_FF0000 : CommonColor.C_FFFFFF);
		if (GLMisc.GetActive(uiObj_needItem2))
		{
			uiLabel_needItem2Before.text = (SweepCount * _perItemNum).ToString();
			uiLabel_needItem2Before.color = ((_ownItemNum < SweepCount * _perItemNum) ? CommonColor.C_FF0000 : CommonColor.C_FFFFFF);
		}
	}

	private void DoSweep()
	{
		if (_ownStamina - SweepCount * _perStamina < 0)
		{
			if (_dungeonData != null)
			{
				EasyBuy.ShowExchangeStaminaConfirm();
			}
			else if (_dungeonDataAct != null)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_NewYear_ticketNotEnough"));
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("今日挑战次数已用完"));
			}
			return;
		}
		if (_dungeonData != null)
		{
			_ctrl.Proto_Sweep(_baseData, _sweepCount, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepOver });
			});
		}
		else
		{
			_ctrl.Proto_SweepActivity(_baseData, _dungeonDataAct, _sweepCount, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepOver });
			});
		}
		CB_BottomBack();
	}

	protected override void setupDelegateCmd()
	{
		registerDelegateFunc(new UICmd_UI_SweepPop__SetContent(CallBack_SweepData));
		registerDelegateFunc(new UICmd_UI_SweepPop_Activity__SetContent(CallBack_SweepData));
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
