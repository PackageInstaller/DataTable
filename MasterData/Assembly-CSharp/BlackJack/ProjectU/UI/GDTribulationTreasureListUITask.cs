using System;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationTreasureListUITask(string _1) : UITask(_1)
{
	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_CharId = "CharId";

	private GDTribulationTreasureListUIController m_mainCtrl;

	private int m_entryId;

	private int m_selectCharId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationTreasureListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/BaoWuHouseUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationTreasureListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationTreasureListUIController"),
			m_ctrlName = "GDTribulationTreasureListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, UIIntent _1, int _1, Action<bool> _1 = null)
	{
		if (GDTribulationMainUtil.IsFuncOpen(_1, _1: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationTreasureListUITask).Name);
			uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
			uIIntentReturnable.SetParam(ParamKey_CharId, _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationTreasureListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnFunctionClick);
			m_mainCtrl.SetButtonClickListener("m_spPointBtn1", OnSpGetPath);
			m_mainCtrl.SetButtonClickListener("m_spPointBtn2", OnSpGetPath);
			m_mainCtrl.EventOnTreasureUse = OnTreasureUseClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowUIProcess());
		}
		m_mainCtrl.UpdatePanel(m_entryId, m_selectCharId, flag);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnSpGetPath(UIControllerBase _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		ConfigDataItemInfo configDataItemInfo = ((configDataGDTribulationEntryInfo != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID) : null);
		if (configDataItemInfo != null && configDataGDTribulationEntryInfo != null)
		{
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent);
		}
	}

	private void OnFunctionClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationTreasure);
	}

	private void OnTreasureUseClick(int _1)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			return;
		}
		if (!GDTribulationSpUtil.IsTreasureUnlock(_1))
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(configDataGDTribulationTreasureInfo.LimitAchievementIds.get_Item(0));
			MessageBox.Show(string.Format(StringTableId.StringTableId_GDTSpTreasure2.GetString(), configDataBattleAchievementInfo.Name, GDTribulationMainUtil.GetLevelName(configDataGDTribulationTreasureInfo.LimitLevelId)), () =>
			{
				OnGotoAchievement(_1);
			}, null, MessageBoxType.Normal, _1: true);
			return;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(m_entryId);
		GDTribulationSPCharInfo spCharacterInfo = GDTribulationSpUtil.GetSpCharacterInfo(m_entryId, m_selectCharId);
		int num = gDTribulationEntryInfo._0024uib(_1);
		int num2 = spCharacterInfo?.TreasureIdEquiped ?? 0;
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo2 = ((num2 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(num2));
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
		bool isEquip = num2 != _1;
		if (!GameStaticVar.gamePlayer._0024UpD(m_entryId, m_selectCharId, _1, isEquip, out var _2, out var _3))
		{
			CommonUtility.ShowErrorCodeStringInfo(_3);
			return;
		}
		Action action = () =>
		{
			GDTribulationSPCharEquipTreasureNetTask gDTribulationSPCharEquipTreasureNetTask = new GDTribulationSPCharEquipTreasureNetTask(m_entryId, m_selectCharId, _1, isEquip);
			gDTribulationSPCharEquipTreasureNetTask.EventOnStop += (Task task) =>
			{
				GDTribulationSPCharEquipTreasureNetTask gDTribulationSPCharEquipTreasureNetTask2 = task as GDTribulationSPCharEquipTreasureNetTask;
				if (gDTribulationSPCharEquipTreasureNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(gDTribulationSPCharEquipTreasureNetTask2.Result);
				}
				else
				{
					StartUpdatePipeLine();
				}
			};
			gDTribulationSPCharEquipTreasureNetTask.Start();
		};
		if (isEquip)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num3 = 0;
			if (num <= 0)
			{
				num3 = ((configDataGDTribulationTreasureInfo2 == null) ? configDataGDTribulationTreasureInfo3.EquipNeedSp : (configDataGDTribulationTreasureInfo3.EquipNeedSp - configDataGDTribulationTreasureInfo2.EquipNeedSp));
			}
			else
			{
				num3 = ((configDataGDTribulationTreasureInfo2 != null) ? (-configDataGDTribulationTreasureInfo2.EquipNeedSp) : 0);
			}
			if (num > 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
				stringBuilder.AppendLine(string.Format(StringTableId.StringTableId_GDTSpTreasure4.GetString(), configDataCharacterInfo.Name));
			}
			if (_2 != null && _2.Count > 0)
			{
				stringBuilder.AppendLine(StringTableId.StringTableId_GDTSpTreasure1.GetString());
			}
			string text = ((num3 > 0) ? "-" : "+");
			if (num3 != 0)
			{
				text += Mathf.Abs(num3);
				text = UIUtility.AddColorTag(text, (num3 > 0) ? "#FF000C" : "#00FF0C");
				stringBuilder.AppendLine(string.Format(StringTableId.StringTableId_GDTSpTreasure3.GetString(), text));
			}
			if (stringBuilder.Length > 0)
			{
				MessageBox.Show(stringBuilder.ToString(), action, null, MessageBoxType.Normal, _1: true);
			}
			else
			{
				action();
			}
		}
		else
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			if (_2 != null && _2.Count > 0)
			{
				stringBuilder2.AppendLine(StringTableId.StringTableId_GDTSpTreasure5.GetString());
			}
			if (stringBuilder2.Length > 0)
			{
				MessageBox.Show(stringBuilder2.ToString(), action, null, MessageBoxType.Normal, _1: true);
			}
			else
			{
				action();
			}
		}
	}

	private void OnGotoAchievement(int _1)
	{
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		UITaskBase uITaskBase = null;
		if (configDataGDTribulationEntryInfo.Type == 1)
		{
			uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType2UITask).Name);
		}
		else
		{
			uITaskBase = ((configDataGDTribulationEntryInfo.Type != 2) ? UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainUITask).Name) : UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType3UITask).Name));
		}
		GDTribulationMainUtil.StartMainUITask((uITaskBase != null) ? (uITaskBase.CurrentIntent as UIIntentReturnable).PrevTaskIntent : null, m_entryId);
		Singleton<EventManager>.Instance._0024sNb(EventID.GDTribulation_MoveToLevelAndCheckAchievement, configDataGDTribulationTreasureInfo.LimitLevelId);
		Pause();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_selectCharId = uIIntentCustom.GetStructParam<int>(ParamKey_CharId);
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}
}
