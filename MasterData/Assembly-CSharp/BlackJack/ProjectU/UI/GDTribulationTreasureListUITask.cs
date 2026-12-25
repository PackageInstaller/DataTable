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

public class GDTribulationTreasureListUITask(string p1) : UITask(p1)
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

	public static void StartUITask(int p1, UIIntent p2, int p3, Action<bool> p4 = null)
	{
		if (GDTribulationMainUtil.IsFuncOpen(p1, p2: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(GDTribulationTreasureListUITask).Name);
			uIIntentReturnable.SetParam(ParamKey_EntryId, p1);
			uIIntentReturnable.SetParam(ParamKey_CharId, p3);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4);
		}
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

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnSpGetPath(UIControllerBase p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		ConfigDataItemInfo configDataItemInfo = ((configDataGDTribulationEntryInfo != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID) : null);
		if (configDataItemInfo != null && configDataGDTribulationEntryInfo != null)
		{
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent);
		}
	}

	private void OnFunctionClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationTreasure);
	}

	private void OnTreasureUseClick(int p1)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			return;
		}
		if (!GDTribulationSpUtil.IsTreasureUnlock(p1))
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p1);
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(configDataGDTribulationTreasureInfo.LimitAchievementIds.get_Item(0));
			MessageBox.Show(string.Format(StringTableId.StringTableId_GDTSpTreasure2.GetString(), configDataBattleAchievementInfo.Name, GDTribulationMainUtil.GetLevelName(configDataGDTribulationTreasureInfo.LimitLevelId)), () =>
			{
				OnGotoAchievement(p1);
			}, null, MessageBoxType.Normal, p5: true);
			return;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
		GDTribulationSPCharInfo spCharacterInfo = GDTribulationSpUtil.GetSpCharacterInfo(m_entryId, m_selectCharId);
		int num = gDTribulationEntryInfo._0024Cjb(p1);
		int num2 = spCharacterInfo?.TreasureIdEquiped ?? 0;
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo2 = ((num2 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(num2));
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p1);
		bool isEquip = num2 != p1;
		if (!GameStaticVar.gamePlayer._0024MVD(m_entryId, m_selectCharId, p1, isEquip, out var p2, out var p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		Action action = () =>
		{
			GDTribulationSPCharEquipTreasureNetTask gDTribulationSPCharEquipTreasureNetTask = new GDTribulationSPCharEquipTreasureNetTask(m_entryId, m_selectCharId, p1, isEquip);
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
			if (p2 != null && p2.Count > 0)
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
				MessageBox.Show(stringBuilder.ToString(), action, null, MessageBoxType.Normal, p5: true);
			}
			else
			{
				action();
			}
		}
		else
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			if (p2 != null && p2.Count > 0)
			{
				stringBuilder2.AppendLine(StringTableId.StringTableId_GDTSpTreasure5.GetString());
			}
			if (stringBuilder2.Length > 0)
			{
				MessageBox.Show(stringBuilder2.ToString(), action, null, MessageBoxType.Normal, p5: true);
			}
			else
			{
				action();
			}
		}
	}

	private void OnGotoAchievement(int p1)
	{
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p1);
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
		Singleton<EventManager>.Instance._0024BOb(EventID.GDTribulation_MoveToLevelAndCheckAchievement, configDataGDTribulationTreasureInfo.LimitLevelId);
		Pause();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_selectCharId = uIIntentCustom.GetStructParam<int>(ParamKey_CharId);
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}
}
