using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GodDemonChangeJoinUITask(string _1) : UITask(_1)
{
	private int m_slotId;

	private int m_layerPriority;

	private CharacterDetailDataType m_charDataType;

	private EquipSeparatorType m_equipType;

	private List<int> m_formationList;

	private StaticActor m_actor;

	private GodDemonChangeJoinUIController m_mainCtrl;

	private Action m_onClose;

	private Action<int, int, int, int> m_onJoinChange;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GodDemonChangeJoinUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/HunLianDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GodDemonChangeJoinUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GodDemonChangeJoinUIController"),
			m_ctrlName = "GodDemonChangeJoinUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GodDemonChangeJoinUITask StartTask(StaticActor _1, UIIntent _1, GodDemonChangeJoinIntentData _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GodDemonChangeJoinUITask).Name);
		uIIntentReturnable.SetParam("sactor", _1);
		uIIntentReturnable.SetParam("id", _1.SlotId);
		uIIntentReturnable.SetParam("charType", _1.CharDataType);
		uIIntentReturnable.SetParam("equipType", _1.EquipType);
		uIIntentReturnable.SetParam("flist", _1.FormationList);
		uIIntentReturnable.SetParam("priority", _1.LayerPriority);
		GodDemonChangeJoinUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as GodDemonChangeJoinUITask;
		obj.m_onClose = _1.OnClose;
		obj.m_onJoinChange = _1.OnJoinChang;
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void ClearContextOnPause()
	{
		base.ClearContextOnPause();
		m_onClose = null;
		m_onJoinChange = null;
		m_mainCtrl.m_heroWrap.ClearCachedRes();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		MainLayer.SetLayerPriority(m_layerPriority);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GodDemonChangeJoinUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			m_mainCtrl.EventOnChangeCharJoin = OnChangeCharJoin;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_actor, m_slotId, m_charDataType, flag, m_formationList);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if ((m_currIntent as UIIntentReturnable).PrevTaskIntent != null)
		{
			ReturnPrevUITask();
		}
		if (m_onClose != null)
		{
			m_onClose();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GodDemonSlotEdit);
	}

	private void OnChangeCharJoin(int _1, int _1)
	{
		bool flag = false;
		int num = 0;
		if (_1 > 0)
		{
			num = CustomizedCharacterUIUtility.GetCharJoinedToGodDemonId(m_charDataType, _1);
			if (num > 0 && num == m_actor._0024MIC())
			{
				_1 = GodDemonUIUtil.GetSlotCharSlotId(m_actor, _1);
				_1 = 0;
			}
		}
		m_slotId = _1;
		bool flag2 = GodDemonUIUtil.IsAttackSlot(m_actor._0024cFC(), _1);
		if (_1 > 0 && GodDemonUIUtil.IsSlotFull(m_actor, flag2))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GodDemonFull.GetString());
			return;
		}
		if (_1 > 0 && num > 0 && num != m_actor._0024MIC())
		{
			flag = true;
			string name = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).Name;
			string name2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name;
			MessageBox.Show(string.Format(StringTableId.StringTableId_GodDemonChange.GetString(), name, name2), () =>
			{
				SendMsg(_1, _1);
			}, null, MessageBoxType.Normal, _1: true);
		}
		if (!flag)
		{
			SendMsg(_1, _1);
		}
	}

	private void SendMsg(int _1, int _1)
	{
		if (m_charDataType == CharacterDetailDataType.Normal)
		{
			bool flag = GodDemonUIUtil.IsAttackSlot(m_actor._0024cFC(), _1);
			new GodDemonCharJoinReqNetTask(m_actor._0024MIC(), _1, _1, flag).Send((GodDemonCharJoinReqNetTask godDemonCharJoinReqNetTask) =>
			{
				if (godDemonCharJoinReqNetTask.Result == 0)
				{
					m_actor = GameStaticVar.gamePlayer._0024qmD(m_actor._0024MIC()) as StaticActor;
					FormulationGodDemonConflictTip(godDemonCharJoinReqNetTask.m_slotCharId);
					if (m_onJoinChange != null)
					{
						m_onJoinChange(m_actor._0024MIC(), godDemonCharJoinReqNetTask.m_slot, godDemonCharJoinReqNetTask.m_slotCharId, godDemonCharJoinReqNetTask.OldGodDemonId);
					}
					m_mainCtrl.PlaySlotAni(godDemonCharJoinReqNetTask.m_slotCharId);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(godDemonCharJoinReqNetTask.Result);
				}
			});
			return;
		}
		EquipSeparatorWrapper.SendEquipSeparatorEquipGodDemonReq(m_actor._0024MIC(), _1, _1, (bool flag2, int num2, int arg, int num, int arg2) =>
		{
			if (flag2)
			{
				m_actor = EquipSeparatorWrapper.GetStaticActor(m_actor._0024MIC());
				FormulationGodDemonConflictTip(num);
				if (m_onJoinChange != null)
				{
					m_onJoinChange(m_actor._0024MIC(), arg, num, arg2);
				}
				StartUpdatePipeLine();
			}
		});
	}

	private void FormulationGodDemonConflictTip(int _1)
	{
		if (m_formationList != null && m_formationList.Count >= 1 && _1 > 0 && m_formationList.Contains(_1))
		{
			string name = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).Name;
			string name2 = m_actor._0024Old().Name;
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), name, name2), TipWindowUITask.TipType.Loop);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_equipType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (uIIntentCustom.TryGetParam("equipType", out var _2))
			{
				m_equipType = (EquipSeparatorType)_2;
			}
			if (m_equipType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, m_equipType);
			}
			m_slotId = uIIntentCustom.GetStructParam<int>("id");
			m_layerPriority = uIIntentCustom.GetStructParam<int>("priority");
			m_charDataType = uIIntentCustom.GetStructParam<CharacterDetailDataType>("charType");
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("sactor");
			m_formationList = uIIntentCustom.GetClassParam<List<int>>("flist");
		}
	}
}
