using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GodDemonChangeJoinUITask(string p1) : UITask(p1)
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

	public static GodDemonChangeJoinUITask StartTask(StaticActor p1, UIIntent p2, GodDemonChangeJoinIntentData p3, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(GodDemonChangeJoinUITask).Name);
		uIIntentReturnable.SetParam("sactor", p1);
		uIIntentReturnable.SetParam("id", p3.SlotId);
		uIIntentReturnable.SetParam("charType", p3.CharDataType);
		uIIntentReturnable.SetParam("equipType", p3.EquipType);
		uIIntentReturnable.SetParam("flist", p3.FormationList);
		uIIntentReturnable.SetParam("priority", p3.LayerPriority);
		GodDemonChangeJoinUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as GodDemonChangeJoinUITask;
		obj.m_onClose = p3.OnClose;
		obj.m_onJoinChange = p3.OnJoinChang;
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_actor, m_slotId, m_charDataType, flag, m_formationList);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if ((m_currIntent as UIIntentReturnable).PrevTaskIntent != null)
		{
			ReturnPrevUITask();
		}
		if (m_onClose != null)
		{
			m_onClose();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GodDemonSlotEdit);
	}

	private void OnChangeCharJoin(int p1, int p2)
	{
		bool flag = false;
		int num = 0;
		if (p2 > 0)
		{
			num = CustomizedCharacterUIUtility.GetCharJoinedToGodDemonId(m_charDataType, p2);
			if (num > 0 && num == m_actor._0024IJC())
			{
				p1 = GodDemonUIUtil.GetSlotCharSlotId(m_actor, p2);
				p2 = 0;
			}
		}
		m_slotId = p1;
		bool p3 = GodDemonUIUtil.IsAttackSlot(m_actor._0024XgC(), p1);
		if (p2 > 0 && GodDemonUIUtil.IsSlotFull(m_actor, p3))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GodDemonFull.GetString());
			return;
		}
		if (p2 > 0 && num > 0 && num != m_actor._0024IJC())
		{
			flag = true;
			string name = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).Name;
			string name2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name;
			MessageBox.Show(string.Format(StringTableId.StringTableId_GodDemonChange.GetString(), name, name2), () =>
			{
				SendMsg(p1, p2);
			}, null, MessageBoxType.Normal, p5: true);
		}
		if (!flag)
		{
			SendMsg(p1, p2);
		}
	}

	private void SendMsg(int p1, int p2)
	{
		if (m_charDataType == CharacterDetailDataType.Normal)
		{
			bool p3 = GodDemonUIUtil.IsAttackSlot(m_actor._0024XgC(), p1);
			new GodDemonCharJoinReqNetTask(m_actor._0024IJC(), p2, p1, p3).Send((GodDemonCharJoinReqNetTask godDemonCharJoinReqNetTask) =>
			{
				if (godDemonCharJoinReqNetTask.Result == 0)
				{
					m_actor = GameStaticVar.gamePlayer._0024snD(m_actor._0024IJC()) as StaticActor;
					FormulationGodDemonConflictTip(godDemonCharJoinReqNetTask.m_slotCharId);
					if (m_onJoinChange != null)
					{
						m_onJoinChange(m_actor._0024IJC(), godDemonCharJoinReqNetTask.m_slot, godDemonCharJoinReqNetTask.m_slotCharId, godDemonCharJoinReqNetTask.OldGodDemonId);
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
		EquipSeparatorWrapper.SendEquipSeparatorEquipGodDemonReq(m_actor._0024IJC(), p1, p2, (bool flag, int num2, int arg, int num, int arg2) =>
		{
			if (flag)
			{
				m_actor = EquipSeparatorWrapper.GetStaticActor(m_actor._0024IJC());
				FormulationGodDemonConflictTip(num);
				if (m_onJoinChange != null)
				{
					m_onJoinChange(m_actor._0024IJC(), arg, num, arg2);
				}
				StartUpdatePipeLine();
			}
		});
	}

	private void FormulationGodDemonConflictTip(int p1)
	{
		if (m_formationList != null && m_formationList.Count >= 1 && p1 > 0 && m_formationList.Contains(p1))
		{
			string name = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1).Name;
			string name2 = m_actor._0024Qmd().Name;
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), name, name2), TipWindowUITask.TipType.Loop);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_equipType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (uIIntentCustom.TryGetParam("equipType", out var p2))
			{
				m_equipType = (EquipSeparatorType)p2;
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
