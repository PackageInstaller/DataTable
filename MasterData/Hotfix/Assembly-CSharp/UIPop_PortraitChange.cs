using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

public class UIPop_PortraitChange : UIBase
{
	[Header("头像信息")]
	public UI2DSprite sprite_portrait;

	public UI2DSprite sprite_box;

	public UILabel uiLabel_name;

	public UILabel uiLabel_desc;

	public GameObject uiObj_limitTime;

	public UILabel uILabel_time;

	public GameObject uiObj_expired;

	public GameObject uiObj_noGet;

	[Header("头像选择界面")]
	public NewCommonLoopScrollList portraitLoopList;

	public DEffect_Toggle dEffect_Toggle;

	private int curSelectPortraitId;

	private int curSelectboxId;

	private List<GameData_Portrait> allPortraitDataList = new List<GameData_Portrait>();

	private List<GameData_Portrait> allBoxDataList = new List<GameData_Portrait>();

	private List<GameData_Portrait> _showDataList = new List<GameData_Portrait>();

	private List<Proto_Player_PortraitState> allHavePortraitList;

	private UIComponent_portrait _currPortraitItem;

	private int _panelType;

	public override void Init()
	{
		base.Init();
		portraitLoopList.refreshFunc = RefreshPortraitItem;
		InitData();
		dEffect_Toggle.SwitchTo(0, () =>
		{
			SwitchPanel(0);
		});
	}

	public override void Term()
	{
		base.Term();
		Singleton<RedManager>.Get().SetAllNoNewPortraitRed(_panelType);
		Singleton<SignalManager>.Get().Find<RedUpdate_PlayerInfo_ChangePortrait>()?.Invoke();
	}

	private void InitData()
	{
		ResetData();
		InitPortraitList();
	}

	private void ResetData()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		curSelectPortraitId = master.Portrait_headId;
		curSelectboxId = master.Portrait_boxId;
	}

	private void InitPortraitList()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Portrait> dataList);
		allHavePortraitList = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPortraitState;
		dataList.Sort((GameData_Portrait x, GameData_Portrait y) =>
		{
			int num2 = (CheckPortraitOwn(x.ID) ? 1 : (-1));
			int num3 = (CheckPortraitOwn(y.ID) ? 1 : (-1));
			if (num2 == num3)
			{
				int sort = x.sort;
				int sort2 = y.sort;
				if (sort == sort2)
				{
					if (x.ID >= y.ID)
					{
						return 1;
					}
					return -1;
				}
				if (sort >= sort2)
				{
					return 1;
				}
				return -1;
			}
			return (num2 <= num3) ? 1 : (-1);
		});
		for (int num = 0; num < dataList.Count; num++)
		{
			GameData_Portrait gameData_Portrait = dataList.get_Item(num);
			if (gameData_Portrait != null)
			{
				if (gameData_Portrait.type == 0)
				{
					allPortraitDataList.Add(gameData_Portrait);
				}
				else
				{
					allBoxDataList.Add(gameData_Portrait);
				}
			}
		}
	}

	private void RefreshPanel()
	{
		if (_panelType == 0)
		{
			RefreshTopInfo(curSelectPortraitId);
		}
		else
		{
			RefreshTopInfo(curSelectboxId);
		}
		RefreshPortrait();
	}

	private void RefreshTopInfo(int portraitId)
	{
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portraitId);
		if (data != null)
		{
			bool flag = CheckPortraitOwn(portraitId);
			if (flag)
			{
				GLMisc.SetText(uiLabel_desc, data.unlockDesc);
				GLMisc.SetActive(uiObj_noGet, in_enable: false);
			}
			else
			{
				GLMisc.SetText(uiLabel_desc, data.lockDesc);
				GLMisc.SetActive(uiObj_noGet, in_enable: true);
			}
			GLMisc.SetText(uiLabel_name, data.name);
			long portraitExpireTime = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetPortraitExpireTime(portraitId);
			RefreshTime(flag, portraitExpireTime, data);
		}
	}

	private void RefreshTime(bool isHave, long expireTime, GameData_Portrait portraitData)
	{
		ClearOnceDelayFunc();
		if (portraitData == null)
		{
			return;
		}
		int num = portraitData.shelf_life * 3600;
		if (num == 0)
		{
			GLMisc.SetActive(uiObj_limitTime, in_enable: false);
			GLMisc.SetActive(uiObj_expired, in_enable: false);
			GLMisc.SetText(uILabel_time, "");
			return;
		}
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		DateTime dateTime = Misc.Timestamp2DateTime(expireTime / 1000);
		if (serverTime_dt >= dateTime)
		{
			if (expireTime == 0L)
			{
				GLMisc.SetActive(uiObj_limitTime, in_enable: false);
				GLMisc.SetActive(uiObj_expired, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_limitTime, in_enable: false);
				GLMisc.SetActive(uiObj_expired, in_enable: true);
			}
			GLMisc.SetText(uILabel_time, GLMisc.StringText("UIPop_PortraitChange_ExpireTime", GLMisc.ParseTimeStrDH(num)));
			return;
		}
		GLMisc.SetActive(uiObj_limitTime, in_enable: true);
		GLMisc.SetActive(uiObj_expired, in_enable: false);
		TimeSpan endTime = dateTime - serverTime_dt;
		GLMisc.SetText(uILabel_time, GLMisc.StringText("UIPop_PortraitChange_ExpireTime", GLMisc.ParseTimeStrDH(endTime)));
		float y = (float)endTime.TotalSeconds;
		DelayInvokeOnce(math.max(1f, y), (float pass, float delta) =>
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
			TimeSpan timeSpan2 = endTime - timeSpan;
			GLMisc.SetText(uILabel_time, GLMisc.StringText("UIPop_PortraitChange_ExpireTime", GLMisc.ParseTimeStrDH(timeSpan2)));
		}, () =>
		{
			RefreshPanel();
		});
	}

	private void RefreshPortrait()
	{
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(curSelectPortraitId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_portrait, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res));
		}
		GameData_Portrait data2 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(curSelectboxId);
		if (data2 != null)
		{
			GLMisc.SetUI2DSprite(sprite_box, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data2.res));
		}
	}

	public void SwitchPanel(int page)
	{
		_panelType = page;
		RefreshList();
		RefreshRedPoint();
		RefreshPanel();
	}

	private void RefreshRedPoint()
	{
		Singleton<RedManager>.Get().SetAllNoNewPortraitRed(_panelType);
		dEffect_Toggle.SetNewRedPoint(0, Singleton<RedManager>.Get().CheckShowGetNewPortraitRed(0));
		dEffect_Toggle.SetNewRedPoint(1, Singleton<RedManager>.Get().CheckShowGetNewPortraitRed(1));
	}

	private void RefreshList()
	{
		if (_panelType == 0)
		{
			_showDataList = allPortraitDataList;
		}
		else
		{
			_showDataList = allBoxDataList;
		}
		portraitLoopList.RefreshList(_showDataList.Count);
	}

	private void RefreshPortraitItem(int dataIndex, Transform trans)
	{
		if (_showDataList.Count <= dataIndex)
		{
			return;
		}
		UIComponent_portrait uicomp_portrait = trans.GetComponent<UIComponent_portrait>();
		if (uicomp_portrait == null)
		{
			return;
		}
		Transform content = GLMisc.GetChild(trans, "Content");
		GameData_Portrait portraitData = _showDataList.get_Item(dataIndex);
		if (portraitData == null)
		{
			uicomp_portrait.RefreshEmpty();
			GLMisc.SetNewRedPoint(content, active: false);
			return;
		}
		int iD = portraitData.ID;
		bool isHave = CheckPortraitOwn(iD);
		uicomp_portrait.RefreshData(portraitData, isHave, () =>
		{
			ClickPortritItem(uicomp_portrait, portraitData);
			GLMisc.SetNewRedPoint(content, active: false);
		});
		long portraitExpireTime = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetPortraitExpireTime(iD);
		if (portraitExpireTime > 0)
		{
			if (CheckPortraitIsExpire(portraitExpireTime))
			{
				uicomp_portrait.RefreshTimeLimit(isLimit: false);
				uicomp_portrait.RefreshExpire(isExpire: true);
			}
			else
			{
				uicomp_portrait.RefreshTimeLimit(isLimit: true);
				uicomp_portrait.RefreshExpire(isExpire: false);
			}
		}
		else
		{
			uicomp_portrait.RefreshTimeLimit(isLimit: false);
			uicomp_portrait.RefreshExpire(isExpire: false);
		}
		if (_panelType == 0)
		{
			if (iD == curSelectPortraitId)
			{
				uicomp_portrait.RefreshSelect(isSelect: true);
				_currPortraitItem = uicomp_portrait;
				GLMisc.SetNewRedPoint(content, active: false);
			}
			else
			{
				uicomp_portrait.RefreshSelect(isSelect: false);
			}
		}
		else if (iD == curSelectboxId)
		{
			uicomp_portrait.RefreshSelect(isSelect: true);
			_currPortraitItem = uicomp_portrait;
			GLMisc.SetNewRedPoint(content, active: false);
		}
		else
		{
			uicomp_portrait.RefreshSelect(isSelect: false);
		}
		if (Singleton<RedManager>.Get().CheckIsNewPortrait(iD))
		{
			GLMisc.SetNewRedPoint(content, active: true, 120, 102);
		}
		else
		{
			GLMisc.SetNewRedPoint(content, active: false);
		}
	}

	public void ClickPortritItem(UIComponent_portrait uicomp_portrait, GameData_Portrait portrait)
	{
		_currPortraitItem?.RefreshSelect(isSelect: false);
		_currPortraitItem = uicomp_portrait;
		_currPortraitItem?.RefreshSelect(isSelect: true);
		Singleton<RedManager>.Get().SetNoNewPortraitRed(portrait.ID);
		if (_panelType == 0)
		{
			curSelectPortraitId = portrait.ID;
		}
		else
		{
			curSelectboxId = portrait.ID;
		}
		RefreshPanel();
	}

	private bool CheckPortraitIsExpire(long expireTime)
	{
		if (expireTime > 0)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			DateTime dateTime = Misc.Timestamp2DateTime(expireTime / 1000);
			return serverTime_dt >= dateTime;
		}
		return false;
	}

	private bool CheckPortraitOwn(int id)
	{
		for (int i = 0; i < allHavePortraitList.Count; i++)
		{
			if (allHavePortraitList.get_Item(i).id == id)
			{
				return true;
			}
		}
		return false;
	}

	public void CallBack_ClickSureBtn()
	{
		if (!CheckPortraitOwn(curSelectPortraitId))
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText156"));
			return;
		}
		if (!CheckPortraitOwn(curSelectboxId))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UIPop_PortraitChangeText1"));
			return;
		}
		if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.CheckPortraitIsExpire(curSelectPortraitId))
		{
			CommonUI.ShowFloatText(Localization.Get("UIPop_PortraitChange_PortraitExpire"));
			return;
		}
		if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.CheckPortraitIsExpire(curSelectboxId))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UIPop_PortraitChange_BoxExpire"));
			return;
		}
		List<int> list = new List<int>();
		if (Singleton<PlayerManager>.Get().Master.Portrait_headId != curSelectPortraitId)
		{
			list.Add(curSelectPortraitId);
		}
		if (Singleton<PlayerManager>.Get().Master.Portrait_boxId != curSelectboxId)
		{
			list.Add(curSelectboxId);
		}
		if (list.Count == 1)
		{
			Proto_SetPortrait(list.get_Item(0), () =>
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_SetPortraitHead_Success"));
				Singleton<SignalManager>.Get().Find<Signal_PlayerInfo_SetPortraitSuccess>()?.Invoke();
				closeMe();
			});
		}
		else if (list.Count == 2)
		{
			Proto_SetPortrait(list.get_Item(0), () =>
			{
				Proto_SetPortrait(list.get_Item(1), () =>
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_SetPortraitHead_Success"));
					Singleton<SignalManager>.Get().Find<Signal_PlayerInfo_SetPortraitSuccess>()?.Invoke();
					closeMe();
				});
			});
		}
		else
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_SetPortraitHead_Success"));
			closeMe();
		}
	}

	public void CallBack_ClickCancelBtn()
	{
		closeMe();
	}

	public void CallBack_ClickPage1Btn()
	{
		if (dEffect_Toggle.Index != 0)
		{
			dEffect_Toggle.SwitchTo(0, () =>
			{
				SwitchPanel(0);
			});
		}
	}

	public void CallBack_ClickPage2Btn()
	{
		if (dEffect_Toggle.Index != 1)
		{
			dEffect_Toggle.SwitchTo(1, () =>
			{
				SwitchPanel(1);
			});
		}
	}

	public void Proto_SetPortrait(int portraitId, Action success)
	{
		string url = Proto_Player_setPortrait.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setPortrait proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portraitId);
				if (data != null)
				{
					if (data.type == 0)
					{
						Singleton<PlayerManager>.Get().Master.Portrait_headId = portraitId;
					}
					else
					{
						Singleton<PlayerManager>.Get().Master.Portrait_boxId = portraitId;
					}
				}
				success?.Invoke();
			}
			else
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_Set_Fail"));
			}
		}, portraitId);
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
