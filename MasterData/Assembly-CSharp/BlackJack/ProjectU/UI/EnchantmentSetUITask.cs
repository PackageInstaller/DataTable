using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EnchantmentSetUITask(string _1) : UITask(_1)
{
	private static string paramCharId = "CharId";

	private EnchantmentSetUICtrl m_ctrl;

	private int m_charId;

	private IStaticActor m_charInfo;

	private IEnumerable<CharacterEquipInfo> m_allEquipInfo;

	private List<JewelryPlanInfo> m_jewelryInfoPlans;

	private CharacterDetailDataType m_charDataType;

	private EquipSeparatorType m_equipType;

	private LayerDesc[] m_descArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "EnchantmentSetUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/EquipProgramUIPrefabPanel.prefab"
		}
	};

	private UIControllerDesc[] m_ctrlArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EnchantmentSetUILayer",
			m_attachPath = "./",
			m_ctrlName = "EnchantmentSetUICtrl",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EnchantmentSetUICtrl")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_descArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlArray;

	public static void StartUITask(int _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow, UIIntent _1 = null)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_JewelryPlanSet, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_JewelryPlanSet);
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(EnchantmentSetUITask).Name);
		uIIntentReturnable.SetParam(paramCharId, _1);
		uIIntentReturnable.SetParam("charType", _1);
		uIIntentReturnable.SetParam("equipType", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
		m_charInfo = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_charId);
		m_allEquipInfo = m_charInfo._0024Bhd();
		m_jewelryInfoPlans = GameStaticVar.gamePlayer._0024AWD(m_charId);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray[0] != null)
		{
			m_ctrl = m_uiCtrlArray[0] as EnchantmentSetUICtrl;
		}
		m_ctrl.SetButtonClickListener("m_closeButton", ClosePanel);
		m_ctrl.SetButtonClickListener("m_saveProgramButton", SaveCurEnchantmentSetAsProgram);
		m_ctrl.SetButtonClickListener("m_applyButton", ApplyCurEnchantmentSet);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateUIProcess("Show"));
			m_ctrl.m_index = 0;
		}
		m_ctrl.UpdateView(m_allEquipInfo.ToList(), m_jewelryInfoPlans);
	}

	private void ApplyCurEnchantmentSet(UIControllerBase _1)
	{
		EnchantmentSetUICtrl enchantmentSetUICtrl = _1 as EnchantmentSetUICtrl;
		JewelryPlanInfo curEnchantmentSet = enchantmentSetUICtrl.GetCurSelectedEnchantmentSet();
		int charId = m_charId;
		if (curEnchantmentSet == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip3);
			return;
		}
		if (!CustomizedCharacterUIUtility.CanApplyJewelryPlanInfo(m_charDataType, charId, curEnchantmentSet.m_index, out var _2))
		{
			CustomizedCharacterUIUtility.HandleApplyJewelryPlanError(_2, curEnchantmentSet);
			return;
		}
		bool flag = true;
		int[] jewelryIds = curEnchantmentSet.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0 && !CharacterUtil.IsEnchantmentItemOnCharater(m_charDataType, num, curEnchantmentSet.m_charId) && !CharacterUtil.HasEnoughEnchantmentItemToEquip(m_charDataType, num))
			{
				flag = false;
			}
		}
		if (flag)
		{
			ConfirmChangeJewelryPlan(curEnchantmentSet);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.EnchantmentInLayInApplyEnchantmentSet))
		{
			Dictionary<int, int> dictionary = ConstructAllNotEnoughEquipItemOnMinPowerChar(curEnchantmentSet);
			if (RemoveSameCharacterIdAsCurSelectedOne(m_charId, dictionary).Count() == 0)
			{
				ConfirmChangeJewelryPlan(curEnchantmentSet);
				return;
			}
			ChangeSetReminderUITask.StartTask(dictionary, () =>
			{
				SendJewelryPlanApplyReq(m_charId, curEnchantmentSet.m_index);
			});
		}
		else
		{
			ConfirmChangeJewelryPlan(curEnchantmentSet);
		}
	}

	private void ConfirmChangeJewelryPlan(JewelryPlanInfo _1)
	{
		MessageBox.Show(StringTableId.StringTableId_SoulSetTip5, () =>
		{
			SendJewelryPlanApplyReq(m_charId, _1.m_index);
		}, () =>
		{
		});
	}

	private IEnumerable<KeyValuePair<int, int>> RemoveSameCharacterIdAsCurSelectedOne(int _1, Dictionary<int, int> _1)
	{
		return _1.Where((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value != _1);
	}

	private void SaveCurEnchantmentSetAsProgram(UIControllerBase _1)
	{
		EnchantmentSetUICtrl obj = _1 as EnchantmentSetUICtrl;
		int curSelectedSetIndex = obj.GetCurSelectedSetIndex();
		List<CharacterEquipInfo> curCharEquipInfo = obj.GetCurCharEquipInfo();
		JewelryPlanInfo jewelryPlanInfo = ConstructNewJewelryInfo(m_charId, curSelectedSetIndex, curCharEquipInfo);
		SendJewelryPlanUpdateReq(jewelryPlanInfo);
	}

	private void ClosePanel(UIControllerBase _1)
	{
		EnchantmentSetUICtrl enchantmentSetUICtrl = _1 as EnchantmentSetUICtrl;
		PlayUIProcess(enchantmentSetUICtrl.CreateUIProcess("Close"), _1: true, delegate
		{
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void InitIntent(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>(paramCharId);
		m_equipType = EquipSeparatorType.EquipSeparatorType_Unknow;
		if (uIIntentCustom.TryGetParam("equipType", out var _2))
		{
			m_equipType = (EquipSeparatorType)_2;
		}
		if (m_equipType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorWrapper.EnterEquipSeparator(Name, m_equipType);
		}
		m_charDataType = uIIntentCustom.GetStructParam<CharacterDetailDataType>("charType");
	}

	private void SendJewelryPlanUpdateReq(JewelryPlanInfo _1)
	{
		EnchantmentSetUpdateReq enchantmentSetUpdateReq = new EnchantmentSetUpdateReq(_1);
		enchantmentSetUpdateReq.EventOnStop += (Task task) =>
		{
			EnchantmentSetUpdateReq enchantmentSetUpdateReq2 = task as EnchantmentSetUpdateReq;
			if (enchantmentSetUpdateReq2.Result == 0)
			{
				StartUpdatePipeLine();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSucceed);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(enchantmentSetUpdateReq2.Result);
			}
		};
		enchantmentSetUpdateReq.Start();
	}

	private void SendJewelryPlanApplyReq(int _1, int _1)
	{
		if (m_charDataType == CharacterDetailDataType.EquipSeparator)
		{
			EquipSeparatorWrapper.SendEnchantmentSetApplyReq(_1, _1, (bool flag) =>
			{
				if (flag)
				{
					m_charInfo = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_charId);
					m_allEquipInfo = m_charInfo._0024Bhd();
					StartUpdatePipeLine();
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip4);
				}
			});
			return;
		}
		EnchantmentSetApplyReq enchantmentSetApplyReq = new EnchantmentSetApplyReq(_1, _1);
		enchantmentSetApplyReq.EventOnStop += (Task task) =>
		{
			EnchantmentSetApplyReq enchantmentSetApplyReq2 = task as EnchantmentSetApplyReq;
			if (enchantmentSetApplyReq2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.JewelryPlanAppliedToChar);
				StartUpdatePipeLine();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip4);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(enchantmentSetApplyReq2.Result);
			}
		};
		enchantmentSetApplyReq.Start();
	}

	private JewelryPlanInfo ConstructNewJewelryInfo(int _1, int _1, List<CharacterEquipInfo> _1)
	{
		JewelryPlanInfo jewelryPlanInfo = new JewelryPlanInfo();
		jewelryPlanInfo.m_charId = _1;
		jewelryPlanInfo.m_index = _1;
		for (int i = 0; i < _1.Count; i++)
		{
			jewelryPlanInfo.m_jewelryIds[i] = _1.get_Item(i).ScrollId;
		}
		return jewelryPlanInfo;
	}

	private Dictionary<int, int> ConstructAllNotEnoughEquipItemOnMinPowerChar(JewelryPlanInfo _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] jewelryIds = _1.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0 && !CharacterUtil.IsEnchantmentItemOnCharater(m_charDataType, num, _1.m_charId) && !CharacterUtil.HasEnoughEnchantmentItemToEquip(m_charDataType, num))
			{
				int minBattlePowerCharJewelryInfo = CustomizedCharacterUIUtility.GetMinBattlePowerCharJewelryInfo(m_charDataType, num);
				dictionary.Add(num, minBattlePowerCharJewelryInfo);
			}
		}
		return dictionary;
	}
}
